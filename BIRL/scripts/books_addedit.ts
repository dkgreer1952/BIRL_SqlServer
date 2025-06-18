import { broadcastChannel, dataItems, dataActions, BIRLMessage } from "./globals.js";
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

const isbn = document.getElementById('Book_Isbn') as HTMLInputElement
const btnSearchISBN = document.getElementById('btnSearchISBN') as HTMLButtonElement
const authorPattern = document.getElementById('AuthorPattern') as HTMLInputElement
const btnSearchAuthors = document.getElementById('btnSearchAuthors') as HTMLButtonElement
const listPattern = document.getElementById('filterlists') as HTMLInputElement
const genrePattern = document.getElementById('filtergenres') as HTMLInputElement
const token = (document.querySelector('[name="__RequestVerificationToken"]') as HTMLInputElement).value
const assignVolBtn = document.getElementById('assignVolume') as HTMLButtonElement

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

    const cancelBtns = document.querySelectorAll(`button.btn-cancel`) as NodeListOf<HTMLButtonElement>
    cancelBtns.forEach(btn => {
        btn.addEventListener('click', Cancel)
    })

    window.addEventListener("beforeunload", BeforeWeGo);

});

function AddAssignedAuthorListeners() {
    const authorBtns = document.querySelectorAll(`button[data-authorid]`) as NodeListOf<HTMLButtonElement>
    authorBtns.forEach(btn => {
        btn.addEventListener('click', () => UnassignAuthor(parseInt(btn.dataset.authorid), btn.dataset.owner))
    })
}

function AddAssignedListListeners() {
    const listBtns = document.querySelectorAll(`button[data-listid]`) as NodeListOf<HTMLButtonElement>
    listBtns.forEach(btn => btn.addEventListener('click', () => UnassignList(parseInt(btn.dataset.listid), btn.dataset.owner)));

    const rankEls = document.querySelectorAll(`[data-ranklist]`) as NodeListOf<HTMLInputElement>
    rankEls.forEach(rankEl => {
        rankEl.addEventListener("change", () => {
            setDirty()
            RankChanged(rankEl.value, parseInt(rankEl.dataset.ranklist), rankEl.dataset.owner)
        })
    })

    const sortName = document.getElementById('listname') as HTMLElement
    const sortDate = document.getElementById('listdate') as HTMLElement
    sortName.addEventListener('click', () => SortAssignedLists('Name'))
    sortDate.addEventListener('click', () => SortAssignedLists('Date'))

}

function AddAssignedGenreListeners() {
    const genreBtns = document.querySelectorAll(`button[data-genreid]`) as NodeListOf<HTMLButtonElement>
    genreBtns.forEach(btn => btn.addEventListener('click', () => UnassignGenre(parseInt(btn.dataset.genreid), btn.dataset.owner)));
}

if (isbn.value.trim() != '') {
    btnSearchISBN.disabled = false
};

authorPattern.addEventListener('keydown', function (e) {
    if (e.key === 'Enter' || e.key === 'Tab') {
        ShowAuthorsList()
        e.preventDefault()
    }
})

listPattern.addEventListener('keydown', function (e) {
    if (e.key === 'Enter') {
        document.getElementById('SelectedListId').focus()
    }
    else if (e.key === 'Tab') {
        document.getElementById('SelectedListId').focus()
        e.preventDefault()
    }
})

genrePattern.addEventListener('keydown', function (e) {
    if (e.key === 'Enter') {
        document.getElementById('SelectedGenreId').focus()
    }
    else if (e.key === 'Tab') {
        document.getElementById('SelectedGenreId').focus()
        e.preventDefault()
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

function AssignAuthor(DataOwner: string) {
    const assignedAuthorsInput = document.getElementById('jsonAssignedAuthors') as HTMLInputElement
    const selectedAuthorEl = document.getElementById('SelectedAuthorId') as HTMLInputElement

    try {
        fetch(`/api/books/addauthor/${selectedAuthorEl.value}/${DataOwner}`, {
            method: 'put',
            headers: {
                "Content-type": "application/json",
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
            bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksAuthorsLink, dataActions.Added, parseInt(selectedAuthorEl.value), DataOwner));
        });
    }
    catch (error) {
        console.error(error.message)
    }
}

function UnassignAuthor(id: number, DataOwner: string) {
    const assignedAuthorsInput = document.getElementById('jsonAssignedAuthors') as HTMLInputElement

    fetch(`/api/books/removeauthor/${id}/${DataOwner}`, {
        method: 'delete',
        headers: {
            "Content-type": "application/json",
        },
        body: assignedAuthorsInput.value
    }).then((response) => {
        return response.json()
    }).then((data) => {
        assignedAuthorsInput.value = data;
        ShowAssignedAuthors();
        ShowAuthorsList();
        setDirty();
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksAuthorsLink, dataActions.Deleted, id, DataOwner));
    });
}

