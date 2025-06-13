import { broadcastChannel, dataItems, dataActions } from "./globals.js";
const bcDataChanged = new BroadcastChannel(broadcastChannel);
export { };

declare global {
    function setDirty(): void
    function notLeaving(): void
    function ActivateTooltips(): void
    function BeforeWeGo(): void

    function AssignAuthor(DataOwner: string): void
    function UnassignAuthor(id: number, DataOwner: string): void
    function AssignList(DataOwner: string): void
    function UnassignList(id: number, DataOwner: string): void
    function RankChanged(value: string, listid: number, DataOwner: string): void
    function AssignGenre(DataOwner: string): void
    function UnassignGenre(id: number, DataOwner: string): void
    function filterLists(): void
    function filterGenres(): void
    function SortAssignedLists(Col: string) : void
}

const isbn = document.getElementById('Book_Isbn') as HTMLInputElement
const btnSearchISBN = document.getElementById('btnSearchISBN') as HTMLButtonElement
const authorPattern = document.getElementById('AuthorPattern') as HTMLInputElement
const btnSearchAuthors = document.getElementById('btnSearchAuthors') as HTMLButtonElement
const listPattern = document.getElementById('filterlists') as HTMLInputElement
const genrePattern = document.getElementById('filtergenres') as HTMLInputElement
const tokenEl = document.querySelector('[name="__RequestVerificationToken"]') as HTMLInputElement
const token = tokenEl.value;
const assignVolBtn = document.getElementById('assignVolume') as HTMLButtonElement

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data
    switch (data.item) {
        case dataItems.Author: RefreshAuthors(data.action); break;
        case dataItems.Booklist: RefreshLists(data.action); break;
        case dataItems.Genre: RefreshGenres(data.action); break;
        default:
    };
}

document.addEventListener("DOMContentLoaded", () => {
    ActivateTooltips()

    if (isbn.value.trim() != '') {
        btnSearchISBN.disabled = false
    };

    authorPattern.addEventListener('keydown', function (e) {
        if (e.key === 'Enter' || e.key === 'Tab') {
            btnSearchAuthors.click()
            return false
        }
    })

    listPattern.addEventListener('keydown', function (e) {
        if (e.key === 'Enter') {
            document.getElementById('SelectedListId').focus()
            return false
        }

    })

    genrePattern.addEventListener('keydown', function (e) {
        if (e.key === 'Enter') {
            document.getElementById('SelectedGenreId').focus()
            return false
        }

    })

    window.addEventListener("beforeunload", BeforeWeGo);

    window.AssignAuthor = AssignAuthor
    window.UnassignAuthor = UnassignAuthor
    window.AssignList = AssignList
    window.UnassignList = UnassignList
    window.AssignGenre = AssignGenre
    window.UnassignGenre = UnassignGenre
    window.filterLists = filterLists
    window.filterGenres = filterGenres
    window.RankChanged = RankChanged
    window.SortAssignedLists = SortAssignedLists

    setAssignedListsHeight()

    ShowListsList()
    ShowGenresList()
});

function setAssignedListsHeight() {
    const theTable = document.getElementById('tblBookList') as HTMLTableElement
    const assignedLists = theTable.tBodies[0]
    const maxRows = 8
    if (assignedLists.rows.length > maxRows) {
        assignedLists.style.height = `${(maxRows * 2.125)}rem`
        assignedLists.style.resize = 'vertical'
    }
}

isbn.addEventListener("input", () => {
    setDirty()

    btnSearchISBN.disabled = isbn.value.trim() != '' ? false : true
})

btnSearchISBN.addEventListener("click", () => {
    notLeaving()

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
radios.forEach(btn => {
    btn.addEventListener("click", () => {
        assignVolBtn.disabled = false
    })
})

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
            bcDataChanged.postMessage({ item: dataItems.BooksAuthorsLink, action: dataActions.Added, id: selectedAuthorEl.value, owner: `${DataOwner}` });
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
        bcDataChanged.postMessage({ item: dataItems.BooksAuthorsLink, action: dataActions.Deleted, id: id, owner: `${DataOwner}` });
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
        bcDataChanged.postMessage({ item: dataItems.BooksListsLink, action: dataActions.Added, id: selectedListEl.value, owner: `${DataOwner}` });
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
        bcDataChanged.postMessage({ item: dataItems.BooksListsLink, action: dataActions.Deleted, id: id, owner: `${DataOwner}` });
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
        bcDataChanged.postMessage({ item: dataItems.BooksGenresLink, action: dataActions.Added, id: selectedGenreEl.value, owner: `${DataOwner}` });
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
        bcDataChanged.postMessage({ item: dataItems.BooksGenresLink, action: dataActions.Deleted, id: id, owner: `${DataOwner}` });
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

btnSearchAuthors.addEventListener('click', ShowAuthorsList)
function ShowAuthorsList() {
    let pattern = (document.getElementById('AuthorPattern') as HTMLInputElement).value;
    const assignedAuthorsInput = document.getElementById('jsonAssignedAuthors') as HTMLInputElement

    fetch(`?handler=AuthorsPartial&authorPattern=${pattern}`, {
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
        document.getElementById('SelectedAuthorId').focus()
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
    });
}

function filterLists() {
    console.log("filterLists")
    var input, filter, select, options, i;
    input = document.getElementById("filterlists");
    filter = input.value.toUpperCase();
    select = document.getElementById("SelectedListId");
    options = select.getElementsByTagName("option");

    for (i = 0; i < options.length; i++) {
        if (options[i].text.toUpperCase().startsWith(filter)) {
            options[i].style.display = "";
        } else {
            options[i].style.display = "none";
        }
    }
}

function filterGenres() {
    var input, filter, select, options, i;
    input = document.getElementById("filtergenres");
    filter = input.value.toUpperCase();
    select = document.getElementById("SelectedGenreId");
    options = select.getElementsByTagName("option");

    for (i = 0; i < options.length; i++) {
        if (options[i].text.toUpperCase().startsWith(filter)) {
            options[i].style.display = "";
        } else {
            options[i].style.display = "none";
        }
    }
}
