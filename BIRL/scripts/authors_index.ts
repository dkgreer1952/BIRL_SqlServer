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

let lastRowCount: number;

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
                    AddUpdateBooks(birlMsg.owner!)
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
                AddBookAttribute(birlMsg.id, birlMsg.owner!);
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

async function AddUpdateBooks(owner: string) {
    let rows = document.querySelectorAll<HTMLTableRowElement>(`[${dataItems.BookAttribute}]`);
    let url: string;
    let numbooks = 0;

    try {
        for await (const row of rows) {
            const url = `/api/authors/updatebooks/${row.dataset.updatebooks}/${owner}`
            let minBooks = parseInt(minBooksEl.value);
            let maxBooks = parseInt(maxBooksEl.value);
            numbooks = await fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url));

            if ((isNaN(minBooks) || numbooks >= minBooks) && (isNaN(maxBooks) || numbooks <= maxBooks)) {
                row.querySelector('a.numbooks')!.textContent = numbooks.toString()
                row.removeAttribute(dataItems.BookAttribute)
            }
            else {
                row.remove()
            }
        }
    }
    catch (error) {
        console.error(error)
        alert(error)
    }
}

async function AddBookAttribute(authorId: number, owner: string) {
    let row = getElementById<HTMLTableRowElement>(`AuthorId${authorId}`)!;
    if (row != null) {
        row.setAttribute(dataItems.BookAttribute, authorId.toString());
    }
    else {
        //This author is not presently on the screen. Should it be?

        try {
            const belongsHere = await isAuthorVisible(authorId, owner);
            if (belongsHere) {
                //It should be.  Create and insert it
                row = document.createElement('tr');
                row.id = `AuthorId${authorId}`
                const html = await getRowHTML(authorId, owner);
                row.innerHTML = html;
                row.setAttribute(dataItems.BookAttribute, authorId.toString());
                tbody.prepend(row);
            }
        }
        catch (error) {
            console.error(error);
            alert(error);
        }
    }
}

/**
 * Monitors the table body for any changes to the number of rows,
 * and updates the count at the top of the page
 */
new MutationObserver(() => {
    let count = tbody.children.length;

    if (count !== lastRowCount) {
        lastRowCount = count;
        numAuthors.textContent = count.toString();
    }
}).observe(tbody, { childList: true, subtree: false });


/**
 * Constructs the url containing the filter parameters
 * @param searchIn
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
async function AddAuthor(id: number, owner: string) {

    try {
        const belongsHere = await isAuthorVisible(id, owner);
        if (belongsHere) {
            const newRow = document.createElement('tr') as HTMLTableRowElement;
            newRow.id = `AuthorId${id}`
            const html = await getRowHTML(id, owner);
            newRow.innerHTML = html;
            tbody.prepend(newRow);
        }
    }
    catch (error) {
        console.error(error);
        alert(error);
    }
}

/**
 * Removes the author row from the table
 * @param id - The author id
 * @param owner - The data owner
 */
async function DeleteAuthor(id: number, owner: string) {
    const row = getElementById<HTMLTableRowElement>(`AuthorId${id}`);

    row?.remove();
}

/**
 * Updates the author row in-place, or adds row if necessary
 * @param id - The author id
 * @param owner - The data owner
 */
async function UpdateAuthor(id: number, owner: string) {
    let rowid = `AuthorId${id}`;
    let row = getElementById<HTMLTableRowElement>(rowid)!;

    try {
        const belongsHere = await isAuthorVisible(id, owner);
        if (belongsHere) {
            const html = await getRowHTML(id, owner);
            if (row == null) {
                row = document.createElement('tr');
                row.id = rowid
                row.innerHTML = html;
                tbody.prepend(row);
            }
            else {
                row.innerHTML = html;
            }
        }
        else {
            row?.remove();
        }
    }
    catch (error) {
        console.error(error);
        alert(error);
    }   
};
