import { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, rejectPromise, sortTable, IndicatorClass } from 'globals'

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    numGenres = getElementById('numgenres');

function Initialize() {
    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data as BIRLMessage;
        switch (birlMsg.item) {
            case dataItems.DataOwner: location.href = '/Genres'; break;
            case dataItems.Book:
                if (birlMsg.action == dataActions.Added || birlMsg.action == dataActions.Updated) {
                    let rows = document.querySelectorAll<HTMLTableRowElement>(`[${dataItems.BookAttribute}]`);
                    let url
                    rows.forEach(row => {
                        url = `/api/genres/updatebooks/${row.dataset.updatebooks}/${birlMsg.owner}`
                        fetch(url, {
                            method: 'get',
                        }).then((response) => response.ok ? response.json() : rejectPromise(response, url)
                        ).then((numbooks) => {
                            row.querySelector("a.numbooks").textContent = numbooks;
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
                    AddGenre(birlMsg.id, birlMsg.owner);
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    DeleteGenre(birlMsg.id);
                }
                else if (birlMsg.action == dataActions.Updated) {
                    UpdateGenre(birlMsg.id, birlMsg.owner);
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
}

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", Initialize)
}
else {
    // `DOMContentLoaded` has already fired
    Initialize()
}

function AddGenre(id: number, owner: string) {
    const tbody = getElementById<HTMLTableElement>('tblGenres').tBodies[0];
    let num = +numGenres.textContent;
    const newRow = document.createElement('tr') as HTMLTableRowElement;
    newRow.id = `GenreId${id}`;
    const url = `?handler=GenreRowPartial&id=${id}&owner=${owner}`
    fetch(url)
        .then(response => response.ok ? response.text() : rejectPromise(response, url)
        ).then((html) => {
            newRow.innerHTML = html;
            tbody.prepend(newRow);
        }).catch((error) => {
            console.error(error)
            alert(error)
        });
    numGenres.textContent = (++num).toString();
}
function UpdateGenre(id: number, owner: string) {
    const row = getElementById<HTMLTableRowElement>(`GenreId${id}`);
    const url = `?handler=GenreRowPartial&id=${id}&owner=${owner}`
    if (row != null) {
        fetch(url)
            .then(response => response.ok ? response.text() : rejectPromise(response, url)
            ).then((html) => {
                row.innerHTML = html;
            }).catch((error) => {
                console.error(error)
                alert(error)
            });
    }
}
function DeleteGenre(id: number) {
    const row = getElementById<HTMLTableRowElement>(`GenreId${id}`);
    let num = +numGenres.textContent;
    if (row != null) {
        row.remove();
        numGenres.textContent = (--num).toString();
    }
}
