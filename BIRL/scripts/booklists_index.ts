import {
    broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, rejectPromise,
    InitSort, getPathFromApiName, ReplaceStrings
} from 'globals'

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    tbody = getElementById<HTMLTableElement>('tblBookList')?.tBodies[0]!,
    searchEl = getElementById<HTMLInputElement>('Search')!,
    numLists = getElementById('numlists')!;

let lastRowCount: number;

interface ListNumBooks {
    listId: number;
    numBooks: number;
}

function Initialize() {
    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data as BIRLMessage;
        switch (birlMsg.item) {
            case dataItems.DataOwner: location.href = '/Booklists'; break;
            case dataItems.Book:
                UpdateNumBooks(birlMsg.owner!);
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

    window.addEventListener('focus', () => {
        setTimeout(() => {
            searchEl.focus();
        }, 100)

    });

    lastRowCount = tbody.rows.length;

    const searchInBtns = document.querySelectorAll<HTMLButtonElement>('button[data-search-in]');
    searchInBtns.forEach(btn => {
        btn.onclick = () => search(btn.dataset.searchIn);
    })

    searchEl.onkeydown = (e) => {
        if (e.key === 'Enter') {
            e.preventDefault(); //Suppress submit to prevent to Excel button from being pressed
            search();
        }
    }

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
 * Constructs the url containing the filter parameters
 * @param searchIn
 * @returns - url string
 */
function buildUrl(searchIn?: string): string {
    const url = '/Booklists';
    const searchParams = new URLSearchParams();

    if (searchEl.value.length > 0) {
        searchParams.append('Search', searchEl.value);
        if (searchIn) {
            searchParams.append('SearchIn', searchIn);
        }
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
 * Monitors the table body for any changes to the number of rows,
 * and updates the count at the top of the page
 */
new MutationObserver(() => {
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
async function AddBooklist(id: number, owner: string) {
    const newRow = document.createElement('tr') as HTMLTableRowElement;
    newRow.id = `ListID${id}`;
    try {
        const html = await getRowHTML(id, owner);
        newRow.innerHTML = html;
        tbody.prepend(newRow);
    } catch (error) {
        console.error(error);
        alert(error);
    }
}

/**
 * Updates the BookList row in-place
 * @param id - The BookList id
 * @param owner - The data owner
 */
async function UpdateBooklist(id: number, owner: string) {
    const row = getElementById<HTMLTableRowElement>(`ListID${id}`);
    if (row != null) {
        try {
            const html = await getRowHTML(id, owner);
            row.innerHTML = html;
        } catch (error) {
            console.error(error);
            alert(error);
        }
    }
}

/**
 * Removes the BookList row from the table
 * @param id - The BookList id
 */
async function DeleteBooklist(id: number) {
    const row = getElementById<HTMLTableRowElement>(`ListID${id}`);
    if (row != null) {
        row.remove();
    }
}

/**
 * Obtains the number of books in each list for the specified owner, and updates the table rows accordingly
 * @param owner
 */
async function UpdateNumBooks(owner: string) {
    let row: HTMLTableRowElement | null = null;

    try {
        const path = await getPathFromApiName('ListsNumBooks');
        let url = ReplaceStrings(path!, [['{Ownerid}', owner]]);

        const listRecs = await fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url)) as ListNumBooks[];
        listRecs.forEach((listRec) => {
            row = getElementById<HTMLTableRowElement>(`ListID${listRec.listId}`);
            if (row != null) {
                row.querySelector("a.numbooks")!.textContent = listRec.numBooks.toString();
            }
        });
    }
    catch (error) {
        console.error(error);
        alert(error);
    }
}