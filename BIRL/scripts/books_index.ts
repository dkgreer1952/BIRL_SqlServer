import { broadcastChannel, configChannel, jsontype, dataItems, configItems, dataActions, BIRLMessage, ConfigMessage, getElementById, rejectPromise, parseBool, InitSort } from 'globals';
import { WikiName, GoodReads } from 'search_lib';

//Manually synchronize with the ColumnCounts class in Books.Index.cshtml.cs
interface ColumnCounts {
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
    btnSql = document.getElementById('btnSql')!,
    searchEl = getElementById<HTMLInputElement>('Search')!,
    queryEl = getElementById<HTMLInputElement>('jsonQuery')!,
    paramsEl = getElementById<HTMLInputElement>('jsonParams')!,
    tblBooks = getElementById<HTMLTableElement>('tblBooks')!,
    btnClear = getElementById<HTMLButtonElement>('btnClear')!,
    clearText = 'Clear Filter',
    confirm = 'Confirm: Clear Filter?',
    bDescriptions = parseBool(tblBooks.dataset.descriptions!);

let showcounts = parseBool(document.querySelector<HTMLElement>(`[data-columncounts]`)!.dataset.columncounts!);

btnClear.textContent = clearText;

const alertPlaceholder = getElementById('sqlinfoPlaceholder')!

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

