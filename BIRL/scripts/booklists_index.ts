import { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, FetchError } from "./globals.js"

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    numLists = getElementById('numlists');

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as BIRLMessage;
    switch (data.item) {
        case dataItems.DataOwner: location.href = '/Booklists'; break;
        case dataItems.Book:
            if (data.action == dataActions.Added || data.action == dataActions.Updated) {
                let rows = document.querySelectorAll(`[${dataItems.BookAttribute}]`) as NodeListOf<HTMLTableRowElement>;
                let url
                rows.forEach(row => {
                    url = `/api/lists/updatebooks/${row.dataset.updatebooks}/${data.owner}`
                    fetch(url, {
                        method: 'get',
                    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
                    ).then((numbooks) => {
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
            const row = getElementById<HTMLTableRowElement>(`ListID${data.id}`);
            if (row != null) {
                row.setAttribute(dataItems.BookAttribute, data.id.toString());
            }
            break;
        default:
    }
    ;
};

bcConfigChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as ConfigMessage;
    switch (data.item) {
        case configItems.Banner: setBanner(); break;
    };
};

function AddBooklist(id: number, owner: string) {
    const tbody = getElementById<HTMLTableElement>('tblBookList').tBodies[0];
    let num = parseInt(numLists.textContent);
    const row = tbody.insertRow(0);
    row.id = `ListID${id}`;
    const url = `?handler=BooklistRowPartial&id=${id}&owner=${owner}`
    fetch(url)
        .then(response => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
        ).then((html) => {
            row.innerHTML = html;
        }).catch((error) => {
            console.error(error)
            alert(error)
        });
    numLists.textContent = (++num).toString();
}
function UpdateBooklist(id: number, owner: string) {
    const row = getElementById<HTMLTableRowElement>(`ListID${id}`);
    const url = `?handler=BooklistRowPartial&id=${id}&owner=${owner}`
    if (row != null) {
        fetch(url)
            .then(response => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
            ).then((html) => {
                row.innerHTML = html;
            }).catch((error) => {
                console.error(error)
                alert(error)
            });
    }
}
function DeleteBooklist(id: number) {
    const row = getElementById<HTMLTableRowElement>(`ListID${id}`);
    let num = parseInt(numLists.textContent);
    if (row != null) {
        row.remove();
        numLists.textContent = (--num).toString();
    }
}
