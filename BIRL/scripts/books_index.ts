import { broadcastChannel, dataItems, dataActions, BIRLMessage } from "./globals.js";
const bcDataChanged = new BroadcastChannel(broadcastChannel);
export { };

//These are in site.js
declare global {
    function GetToast(element: any): any
    function GetTooltip(element: any): any
    function WikiName(AuthorName: string): void
    function GoodReads(title: string, AuthorName: string): void
}

const searchEl = document.getElementById('Search') as HTMLInputElement
const modelvalsEl = document.getElementById('modelvals')
const descriptionsEl = document.getElementById('chkDescriptions') as HTMLInputElement
const tblBooks = document.getElementById('tblBooks') as HTMLTableElement

const confirm = 'Confirm: Clear Filter?'

const clearFilterEl = document.getElementById('clearfilter')

clearFilterEl.addEventListener("click", () => {
    const clearFilter = document.getElementById('clearfilter')
    const btnClear = document.getElementById('btnClear')
    if (clearFilter.textContent == confirm) {
        btnClear.click()
        BookFilterChanged()
    }
    else {
        clearFilter.textContent = confirm
        setTimeout(function () { clearFilter.textContent = 'Clear Filter' }, 3000)
    }
})
function BookFilterChanged() {
    bcDataChanged.postMessage(new BIRLMessage(dataItems.FilterGroup, dataActions.Updated));
}

const alertPlaceholder = document.getElementById('sqlinfoPlaceholder')

const appendAlert = (message: string, type: string) => {
    if (!document.getElementById('sqlAlert')) {
        alertPlaceholder.innerHTML = [
            `<div id="sqlAlert" class="alert alert-${type} alert-dismissible" role="alert">`,
            `   <button id='copySql' type="button" class="float-end  border-0 bg-transparent d-print-none" title="Copy to clipboard" ><i class="fa-regular fa-copy fa-lg"></i></button>`,
            `   <pre id="sqlMessage">${message}</pre>`,
            '   <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>',
            '</div>'
        ].join('')

        const sqlAlert = document.getElementById('sqlAlert')
        if (sqlAlert) {
            sqlAlert.addEventListener('closed.bs.alert', event => {
                document.getElementById('Search').focus()
            })
        }
    }

    const copySqlEl = document.getElementById('copySql')
    copySqlEl.addEventListener("click", () => {
        const theTextItem = document.getElementById("sqlMessage")
        navigator.clipboard.writeText(theTextItem.textContent)

        const theToast = GetToast(document.getElementById('clipboardToast'))

        theToast.show()

    })
}

document.addEventListener("DOMContentLoaded", () => {
    ActivateTooltips()

    const btnSearchIn = document.querySelectorAll('button.dropdown-item') as NodeListOf<HTMLButtonElement>
    btnSearchIn.forEach(btn => {
        btn.addEventListener('click', displayBusyIndicator)
    })

    const btnSql = document.getElementById('btnSql')
    btnSql.addEventListener('click', () => appendAlert(btnSql.dataset.sqlinfo, 'info'))

    const btnFilters = document.querySelectorAll(`button[data-filter]`) as NodeListOf<HTMLButtonElement>
    btnFilters.forEach(btn => {
        btn.addEventListener('click', BookFilterChanged)
    })

    const bookTitles = document.querySelectorAll('span.link-span') as NodeListOf<HTMLSpanElement>
    bookTitles.forEach(bookTitle => {
        bookTitle.addEventListener('click', () => GoodReads(bookTitle.textContent, bookTitle.dataset.authorname))
    })

    const btnWikis = document.querySelectorAll(`button.btn-wiki`) as NodeListOf<HTMLButtonElement>
    btnWikis.forEach(btnWiki => {
        btnWiki.addEventListener('click', () => WikiName(btnWiki.dataset.author))
    })
});

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as BIRLMessage;
    switch (data.item) {
        case dataItems.DataOwner:
        case dataItems.Configuration: location.reload(); break;
        case dataItems.Book:
            if (data.action == dataActions.Added) {
                AddBook(data.id, data.owner)
            }
            else if (data.action == dataActions.Updated) {
                UpdateBook(data.id, data.owner)
            }
            else if (data.action == dataActions.Deleted) {
                DeleteBook(data.id)
            }
            ShowHeaderRow(data.owner)
            break;
        case dataItems.Author:
            if (data.action == dataActions.Updated) {
                UpdateAuthor(data.id, data.owner)
            }
            else if (data.action == dataActions.Deleted) {
                DeleteAuthor(data.id)
            }
            break;
        case dataItems.Genre:
            if (data.action == dataActions.Updated) {
                UpdateGenre(data.id, data.owner)
            }
            else if (data.action == dataActions.Deleted) {
                DeleteGenre(data.id)
            }
            break;
        case dataItems.Booklist:
            if (data.action == dataActions.Deleted || data.action == dataActions.Updated) {
                location.reload()
            }
            break;
        default:
    }
}

function DeleteAuthor(id: number) {
    let authors = document.querySelectorAll(`*[data-authorid="${id}"]`)
    authors.forEach(author => author.remove())
}

