import { broadcastChannel, dataItems, dataActions, BIRLMessage, Author, FetchError } from "./globals.js";

//These are in site.js
declare global {
    function setDirty(): void
    function notLeaving(): void
    function Cancel(): void
    function BeforeWeGo(): void
}

const bcDataChanged = new BroadcastChannel(broadcastChannel),
    ownerId = (document.getElementById('Book_OwnerId') as HTMLInputElement).value,
    isbn = document.getElementById('Book_Isbn') as HTMLInputElement,
    btnSearchISBN = document.getElementById('btnSearchISBN') as HTMLButtonElement,
    authorPattern = document.getElementById('AuthorPattern') as HTMLInputElement,
    btnSearchAuthors = document.getElementById('btnSearchAuthors') as HTMLButtonElement,
    listPattern = document.getElementById('filterlists') as HTMLInputElement,
    genrePattern = document.getElementById('filtergenres') as HTMLInputElement,
    token = (document.querySelector('[name="__RequestVerificationToken"]') as HTMLInputElement).value,
    assignVolBtn = document.getElementById('assignVolume') as HTMLButtonElement,

    authorsPlaceholder = document.getElementById('AuthorsPlaceholder') as HTMLSpanElement,
    listsPlaceholder = document.getElementById('ListsPlaceholder') as HTMLSpanElement,
    genresPlaceholder = document.getElementById('GenresPlaceholder') as HTMLSpanElement,
    assignedAuthorsInput = document.getElementById('jsonAssignedAuthors') as HTMLInputElement,
    assignedListsInput = document.getElementById('jsonAssignedLists') as HTMLInputElement,
    assignedGenresInput = document.getElementById('jsonAssignedGenres') as HTMLInputElement,

    tblLists = (document.getElementById('tblBookList') as HTMLTableElement).tBodies[0],
    tblGenres = document.getElementById('tblGenres') as HTMLTableElement,
    tblAuthors = document.getElementById('tblAuthors') as HTMLTableElement,

    nameHeader = document.getElementById('listname') as HTMLInputElement,
    dateHeader = document.getElementById('listdate') as HTMLInputElement,

    filterListsEl = document.getElementById("filterlists") as HTMLInputElement,
    filterGenresEl = document.getElementById("filtergenres") as HTMLInputElement,
    jsontype = 'application/json';

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as BIRLMessage
    switch (data.item) {
        case dataItems.Author: RefreshAuthors(data.action); break;
        case dataItems.Booklist: RefreshLists(data.action); break;
        case dataItems.Genre: RefreshGenres(data.action); break;
        default:
    };
}

//Listeners

document.addEventListener("DOMContentLoaded", () => {
    ActivateTooltips()

    setAssignedListsHeight()

    ShowListsList()
    ShowGenresList()

    tblAuthors.addEventListener('click', UnassignAuthorEvt)

    authorsPlaceholder.addEventListener('change', AuthorSelectedEvt)
    listsPlaceholder.addEventListener('change', ListSelectedEvt)
    listPattern.addEventListener('blur', filterLists)

    tblLists.addEventListener('change', ListRankChanged)
    tblLists.addEventListener('click', ListUnassigned)

    nameHeader.addEventListener('click', SortEvt)
    dateHeader.addEventListener('click', SortEvt)

    genresPlaceholder.addEventListener('change', GenreSelectedEvt)
    genrePattern.addEventListener('blur', filterGenres)

    tblGenres.addEventListener('click', UnassignGenreEvt)

    const inputEls = document.querySelectorAll('input:not(#AuthorPattern):not(#filterlists):not(#filtergenres), textarea') as NodeListOf<HTMLInputElement>
    inputEls.forEach(input => {
        input.addEventListener("change", setDirty)
    })

    const submitBtns = document.querySelectorAll(`button[type="submit"]`) as NodeListOf<HTMLButtonElement>
    submitBtns.forEach(btn => {
        btn.addEventListener('click', notLeaving)
    })

    document.querySelector(`button.btn-cancel`).addEventListener('click', Cancel)

    document.getElementById('btnGoodReads').addEventListener('click', () => {
        let AuthorName: string;
        try {
            let authorArray = JSON.parse(assignedAuthorsInput.value.trim()) as Author[]
            if (authorArray.length > 0) {
                AuthorName = authorArray[0].Name
            }
        }
        catch (e) { }

        GoodReads((document.getElementById('Book_Title') as HTMLInputElement).value, AuthorName)
    })

    window.addEventListener("beforeunload", BeforeWeGo);

});

