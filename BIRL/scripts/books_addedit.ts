import { broadcastChannel, dataItems, dataActions, BIRLMessage, jsontype } from "./globals.js";
const bcDataChanged = new BroadcastChannel(broadcastChannel);
export { };

//These are in site.js
declare global {
    function setDirty(): void
    function notLeaving(): void
    function Cancel(): void
    function ActivateTooltips(): void
    function BeforeWeGo(): void
}

const ownerId = (document.getElementById('Book_OwnerId') as HTMLInputElement).value
const isbn = document.getElementById('Book_Isbn') as HTMLInputElement
const btnSearchISBN = document.getElementById('btnSearchISBN') as HTMLButtonElement
const authorPattern = document.getElementById('AuthorPattern') as HTMLInputElement
const btnSearchAuthors = document.getElementById('btnSearchAuthors') as HTMLButtonElement
const listPattern = document.getElementById('filterlists') as HTMLInputElement
const genrePattern = document.getElementById('filtergenres') as HTMLInputElement
const token = (document.querySelector('[name="__RequestVerificationToken"]') as HTMLInputElement).value
const assignVolBtn = document.getElementById('assignVolume') as HTMLButtonElement

const assignedAuthorsInput = document.getElementById('jsonAssignedAuthors') as HTMLInputElement
const assignedListsInput = document.getElementById('jsonAssignedLists') as HTMLInputElement
const assignedGenresInput = document.getElementById('jsonAssignedGenres') as HTMLInputElement

const filterListsEl = document.getElementById("filterlists") as HTMLInputElement
const filterGenresEl = document.getElementById("filtergenres") as HTMLInputElement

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

    window.addEventListener("beforeunload", BeforeWeGo);

});

function AddAssignedAuthorListeners() {
    const authorBtns = document.querySelectorAll(`button[data-authorid]`) as NodeListOf<HTMLButtonElement>
    authorBtns.forEach(btn => {
        btn.addEventListener('click', () => UnassignAuthor(parseInt(btn.dataset.authorid)))
    })
}

function AddAssignedListListeners() {
    const listBtns = document.querySelectorAll(`button[data-listid]`) as NodeListOf<HTMLButtonElement>
    listBtns.forEach(btn => btn.addEventListener('click', () => UnassignList(parseInt(btn.dataset.listid))));

    const rankEls = document.querySelectorAll(`[data-ranklist]`) as NodeListOf<HTMLInputElement>
    rankEls.forEach(rankEl => {
        rankEl.addEventListener("change", () => {
            setDirty()
            if (rankEl.reportValidity()) {
                RankChanged(parseInt(rankEl.value), parseInt(rankEl.dataset.ranklist))
            }
        })
    })

    const sortName = document.getElementById('listname') as HTMLElement
    const sortDate = document.getElementById('listdate') as HTMLElement
    sortName.addEventListener('click', () => SortAssignedLists('Name'))
    sortDate.addEventListener('click', () => SortAssignedLists('Date'))

}

function AddAssignedGenreListeners() {
    const genreBtns = document.querySelectorAll(`button[data-genreid]`) as NodeListOf<HTMLButtonElement>
    genreBtns.forEach(btn => btn.addEventListener('click', () => UnassignGenre(parseInt(btn.dataset.genreid))));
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
    btnSearchISBN.disabled = isbn.value.trim() != '' ? false : true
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
    }).then((response) => {
        if (!response.ok) {
            throw new Error(`AssignAuthor failed: ${response.status}`)
        }
        return response.json()
    }).then((data) => {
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
    }).then((response) => {
        if (response.ok) {
            return response.json()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((data) => {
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
    }).then((response) => {
        if (response.ok) {
            return response.json()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((data) => {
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
    }).then((response) => {
        if (response.ok) {
            return response.json()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((data) => {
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
    }).then((response) => {
        if (response.ok) {
            return response.json()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((data) => {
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
    }).then((response) => {
        if (response.ok) {
            return response.json()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((data) => {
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
    }).then((response) => {
        if (response.ok) {
            return response.json()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((data) => {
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
    }).then((response) => {
        if (response.ok) {
            return response.json()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((data) => {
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
    }).then((response) => {
        if (response.ok) {
            return response.json()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((data) => {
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
    }).then((response) => {
        if (response.ok) {
            return response.json()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((data) => {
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
function ShowAuthorsList() {
    const url = `?handler=AuthorsPartial&authorPattern=${authorPattern.value}`
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
            "RequestVerificationToken": token
        },
        body: assignedAuthorsInput.value
    }).then((response) => {
        if (response.ok) {
            return response.text()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((html) => {
        document.getElementById('AuthorsPlaceholder').innerHTML = html
        const authorsList = document.getElementById('SelectedAuthorId') as HTMLSelectElement
        authorsList.addEventListener('change', () => AssignAuthor(parseInt(authorsList.value)))
        authorsList.focus()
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
    }).then((response) => {
        if (response.ok) {
            return response.text()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((html) => {
        document.getElementById('assignedAuthors_placeholder').innerHTML = html
        AddAssignedAuthorListeners()
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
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
    }).then((response) => {
        if (response.ok) {
            return response.text()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((html) => {
        document.getElementById('ListsPlaceholder').innerHTML = html
        const listsList = document.getElementById('SelectedListId') as HTMLSelectElement
        listsList.addEventListener('change', () => AssignList(parseInt(listsList.value)))
        listsList.addEventListener('focus', filterLists)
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
    }).then((response) => {
        if (response.ok) {
            return response.text()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((html) => {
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

let AssignedListsSortCol = 'Name';
let AssignedListsSortDir = 'Asc';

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

function ShowGenresList() {
    const url = '?handler=GenresPartial'
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
            "RequestVerificationToken": token
        },
        body: assignedGenresInput.value
    }).then((response) => {
        if (response.ok) {
            return response.text()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((html) => {
        document.getElementById('GenresPlaceholder').innerHTML = html
        const genresList = document.getElementById('SelectedGenreId') as HTMLSelectElement
        genresList.addEventListener('change', () => AssignGenre(parseInt(genresList.value)))
        genresList.addEventListener('focus', filterGenres)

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
    }).then((response) => {
        if (response.ok) {
            return response.text()
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((html) => {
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