        getElementById('copySql')!.onclick = () => {
            navigator.clipboard.writeText(message)

            const theToast = GetToast(getElementById('clipboardToast')!)
            theToast.show()
        }
    }
    else {
        //The alert is already showing. Dismiss it. (btnSql toggle)
        document.querySelector<HTMLButtonElement>(`button[data-bs-dismiss="alert"]`)!.click()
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

    btnSql.onclick = () => appendAlert(btnSql.dataset.sqlinfo!, 'info')

    //Use event delegation to process any click in the books table with a single listener and handler
    //https://www.geeksforgeeks.org/javascript/event-delegation-in-javascript/

    document.getElementById('tblBooks')!.onclick = (evt) => {
        const el = evt.target as HTMLElement, nodeName = el.nodeName.toLowerCase();
        let authorEl: HTMLAnchorElement;
        switch (nodeName) {
            case 'span':
                authorEl = el.parentElement!.nextElementSibling!.querySelector(`a`)!;
                GoodReads(el.textContent, authorEl.dataset.authorName!);
                break;

            default: //Possible a, svg, or use clicked
                const btn = el.closest(`button`) as HTMLButtonElement;
                if (btn != null) { //if there was a button parent it's a Wiki button
                    authorEl = btn.nextElementSibling as HTMLAnchorElement;
                    WikiName(authorEl.dataset.authorName!);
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
            selectFilter(0, 0)
                .then((response) => {
                    if (response.ok) {
                        bcDataChanged.postMessage(new BIRLMessage(dataItems.FilterGroup, dataActions.Updated));
                        location.reload();
                    }
                }).catch((error) => {
                    console.error(error)
                    alert(error)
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
    const filterParent = document.querySelector<HTMLDivElement>('div.accordion')!;
    filterParent.onclick = (evt) => {
        const btn = (evt.target as HTMLElement).closest('button.filter') as HTMLButtonElement;
        if (btn) {
            selectFilter(+btn.dataset.groupId!, +btn.dataset.filterId!)
                .then((response) => {
                    if (response.ok) {
                        bcDataChanged.postMessage(new BIRLMessage(dataItems.FilterGroup, dataActions.Updated));
                        location.reload(); //with new filter
                    }
                }).catch((error) => {
                    console.error(error)
                    alert(error)
                })
        }
    }

    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data as BIRLMessage;
        switch (birlMsg.item) {
            case dataItems.DataOwner: location.href = '/Books'; break;
            case dataItems.Book:
                if (birlMsg.action == dataActions.Added) {
                    AddBook(birlMsg.id, birlMsg.owner!)
                }
                else if (birlMsg.action == dataActions.Updated) {
                    UpdateBook(birlMsg.id, birlMsg.owner!)
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    DeleteBook(birlMsg.id, birlMsg.owner!)
                }
                break;
            case dataItems.Author:
                if (birlMsg.action == dataActions.Updated) {
                    UpdateAuthor(birlMsg.id, birlMsg.owner!)
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    DeleteAuthor(birlMsg.id)
                }
                break;
            case dataItems.Genre:
                if (birlMsg.action == dataActions.Updated) {
                    UpdateGenre(birlMsg.id, birlMsg.owner!)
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
            case configItems.ShowColumnCounts: showcounts = configMsg.checked!; UpdateColumnCounts(configMsg.owner!); break;
            case configItems.Banner: setBanner(); break;
        };
    };

    InitSort();

} //Initialize

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", Initialize)
}
else {
    // `DOMContentLoaded` has already fired
    Initialize()
}

async function selectFilter(groupId: number, filterId: number) {
    let dataOwner: string | null = null;
    let dataOwnerCookie = tblBooks.dataset.cookieName;
    if (dataOwnerCookie) {
        dataOwner = getCookie(dataOwnerCookie);
    }
    dataOwner ??= '*';

    const url = `/api/selectfilter/${dataOwner}/${groupId}/${filterId}`
    return await fetch(url, {
        method: 'put'
    }).then((response) => {
        if (response.ok) {
            return response;
        }
        else {
            return rejectPromise(response, url);
        }
    });
}

function buildUrl(searchIn?: string): string {
    const url = `/Books`;
    const searchParams = new URLSearchParams();

    if (searchEl.value.length > 0) {
        searchParams.append('Search', searchEl.value);
    }

    if (searchIn && searchIn.length > 0) {
        searchParams.append('SearchIn', searchIn);
    }

    return searchParams.size > 0 ? `${url}?${searchParams.toString()}` : url;
}


function search(searchIn?: string) {
    location.replace(buildUrl(searchIn));
}

function DeleteAuthor(id: number) {
    let authors = document.querySelectorAll(`*[data-authorid="${id}"]`)
    authors.forEach(author => author.remove())
}

function UpdateAuthor(id: number, owner: string) {
    //Get all the books having this author and redraw the rows
    const url = `/api/books/booksforauthor/${id}/${owner}`;
    fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url)
    ).then((authorBooks: number[]) => {
        authorBooks.forEach(bookId => {
            UpdateBook(bookId, owner);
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
    fetch(url).then((response) => response.ok ? response.text() : rejectPromise(response, url)
    ).then((name) => {
        let genres = document.querySelectorAll(`*[data-genreid="${id}"]`)
        genres.forEach(genre => genre.textContent = name)
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

async function isBookVisible(id: number) {

    const url = `/api/books/isbookvisible/${id}/${paramsEl.value}`

    return await fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype
        },
        body: queryEl.value
    }).then((response) => response.ok ? response.json() : rejectPromise(response, url));
}

async function getRowHTML(id: number, owner: string) {
    const url = `?handler=BookRowPartial&id=${id}&owner=${owner}&bDescriptions=${bDescriptions}`;

    return await fetch(url)
        .then(response => response.ok ? response.text() : rejectPromise(response, url))
}

function AddBook(id: number, owner: string) {
    let rowid = `BookId${id}`;

    //Hedge against duplicate rows
    const existingRow = getElementById<HTMLTableRowElement>(rowid);
    if (existingRow) {
        console.error(`AddBook: A row already exists for book id ${id}! Aborting.`);
        return;
    }

    isBookVisible(id)
        .then((belongsHere) => {
            if (belongsHere) {
                //Create a new row off-DOM and populate it
                const newRow = document.createElement('tr') as HTMLTableRowElement;
                const rowCreated = newRow instanceof HTMLTableRowElement;

                if (rowCreated) {
                    newRow.id = rowid;
                    getRowHTML(id, owner)
                        .then((html) => {
                            newRow.innerHTML = html;
                            const theDescription = newRow.querySelector('[data-bs-toggle="tooltip"]')
                            if (theDescription != null) {
                                GetTooltip(theDescription)
                            }
                            //Insert the off-DOM row at the top
                            console.log(`Inserting row at top for book id: ${id}`)
                            tblBooks.tBodies[0].prepend(newRow);
                            window.scrollTo(0, 0);

                            btnSql.textContent = tblBooks.tBodies[0].rows.length.toString();
                            UpdateColumnCounts(owner);
                        }).catch((error) => {
                            console.error(error)
                            alert(`function BookRowPartial: ${error}`)
                        });
                }
                else {
                    console.error(`AddBook: Failed to create row for book id: ${id}`);
                }
            }
            else {
                console.log(`Book id ${id} is filtered out for this page.  No row inserted.`)
            }

        })
        .catch((error) => {
            console.error(error)
            alert(`function AddBook: ${error}`)
        });
}

function UpdateBook(id: number, owner: string) {
    const rowid = `BookId${id}`
    let theRow = getElementById<HTMLTableRowElement>(rowid) //Try to find the row

    isBookVisible(id)
        .then((belongsHere) => {
            if (belongsHere) {
                if (theRow == null) {
                    //Couldn't find it.  Make a new row at the top
                    theRow = document.createElement('tr');
                    const rowCreated = theRow instanceof HTMLTableRowElement;

                    if (rowCreated) {
                        theRow.id = rowid

                        getRowHTML(id, owner)
                            .then((html) => {
                                theRow!.innerHTML = html;
                                console.log(`UpdateBook: Inserting row at top for book id: ${id}`)
                                tblBooks.tBodies[0].prepend(theRow!);
                                window.scrollTo(0, 0);

                                const theDescription = theRow!.querySelector('[data-bs-toggle="tooltip"]')
                                if (theDescription != null) {
                                    GetTooltip(theDescription)
                                }

                                UpdateColumnCounts(owner);
                                btnSql.textContent = tblBooks.tBodies[0].rows.length.toString();
                            })
                            .catch((error) => {
                                console.error(error)
                                alert(`function BookRowPartial: ${error}`)
                            });
                    }
                    else {
                        console.error(`UpdateBook: Failed to create new row for book id: ${id}`)
                    }
                }
                else {
                    //Row existed. Update it in-place
                    getRowHTML(id, owner)
                        .then((html) => {
                            theRow!.innerHTML = html;
                            const theDescription = theRow!.querySelector('[data-bs-toggle="tooltip"]')
                            if (theDescription != null) {
                                GetTooltip(theDescription)
                            }

                            UpdateColumnCounts(owner);
                            btnSql.textContent = tblBooks.tBodies[0].rows.length.toString();

                            console.log(`UpdateBook: Updated row for book id ${id} in-place`)
                        }).catch((error) => {
                            console.error(error)
                            alert(`function BookRowPartial: ${error}`)
                        });
                }
            }
            else {
                //Row is filtered out
                console.log(`UpdateBook: Removing row for book id ${id}`)
                theRow?.remove();

                UpdateColumnCounts(owner);
                btnSql.textContent = tblBooks.tBodies[0].rows.length.toString();
            }
        }).catch((error) => {
            console.error(error)
            alert(`function UpdateBook: ${error}`)
        });
}

function DeleteBook(id: number, owner: string) {
    const theRow = document.getElementById(`BookId${id}`)!
    const btnSql = document.getElementById('btnSql')!

    if (theRow != null) {
        theRow.remove()
        btnSql.textContent = tblBooks.tBodies[0].rows.length.toString();
        UpdateColumnCounts(owner);
    }
}

function UpdateColumnCounts(owner: string) {
    const countEls = document.querySelectorAll<HTMLDivElement>('div.header-count');
    if (showcounts) {
        if (paramsEl?.value == null || paramsEl?.value == '') {
            alert('UpdateColumnCounts: parameters is null!');
            return;
        }

        if (queryEl?.value == null || queryEl?.value == '') {
            alert('UpdateColumnCounts: query is null!');
            return;
        }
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
            document.getElementById("numHardcover")!.textContent = counts.numHardcover.toString()
            document.getElementById("numPaperback")!.textContent = counts.numPaperback.toString()
            document.getElementById("numKindle")!.textContent = counts.numKindle.toString()
            document.getElementById("numNook")!.textContent = counts.numNook.toString()
            document.getElementById("numAcquired")!.textContent = counts.numAcquired.toString()
            document.getElementById("numRead")!.textContent = counts.numRead.toString()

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