function UnassignAuthorEvt(evt) {
    const btnRemove = evt.target.closest(`button[data-authorid]`) as HTMLButtonElement
    if (btnRemove != null) {
        UnassignAuthor(parseInt(btnRemove.dataset.authorid))
    }
}

function ListRankChanged(evt) {
    const rankEl = evt.target as HTMLInputElement
    if (rankEl.reportValidity()) {
        RankChanged(parseInt(rankEl.value), parseInt(rankEl.dataset.ranklist))
    }
}

function ListUnassigned(evt) {
    const btn = evt.target.closest(`button[data-listid]`) as HTMLButtonElement
    if (btn != null) {
        UnassignList(parseInt(btn.dataset.listid))
    }
}

function SortEvt() {
    SortAssignedLists(this.textContent)
}
function UnassignGenreEvt(evt) {
    const btnRemove = evt.target.closest(`button[data-genreid]`) as HTMLButtonElement
    if (btnRemove != null) {
        UnassignGenre(parseInt(btnRemove.dataset.genreid))
    }
}

if (isbn.value.trim() != '') {
    btnSearchISBN.disabled = false
};

authorPattern.addEventListener('keydown', function (e) {
    if (e.key === 'Enter') {
        ShowAuthorsList()
    }
    else if (e.key === 'Tab' && !e.shiftKey) {
        ShowAuthorsList()
        e.preventDefault()
    }
})

listPattern.addEventListener('keydown', function (e) {
    if (e.key === 'Enter') {
        document.getElementById('SelectedListId').focus()
    }
})

genrePattern.addEventListener('keydown', function (e) {
    if (e.key === 'Enter') {
        document.getElementById('SelectedGenreId').focus()
    }
})

isbn.addEventListener("input", () => {
    btnSearchISBN.disabled = isbn.value.trim() == ''
})

btnSearchISBN.addEventListener("click", () => {
    // If no Title has yet been entered,
    // put a placeholder in the Title field to appease the Title Required client-side validation.
    // The search should return the proper Title and replace the placeholder.

    const bookTitle = document.getElementById('Book_Title') as HTMLInputElement

    if (bookTitle.value.trim() == '') {
        bookTitle.value = 'Searching for Title'
    }
})

//When multiple volumes are returned for an ISBN search, the "Assign Volume" button
//is initially disabled, as no volume is yet selected.
//Enable it when one of the volumes is selected with the radio button on its left.
const radios = document.querySelectorAll("input[type='radio']") as NodeListOf<HTMLInputElement>
radios.forEach(radio => {
    radio.addEventListener("click", () => {
        assignVolBtn.disabled = false
    })
})

btnSearchAuthors.addEventListener('click', ShowAuthorsList)

//end listeners
function setAssignedListsHeight() {
    const theTable = document.getElementById('tblBookList') as HTMLTableElement
    const assignedLists = theTable.tBodies[0]
    const maxRows = 8
    if (assignedLists.rows.length > maxRows) {
        assignedLists.style.height = `${(maxRows * 2.125)}rem`
        assignedLists.style.resize = 'vertical'
    }
}

