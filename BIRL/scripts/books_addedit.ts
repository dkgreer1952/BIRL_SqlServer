import { broadcastChannel, dataItems, dataActions, BIRLMessage, Author, FetchError } from "./globals.js";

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

//Listeners

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as BIRLMessage
    switch (data.item) {
        case dataItems.Author: RefreshAuthors(data.action); break;
        case dataItems.Booklist: RefreshLists(data.action); break;
        case dataItems.Genre: RefreshGenres(data.action); break;
        default:
    };
}

function Initialize() {
    ActivateTooltips()

    setAssignedListsHeight()

    ShowListsList()
    ShowGenresList()
}

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", Initialize)
}
else {
    // `DOMContentLoaded` has already fired
    Initialize()
}

window.onbeforeunload = BeforeWeGo;

tblAuthors.onclick = UnassignAuthorEvt
tblLists.onclick = UnassignListEvt
tblLists.onchange = ListRankChanged; //Monitor dynamic rank inputs for changes
tblGenres.onclick = UnassignGenreEvt

authorsPlaceholder.onchange = AuthorSelectedEvt
listsPlaceholder.onchange = ListSelectedEvt
genresPlaceholder.onchange = GenreSelectedEvt

listPattern.onblur = filterLists
genrePattern.onblur = filterGenres

nameHeader.onclick = SortEvt
dateHeader.onclick = SortEvt

//Add change listeners for static data input fields, except non-data pattern fields and dynamic rank inputs
const inputEls = document.querySelectorAll('input:not(#AuthorPattern,#filterlists,#filtergenres,[data-ranklist]), textarea') as NodeListOf<HTMLInputElement>
inputEls.forEach(input => input.onchange = setDirty)

const saveBtn = document.querySelector('button.btn-save') as HTMLButtonElement
const cancelBtn = document.querySelector(`button.btn-cancel`) as HTMLButtonElement
saveBtn.onclick = notLeaving
cancelBtn.onclick = Cancel

document.getElementById('btnGoodReads').onclick = () => {
    let AuthorName: string;
    try {
        let authorArray = JSON.parse(assignedAuthorsInput.value.trim()) as Author[]
        if (authorArray.length > 0) {
            AuthorName = authorArray[0].Name
        }
    }
    catch (e) { }

    GoodReads((document.getElementById('Book_Title') as HTMLInputElement).value, AuthorName)
}

function SortEvt() {
    SortAssignedLists(this.textContent)
}

if (isbn.value.trim() != '') {
    btnSearchISBN.disabled = false
};

authorPattern.onkeydown = function (e) {
    if (e.key === 'Enter') {
        ShowAuthorsList()
    }
    else if (e.key === 'Tab' && !e.shiftKey) {
        ShowAuthorsList()
        e.preventDefault()
    }
}

listPattern.onkeydown = function (e) {
    if (e.key === 'Enter') {
        document.getElementById('SelectedListId').focus()
    }
}

genrePattern.onkeydown = function (e) {
    if (e.key === 'Enter') {
        document.getElementById('SelectedGenreId').focus()
    }
}

isbn.oninput = () => {
    btnSearchISBN.disabled = isbn.value.trim() == ''
    if (!btnSearchISBN.disabled) {
        btnSearchISBN.onclick = notLeaving
    }
}

btnSearchISBN.onclick = () => {
    // If no Title has yet been entered,
    // put a placeholder in the Title field to appease the Title Required client-side validation.
    // The search should return the proper Title and replace the placeholder.

    const bookTitle = document.getElementById('Book_Title') as HTMLInputElement

    if (bookTitle.value.trim() == '') {
        bookTitle.value = 'Searching for Title'
    }
}

//When multiple volumes are returned for an ISBN search, the "Assign Volume" button
//is initially disabled, as no volume is yet selected.
//Enable it when one of the volumes is selected with the radio button on its left.
const radios = document.querySelectorAll("input[type='radio']") as NodeListOf<HTMLInputElement>
radios.forEach(radio => {
    radio.onclick = () => {
        assignVolBtn.disabled = false; assignVolBtn.onclick = notLeaving;
    }
})

btnSearchAuthors.onclick = () => ShowAuthorsList()

//end listeners