function RefreshAuthors(action: string) {
    const assignedAuthorsInput = document.getElementById('jsonAssignedAuthors') as HTMLInputElement

    fetch('/api/books/refreshauthors', {
        method: 'post',
        headers: {
            "Content-type": "application/json",
        },
        body: assignedAuthorsInput.value
    }).then((response) => {
        return response.json()
    }).then((data) => {
        assignedAuthorsInput.value = data;
        if (action === dataActions.Updated || action === dataActions.Deleted) {
            ShowAssignedAuthors();
        }
        ShowAuthorsList();
    });
}

function AssignList(DataOwner: string) {
    const assignedListsInput = document.getElementById('jsonAssignedLists') as HTMLInputElement
    const selectedListEl = document.getElementById('SelectedListId') as HTMLInputElement

    fetch(`/api/books/addlist/${selectedListEl.value}/${DataOwner}`, {
        method: 'put',
        headers: {
            "Content-type": "application/json",
        },
        body: assignedListsInput.value
    }).then((response) => {
        return response.json()
    }).then((data) => {
        assignedListsInput.value = data;
        ShowAssignedLists();
        ShowListsList();
        setDirty();
        filterListsEl.value = ''
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksListsLink, dataActions.Added, parseInt(selectedListEl.value), DataOwner));
    });
}

function UnassignList(id: number, DataOwner: string) {
    const assignedListsInput = document.getElementById('jsonAssignedLists') as HTMLInputElement

    fetch(`/api/books/removelist/${id}/${DataOwner}`, {
        method: 'delete',
        headers: {
            "Content-type": "application/json",
        },
        body: assignedListsInput.value
    }).then((response) => {
        return response.json()
    }).then((data) => {
        assignedListsInput.value = data;
        ShowAssignedLists();
        ShowListsList();
        setDirty();
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksListsLink, dataActions.Deleted, id, DataOwner));
    });
}

function RankChanged(value: string, listid: number, DataOwner: string) {
    const assignedListsInput = document.getElementById('jsonAssignedLists') as HTMLInputElement
    let rank = parseInt(value)

    if (isNaN(rank)) {
        rank = 0;
    }

    fetch(`/api/books/rankchanged/${listid}/${DataOwner}/${rank}`, {
        method: 'put',
        headers: {
            "Content-type": "application/json",
        },
        body: assignedListsInput.value
    }).then((response) => {
        return response.json()
    }).then((data) => {
        assignedListsInput.value = data;
    });
}

function RefreshLists(action: string) {
    const assignedListsInput = document.getElementById('jsonAssignedLists') as HTMLInputElement

    fetch('/api/books/refreshlists', {
        method: 'post',
        headers: {
            "Content-type": "application/json",
        },
        body: assignedListsInput.value
    }).then((response) => {
        return response.json()
    }).then((data) => {
        assignedListsInput.value = data;
        if (action === dataActions.Updated || action === dataActions.Deleted) {
            ShowAssignedLists();
        }
        ShowListsList()
    });
}

function AssignGenre(DataOwner: string) {
    const assignedGenresInput = document.getElementById('jsonAssignedGenres') as HTMLInputElement
    const selectedGenreEl = document.getElementById('SelectedGenreId') as HTMLInputElement

    fetch(`/api/books/addgenre/${selectedGenreEl.value}/${DataOwner}`, {
        method: 'put',
        headers: {
            "Content-type": "application/json",
        },
        body: assignedGenresInput.value
    }).then((response) => {
        return response.json()
    }).then((data) => {
        assignedGenresInput.value = data;
        ShowAssignedGenres();
        ShowGenresList();
        setDirty();
        filterGenresEl.value = '';
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksGenresLink, dataActions.Added, parseInt(selectedGenreEl.value), DataOwner));
    });
}

