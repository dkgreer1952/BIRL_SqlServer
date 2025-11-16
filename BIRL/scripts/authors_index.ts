import { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, FetchError } from 'globals'

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    numAuthors = getElementById('numauthors'),
    minBooksEl = getElementById<HTMLInputElement>('MinBooks'),
    maxBooksEl = getElementById<HTMLInputElement>('MaxBooks'),
    searchEl = getElementById<HTMLInputElement>('Search'),
    filterInputEl = getElementById<HTMLInputElement>('authorFilter'),
    authorFilterEl = getElementById<HTMLSelectElement>('authorFilter'),
    form = getElementById<HTMLFormElement>('theForm');

authorFilterEl.onchange = () => {
    form.submit()
}

document.getElementById('tblAuthors').onclick = (evt) => {
    const btn = (evt.target as HTMLElement).closest(`button[data-author]`) as HTMLButtonElement;

    if (btn != null) {
        WikiName(btn.dataset.author)
    }
}

bcDataChanged.onmessage = (messageEvent) => {
    const birlMsg = messageEvent.data as BIRLMessage;
    switch (birlMsg.item) {
        case dataItems.DataOwner: location.href = '/Authors'; break;
        case dataItems.Book:
            if (birlMsg.action == dataActions.Added || birlMsg.action == dataActions.Updated) {
                let rows = document.querySelectorAll(`[${dataItems.BookAttribute}]`) as NodeListOf<HTMLTableRowElement>;
                let url
                rows.forEach(row => {
                    url = `/api/authors/updatebooks/${row.dataset.updatebooks}/${birlMsg.owner}`
                    fetch(url, {
                        method: 'get',
                    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
                    ).then((numbooks) => {
                        let numauthors = +numAuthors.textContent;
                        let minBooks = parseInt(minBooksEl.value);
                        let maxBooks = parseInt(maxBooksEl.value);

                        if ((isNaN(minBooks) || numbooks >= minBooks) && (isNaN(maxBooks) || numbooks <= maxBooks)) {
                            row.querySelector('a.numbooks').textContent = numbooks
                            row.removeAttribute(dataItems.BookAttribute)
                        }
                        else {
                            row.remove()
                            numAuthors.textContent = (--numauthors).toString()
                        }
                    }).catch((error) => {
                        console.error(error)
                        alert(error)
                    });
                })
            }
            else if (birlMsg.action == dataActions.Deleted) {
                location.reload()
            }

            break;
        case dataItems.Author:
            if (birlMsg.action == dataActions.Added) {
                AddAuthor(birlMsg.id, birlMsg.owner);
            }
            else if (birlMsg.action == dataActions.Deleted) {
                DeleteAuthor(birlMsg.id, birlMsg.owner);
            }
            else if (birlMsg.action == dataActions.Updated) {
                UpdateAuthor(birlMsg.id, birlMsg.owner);
            }
            break;
        case dataItems.BooksAuthorsLink:
            const row = getElementById<HTMLTableRowElement>(`AuthorId${birlMsg.id}`)
            if (row != null) {
                row.setAttribute(dataItems.BookAttribute, birlMsg.id.toString())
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

function AddAuthor(id: number, owner: string) {
    const tbody = getElementById<HTMLTableElement>('tblAuthors').tBodies[0]

    const authorFilter = filterInputEl.value
    let minBooks = minBooksEl.value
    let maxBooks = maxBooksEl.value

    let num = +numAuthors.textContent;

    const url = `?handler=IsVisible&AuthorId=${id}&OwnerId=${owner}&MinBooks=${minBooks}&MaxBooks=${maxBooks}&Search=${searchEl.value}&SearchIn=${searchEl.dataset.searchin}&authorFilter=${authorFilter}`

    fetch(url).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((isVisible) => {
        if (isVisible) {
            const newRow = document.createElement('tr') as HTMLTableRowElement;
            newRow.id = `AuthorId${id}`
            const url = `?handler=AuthorRowPartial&id=${id}&owner=${owner}`
            fetch(url)
                .then(response => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
                ).then((html) => {
                    newRow.innerHTML = html;
                    tbody.prepend(newRow);
                }).catch((error) => {
                    console.error(error)
                    alert(error)
                });
            numAuthors.textContent = (++num).toString()
        }
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function DeleteAuthor(id: number, owner: string) {
    const row = getElementById<HTMLTableRowElement>(`AuthorId${id}`);
    let num = +numAuthors.textContent;

    if (row != null) {
        row.remove();
        numAuthors.textContent = (--num).toString();
    }
}

function UpdateAuthor(id: number, owner: string) {
    let rowid = `AuthorId${id}`;
    let row = getElementById<HTMLTableRowElement>(rowid);
    const tbody = getElementById<HTMLTableElement>('tblAuthors').tBodies[0];
    let num = +numAuthors.textContent;

    const authorFilter = filterInputEl.value;
    let minBooks = minBooksEl.value;
    let maxBooks = maxBooksEl.value;

    const url = `?handler=IsVisible&AuthorId=${id}&OwnerId=${owner}&MinBooks=${minBooks}&MaxBooks=${maxBooks}&Search=${searchEl.value}&SearchIn=${searchEl.dataset.searchin}&authorFilter=${authorFilter}`

    fetch(url).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((isVisible) => {
        if (isVisible) {
            if (row == null) {
                row = document.createElement('tr') as HTMLTableRowElement;
                row.id = rowid
                numAuthors.textContent = (++num).toString()
            }
            const url = `?handler=AuthorRowPartial&id=${id}&owner=${owner}`
            fetch(url)
                .then(response => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
                ).then((html) => {
                    row.innerHTML = html
                    if (row.parentElement == null) {
                        tbody.prepend(row);
                    }
                }).catch((error) => {
                    console.error(error)
                    alert(error)
                });
        }
        else {
            if (row != null) {
                row.remove();
            }
            numAuthors.textContent = (--num).toString();
        }
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}