//Called at page load, and whenever a list is added or removed
function setAssignedListsHeight(changed?: boolean) {
    if (tblLists.rows.length > 0) {
        const rowHeight = tblLists.rows[0].getBoundingClientRect().height
        const maxRows = 8, minHeight = maxRows * rowHeight + 3  //3px padding on bottom row
        if (tblLists.rows.length > maxRows) {
            if (!changed || tblLists.offsetHeight < minHeight) {
                tblLists.style.height = `${minHeight}px`
            }
            tblLists.style.resize = 'vertical'
        }
        else {
            tblLists.style.height = `${(tblLists.rows.length * rowHeight) + 3}px`
            tblLists.style.resize = 'none'
        }
    }
}

function AuthorSelectedEvt(evt) {
    AssignAuthor(parseInt(evt.target.value))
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
        ShowAuthorsList(false);
        setDirty();
        authorPattern.value = ''
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksAuthorsLink, dataActions.Added, AuthorId, ownerId))
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function UnassignAuthorEvt(evt) {
    const btnRemove = evt.target.closest(`button[data-authorid]`) as HTMLButtonElement
    if (btnRemove != null) {
        UnassignAuthor(parseInt(btnRemove.dataset.authorid))
    }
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
        ShowAuthorsList(false);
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

let focusList = 0;
function ListSelectedEvt(evt) {
    AssignList(parseInt(evt.target.value))
}
function AssignList(ListId: number) {
    focusList = ListId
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
        ShowAssignedLists().then(() => setAssignedListsHeight(true))
        ShowListsList();
        setDirty();
        filterListsEl.value = ''
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksListsLink, dataActions.Added, ListId, ownerId))
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function UnassignListEvt(evt) {
    const btn = evt.target.closest(`button[data-listid]`) as HTMLButtonElement
    if (btn != null) {
        UnassignList(parseInt(btn.dataset.listid))
    }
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
        ShowAssignedLists().then(() => setAssignedListsHeight(true))
        ShowListsList();
        setDirty();
        bcDataChanged.postMessage(new BIRLMessage(dataItems.BooksListsLink, dataActions.Deleted, id, ownerId))
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function ListRankChanged(evt) {
    const rankEl = evt.target as HTMLInputElement
    if (rankEl.reportValidity()) {
        setDirty()
        RankChanged(parseInt(rankEl.value), parseInt(rankEl.dataset.ranklist))
    }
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

function GenreSelectedEvt(evt) {
    AssignGenre(parseInt(evt.target.value))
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

function UnassignGenreEvt(evt) {
    const btnRemove = evt.target.closest(`button[data-genreid]`) as HTMLButtonElement
    if (btnRemove != null) {
        UnassignGenre(parseInt(btnRemove.dataset.genreid))
    }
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

function ShowAuthorsList(showList?: boolean) {
    let url: string
    url = showList == false ? '?handler=AuthorsPartial&clearList=true' : `?handler=AuthorsPartial&authorPattern=${authorPattern.value}`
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

let AssignedListsSortCol: string, AssignedListsSortDir: string;
async function ShowAssignedLists(SortCol?: string, SortDir?: string) {
    if (SortCol == null && SortDir == null) {
        AssignedListsSortCol = 'Name'; AssignedListsSortDir = 'Asc'; //reset to initial values
    }
    const url = `?handler=AssignedListsPartial&SortCol=${SortCol}&SortDir=${SortDir}`
    await fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
            "RequestVerificationToken": token
        },
        body: assignedListsInput.value
    }).then((response) => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
    ).then((html) => {
        tblLists.innerHTML = html
        tblLists.scrollTo(0, 0)
        nameHeader.className = null; dateHeader.className = null; //Clear sort direction indicators
        const className = SortDir == 'Asc' ? 'up' : 'down';
        if (SortCol == 'Date') {
            dateHeader.className = className; //Append sort direction indicator to Date header
        }
        else if (SortCol == 'Name') {
            nameHeader.className = className; //Append sort direction indicator to Name header
        }
        if (focusList > 0) {
            const el = document.querySelector(`input[data-ranklist="${focusList}"]`) as HTMLInputElement
            if (el != null) {
                el.focus()
                focusList = 0
            }
        }
        ActivateTooltips()
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function SortAssignedLists(Col: string) {
    if (AssignedListsSortCol == Col) {
        AssignedListsSortDir = AssignedListsSortDir == 'Asc' ? 'Desc' : 'Asc' //Toggle sort direction indicator
    }
    else {
        AssignedListsSortCol = Col
        AssignedListsSortDir = Col == 'Name' ? 'Asc' : 'Desc' //Set initial sort direction to Asc for Name, Desc for Date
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
