import { broadcastChannel, BIRLMessage, dataItems, dataActions } from "./globals.js"

const bcDataChanged = new BroadcastChannel(broadcastChannel);

const numLists = document.getElementById('numlists');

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
                    url = `/api/lists/updatebooks/${row.dataset.updatebooks}/${data.owner}`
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
        case dataItems.Booklist:
            if (data.action == dataActions.Added) {
                AddBooklist(data.id, data.owner);
            }
            else if (data.action == dataActions.Deleted) {
                DeleteBooklist(data.id);
            }
            else if (data.action == dataActions.Updated) {
                UpdateBooklist(data.id, data.owner);
            }
            break;
        case dataItems.BooksListsLink:
            const row = document.getElementById(`ListID${data.id}`) as HTMLTableRowElement;
            if (row != null) {
                row.setAttribute(dataItems.BookAttribute, data.id.toString());
            }
            break;
        default:
    }
    ;
};
function AddBooklist(id: number, owner: string) {
    const myTable = document.getElementById('tblBookList') as HTMLTableElement;
    const tbody = myTable.tBodies[0];
    let num = parseInt(numLists.textContent);
    const row = tbody.insertRow(0);
    row.id = `ListID${id}`;
    const url = `?handler=BooklistRowPartial&id=${id}&owner=${owner}`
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
    numLists.textContent = (++num).toString();
}
function UpdateBooklist(id: number, owner: string) {
    const row = document.getElementById(`ListID${id}`) as HTMLTableRowElement;
    const url = `?handler=BooklistRowPartial&id=${id}&owner=${owner}`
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
function DeleteBooklist(id: number) {
    const row = document.getElementById(`ListID${id}`) as HTMLTableRowElement;
    let num = parseInt(numLists.textContent);
    if (row != null) {
        row.remove();
        numLists.textContent = (--num).toString();
    }
}
