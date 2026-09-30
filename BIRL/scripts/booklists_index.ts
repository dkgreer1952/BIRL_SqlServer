import { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, rejectPromise, InitSort } from 'globals'

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    tbody = getElementById<HTMLTableElement>('tblBookList')?.tBodies[0]!,
    numLists = getElementById('numlists')!;

let lastRowCount: number;

function Initialize() {
    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data as BIRLMessage;
        switch (birlMsg.item) {
            case dataItems.DataOwner: location.href = '/Booklists'; break;
            case dataItems.Book:
                if (birlMsg.action == dataActions.Added || birlMsg.action == dataActions.Updated) {
                    let rows = document.querySelectorAll<HTMLTableRowElement>(`[${dataItems.BookAttribute}]`);
                    let url: string;
                    rows.forEach(row => {
                        url = `/api/lists/updatebooks/${row.dataset.updatebooks}/${birlMsg.owner}`
                        fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url)
                        ).then((numbooks) => {
                            row.querySelector("a.numbooks")!.textContent = numbooks;
                            row.removeAttribute(dataItems.BookAttribute);
                        }).catch((error) => {
                            console.error(error)
                            alert(error)
                        });
                    });
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    location.reload();
                }
                break;
            case dataItems.Booklist:
                if (birlMsg.action == dataActions.Added) {
                    AddBooklist(birlMsg.id, birlMsg.owner!);
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    DeleteBooklist(birlMsg.id);
                }
                else if (birlMsg.action == dataActions.Updated) {
                    UpdateBooklist(birlMsg.id, birlMsg.owner!);
                }
                break;
            case dataItems.BooksListsLink:
                const row = getElementById<HTMLTableRowElement>(`ListID${birlMsg.id}`);
                if (row != null) {
                    row.setAttribute(dataItems.BookAttribute, birlMsg.id.toString());
                }
                break;
            default:
        }
        ;
    };

    bcConfigChanged.onmessage = (messageEvent) => {
        const configMsg = messageEvent.data as ConfigMessage;
        switch (configMsg.item) {
            case configItems.Banner: setBanner(); break;
        };
    };

    lastRowCount = tbody.rows.length;

    InitSort();

}

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", Initialize)
}
else {
    // `DOMContentLoaded` has already fired
    Initialize()
}

/**
 * Monitors the table body for any changes to the number of rows,
 * and updates the count at the top of the page
 */
new MutationObserver((mutations) => {
    let count = tbody.children.length;

    if (count !== lastRowCount) {
        lastRowCount = count;
        numLists.textContent = count.toString();
    }
}).observe(tbody, { childList: true, subtree: false });

/**
 * 
 * @param BooklistId - The Booklist id
 * @param Owner - The data owner
 * @returns - Promise<string>
 */
async function getRowHTML(BooklistId: number, Owner: string) {
    const url = `?handler=BooklistRowPartial&id=${BooklistId}&owner=${Owner}`

    return await fetch(url)
        .then(response => response.ok ? response.text() : rejectPromise(response, url))
}

/**
 * Adds the BookList to the top of the page
 * @param id - The BookList id
 * @param owner - The data owner
 */
function AddBooklist(id: number, owner: string) {
    const newRow = document.createElement('tr') as HTMLTableRowElement;
    newRow.id = `ListID${id}`;
    getRowHTML(id, owner)
        .then((html) => {
            newRow.innerHTML = html;
            tbody.prepend(newRow);
        }).catch((error) => {
            console.error(error)
            alert(error)
        });
}

/**
 * Updates the BookList row in-place
 * @param id - The BookList id
 * @param owner - The data owner
 */
function UpdateBooklist(id: number, owner: string) {
    const row = getElementById<HTMLTableRowElement>(`ListID${id}`);
    if (row != null) {
        getRowHTML(id, owner)
            .then((html) => {
                row.innerHTML = html;
            }).catch((error) => {
                console.error(error)
                alert(error)
            });
    }
}

/**
 * Removes the BookList row from the table
 * @param id - The BookList id
 */
function DeleteBooklist(id: number) {
    const row = getElementById<HTMLTableRowElement>(`ListID${id}`);
    if (row != null) {
        row.remove();
    }
}
