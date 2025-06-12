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
                rows.forEach(row => {
                    fetch(`/api/lists/updatebooks/${row.dataset.updatebooks}/${data.owner}`, {
                        method: 'get',
                    }).then((response) => {
                        return response.json();
                    }).then((numbooks) => {
                        row.querySelector("a.numbooks").textContent = numbooks;
                        row.removeAttribute(dataItems.BookAttribute);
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
    fetch(`?handler=BooklistRowPartial&id=${id}&owner=${owner}`)
        .then(response => {
            return response.text();
        }).then((html) => {
            row.innerHTML = html;
        });
    numLists.textContent = (++num).toString();
}
function UpdateBooklist(id: number, owner: string) {
    const row = document.getElementById(`ListID${id}`) as HTMLTableRowElement;
    if (row != null) {
        fetch(`?handler=BooklistRowPartial&id=${id}&owner=${owner}`)
            .then(response => {
                return response.text();
            }).then((html) => {
                row.innerHTML = html;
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
