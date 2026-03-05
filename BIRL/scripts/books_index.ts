import { broadcastChannel, configChannel, dataItems, configItems, dataActions, BIRLMessage, ConfigMessage, getElementById, rejectPromise, parseBool, sortTable, IndicatorClass } from 'globals';
import { WikiName, GoodReads } from 'search_lib';

//Manually synchronize with the ColumnCounts class in Books.Index.cshtml.cs
class ColumnCounts {
    showColumnCounts: boolean
    numHardcover: number
    numPaperback: number
    numKindle: number
    numNook: number
    numAcquired: number
    numRead: number
}

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),
    btnSql = document.getElementById('btnSql'),
    searchEl = getElementById<HTMLInputElement>('Search'),
    queryEl = getElementById<HTMLInputElement>('jsonQuery'),
    paramsEl = getElementById<HTMLInputElement>('jsonParams'),
    tblBooks = getElementById<HTMLTableElement>('tblBooks'),
    modalLists = getElementById('modalLists'),
    modalListsTitle = modalLists.querySelector('*.modal-title'),
    listsBody = getElementById<HTMLTableElement>('tblBookList').tBodies[0],
    btnClear = getElementById<HTMLButtonElement>('btnClear'),
    clearText = 'Clear Filter',
    confirm = 'Confirm: Clear Filter?',
    bDescriptions = parseBool(tblBooks.dataset.descriptions),
    jsontype = 'application/json';

let showcounts = parseBool(document.querySelector<HTMLElement>(`[data-columncounts]`).dataset.columncounts);

btnClear.textContent = clearText;

const alertPlaceholder = getElementById('sqlinfoPlaceholder')

const appendAlert = (message: string, type: string) => {
    if (!getElementById('sqlAlert')) {
        alertPlaceholder.innerHTML =
            `<div id="sqlAlert" class="alert alert-${type} alert-dismissible" role="alert">
               <button id='copySql' type="button" class="float-end  border-0 bg-transparent d-print-none" title="Copy to clipboard" ><i class="fa-regular fa-copy fa-lg"></i></button>
               <pre>${message}</pre>
               <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
            </div>`;

        const sqlAlert = getElementById('sqlAlert')
        if (sqlAlert) {
            sqlAlert.addEventListener('closed.bs.alert', event => {
                searchEl.focus()
            })
        }

        getElementById('copySql').onclick = () => {
            navigator.clipboard.writeText(message)

            const theToast = GetToast(getElementById('clipboardToast'))
            theToast.show()
        }
    }
    else {
        //The alert is already showing. Dismiss it. (btnSql toggle)
        document.querySelector<HTMLButtonElement>(`button[data-bs-dismiss="alert"]`).click()
    }
}