function AssignAuthor(AuthorId: number) {
    const url = `/api/books/addauthor/${AuthorId}/${ownerId}`
    fetch(url, {
        method: 'put',
        headers: {
            "Content-type": jsontype,
        },
        body: assignedAuthorsInput.value
    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((data) => {
        assignedAuthorsInput.value = data;
        ShowAssignedAuthors();
        ShowAuthorsList();
        setDirty();
        authorPattern.value = ''
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksAuthorsLink, dataActions.Added, AuthorId, ownerId))
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function UnassignAuthor(id: number) {
    const url = `/api/books/removeauthor/${id}/${ownerId}`
    fetch(url, {
        method: 'delete',
        headers: {
            "Content-type": jsontype,
        },
        body: assignedAuthorsInput.value
    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((data) => {
        assignedAuthorsInput.value = data;
        ShowAssignedAuthors();
        ShowAuthorsList();
        setDirty();
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksAuthorsLink, dataActions.Deleted, id, ownerId))
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function RefreshAuthors(action: string) {
    const url = '/api/books/refreshauthors'
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
        },
        body: assignedAuthorsInput.value
    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((data) => {
        assignedAuthorsInput.value = data;
        if (action === dataActions.Updated || action === dataActions.Deleted) {
            ShowAssignedAuthors();
        }
        ShowAuthorsList();
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function AssignList(ListId: number) {
    const url = `/api/books/addlist/${ListId}/${ownerId}`
    fetch(url, {
        method: 'put',
        headers: {
            "Content-type": jsontype,
        },
        body: assignedListsInput.value
    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((data) => {
        assignedListsInput.value = data;
        ShowAssignedLists();
        ShowListsList();
        setDirty();
        filterListsEl.value = ''
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksListsLink, dataActions.Added, ListId, ownerId))
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function UnassignList(id: number) {
    const url = `/api/books/removelist/${id}/${ownerId}`
    fetch(url, {
        method: 'delete',
        headers: {
            "Content-type": jsontype,
        },
        body: assignedListsInput.value
    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((data) => {
        assignedListsInput.value = data;
        ShowAssignedLists();
        ShowListsList();
        setDirty();
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksListsLink, dataActions.Deleted, id, ownerId))
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function RankChanged(rank: number, listid: number) {
    let url = `/api/books/rankchanged/${listid}/${ownerId}`

    if (!isNaN(rank)) {
        url += `/${rank}`
    }

    fetch(url, {
        method: 'put',
        headers: {
            "Content-type": jsontype,
        },
        body: assignedListsInput.value
    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((data) => {
        assignedListsInput.value = data;
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function RefreshLists(action: string) {
    const url = '/api/books/refreshlists'
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
        },
        body: assignedListsInput.value
    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((data) => {
        assignedListsInput.value = data;
        if (action === dataActions.Updated || action === dataActions.Deleted) {
            ShowAssignedLists();
        }
        ShowListsList()
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function AssignGenre(GenreId: number) {
    const url = `/api/books/addgenre/${GenreId}/${ownerId}`
    fetch(url, {
        method: 'put',
        headers: {
            "Content-type": jsontype,
        },
        body: assignedGenresInput.value
    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((data) => {
        assignedGenresInput.value = data;
        ShowAssignedGenres();
        ShowGenresList();
        setDirty();
        filterGenresEl.value = '';
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksGenresLink, dataActions.Added, GenreId, ownerId))
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function UnassignGenre(id: number) {
    const url = `/api/books/removegenre/${id}/${ownerId}`
    fetch(url, {
        method: 'delete',
        headers: {
            "Content-type": jsontype,
        },
        body: assignedGenresInput.value
    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((data) => {
        assignedGenresInput.value = data;
        ShowAssignedGenres();
        ShowGenresList();
        setDirty();
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksGenresLink, dataActions.Deleted, id, ownerId))
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function RefreshGenres(action: string) {
    const url = '/api/books/refreshgenres'
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
        },
        body: assignedGenresInput.value
    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((data) => {
        assignedGenresInput.value = data;
        if (action === dataActions.Updated || action === dataActions.Deleted) {
            ShowAssignedGenres();
        }
        ShowGenresList();
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function AuthorSelectedEvt(evt) {
    const select = evt.target.closest('select')
    if (select != null) {
        AssignAuthor(parseInt(select.value))
    }
}
function ShowAuthorsList() {
    const url = `?handler=AuthorsPartial&authorPattern=${authorPattern.value}`
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
            "RequestVerificationToken": token
        },
        body: assignedAuthorsInput.value
    }).then((response) => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
    ).then((html) => {
        authorsPlaceholder.innerHTML = html
        document.getElementById('SelectedAuthorId').focus()
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function ShowAssignedAuthors() {
    const url = '?handler=AssignedAuthorsPartial'
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
            "RequestVerificationToken": token
        },
        body: assignedAuthorsInput.value
    }).then((response) => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
    ).then((html) => {
        tblAuthors.innerHTML = html
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function ListSelectedEvt(evt) {
    const select = evt.target.closest('select')
    if (select != null) {
        AssignList(parseInt(select.value))
    }
}
function ShowListsList() {
    const url = '?handler=ListsPartial'
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
            "RequestVerificationToken": token
        },
        body: assignedListsInput.value
    }).then((response) => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
    ).then((html) => {
        listsPlaceholder.innerHTML = html
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function ShowAssignedLists(SortCol?: string, SortDir?: string) {
    const url = `?handler=AssignedListsPartial&SortCol=${SortCol}&SortDir=${SortDir}`
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
            "RequestVerificationToken": token
        },
        body: assignedListsInput.value
    }).then((response) => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
    ).then((html) => {
        tblLists.innerHTML = html
        nameHeader.className = null; dateHeader.className = null;
        if (SortCol == 'Date') {
            dateHeader.className = SortDir == 'Asc' ? 'up' : 'down'
        }
        else if (SortCol == 'Name') {
            nameHeader.className = SortDir == 'Asc' ? 'up' : 'down'
        }
        setAssignedListsHeight()
        let focusEl = document.querySelector('input[data-focus]') as HTMLInputElement
        if (focusEl != null) {
            focusEl.scrollIntoView(true)
            focusEl.focus()
        }

        ActivateTooltips()
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

let AssignedListsSortCol = 'Name', AssignedListsSortDir = 'Asc';
function SortAssignedLists(Col: string) {
    if (AssignedListsSortCol == Col) {
        AssignedListsSortDir = AssignedListsSortDir == 'Asc' ? 'Desc' : 'Asc'
    }
    else {
        AssignedListsSortCol = Col
        AssignedListsSortDir = Col == 'Name' ? 'Asc' : 'Desc'
    }

    ShowAssignedLists(AssignedListsSortCol, AssignedListsSortDir)
}

function GenreSelectedEvt(evt) {
    const select = evt.target.closest('select')
    if (select != null) {
        AssignGenre(parseInt(select.value))
    }
}
function ShowGenresList() {
    const url = '?handler=GenresPartial'
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
            "RequestVerificationToken": token
        },
        body: assignedGenresInput.value
    }).then((response) => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
    ).then((html) => {
        genresPlaceholder.innerHTML = html
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function ShowAssignedGenres() {
    const url = '?handler=AssignedGenresPartial'
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
            "RequestVerificationToken": token
        },
        body: assignedGenresInput.value
    }).then((response) => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
    ).then((html) => {
        tblGenres.innerHTML = html
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function filterLists() {
    const filter = filterListsEl.value.toUpperCase();
    const options = document.getElementById("SelectedListId").getElementsByTagName("option");

    for (let i = 0; i < options.length; i++) {
        if (options[i].text.toUpperCase().startsWith(filter)) {
            options[i].style.display = "";
        } else {
            options[i].style.display = "none";
        }
    }
}

function filterGenres() {
    const filter = filterGenresEl.value.toUpperCase();
    const options = document.getElementById("SelectedGenreId").getElementsByTagName("option");

    for (let i = 0; i < options.length; i++) {
        if (options[i].text.toUpperCase().startsWith(filter)) {
            options[i].style.display = "";
        } else {
            options[i].style.display = "none";
        }
    }
}
