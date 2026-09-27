import { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, rejectPromise, InitSort } from 'globals'
import { WikiName } from 'search_lib';

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    numAuthors = getElementById('numauthors')!,
    minBooksEl = getElementById<HTMLInputElement>('MinBooks')!,
    maxBooksEl = getElementById<HTMLInputElement>('MaxBooks')!,
    searchEl = getElementById<HTMLInputElement>('Search')!,
    authorFilterEl = getElementById<HTMLSelectElement>('authorFilter')!,
    tbody = getElementById<HTMLTableElement>('tblAuthors')!.tBodies[0];

/**
 * Determines whether this author should be visible on this page
 * @param AuthorId - The author id
 * @param Owner - The data owner
 * @returns - Promise<boolean>
 */
async function isAuthorVisible(AuthorId: number, Owner: string) {
    const url = `?handler=IsVisible&AuthorId=${AuthorId}&OwnerId=${Owner}&Search=${searchEl.value}&SearchIn=${searchEl.dataset.searchin}`;
    return await fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url))
        .then((visible) => visible as boolean)
}

/**
 * Gets the number of authors on this page
 * @returns - a string with the number of authors
 */
function getNumAuthors(): string {
    return tbody.rows.length.toString();
}

/**
 * Gets the html for the row of the rquested author
 * @param AuthorId - The author id
 * @param Owner - The data owner
 * @returns - Promise<string>
 */
async function getRowHTML(AuthorId: number, Owner: string) {
    const url = `?handler=AuthorRowPartial&id=${AuthorId}&owner=${Owner}`
    return await fetch(url)
        .then(response => response.ok ? response.text() : rejectPromise(response, url))
}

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

    document.getElementById('tblAuthors')!.onclick = (evt) => {
        const btn = (evt.target as HTMLElement).closest('button.btn-wiki') as HTMLButtonElement;

        if (btn != null) {
            const span = btn.nextElementSibling as HTMLSpanElement;
            WikiName(span.dataset.authorName!);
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
                    let url: string;
                    rows.forEach(row => {
                        url = `/api/authors/updatebooks/${row.dataset.updatebooks}/${birlMsg.owner}`
                        fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url)
                        ).then((numbooks) => {
                            let minBooks = parseInt(minBooksEl.value);
                            let maxBooks = parseInt(maxBooksEl.value);

                            if ((isNaN(minBooks) || numbooks >= minBooks) && (isNaN(maxBooks) || numbooks <= maxBooks)) {
                                row.querySelector('a.numbooks')!.textContent = numbooks
                                row.removeAttribute(dataItems.BookAttribute)
                            }
                            else {
                                row.remove()
                            }
                        }).catch((error) => {
                            console.error(error)
                            alert(error)
                        });
                    })
                    numAuthors.textContent = getNumAuthors();
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    location.reload()
                }

                break;
            case dataItems.Author:
                if (birlMsg.action == dataActions.Added) {
                    AddAuthor(birlMsg.id, birlMsg.owner!);
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    DeleteAuthor(birlMsg.id, birlMsg.owner!);
                }
                else if (birlMsg.action == dataActions.Updated) {
                    UpdateAuthor(birlMsg.id, birlMsg.owner!);
                }
                break;
            case dataItems.BooksAuthorsLink:
                let row = getElementById<HTMLTableRowElement>(`AuthorId${birlMsg.id}`)!;
                if (row != null) {
                    row.setAttribute(dataItems.BookAttribute, birlMsg.id.toString());
                }
                else {
                    //This author is not presently on the screen. Should it be?

                    isAuthorVisible(+birlMsg.id, birlMsg.owner!)
                        .then((belongsHere) => {
                            if (belongsHere) {
                                //It should be.  Create and insert it
                                row = document.createElement('tr');
                                row.id = `AuthorId${birlMsg.id}`
                                getRowHTML(birlMsg.id, birlMsg.owner!)
                                    .then((html) => {
                                        row.innerHTML = html;
                                        row.setAttribute(dataItems.BookAttribute, birlMsg.id.toString());
                                        tbody.prepend(row);
                                        numAuthors.textContent = getNumAuthors();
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

/**
 * Constructs the url containing the filter parameters
 * @param searchIn - Column to search in (if any)
 * @returns - url string
 */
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

    if (searchIn != undefined && searchIn.length > 0) {
        searchParams.append('SearchIn', searchIn);
    }

    return searchParams.size > 0 ? `${url}?${searchParams.toString()}` : url;
}


/**
 * Redraws the page (without browser history) using the filter parameters
 * @param searchIn
 */
function search(searchIn?: string) {
    location.replace(buildUrl(searchIn));
}

/**
 * Adds the author to the top of the page
 * @param id - The author id
 * @param owner - The data owner
 */
function AddAuthor(id: number, owner: string) {
    const tbody = getElementById<HTMLTableElement>('tblAuthors')!.tBodies[0]

    isAuthorVisible(id, owner)
        .then((belongsHere) => {
            if (belongsHere) {
                const newRow = document.createElement('tr') as HTMLTableRowElement;
                newRow.id = `AuthorId${id}`
                getRowHTML(id, owner)
                    .then((html) => {
                        newRow.innerHTML = html;
                        tbody.prepend(newRow);
                    }).catch((error) => {
                        console.error(error)
                        alert(error)
                    });
                numAuthors.textContent = getNumAuthors();
            }
        }).catch((error) => {
            console.error(error)
            alert(error)
        });
}

/**
 * Removes the author row from the table
 * @param id - The author id
 * @param owner - The data owner
 */
function DeleteAuthor(id: number, owner: string) {
    const row = getElementById<HTMLTableRowElement>(`AuthorId${id}`);
    let num = +numAuthors.textContent;

    row?.remove();
    numAuthors.textContent = getNumAuthors();
}

/**
 * Updates the author row in-place, or adds row if necessary
 * @param id - The author id
 * @param owner - The data owner
 */
function UpdateAuthor(id: number, owner: string) {
    let rowid = `AuthorId${id}`;
    let row = getElementById<HTMLTableRowElement>(rowid)!;
    isAuthorVisible(id, owner)
        .then((belongsHere) => {
            if (belongsHere) {
                if (row == null) {
                    row = document.createElement('tr');
                    row.id = rowid
                }
                getRowHTML(id, owner)
                    .then((html) => {
                        row.innerHTML = html
                        if (row.parentElement == null) {
                            tbody.prepend(row);
                            numAuthors.textContent = getNumAuthors();
                        }
                    }).catch((error) => {
                        console.error(error)
                        alert(error)
                    });
            }
            else {
                row?.remove();
                numAuthors.textContent = getNumAuthors();
            }
        }).catch((error) => {
            console.error(error)
            alert(error)
        });
}