function UpdateAuthor(id: number, owner: string) {
    const url = `/api/books/authorname/${id}/${owner}`
    fetch(url, {
        method: 'get',
    }).then((response) => {
        if (response.ok) {
            return response.text()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((name) => {
        let authors = document.querySelectorAll(`*[data-authorid="${id}"]`)
        authors.forEach(author => {
            let authorAnchor = author.querySelector('a')
            authorAnchor.textContent = name
            let authorWiki = author.querySelector('button')
            authorWiki.dataset.author = name
            authorWiki.addEventListener('click', () => WikiName(name))
        })
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function DeleteGenre(id: number) {
    let genres = document.querySelectorAll(`*[data-genreid="${id}"]`)
    genres.forEach(genre => genre.remove())
}

function UpdateGenre(id: number, owner: string) {
    const url = `/api/books/genrename/${id}/${owner}`
    fetch(url, {
        method: 'get',
    }).then((response) => {
        if (response.ok) {
            return response.text()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((name) => {
        let genres = document.querySelectorAll(`*[data-genreid="${id}"]>a`)
        genres.forEach(genre => genre.textContent = name)
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function AddBook(id: number, owner: string) {
    const url = `?handler=ApplyFilter&Bookid=${id}&owner=${owner}&search=${searchEl.value}&searchIn=${searchEl.dataset.searchin}`
    let rowid = `BookId${id}`
    const btnSql = document.getElementById('btnSql')
    let numbooks = parseInt(btnSql.textContent, 10)
    fetch(url)
        .then((response) => {
            if (response.ok) {
                return response.json()
            }
            throw new Error(`${url} failed with status code: ${response.status}`)
        }).then((IsVisible) => {
            if (IsVisible) {
                const theRow = tblBooks.tBodies[0].insertRow(0)
                theRow.id = rowid
                const url = `?handler=BookRowPartial&id=${id}&owner=${owner}&bDescriptions=${descriptionsEl.checked}`
                fetch(url)
                    .then(response => {
                        if (response.ok) {
                            return response.text()
                        }
                        throw new Error(`${url} failed with status code: ${response.status}`)
                    }).then((html) => {
                        theRow.innerHTML = html;
                        const bookTitle = theRow.querySelector('span') as HTMLSpanElement
                        bookTitle.addEventListener('click', () => GoodReads(bookTitle.textContent, bookTitle.dataset.authorname))
                        const btnWikis = theRow.querySelectorAll('button') as NodeListOf<HTMLButtonElement>
                        btnWikis.forEach(btnWiki => {
                            btnWiki.addEventListener('click', () => WikiName(btnWiki.dataset.author))
                        })
                        const theDescription = theRow.querySelector('[data-bs-toggle="tooltip"]')
                        if (theDescription != null) {
                            GetTooltip(theDescription)
                        }
                    }).catch((error) => {
                        console.error(error)
                        alert(error)
                    });
                btnSql.textContent = (++numbooks).toString()
            }
        }).catch((error) => {
            console.error(error)
            alert(error)
        });
}

function UpdateBook(id: number, owner: string) {
    const url = `?handler=ApplyFilter&Bookid=${id}&owner=${owner}&search=${searchEl.value}&searchIn=${searchEl.dataset.searchin}`
    const rowid = `BookId${id}`
    let theRow = document.getElementById(rowid)
    const btnSql = document.getElementById('btnSql')
    let numbooks = parseInt(btnSql.textContent, 10)
    fetch(url)
        .then((response) => {
            if (response.ok) {
                return response.json()
            }
            throw new Error(`${url} failed with status code: ${response.status}`)
        }).then((IsVisible) => {
            if (IsVisible) {
                if (theRow == null) {
                    theRow = tblBooks.tBodies[0].insertRow(0)
                    theRow.id = rowid
                    btnSql.textContent = (++numbooks).toString()
                }
                const url = `?handler=BookRowPartial&id=${id}&owner=${owner}&bDescriptions=${descriptionsEl.checked}`
                fetch(url)
                    .then(response => {
                        if (response.ok) {
                            return response.text()
                        }
                        throw new Error(`${url} failed with status code: ${response.status}`)
                    }).then((html) => {
                        theRow.innerHTML = html;
                        const bookTitle = theRow.querySelector('span') as HTMLSpanElement
                        bookTitle.addEventListener('click', () => GoodReads(bookTitle.textContent, bookTitle.dataset.authorname))
                        const btnWikis = theRow.querySelectorAll('button') as NodeListOf<HTMLButtonElement>
                        btnWikis.forEach(btnWiki => {
                            btnWiki.addEventListener('click', () => WikiName(btnWiki.dataset.author))
                        })
                        const theDescription = theRow.querySelector('[data-bs-toggle="tooltip"]')
                        if (theDescription != null) {
                            GetTooltip(theDescription)
                        }
                    }).catch((error) => {
                        console.error(error)
                        alert(error)
                    });
            }
            else if (theRow != null) {
                theRow.remove()
                btnSql.textContent = (--numbooks).toString()
            }
        }).catch((error) => {
            console.error(error)
            alert(error)
        });
}

function DeleteBook(id: number) {
    const theRow = document.getElementById(`BookId${id}`)
    const btnSql = document.getElementById('btnSql')
    let numbooks = parseInt(btnSql.textContent, 10)

    if (theRow != null) {
        theRow.remove()
        btnSql.textContent = (--numbooks).toString()
    }
}

function ShowHeaderRow(owner: string) {
    const url = `?handler=BookHeaderRowPartial&owner=${owner}&search=${searchEl.value}&searchIn=${searchEl.dataset.searchin}`
    if (modelvalsEl.dataset.columncounts == 'True') {
        fetch(url)
            .then(response => {
                if (response.ok) {
                    return response.text()
                }
                throw new Error(`${url} failed with status code: ${response.status}`)
            }).then((html) => {
                (document.getElementById('tblHeader') as HTMLTableElement).tHead.innerHTML = html
            }).catch((error) => {
                console.error(error)
                alert(error)
            });
    }
}