function UnassignGenre(id: number, DataOwner: string) {
    const assignedGenresInput = document.getElementById('jsonAssignedGenres') as HTMLInputElement

    fetch(`/api/books/removegenre/${id}/${DataOwner}`, {
        method: 'delete',
        headers: {
            "Content-type": "application/json",
        },
        body: assignedGenresInput.value
    }).then((response) => {
        return response.json()
    }).then((data) => {
        assignedGenresInput.value = data;
        ShowAssignedGenres();
        ShowGenresList();
        setDirty();
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksGenresLink, dataActions.Deleted, id, DataOwner));
    });
}

function RefreshGenres(action: string) {
    const assignedGenresInput = document.getElementById('jsonAssignedGenres') as HTMLInputElement

    fetch('/api/books/refreshgenres', {
        method: 'post',
        headers: {
            "Content-type": "application/json",
        },
        body: assignedGenresInput.value
    }).then((response) => {
        return response.json()
    }).then((data) => {
        assignedGenresInput.value = data;
        if (action === dataActions.Updated || action === dataActions.Deleted) {
            ShowAssignedGenres();
        }
        ShowGenresList();
    });
}
function ShowAuthorsList() {
    const assignedAuthorsInput = document.getElementById('jsonAssignedAuthors') as HTMLInputElement

    fetch(`?handler=AuthorsPartial&authorPattern=${authorPattern.value}`, {
        method: 'post',
        headers: {
            "Content-type": "application/json",
            "RequestVerificationToken": token
        },
        body: assignedAuthorsInput.value
    }).then((response) => {
        return response.text()
    }).then((html) => {
        document.getElementById('AuthorsPlaceholder').innerHTML = html
        const authorsList = document.getElementById('SelectedAuthorId') as HTMLSelectElement
        authorsList.addEventListener('change', () => AssignAuthor(authorsList.dataset.owner))
        authorsList.focus()
    });
}

function ShowAssignedAuthors() {
    const assignedAuthorsInput = document.getElementById('jsonAssignedAuthors') as HTMLInputElement

    fetch('?handler=AssignedAuthorsPartial', {
        method: 'post',
        headers: {
            "Content-type": "application/json",
            "RequestVerificationToken": token
        },
        body: assignedAuthorsInput.value
    }).then((response) => {
        return response.text()
    }).then((html) => {
        document.getElementById('assignedAuthors_placeholder').innerHTML = html
        AddAssignedAuthorListeners()
    });
}

function ShowListsList() {
    const assignedListsInput = document.getElementById('jsonAssignedLists') as HTMLInputElement

    fetch('?handler=ListsPartial', {
        method: 'post',
        headers: {
            "Content-type": "application/json",
            "RequestVerificationToken": token
        },
        body: assignedListsInput.value
    }).then((response) => {
        return response.text()
    }).then((html) => {
        document.getElementById('ListsPlaceholder').innerHTML = html
        const listsList = document.getElementById('SelectedListId');
        listsList.addEventListener('change', () => AssignList(listsList.dataset.owner))
        listsList.addEventListener('focus', filterLists)
    });
}

function ShowAssignedLists(SortCol?: string, SortDir?: string) {
    const assignedListsInput = document.getElementById('jsonAssignedLists') as HTMLInputElement

    fetch(`?handler=AssignedListsPartial&SortCol=${SortCol}&SortDir=${SortDir}`, {
        method: 'post',
        headers: {
            "Content-type": "application/json",
            "RequestVerificationToken": token
        },
        body: assignedListsInput.value
    }).then((response) => {
        return response.text()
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
    const assignedGenresInput = document.getElementById('jsonAssignedGenres') as HTMLInputElement

    fetch('?handler=GenresPartial', {
        method: 'post',
        headers: {
            "Content-type": "application/json",
            "RequestVerificationToken": token
        },
        body: assignedGenresInput.value
    }).then((response) => {
        return response.text()
    }).then((html) => {
        document.getElementById('GenresPlaceholder').innerHTML = html
        const genresList = document.getElementById('SelectedGenreId');
        genresList.addEventListener('change', () => AssignGenre(genresList.dataset.owner))
        genresList.addEventListener('focus', filterGenres)

    });
}

function ShowAssignedGenres() {
    const assignedGenresInput = document.getElementById('jsonAssignedGenres') as HTMLInputElement

    fetch('?handler=AssignedGenresPartial', {
        method: 'post',
        headers: {
            "Content-type": "application/json",
            "RequestVerificationToken": token
        },
        body: assignedGenresInput.value
    }).then((response) => {
        return response.text()
    }).then((html) => {
        document.getElementById('assignedGenres_placeholder').innerHTML = html
        AddAssignedGenreListeners()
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