function Initialize() {
    ActivateTooltips()
    ActivatePopovers();

    //Focus the search box when the tab is clicked
    document.addEventListener('visibilitychange', () => {
        if (!document.hidden) {
            searchEl.focus();
        }
    });

    /*
    Fix following browser dev tools error when closing modal:

    Blocked aria-hidden on an element because its descendant retained focus.
    The focus must not be hidden from assistive technology users.
    Avoid using aria-hidden on a focused element or its ancestor.
    Consider using the inert attribute instead, which will also prevent focus.
    */

    document.addEventListener('hide.bs.modal', () => {
        if (document.activeElement) {
            (document.activeElement as HTMLElement).blur();
        }
    });

    btnSql.onclick = () => appendAlert(btnSql.dataset.sqlinfo, 'info')

    //Use event delegation to process any click in the books table with a single listener and handler
    //https://www.geeksforgeeks.org/javascript/event-delegation-in-javascript/

    document.getElementById('tblBooks').onclick = (evt) => {
        const el = evt.target as HTMLElement, nodeName = el.nodeName.toLowerCase();
        let authorEl: HTMLAnchorElement;
        let bookIdEl: HTMLAnchorElement;
        switch (nodeName) {
            case 'span':
                authorEl = el.parentElement.nextElementSibling.querySelector(`a`);
                GoodReads(el.textContent, authorEl?.textContent);
                break;
            case 'button':
                bookIdEl = el.closest('tr').querySelector('a') as HTMLAnchorElement;
                ShowBookLists(+bookIdEl.textContent);
                break;
            default: //Possible a, svg, or use clicked
                const btn = el.closest(`button`) as HTMLButtonElement;
                if (btn != null) { //if there was a button parent it's a Wiki button
                    authorEl = btn.nextElementSibling as HTMLAnchorElement;
                    WikiName(authorEl.textContent);
                }
            //otherwise, a link was clicked. Perform default action
        }
    }

    btnClear.onclick = (evt) => {
        if (btnClear.textContent != confirm) {
            evt.preventDefault(); //Don't post the Filter change until the user confirms the clear
            btnClear.textContent = confirm;
            setTimeout(function () { btnClear.textContent = clearText }, 3000); //The user has 3 seconds to confirm the clear before the button reverts
        }
        else { //Clear confirmed
            saveFilter(0, 0)
                .then(() => {
                    bcDataChanged.postMessage(new BIRLMessage(dataItems.FilterGroup, dataActions.Updated));
                    location.reload();
                });
        }
    }

    //Column counts are visible by default.  If this option is off, explicitly hide them.
    if (!showcounts) {
        const countEls = document.querySelectorAll<HTMLDivElement>('div.header-count');
        countEls.forEach(el => {
            el.classList.add('invisible')
        })
    }

    const searchInBtns = document.querySelectorAll<HTMLButtonElement>('button[data-search-in]');
    searchInBtns.forEach(btn => {
        btn.onclick = () => search(btn.dataset.searchIn);
    })

    searchEl.onkeydown = (e) => {
        if (e.key === 'Enter') {
            search();
        }
    }

    //Single listener for all filter buttons
    const filterParent = document.querySelector<HTMLDivElement>('div.accordion');
    filterParent.onclick = (evt: any) => {
        const btn = evt.target.closest('button.filter') as HTMLButtonElement;
        if (btn) {
            saveFilter(+btn.dataset.groupId, +btn.dataset.filterId)
                .then((response) => {
                    if (response.ok) {
                        bcDataChanged.postMessage(new BIRLMessage(dataItems.FilterGroup, dataActions.Updated));
                        location.reload(); //with new filter
                    }
                    //No need to catch and report errors, as saveFilter will have already reported them
                })
        }
    }

    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data as BIRLMessage;
        switch (birlMsg.item) {
            case dataItems.DataOwner: location.href = '/Books'; break;
            case dataItems.Book:
                if (birlMsg.action == dataActions.Added) {
                    AddBook(birlMsg.id, birlMsg.owner)
                }
                else if (birlMsg.action == dataActions.Updated) {
                    UpdateBook(birlMsg.id, birlMsg.owner)
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    DeleteBook(birlMsg.id)
                }
                setTimeout(function () { UpdateColumnCounts(birlMsg.owner); }, 500);
                break;
            case dataItems.Author:
                if (birlMsg.action == dataActions.Updated) {
                    UpdateAuthor(birlMsg.id, birlMsg.owner)
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    DeleteAuthor(birlMsg.id)
                }
                break;
            case dataItems.Genre:
                if (birlMsg.action == dataActions.Updated) {
                    UpdateGenre(birlMsg.id, birlMsg.owner)
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    DeleteGenre(birlMsg.id)
                }
                break;
            case dataItems.Booklist:
                if (birlMsg.action == dataActions.Deleted || birlMsg.action == dataActions.Updated) {
                    location.reload()
                }
                break;
            default:
        }
    }

    bcConfigChanged.onmessage = (messageEvent) => {
        const configMsg = messageEvent.data as ConfigMessage;
        switch (configMsg.item) {
            case configItems.DescPopup:
            case configItems.QueryPopup:
            case configItems.MaxBooks:
            case configItems.Sorting:
            case configItems.Filters: location.href = '/Books'; break;
            case configItems.ShowColumnCounts: showcounts = configMsg.checked; UpdateColumnCounts(configMsg.owner); break;
            case configItems.Banner: setBanner(); break;
        };
    };

    const sortHeaders = document.querySelectorAll<HTMLButtonElement>(`button.sort-button`);
    sortHeaders.forEach(btn => {
        btn.onclick = () => sortTable(btn);
    })

    //Apply the up or down sort direction indicator to the current sort column header
    const url = new URL(window.location.href);
    const sortCol = url.searchParams.get('sortCol');

    const sortBtn = document.querySelector<HTMLButtonElement>(`[data-col-name="${sortCol}"]`);
    if (sortBtn) {
        const sortDir = url.searchParams.get('sortDir');
        sortBtn.classList.add(IndicatorClass(sortBtn.dataset.colType, sortDir));
    }

} //Initialize

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", Initialize)
}
else {
    // `DOMContentLoaded` has already fired
    Initialize()
}

