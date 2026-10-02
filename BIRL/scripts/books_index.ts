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
    tbody = tblBooks.tBodies[0]!,
    btnClear = getElementById<HTMLButtonElement>('btnClear')!,
    clearText = 'Clear Filter',
    confirm = 'Confirm: Clear Filter?',
    bDescriptions = parseBool(tblBooks.dataset.descriptions!);

let dataOwnerCookie: string | undefined;
let dataOwner: string | null = null;
let lastRowCount: number;

let showcounts = parseBool(document.querySelector<HTMLElement>(`[data-columncounts]`)!.dataset.columncounts!);

const addBookPromises: Promise<number>[] = [];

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
            setTimeout(() => { btnClear.textContent = clearText }, 3000); //The user has 3 seconds to confirm the clear before the button reverts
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
                        //Notify the Filters page that a new filter is active
                        bcDataChanged.postMessage(new BIRLMessage(dataItems.FilterGroup, dataActions.Updated));
                        location.reload(); //with new filter
                    }
                }).catch((error) => {
                    console.error(error)
                    alert(error)
                })
        }
    }

    /**
     * BIRLMessage router
     * @param messageEvent
     */
    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data as BIRLMessage;
        switch (birlMsg.item) {
            case dataItems.DataOwner:
                location.href = '/Books'; break;
            case dataItems.Book:
                //Javascript is asynchronous and cannot guarantee that messages will be received in the order they were sent.
                //Here we handle the case where an AddBook message is received after an UpdateBook message for the same book id
                //We keep track of any pending AddBook promises and wait for them to settle before processing the UpdateBook message
                if (birlMsg.action == dataActions.Added) {
                    console.log(`AddBook message received for book id ${birlMsg.id}.`)
                    addBookPromises.push(AddBook(birlMsg.id, birlMsg.owner!));
                }
                else if (birlMsg.action == dataActions.Updated) {
                    console.log(`UpdateBook message received for book id ${birlMsg.id}.`)
                    //Give any pending AddBook calls time to finish before updating book rows
                    Promise.all(addBookPromises).then(() => {
                        UpdateBook(birlMsg.id, birlMsg.owner!);
                        addBookPromises.length = 0; //All AddBooks processed - Clear the array
                    });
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
                if (birlMsg.action == dataActions.Deleted) {
                    location.reload() //Recalculate the NumLists for all affected books
                }
                break;
            default:
        }
    }

    /**
     * ConfigMessage router
     * @param messageEvent
     */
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

    dataOwnerCookie = tblBooks.dataset.cookieName;
    if (dataOwnerCookie) {
        dataOwner = getCookie(dataOwnerCookie);
    }

    lastRowCount = tbody.rows.length;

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
 * Monitors the table body for any changes to
 * (1) the number of rows, or
 * (2) an update to a row
 * and updates the count at the top of the page
 * @remarks
 * subtree: true option because we need to monitor for row updates
 * in order for UpdateColumnCounts to work
 */
new MutationObserver((mutations) => {
    let count = tbody.children.length;

    if (count !== lastRowCount) {
        lastRowCount = count;
        btnSql.textContent = count.toString();
    }
    if (dataOwner) {
        UpdateColumnCounts(dataOwner);
    }
}).observe(tbody, { childList: true, subtree: true });

/**
 * Saves a newly-selected filter to the users configuration
 * @param groupId - The selected group id
 * @param filterId - The selected filter id
 * @returns Promise<Response>
 */
async function selectFilter(groupId: number, filterId: number) {

    const url = `/api/selectfilter/${groupId}/${filterId}` + (dataOwner ? `/${dataOwner}` : '');

    return await fetch(url, {
        method: 'put'
    }).then((response) => response.ok ? response : rejectPromise(response, url));
}

/**
 * Builds new url with Search and SearchIn query parameters
 * @param searchIn
 * @returns string containing url
 */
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

/**
 * Executes a search for the contents of the search input 
 * @param searchIn
 */
function search(searchIn?: string) {
    location.replace(buildUrl(searchIn));
}

/**
 * Responds to a delete author message by locating all books with
 * the specified author, and removing the author from each book's row.
 * @param id - The deleted author id
 */
function DeleteAuthor(id: number) {
    let authors = document.querySelectorAll(`*[data-authorid="${id}"]`)
    authors.forEach(author => author.remove())
}

/**
 * Responds to an update author message by locating all books with
 * the specified author, and updating each book's row.
 * @param id - The author id
 * @param owner - The data owner
 */
function UpdateAuthor(id: number, owner: string) {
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

/**
 * Responds to a delete genre message by locating all books with
 * the specified genre, and removing the genre from each book's row.
 * @param id - The genre id
 */
function DeleteGenre(id: number) {
    let genres = document.querySelectorAll(`*[data-genreid="${id}"]`)
    genres.forEach(genre => genre.remove())
}

/**
 * Responds to an update genre message by locating all books with
 * the specified genre, and updating the genre name on each book's row.
 * @param id - The genre id
 * @param owner - The data owner
 */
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

/**
 * Calls server to determine whether this book id should be on this page
 * Passes current SQL and parameters for this page
 * @param id - The book id
 * @returns Promise<boolean> - true if the book should be on the page, false if not
 */
async function isBookVisible(id: number) {
    const url = `/api/books/isbookvisible/${id}/${paramsEl.value}`

    return await fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype
        },
        body: queryEl.value
    }).then((response) => response.ok ? response.json() : rejectPromise(response, url))
        .then((visible) => visible as boolean)
}

