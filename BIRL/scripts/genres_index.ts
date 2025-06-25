import { broadcastChannel, BIRLMessage, dataItems, dataActions } from "./globals.js"

const bcDataChanged = new BroadcastChannel(broadcastChannel);

let numGenres = document.getElementById('numgenres');

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as BIRLMessage;
    switch (data.item) {
        case dataItems.DataOwner:
            location.reload();
            break;
        case dataItems.Book:
            if (data.action == dataActions.Added || data.action == dataActions.Updated) {
                let rows = document.querySelectorAll(`[${dataItems.BookAttribute}]`) as NodeListOf<HTMLTableRowElement>;
                let url
                rows.forEach(row => {
                    url = `/api/genres/updatebooks/${row.dataset.updatebooks}/${data.owner}`
                    fetch(url, {
                        method: 'get',
                    }).then((response) => {
                        if (response.ok) {
                            return response.json();
                        }
                        throw new Error(`${url} failed with status code: ${response.status}`)
                    }).then((numbooks) => {
                        row.querySelector("a.numbooks").textContent = numbooks;
                        row.removeAttribute(dataItems.BookAttribute);
                    }).catch((error) => {
                        console.error(error)
                        alert(error)
                    });
                });
            }
            else if (data.action == dataActions.Deleted) {
                location.reload();
            }
            break;
        case dataItems.Genre:
            if (data.action == dataActions.Added) {
                AddGenre(data.id, data.owner);
            }
            else if (data.action == dataActions.Deleted) {
                DeleteGenre(data.id);
            }
            else if (data.action == dataActions.Updated) {
                UpdateGenre(data.id, data.owner);
            }
            break;
        case dataItems.BooksGenresLink:
            const row = document.getElementById(`GenreId${data.id}`) as HTMLTableRowElement;
            if (row != null) {
                row.setAttribute(dataItems.BookAttribute, data.id.toString());
            }
            break;
        default:
    }
    ;
};
function AddGenre(id: number, owner: string) {
    const myTable = document.getElementById('tblGenres') as HTMLTableElement;
    const tbody = myTable.tBodies[0];
    let num = parseInt(numGenres.textContent);
    const row = tbody.insertRow(0);
    row.id = `GenreId${id}`;
    const url = `?handler=GenreRowPartial&id=${id}&owner=${owner}`
    fetch(url)
        .then(response => {
            if (response.ok) {
                return response.text();
            }
            throw new Error(`${url} failed with status code: ${response.status}`)
        }).then((html) => {
            row.innerHTML = html;
        }).catch((error) => {
            console.error(error)
            alert(error)
        });
    numGenres.textContent = (++num).toString();
}
function UpdateGenre(id: number, owner: string) {
    const row = document.getElementById(`GenreId${id}`) as HTMLTableRowElement;
    const url = `?handler=GenreRowPartial&id=${id}&owner=${owner}`
    if (row != null) {
        fetch(url)
            .then(response => {
                if (response.ok) {
                    return response.text();
                }
                throw new Error(`${url} failed with status code: ${response.status}`)
            }).then((html) => {
                row.innerHTML = html;
            }).catch((error) => {
                console.error(error)
                alert(error)
            });
    }
}
function DeleteGenre(id: number) {
    const row = document.getElementById(`GenreId${id}`) as HTMLTableRowElement;
    let num = parseInt(numGenres.textContent);
    if (row != null) {
        row.remove();
        numGenres.textContent = (--num).toString();
    }
}