async function saveFilter(groupId: number, filterId: number) {
    let result = new Response(null, { status: 500, statusText: "Filter not saved" });
    const url = `/api/savefilter/${getCookie('BIRL_DataOwner')}/${groupId}/${filterId}`
    await fetch(url, {
        method: 'put'
    }).then((response) => {
        if (response.ok) {
            return response;
        }
        else {
            return rejectPromise(response, url);
        }
    }
    ).then((out) => {
        result = out;
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
    return result;
}

function buildUrl(searchIn?: string): string {
    const url = `/Books`;
    const searchParams = new URLSearchParams();

    if (searchEl.value.length > 0) {
        searchParams.append('Search', searchEl.value);
    }

    if (searchIn?.length > 0) {
        searchParams.append('SearchIn', searchIn);
    }

    return searchParams.size > 0 ? `${url}?${searchParams.toString()}` : url;
}

function search(searchIn?: string) {
    location.replace(buildUrl(searchIn));
}

function ShowBookLists(bookid: number) {
    modalListsTitle.textContent = `Lists for book id ${bookid}`;

    //Fetch the lists for this book
    const url = `?handler=AssignedListsPartial&id=${bookid}&owner=${getCookie('BIRL_DataOwner')}`;
    fetch(url).then((response) => response.ok ? response.text() : rejectPromise(response, url))
        .then((html) => {
            listsBody.innerHTML = html;
            listsBody.scrollTo(0, 0);
            GetModal(modalLists).show()
            const tips = listsBody.querySelectorAll(`[data-bs-title]`);
            tips.forEach(tip => GetTooltip(tip));
        }).catch((error) => {
            console.error(error);
            alert(error);
        });
}

function DeleteAuthor(id: number) {
    let authors = document.querySelectorAll(`*[data-authorid="${id}"]`)
    authors.forEach(author => author.remove())
}

function UpdateAuthor(id: number, owner: string) {
    const url = `/api/authors/authorname/${id}/${owner}`
    fetch(url, {
        method: 'get',
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
    ).then((name) => {
        let authors = document.querySelectorAll(`*[data-authorid="${id}"]`)
        authors.forEach(author => {
            let authorAnchor = author.querySelector('a')
            authorAnchor.textContent = name
            let authorWiki = author.querySelector('button')
            authorWiki.dataset.author = name
            authorWiki.onclick = () => WikiName(name)
        })
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function DeleteGenre(id: number) {
    let genres = document.querySelectorAll(`*[data-genreid="${id}"]`)
    genres.forEach(genre => genre.remove())
}

function UpdateGenre(id: number, owner: string) {
    const url = `/api/genres/genrename/${id}/${owner}`
    fetch(url, {
        method: 'get',
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
    ).then((name) => {
        let genres = document.querySelectorAll(`*[data-genreid="${id}"]>a`)
        genres.forEach(genre => genre.textContent = name)
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function AddBook(id: number, owner: string) {
    const url = `/api/books/isbookvisible/${id}/${paramsEl.value}`
    let rowid = `BookId${id}`
    let numbooks = +btnSql.textContent
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype
        },
        body: queryEl.value
    }).then((response) => response.ok ? response.json() : rejectPromise(response, url)
    ).then((IsVisible) => {
        if (IsVisible) {
            //Create a new row off-DOM and populate it
            const newRow = document.createElement('tr') as HTMLTableRowElement;
            newRow.id = rowid;
            const url = `?handler=BookRowPartial&id=${id}&owner=${owner}&bDescriptions=${bDescriptions}`
            fetch(url)
                .then(response => response.ok ? response.text() : rejectPromise(response, url)
                ).then((html) => {
                    newRow.innerHTML = html;
                    const theDescription = newRow.querySelector('[data-bs-toggle="tooltip"]')
                    if (theDescription != null) {
                        GetTooltip(theDescription)
                    }
                    //Insert the off-DOM row at the top
                    tblBooks.tBodies[0].prepend(newRow);
                }).catch((error) => {
                    console.error(error)
                    alert(`function BookRowPartial: ${error}`)
                });
            btnSql.textContent = (++numbooks).toString()
        }
    }).catch((error) => {
        console.error(error)
        alert(`function AddBook: ${error}`)
    });
}

function UpdateBook(id: number, owner: string) {
    const url = `/api/books/isbookvisible/${id}/${paramsEl.value}`
    const rowid = `BookId${id}`
    let theRow = document.getElementById(rowid)
    let numbooks = +btnSql.textContent
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype
        },
        body: queryEl.value
    }).then((response) => response.ok ? response.json() : rejectPromise(response, url)
    ).then((IsVisible) => {
        if (IsVisible) {
            if (theRow == null) {
                theRow = document.createElement('tr') as HTMLTableRowElement;
                theRow.id = rowid
                btnSql.textContent = (++numbooks).toString()
            }
            const url = `?handler=BookRowPartial&id=${id}&owner=${owner}&bDescriptions=${bDescriptions}`
            fetch(url)
                .then(response => response.ok ? response.text() : rejectPromise(response, url)
                ).then((html) => {
                    theRow.innerHTML = html;
                    const theDescription = theRow.querySelector('[data-bs-toggle="tooltip"]')
                    if (theDescription != null) {
                        GetTooltip(theDescription)
                    }
                    if (theRow.parentElement == null) {
                        tblBooks.tBodies[0].prepend(theRow);
                    }
                }).catch((error) => {
                    console.error(error)
                    alert(`function BookRowPartial: ${error}`)
                });
        }
        else if (theRow != null) {
            theRow.remove()
            btnSql.textContent = (--numbooks).toString()
        }
    }).catch((error) => {
        console.error(error)
        alert(`function UpdateBook: ${error}`)
    });
}

function DeleteBook(id: number) {
    const theRow = document.getElementById(`BookId${id}`)
    const btnSql = document.getElementById('btnSql')
    let numbooks = +btnSql.textContent

    if (theRow != null) {
        theRow.remove()
        btnSql.textContent = (--numbooks).toString()
    }
}

function UpdateColumnCounts(owner: string) {
    const countEls = document.querySelectorAll<HTMLDivElement>('div.header-count');
    if (showcounts) {
        const url = `/api/books/updatecolumncounts/${paramsEl.value}`
        fetch(url, {
            method: 'post',
            headers: {
                "Content-type": jsontype
            },
            body: queryEl.value
        }).then(response => response.ok ? response.json() : rejectPromise(response, url)
        ).then((data) => {
            const counts = data as ColumnCounts;
            document.getElementById("numHardcover").textContent = counts.numHardcover.toString()
            document.getElementById("numPaperback").textContent = counts.numPaperback.toString()
            document.getElementById("numKindle").textContent = counts.numKindle.toString()
            document.getElementById("numNook").textContent = counts.numNook.toString()
            document.getElementById("numAcquired").textContent = counts.numAcquired.toString()
            document.getElementById("numRead").textContent = counts.numRead.toString()

            countEls.forEach(el => {
                el.classList.remove('invisible');
            })
        }).catch((error) => {
            const errMsg = `function UpdateColumnCounts: Sql: ${queryEl.value} Parameters: ${paramsEl.value} error: ${error}`;
            console.error(errMsg)
            alert(errMsg)
        });
    }
    else {
        countEls.forEach(el => {
            el.classList.add('invisible');
        })
    }
}
