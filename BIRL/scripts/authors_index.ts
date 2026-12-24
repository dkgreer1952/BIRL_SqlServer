import {
    broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, rejectPromise,
    ArrayDifference, InitSort, jsontype, getPathFromApiName, ReplaceStrings
} from 'globals'
import { WikiName } from 'search_lib';

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    numAuthors = getElementById('numauthors')!,
    minBooksEl = getElementById<HTMLInputElement>('MinBooks')!,
    maxBooksEl = getElementById<HTMLInputElement>('MaxBooks')!,
    searchEl = getElementById<HTMLInputElement>('Search')!,
    searchInEl = getElementById<HTMLInputElement>('SearchIn')!,
    authorFilterEl = getElementById<HTMLSelectElement>('authorFilter')!,
    tbody = getElementById<HTMLTableElement>('tblAuthors')!.tBodies[0];

let lastRowCount: number;
let lastFocused: HTMLElement | null = document.querySelector('[autofocus]');

interface AuthorNumBooks {
    authorId: number;
    numBooks: number;
}
class AuthorParams {
    MinBooks?: number | null;
    MaxBooks?: number | null;
    Search?: string | null;
    SearchIn?: string | null;
    constructor(minBooks?: number | null, maxBooks?: number | null, search?: string | null, searchIn?: string | null) {
        this.MinBooks = minBooks;
        this.MaxBooks = maxBooks;
        this.Search = search;
        this.SearchIn = searchIn;
    }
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

    window.addEventListener('focus', () => { setTimeout(() => { lastFocused?.focus() }, 100) });

    document.querySelectorAll<HTMLElement>('input').forEach(el => {
        el.addEventListener('focus', () => { lastFocused = el });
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
                e.preventDefault(); //Suppress submit to prevent to Excel button from being pressed
                search();
            }
        }
    })

    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data as BIRLMessage;

        switch (birlMsg.item) {
            case dataItems.DataOwner: location.href = '/Authors'; break;
            case dataItems.Book:
                RefreshAuthors(birlMsg.owner!).then(() => UpdateNumBooks(birlMsg.owner!));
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

/**
 * Gets the author ids of the rows currently displayed in the table
 * @returns - number[]
 */
function GetDisplayedIds() {
    const ids: number[] = [];
    for (const row of tbody.rows) {
        ids.push(parseInt(row.dataset.authorId || '0'));
    }
    return ids;
}
/**
 * Determines whether this author should be visible on this page
 * Determines whether this author should be visible on this page
 * @param AuthorId - The author id
 * @param Owner - The data owner
 * @returns - Promise<boolean>
 */
async function isAuthorVisible(AuthorId: number, Owner: string) {

    const MinBooks = minBooksEl.value.length > 0 ? parseInt(minBooksEl.value) : null;
    const MaxBooks = maxBooksEl.value.length > 0 ? parseInt(maxBooksEl.value) : null;
    const Search = searchEl.value.length > 0 ? searchEl.value : null;
    const SearchIn = searchInEl.value.length > 0 ? searchInEl.value : null;

    const authorParams = new AuthorParams(MinBooks, MaxBooks, Search, SearchIn);

    try {
        const path = await getPathFromApiName('IsAuthorVisible');
        const params = [['{AuthorId}', AuthorId.toString()], ['{OwnerId}', Owner], ['{AuthorFilter}', authorFilterEl.value]];
        let url = ReplaceStrings(path!, params);

        const visible: boolean = await fetch(url, {
            method: 'put',
            headers: {
                "Content-type": jsontype,
            },
            body: JSON.stringify(authorParams)
        }
        ).then((response) => response.ok ? response.json() : rejectPromise(response, url));
        return visible;
    }
    catch (error) {
        console.error(error);
        alert(error);
    }
}

/**
 * Refreshes the author rows in the table based on the current filter parameters
 * @param Owner
 */
async function RefreshAuthors(Owner: string) {

    const MinBooks = minBooksEl.value.length > 0 ? parseInt(minBooksEl.value) : null;
    const MaxBooks = maxBooksEl.value.length > 0 ? parseInt(maxBooksEl.value) : null;
    const Search = searchEl.value.length > 0 ? searchEl.value : null;
    const SearchIn = searchInEl.value.length > 0 ? searchInEl.value : null;

    const authorParams = new AuthorParams(MinBooks, MaxBooks, Search, SearchIn);

    try {
        const path = await getPathFromApiName('AllVisibleAuthorIds');
        const params = [['{OwnerId}', Owner], ['{AuthorFilter}', authorFilterEl.value]];
        let url = ReplaceStrings(path!, params);

        const visibleIds = await fetch(url, {
            method: 'put',
            headers: {
                "Content-type": jsontype,
            },
            body: JSON.stringify(authorParams)
        }).then((response) => response.ok ? response.json() : rejectPromise(response, url));
        const displayedIds = GetDisplayedIds();
        const idsToAdd = await ArrayDifference(visibleIds, displayedIds);
        const idsToRemove = await ArrayDifference(displayedIds, visibleIds);

        idsToAdd.forEach(async (id) => {
            const newRow = document.createElement('tr') as HTMLTableRowElement;
            newRow.dataset.authorId = id.toString();
            const html = await getRowHTML(id, Owner);
            newRow.innerHTML = html;
            tbody.prepend(newRow);
        });

        idsToRemove.forEach((id) => {
            const row = document.querySelector<HTMLTableRowElement>(`tr[data-author-id="${id}"]`);
            row?.remove();
        });
    }
    catch (error) {
        const errMsg = `RefreshAuthors error: ${error}`;
        console.error(errMsg);
        alert(errMsg);
    }
}

/**
 * Updates the number of books for each author in the table
 * @param owner
 * @remarks
 * Because there are usually far fewer author rows due to filtering than the total number of records in authorRecs, 
 * we only update the rows that are currently visible in the table.  This is more efficient than updating all authors.
 * authorRecs is returned from the server in descending order of authorId, 
 * thus optimizing find() for the most recently added authors.
*/
async function UpdateNumBooks(owner: string) {
    let authorId = 0;
    let numBooks = 0;

    try {
        const path = await getPathFromApiName('AuthorsNumBooks');
        const params = [['{OwnerId}', owner]];
        let url = ReplaceStrings(path!, params);

        const authorRecs = await fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url)) as AuthorNumBooks[];
        for (const row of tbody.rows) {
            authorId = parseInt(row.dataset.authorId || '0');
            numBooks = authorRecs.find((rec) => rec.authorId === authorId)?.numBooks || 0;
            row.querySelector("a.numbooks")!.textContent = numBooks.toString();
        }
    }
    catch (error) {
        console.error(error);
        alert(error);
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
            newRow.dataset.authorId = id.toString();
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
    const row = document.querySelector<HTMLTableRowElement>(`tr[data-author-id="${id}"]`);

    row?.remove();
}

/**
 * Updates the author row in-place, or adds row if necessary
 * @param id - The author id
 * @param owner - The data owner
 */
async function UpdateAuthor(id: number, owner: string) {
    let row = document.querySelector<HTMLTableRowElement>(`tr[data-author-id="${id}"]`);

    try {
        const belongsHere = await isAuthorVisible(id, owner);
        if (belongsHere) {
            const html = await getRowHTML(id, owner);
            if (row == null) {
                row = document.createElement('tr');
                row.dataset.authorId = id.toString();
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
