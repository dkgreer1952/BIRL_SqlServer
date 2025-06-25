import { broadcastChannel, BIRLMessage, dataItems, dataActions, jsontype } from "./globals.js"

declare global {
    function displayBusyIndicator(): void
}

const bcDataChanged = new BroadcastChannel(broadcastChannel);

const numAuthors = document.getElementById('numauthors')
const minBooksEl = document.getElementById('MinBooks') as HTMLInputElement
const maxBooksEl = document.getElementById('MaxBooks') as HTMLInputElement
const searchEl = document.getElementById('Search') as HTMLInputElement
const filterInputEl = document.getElementById('authorFilter') as HTMLInputElement
const tokenEl = document.querySelector('[name="__RequestVerificationToken"]') as HTMLInputElement
const token = tokenEl.value

const authorFilterEl = document.getElementById('authorFilter') as HTMLSelectElement
const form = document.getElementById('theForm') as HTMLFormElement
authorFilterEl.addEventListener("change", () => {
    form.submit()
})

const btnSearchIn = document.querySelectorAll('button.dropdown-item') as NodeListOf<HTMLButtonElement>
btnSearchIn.forEach(btn => {
    btn.addEventListener('click', displayBusyIndicator)
})

const btnWikis = document.querySelectorAll(`button.btn-wiki`) as NodeListOf<HTMLButtonElement>
btnWikis.forEach(btnWiki => {
    btnWiki.addEventListener('click', () => WikiName(btnWiki.dataset.author))
})

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as BIRLMessage;
    switch (data.item) {
        case dataItems.DataOwner: location.reload(); break;
        case dataItems.Book:
            if (data.action == dataActions.Added || data.action == dataActions.Updated) {
                let rows = document.querySelectorAll(`[${dataItems.BookAttribute}]`) as NodeListOf<HTMLTableRowElement>;
                rows.forEach(row => {
                    fetch(`/api/authors/updatebooks/${row.dataset.updatebooks}/${data.owner}`, {
                        method: 'get',
                    }).then((response) => {
                        return response.json()
                    }).then((numbooks) => {
                        let numauthors = parseInt(numAuthors.textContent)
                        let minBooks = parseInt(minBooksEl.value)
                        let maxBooks = parseInt(maxBooksEl.value)

                        if ((isNaN(minBooks) || numbooks >= minBooks) && (isNaN(maxBooks) || numbooks <= maxBooks)) {
                            row.querySelector('a.numbooks').textContent = numbooks
                            row.removeAttribute(dataItems.BookAttribute)
                        }
                        else {
                            row.remove()
                            numAuthors.textContent = (--numauthors).toString()
                        }
                    });
                })
            }
            else if (data.action == dataActions.Deleted) {
                location.reload()
            }

            break;
        case dataItems.Author:
            if (data.action == dataActions.Added) {
                AddAuthor(data.id, data.owner);
            }
            else if (data.action == dataActions.Deleted) {
                DeleteAuthor(data.id, data.owner);
            }
            else if (data.action == dataActions.Updated) {
                UpdateAuthor(data.id, data.owner);
            }
            break;
        case dataItems.BooksAuthorsLink:
            const row = document.getElementById(`AuthorId${data.id}`) as HTMLTableRowElement
            if (row != null) {
                row.setAttribute(dataItems.BookAttribute, data.id.toString())
            }
            break;
        default:
    };
};

function AddAuthor(id: number, owner: string) {
    const myTable = document.getElementById('tblAuthors') as HTMLTableElement
    const tbody = myTable.tBodies[0]

    const authorFilter = filterInputEl.value
    let minBooks = minBooksEl.value
    let maxBooks = maxBooksEl.value

    let num = parseInt(numAuthors.textContent)

    const url = `?handler=IsVisible&AuthorId=${id}&OwnerId=${owner}&MinBooks=${minBooks}&MaxBooks=${maxBooks}&Search=${searchEl.value}&SearchIn=${searchEl.dataset.searchin}&authorFilter=${authorFilter}`

    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
            "RequestVerificationToken": token
        }
    }).then((response) => {
        if (response.ok) {
            return response.json()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((isVisible) => {
        if (isVisible) {
            const row = tbody.insertRow(0)
            row.id = `AuthorId${id}`
            const url = `?handler=AuthorRowPartial&id=${id}&owner=${owner}`
            fetch(url)
                .then(response => {
                    if (response.ok) {
                        return response.text()
                    }
                    throw new Error(`${url} failed with status code: ${response.status}`)
                }).then((html) => {
                    row.innerHTML = html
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
    const row = document.getElementById(`AuthorId${id}`)
    let num = parseInt(numAuthors.textContent)

    if (row != null) {
        row.remove()
        numAuthors.textContent = (--num).toString()
    }
}

function UpdateAuthor(id: number, owner: string) {
    let rowid = `AuthorId${id}`
    let row = document.getElementById(rowid) as HTMLTableRowElement
    const myTable = document.getElementById('tblAuthors') as HTMLTableElement
    const tbody = myTable.tBodies[0]
    let num = parseInt(numAuthors.textContent)

    const authorFilter = filterInputEl.value
    let minBooks = minBooksEl.value
    let maxBooks = maxBooksEl.value

    const url = `?handler=IsVisible&AuthorId=${id}&OwnerId=${owner}&MinBooks=${minBooks}&MaxBooks=${maxBooks}&Search=${searchEl.value}&SearchIn=${searchEl.dataset.searchin}&authorFilter=${authorFilter}` 

    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
            "RequestVerificationToken": token
        }
    }).then((response) => {
        if (response.ok) {
            return response.json()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((isVisible) => {
        if (isVisible) {
            if (row == null) {
                row = tbody.insertRow(0)
                row.id = rowid
                numAuthors.textContent = (++num).toString()
            }
            const url = `?handler=AuthorRowPartial&id=${id}&owner=${owner}`
            fetch(url)
                .then(response => {
                    if (response.ok) {
                        return response.text()
                    }
                    throw new Error(`${url} failed with status code: ${response.status}`)
                }).then((html) => {
                    row.innerHTML = html
                }).catch((error) => {
                    console.error(error)
                    alert(error)
                });
        }
        else {
            row.remove()
            numAuthors.textContent = (--num).toString()
        }
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}