/**
 * Calls server to build the html for the table row for this book
 * @param id - The book id
 * @param owner = The data owner
 * @returns Promise<string> - html for the row
 */
async function getRowHTML(id: number, owner: string) {
    const url = `?handler=BookRowPartial&id=${id}&owner=${owner}&bDescriptions=${bDescriptions}`;

    return await fetch(url)
        .then(response => response.ok ? response.text() : rejectPromise(response, url))
}

/**
 * Called when an add book message is received to add a table row at the top.
 * This only processes the UI.  The add book message is sent as a result of the
 * book having been inserted into the database.
 * @param id - The book id
 * @param owner - The data owner
 * @returns Promise<number> - The book id.  This allows the caller to await the promise if desired.
 */
async function AddBook(id: number, owner: string) {
    let rowid = `BookId${id}`;

    try {
        const existingRow = getElementById<HTMLTableRowElement>(rowid);
        if (existingRow) {
            //This should never happen, but if it does, throw an error to prevent duplicate rows
            throw new Error(`A row already exists for book id ${id}! Aborting.`);
        }

        const belongsHere = await isBookVisible(id)
        if (belongsHere) {
            //Create a new row off-DOM and populate it
            const newRow = document.createElement('tr');
            const rowCreated = newRow instanceof HTMLTableRowElement;

            if (rowCreated) {
                newRow.id = rowid;
                newRow.innerHTML = await getRowHTML(id, owner);
                const theDescription = newRow.querySelector('[data-bs-toggle="tooltip"]')
                if (theDescription != null) {
                    GetTooltip(theDescription)
                }
                //Insert the off-DOM row at the top
                tbody.prepend(newRow);
                window.scrollTo(0, 0);
                console.log(`AddBook: Completed new row for book id: ${id}`)
            }
            else {
                throw new Error(`AddBook: Failed to create row for book id: ${id}`)
            }
        }
        else {
            console.log(`Book id ${id} is filtered out for this page.  No row inserted.`)
        }
    }
    catch (error) {
        if (error instanceof Error) {
            const errMsg = `AddBook: ${error.message}`;
            console.error(errMsg)
            alert(errMsg);
        }
        else {
            console.error(error)
            alert(error);
        }
        return Promise.reject(error);
    }

    return Promise.resolve(id); //Default result is a resolved promise so that the caller can await it if desired;
}

/**
 * Called when an update book message is received.
 * This only processes the UI.  The update book message is sent as a result of the
 * book having been updated in the database.
 * @remarks 
 * 1. If a row for the book is already present in the table, it is updated in-place.  
 * 2. If the book belongs in the table (isBookVisible) but no existing row is present, one is inserted at the top.
 * 3. If the book has a row in the table, but the book no longer meets the criteria for this page,
 *    it is removed from the table.
 * @param id - The book id
 * @param owner - The data owner
 */
async function UpdateBook(id: number, owner: string) {

    const rowid = `BookId${id}`
    let theRow = getElementById<HTMLTableRowElement>(rowid) //Try to find the row

    try {
        const belongsHere = await isBookVisible(id);
        if (belongsHere) {
            if (theRow == null) {
                //Couldn't find it.  Make a new row at the top
                theRow = document.createElement('tr');

                if (theRow instanceof HTMLTableRowElement) {
                    theRow.id = rowid

                    theRow!.innerHTML = await getRowHTML(id, owner);
                    tbody.prepend(theRow!);
                    window.scrollTo(0, 0);
                    console.log(`UpdateBook: Completed row at top for book id: ${id}`)

                    const theDescription = theRow!.querySelector('[data-bs-toggle="tooltip"]')
                    if (theDescription != null) {
                        GetTooltip(theDescription)
                    }
                }
                else {
                    throw new Error(`UpdateBook: Failed to create new row for book id: ${id}`)
                }
            }
            else {
                //Row existed. Update it in-place
                theRow.innerHTML = await getRowHTML(id, owner);
                const theDescription = theRow!.querySelector('[data-bs-toggle="tooltip"]')
                if (theDescription != null) {
                    GetTooltip(theDescription)
                }
                console.log(`UpdateBook: Completed updating row for book id ${id} in-place`)
            }
        }
        else if (theRow) {
            //Row is filtered out
            console.log(`UpdateBook: Book is filtered out. Removing row for book id ${id}`)
            theRow.remove();
        }
    }
    catch (error) {
        if (error instanceof Error) {
            const errMsg = `UpdateBook: ${error.message}`;
            console.error(errMsg)
            alert(errMsg);
        }
        else {
            console.error(error)
            alert(error);
        }
        return Promise.reject(error);
    }

    return Promise.resolve(id); //Default result is a resolved promise so that the caller can await it if desired;
}


/**
 * Called when a delete book message is received
 * This removes the row (if any) from the table for a book which has been deleted from the database
 * @param id - The book id
 * @param owner - The data owner
 */
function DeleteBook(id: number, owner: string) {
    const theRow = document.getElementById(`BookId${id}`)!

    if (theRow != null) {
        theRow.remove()
        console.log(`DeleteBook: Removed row for book id ${id}`);
    }
}

/**
 * Calls the server to obtain the counts for certain column headings and updates the UI
 * @param owner - The data owner
 */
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
