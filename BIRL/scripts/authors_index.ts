import { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, rejectPromise, sortTable, IndicatorClass } from 'globals'
import { WikiName } from 'search_lib';

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    numAuthors = getElementById('numauthors'),
    minBooksEl = getElementById<HTMLInputElement>('MinBooks'),
    maxBooksEl = getElementById<HTMLInputElement>('MaxBooks'),
    searchEl = getElementById<HTMLInputElement>('Search'),
    authorFilterEl = getElementById<HTMLSelectElement>('authorFilter');

function Initialize() {
    ActivatePopovers();

    //Focus the search box when the tab is clicked
    document.addEventListener('visibilitychange', () => {
        if (!document.hidden) {
            searchEl.focus();
        }
    });

    authorFilterEl.onchange = () => {
        location.replace(buildUrl());
    }
    document.getElementById('tblAuthors').onclick = (evt) => {
        const btn = (evt.target as HTMLElement).closest('button.btn-wiki') as HTMLButtonElement;

        if (btn != null) {
            WikiName(btn.nextElementSibling.textContent);
        }
    }

    const searchInBtns = document.querySelectorAll<HTMLButtonElement>('button[data-search-in]');
    searchInBtns.forEach(btn => {
        btn.onclick = () => search(btn.dataset.searchIn);
    })

    const inputs = document.querySelectorAll<HTMLInputElement>('input');
    inputs.forEach(inputEl => {
        inputEl.onkeydown = (e) => {
            if (e.key === 'Enter') {
                search();
            }
        }
    })

    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data as BIRLMessage;

        switch (birlMsg.item) {
            case dataItems.DataOwner: location.href = '/Authors'; break;
            case dataItems.Book:
                if (birlMsg.action == dataActions.Added || birlMsg.action == dataActions.Updated) {
                    let rows = document.querySelectorAll<HTMLTableRowElement>(`[${dataItems.BookAttribute}]`);
                    let url
                    rows.forEach(row => {
                        url = `/api/authors/updatebooks/${row.dataset.updatebooks}/${birlMsg.owner}`
                        fetch(url, {
                            method: 'get',
                        }).then((response) => response.ok ? response.json() : rejectPromise(response, url)
                        ).then((numbooks) => {
                            let numauthors = +numAuthors.textContent;
                            let minBooks = parseInt(minBooksEl.value);
                            let maxBooks = parseInt(maxBooksEl.value);

                            if ((isNaN(minBooks) || numbooks >= minBooks) && (isNaN(maxBooks) || numbooks <= maxBooks)) {
                                row.querySelector('a.numbooks').textContent = numbooks
                                row.removeAttribute(dataItems.BookAttribute)
                            }
                            else {
                                row.remove()
                                numAuthors.textContent = (--numauthors).toString()
                            }
                        }).catch((error) => {
                            console.error(error)
                            alert(error)
                        });
                    })
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    location.reload()
                }

                break;
            case dataItems.Author:
                if (birlMsg.action == dataActions.Added) {
                    AddAuthor(birlMsg.id, birlMsg.owner);
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    DeleteAuthor(birlMsg.id, birlMsg.owner);
                }
                else if (birlMsg.action == dataActions.Updated) {
                    UpdateAuthor(birlMsg.id, birlMsg.owner);
                }
                break;
            case dataItems.BooksAuthorsLink:
                let row = getElementById<HTMLTableRowElement>(`AuthorId${birlMsg.id}`);
                if (row != null) {
                    row.setAttribute(dataItems.BookAttribute, birlMsg.id.toString());
                }
                else {
                    //This author is not presently on the screen. Should it be?

                    let url = `?handler=IsVisible&AuthorId=${birlMsg.id}&OwnerId=${birlMsg.owner}&Search=${searchEl.value}&SearchIn=${searchEl.dataset.searchin}`
                    fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url)
                    ).then((isVisible) => {
                        if (isVisible) {
                            //It should be.  Create and insert it
                            const tbody = getElementById<HTMLTableElement>('tblAuthors').tBodies[0]
                            row = document.createElement('tr') as HTMLTableRowElement;
                            row.id = `AuthorId${birlMsg.id}`
                            url = `?handler=AuthorRowPartial&id=${birlMsg.id}&owner=${birlMsg.owner}`
                            fetch(url)
                                .then(response => response.ok ? response.text() : rejectPromise(response, url)
                                ).then((html) => {
                                    row.innerHTML = html;
                                    row.setAttribute(dataItems.BookAttribute, birlMsg.id.toString());
                                    tbody.prepend(row);
                                }).catch((error) => {
                                    console.error(error)
                                    alert(error)
                                });
                        }
                    }).catch((error) => {
                        console.error(error)
                        alert(error)
                    });
                }
                break;
            default:
        };
    };

    bcConfigChanged.onmessage = (messageEvent) => {
        const configMsg = messageEvent.data as ConfigMessage;
        switch (configMsg.item) {
            case configItems.Banner: setBanner(); break;
            case configItems.MaxAuthors: location.href = "/Authors"; break;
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

function buildUrl(searchIn?: string): string {
    const url = `/Authors/${authorFilterEl.value}`;
    const searchParams = new URLSearchParams();

    if (minBooksEl.value.length > 0) {
        searchParams.append('MinBooks', minBooksEl.value);
    }

    if (maxBooksEl.value.length > 0) {
        searchParams.append('MaxBooks', maxBooksEl.value);
    }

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

function AddAuthor(id: number, owner: string) {
    const tbody = getElementById<HTMLTableElement>('tblAuthors').tBodies[0]

    let num = +numAuthors.textContent;

    const url = `?handler=IsVisible&AuthorId=${id}&OwnerId=${owner}&Search=${searchEl.value}&SearchIn=${searchEl.dataset.searchin}`

    fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url)
    ).then((isVisible) => {
        if (isVisible) {
            const newRow = document.createElement('tr') as HTMLTableRowElement;
            newRow.id = `AuthorId${id}`
            const url = `?handler=AuthorRowPartial&id=${id}&owner=${owner}`
            fetch(url)
                .then(response => response.ok ? response.text() : rejectPromise(response, url)
                ).then((html) => {
                    newRow.innerHTML = html;
                    tbody.prepend(newRow);
                }).catch((error) => {
                    console.error(error)
                    alert(error)
                });
            numAuthors.textContent = (++num).toString()
        }
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function DeleteAuthor(id: number, owner: string) {
    const row = getElementById<HTMLTableRowElement>(`AuthorId${id}`);
    let num = +numAuthors.textContent;

    if (row != null) {
        row.remove();
        numAuthors.textContent = (--num).toString();
    }
}

function UpdateAuthor(id: number, owner: string) {
    let rowid = `AuthorId${id}`;
    let row = getElementById<HTMLTableRowElement>(rowid);
    const tbody = getElementById<HTMLTableElement>('tblAuthors').tBodies[0];
    let num = +numAuthors.textContent;

    const url = `?handler=IsVisible&AuthorId=${id}&OwnerId=${owner}&Search=${searchEl.value}&SearchIn=${searchEl.dataset.searchin}`

    fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url)
    ).then((isVisible) => {
        if (isVisible) {
            if (row == null) {
                row = document.createElement('tr') as HTMLTableRowElement;
                row.id = rowid
                numAuthors.textContent = (++num).toString()
            }
            const url = `?handler=AuthorRowPartial&id=${id}&owner=${owner}`
            fetch(url)
                .then(response => response.ok ? response.text() : rejectPromise(response, url)
                ).then((html) => {
                    row.innerHTML = html
                    if (row.parentElement == null) {
                        tbody.prepend(row);
                    }
                }).catch((error) => {
                    console.error(error)
                    alert(error)
                });
        }
        else {
            if (row != null) {
                row.remove();
            }
            numAuthors.textContent = (--num).toString();
        }
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}
