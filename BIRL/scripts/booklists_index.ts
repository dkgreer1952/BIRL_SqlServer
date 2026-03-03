import { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, rejectPromise, sortTable, IndicatorClass } from 'globals'

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    numLists = getElementById('numlists');

function Initialize() {
    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data as BIRLMessage;
        switch (birlMsg.item) {
            case dataItems.DataOwner: location.href = '/Booklists'; break;
            case dataItems.Book:
                if (birlMsg.action == dataActions.Added || birlMsg.action == dataActions.Updated) {
                    let rows = document.querySelectorAll<HTMLTableRowElement>(`[${dataItems.BookAttribute}]`);
                    let url
                    rows.forEach(row => {
                        url = `/api/lists/updatebooks/${row.dataset.updatebooks}/${birlMsg.owner}`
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
            case dataItems.Booklist:
                if (birlMsg.action == dataActions.Added) {
                    AddBooklist(birlMsg.id, birlMsg.owner);
                }
                else if (birlMsg.action == dataActions.Deleted) {
                    DeleteBooklist(birlMsg.id);
                }
                else if (birlMsg.action == dataActions.Updated) {
                    UpdateBooklist(birlMsg.id, birlMsg.owner);
                }
                break;
            case dataItems.BooksListsLink:
                const row = getElementById<HTMLTableRowElement>(`ListID${birlMsg.id}`);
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

function AddBooklist(id: number, owner: string) {
    const tbody = getElementById<HTMLTableElement>('tblBookList').tBodies[0];
    let num = +numLists.textContent;
    const newRow = document.createElement('tr') as HTMLTableRowElement;
    newRow.id = `ListID${id}`;
    const url = `?handler=BooklistRowPartial&id=${id}&owner=${owner}`
    fetch(url)
        .then(response => response.ok ? response.text() : rejectPromise(response, url)
        ).then((html) => {
            newRow.innerHTML = html;
            tbody.prepend(newRow);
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
            .then(response => response.ok ? response.text() : rejectPromise(response, url)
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
    let num = +numLists.textContent;
    if (row != null) {
        row.remove();
        numLists.textContent = (--num).toString();
    }
}
