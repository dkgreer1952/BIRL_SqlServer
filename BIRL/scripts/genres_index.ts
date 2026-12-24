import {
    broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, rejectPromise,
    InitSort, getPathFromApiName, ReplaceStrings
} from 'globals'

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    numGenres = getElementById('numgenres')!,
    tbody = getElementById<HTMLTableElement>('tblGenres')!.tBodies[0],
    searchEl = getElementById<HTMLInputElement>('Search')!,
    searchButton = document.querySelector<HTMLButtonElement>('button.searchButton')!;

let lastRowCount: number;

interface GenreNumBooks {
    genreId: number;
    numBooks: number;
}

function Initialize() {
    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data as BIRLMessage;
        switch (birlMsg.item) {
            case dataItems.DataOwner: location.href = '/Genres'; break;
            case dataItems.Book:
                UpdateNumBooks(birlMsg.owner!);
                break;
            case dataItems.Genre:
                if (birlMsg.action == dataActions.Added) {
                    AddGenre(birlMsg.id, birlMsg.owner!);
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    DeleteGenre(birlMsg.id);
                }
                else if (birlMsg.action == dataActions.Updated) {
                    UpdateGenre(birlMsg.id, birlMsg.owner!);
                }
                break;
            default:
        };
    };

    window.addEventListener('focus', () => {
        setTimeout(() => {
            searchEl.focus();
        }, 100)

    });

    searchButton.onclick = () => search();

    searchEl.onkeydown = (e) => {
        if (e.key === 'Enter') {
            e.preventDefault(); //Suppress submit to prevent to Excel button from being pressed
            search();
        }
    }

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
new MutationObserver(() => {
    let count = tbody.children.length;

    if (count !== lastRowCount) {
        lastRowCount = count;
        numGenres.textContent = count.toString();
    }
}).observe(tbody, { childList: true, subtree: false });

/**
 * Constructs the url containing the filter parameters
 * @param searchIn
 * @returns - url string
 */
function buildUrl(): string {
    const url = '/Genres';
    const searchParams = new URLSearchParams();

    if (searchEl.value.length > 0) {
        searchParams.append('Search', searchEl.value);
    }

    return searchParams.size > 0 ? `${url}?${searchParams.toString()}` : url;
}

/**
 * Redraws the page (without browser history) using the filter parameters
 * @param searchIn
 */
function search() {
    location.replace(buildUrl());
}

/**
 * Calls server to build the html for the table row for this genre
 * @param id - The genre id
 * @param owner = The data owner
 * @returns Promise<string> - html for the row
 */
async function getRowHTML(id: number, owner: string) {
    const url = `?handler=GenreRowPartial&id=${id}&owner=${owner}`

    return await fetch(url)
        .then(response => response.ok ? response.text() : rejectPromise(response, url))
}

/**
 * Adds a genre at the top of the table
 * @param id - The genre id
 * @param owner - The data owner
 */
async function AddGenre(id: number, owner: string) {
    const newRow = document.createElement('tr') as HTMLTableRowElement;
    newRow.id = `GenreId${id}`;
    try {
        const html = await getRowHTML(id, owner);
        newRow.innerHTML = html;
        tbody.prepend(newRow);
    }
    catch (error) {
        console.error(error);
        alert(error);
    }
}

/**
 * Updates a genre row in-place
 * @param id - The genre id
 * @param owner - The data owner
 */
async function UpdateGenre(id: number, owner: string) {
    const row = getElementById<HTMLTableRowElement>(`GenreId${id}`);
    if (row != null) {
        try {
            const html = await getRowHTML(id, owner)
            row.innerHTML = html;
        } catch (error) {
            console.error(error)
            alert(error)
        }
    }
}
/**
 * Removes a genre row
 * @param id - The genre id
 */
async function DeleteGenre(id: number) {
    const row = getElementById<HTMLTableRowElement>(`GenreId${id}`);
    if (row != null) {
        row.remove();
    }
}

/**
 * Obtains the number of books having each genre for the specified owner, and updates the table rows accordingly
 * @param owner
 */
async function UpdateNumBooks(owner: string) {
    let row: HTMLTableRowElement | null = null;

    try {
        const path = await getPathFromApiName('GenresNumBooks');
        const url = ReplaceStrings(path!, [['{Ownerid}', owner]]);

        const genreRecs = await fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url)) as GenreNumBooks[];
        genreRecs.forEach((genreRec) => {
            row = getElementById<HTMLTableRowElement>(`GenreId${genreRec.genreId}`);
            if (row != null) {
                row.querySelector("a.numbooks")!.textContent = genreRec.numBooks.toString();
            }
        });
    }
    catch (error) {
        console.error(error);
        alert(error);
    }
}
