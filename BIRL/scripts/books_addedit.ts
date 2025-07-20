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

    assignedAuthorsInput = document.getElementById('jsonAssignedAuthors') as HTMLInputElement,
    assignedListsInput = document.getElementById('jsonAssignedLists') as HTMLInputElement,
    assignedGenresInput = document.getElementById('jsonAssignedGenres') as HTMLInputElement,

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

    AddAssignedAuthorListeners()
    AddAssignedListListeners()
    AddAssignedGenreListeners()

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
            let authorArray = JSON.parse((document.getElementById('jsonAssignedAuthors') as HTMLInputElement).value.trim())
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
function AddAssignedAuthorListeners() {
    const authorsTbl = document.getElementById('tblAuthors') as HTMLTableElement
    authorsTbl.addEventListener('click', UnassignAuthorEvt)
}
function RemoveAssignedAuthorListeners() {
    const authorsTbl = document.getElementById('tblAuthors') as HTMLTableElement
    authorsTbl.removeEventListener('click', UnassignAuthorEvt)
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
function AddAssignedListListeners() {
    const listTbl = document.getElementById('tblBookList') as HTMLTableElement
    listTbl.addEventListener('change', ListRankChanged)
    listTbl.addEventListener('click', ListUnassigned)

    const sortName = document.getElementById('listname') as HTMLElement
    const sortDate = document.getElementById('listdate') as HTMLElement
    sortName.addEventListener('click', SortEvt)
    sortDate.addEventListener('click', SortEvt)
}

function RemoveAssignedListListeners() {
    const tblBookList = document.getElementById('tblBookList') as HTMLTableElement
    if (tblBookList != null) {
        const sortName = document.getElementById('listname') as HTMLElement
        const sortDate = document.getElementById('listdate') as HTMLElement

        tblBookList.removeEventListener('change', ListRankChanged)
        tblBookList.removeEventListener('click', ListUnassigned)
        sortName.removeEventListener('click', () => SortAssignedLists('Name'))
        sortDate.removeEventListener('click', () => SortAssignedLists('Date'))
    }
}
function UnassignGenreEvt(evt) {
    const btnRemove = evt.target.closest(`button[data-genreid]`) as HTMLButtonElement
    if (btnRemove != null) {
        UnassignGenre(parseInt(btnRemove.dataset.genreid))
    }
}
function AddAssignedGenreListeners() {
    const tblGenres = document.getElementById('tblGenres') as HTMLTableElement
    tblGenres.addEventListener('click', UnassignGenreEvt)
}

function RemoveAssignedGenreListeners() {
    const tblGenres = document.getElementById('tblGenres') as HTMLTableElement
    tblGenres.removeEventListener('click', UnassignGenreEvt)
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
function AuthorSelectedEvt() {
    AssignAuthor(parseInt(this.value))
}
function ShowAuthorsList() {
    let authorsList = document.getElementById('SelectedAuthorId') as HTMLSelectElement
    if (authorsList != null) {
        authorsList.removeEventListener('change', AuthorSelectedEvt)
    }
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
        document.getElementById('AuthorsPlaceholder').innerHTML = html
        const authorsList = document.getElementById('SelectedAuthorId') as HTMLSelectElement
        authorsList.addEventListener('change', AuthorSelectedEvt)
        authorsList.focus()
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function ShowAssignedAuthors() {
    RemoveAssignedAuthorListeners()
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
        document.getElementById('assignedAuthors_placeholder').innerHTML = html
        AddAssignedAuthorListeners()
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function ListSelectedEvt() {
    AssignList(parseInt(this.value))
}
function ShowListsList() {
    let listsList = document.getElementById('SelectedListId') as HTMLSelectElement
    if (listsList != null) {
        listsList.removeEventListener('change', ListSelectedEvt)
        listsList.removeEventListener('focus', filterLists)
    }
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
        document.getElementById('ListsPlaceholder').innerHTML = html
        const listsList = document.getElementById('SelectedListId') as HTMLSelectElement
        listsList.addEventListener('change', ListSelectedEvt)
        listsList.addEventListener('focus', filterLists)
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function ShowAssignedLists(SortCol?: string, SortDir?: string) {
    RemoveAssignedListListeners()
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
        document.getElementById('assignedLists_placeholder').innerHTML = html
        if (SortCol == 'Date') {
            document.getElementById('listdate').className += SortDir == 'Asc' ? 'up' : 'down'
        }
        else if (SortCol == 'Name') {
            document.getElementById('listname').className += SortDir == 'Asc' ? 'up' : 'down'
        }
        setAssignedListsHeight()
        let focusEl = document.querySelector('input[data-focus]') as HTMLInputElement
        if (focusEl != null) {
            focusEl.scrollIntoView(true)
            focusEl.focus()
        }

        AddAssignedListListeners()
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
function GenreSelectedEvt() {
    AssignGenre(parseInt(this.value))
}
function ShowGenresList() {
    let genresList = document.getElementById('SelectedGenreId') as HTMLSelectElement
    if (genresList != null) {
        genresList.removeEventListener('change', GenreSelectedEvt)
        genresList.removeEventListener('focus', filterGenres)
    }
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
        document.getElementById('GenresPlaceholder').innerHTML = html
        const genresList = document.getElementById('SelectedGenreId') as HTMLSelectElement
        genresList.addEventListener('change', GenreSelectedEvt)
        genresList.addEventListener('focus', filterGenres)

    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function ShowAssignedGenres() {
    RemoveAssignedGenreListeners()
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
        document.getElementById('assignedGenres_placeholder').innerHTML = html
        AddAssignedGenreListeners()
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
