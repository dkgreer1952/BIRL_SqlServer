import { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, rejectPromise, InitSort } from 'globals'

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    numGenres = getElementById('numgenres')!,
    tbody = getElementById<HTMLTableElement>('tblGenres')!.tBodies[0];

function Initialize() {
    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data as BIRLMessage;
        switch (birlMsg.item) {
            case dataItems.DataOwner: location.href = '/Genres'; break;
            case dataItems.Book:
                if (birlMsg.action == dataActions.Added || birlMsg.action == dataActions.Updated) {
                    let rows = document.querySelectorAll<HTMLTableRowElement>(`[${dataItems.BookAttribute}]`);
                    let url: string;
                    rows.forEach(row => {
                        url = `/api/genres/updatebooks/${row.dataset.updatebooks}/${birlMsg.owner}`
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
            case dataItems.BooksGenresLink:
                const row = getElementById<HTMLTableRowElement>(`GenreId${birlMsg.id}`);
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
 * Gets the number of genre rows in the table
 * @returns - The number of genre rows in the table as a string
 */
function getNumGenres(): string {
    return tbody.rows.length.toString();
}

/**
 * Adds a genre at the top of the table
 * @param id - The genre id
 * @param owner - The data owner
 */
function AddGenre(id: number, owner: string) {
    const newRow = document.createElement('tr') as HTMLTableRowElement;
    newRow.id = `GenreId${id}`;
    getRowHTML(id, owner)
        .then((html) => {
            newRow.innerHTML = html;
            tbody.prepend(newRow);
            numGenres.textContent = getNumGenres();
        }).catch((error) => {
            console.error(error)
            alert(error)
        });
}

/**
 * Updates a genre row in-place
 * @param id - The genre id
 * @param owner - The data owner
 */
function UpdateGenre(id: number, owner: string) {
    const row = getElementById<HTMLTableRowElement>(`GenreId${id}`);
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
 * Removes a genre row
 * @param id - The genre id
 */
function DeleteGenre(id: number) {
    const row = getElementById<HTMLTableRowElement>(`GenreId${id}`);
    if (row != null) {
        row.remove();
        numGenres.textContent = getNumGenres();
    }
}
