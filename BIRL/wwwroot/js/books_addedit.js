import { broadcastChannel, dataItems, dataActions } from "./globals.js";
const bcDataChanged = new BroadcastChannel(broadcastChannel);

const isbn = document.getElementById('Book_Isbn')
const btnSearchISBN = document.getElementById('btnSearchISBN')
const authorPattern = document.getElementById('AuthorPattern')
const btnSearchAuthors = document.getElementById('btnSearchAuthors')
const listPattern = document.getElementById('filterlists')
const genrePattern = document.getElementById('filtergenres')
const token = document.querySelector('[name="__RequestVerificationToken"]').value;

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
    const assignedLists = document.getElementById('tblBookList').tBodies[0]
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

    const bookTitle = document.getElementById('Book_Title')

    if (bookTitle.value.trim() == '') {
        bookTitle.value = 'Searching for Title'
    }
})

//When multiple volumes are returned for an ISBN search, the "Assign Volume" button
//is initially disabled, as no volume is yet selected.
//Enable it when one of the volumes is selected with the radio button on its left.
document.querySelectorAll("input[type='radio']").forEach(btn => {
    btn.addEventListener("click", () => {
        document.getElementById('assignVolume').disabled = false
    })
})

function AssignAuthor(DataOwner) {
    const assignedAuthorsInput = document.getElementById('jsonAssignedAuthors')
    let theId = document.getElementById('SelectedAuthorId').value;

    try {
        fetch(`/api/books/addauthor/${theId}/${DataOwner}`, {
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
            bcDataChanged.postMessage({ item: dataItems.BooksAuthorsLink, action: dataActions.Added, id: theId, owner: `${DataOwner}` });
        });
    }
    catch (error) {
        console.error(error.message)
    }
}

function UnassignAuthor(id, DataOwner) {
    const assignedAuthorsInput = document.getElementById('jsonAssignedAuthors')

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

function RefreshAuthors(action) {
    const assignedAuthorsInput = document.getElementById('jsonAssignedAuthors')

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

function AssignList(DataOwner) {
    const assignedListsInput = document.getElementById('jsonAssignedLists')
    let theId = document.getElementById('SelectedListId').value;

    fetch(`/api/books/addlist/${theId}/${DataOwner}`, {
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
        bcDataChanged.postMessage({ item: dataItems.BooksListsLink, action: dataActions.Added, id: theId, owner: `${DataOwner}` });
    });
}

function UnassignList(id, DataOwner) {
    const assignedListsInput = document.getElementById('jsonAssignedLists')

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

function RankChanged(value, listid, DataOwner) {
    const assignedListsInput = document.getElementById('jsonAssignedLists')
    let rank = parseInt(value, 10)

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

function RefreshLists(action) {
    const assignedListsInput = document.getElementById('jsonAssignedLists')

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

function AssignGenre(DataOwner) {
    const assignedGenresInput = document.getElementById('jsonAssignedGenres')
    let theId = document.getElementById('SelectedGenreId').value;

    fetch(`/api/books/addgenre/${theId}/${DataOwner}`, {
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
        bcDataChanged.postMessage({ item: dataItems.BooksGenresLink, action: dataActions.Added, id: theId, owner: `${DataOwner}` });
    });
}

function UnassignGenre(id, DataOwner) {
    const assignedGenresInput = document.getElementById('jsonAssignedGenres')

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

function RefreshGenres(action) {
    const assignedGenresInput = document.getElementById('jsonAssignedGenres')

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

btnSearchAuthors.addEventListener('click', ShowAuthorsList )
function ShowAuthorsList() {
    let pattern = document.getElementById('AuthorPattern').value;
    const assignedAuthorsInput = document.getElementById('jsonAssignedAuthors')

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
    const assignedAuthorsInput = document.getElementById('jsonAssignedAuthors')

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
    const assignedListsInput = document.getElementById('jsonAssignedLists')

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

function ShowAssignedLists(SortCol, SortDir) {
    const assignedListsInput = document.getElementById('jsonAssignedLists')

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
        let focusEl = document.querySelector('input[data-focus]')
        if (focusEl != null) {
            focusEl.scrollIntoView(true)
            focusEl.focus()
        }

        ActivateTooltips()
    });
}

let AssignedListsSortCol = 'Name';
let AssignedListsSortDir = 'Asc';

function SortAssignedLists(Col) {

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
    const assignedGenresInput = document.getElementById('jsonAssignedGenres')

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
    const assignedGenresInput = document.getElementById('jsonAssignedGenres')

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
