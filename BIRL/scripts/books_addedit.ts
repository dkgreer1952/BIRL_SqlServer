import { broadcastChannel, configChannel, dataItems, configItems, dataActions, BIRLMessage, ConfigMessage, getElementById, rejectPromise, parseBool, encodeTitle, getFullName } from 'globals';

let SearchWindow: Window;

//Manually synchronize with Author class in Books.BaseBooksPageModel.cs
class Author {
    id: number
    name: string
    ownerId: string
}

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    ownerId = getElementById<HTMLInputElement>('Book_OwnerId').value,
    bookTitle = getElementById<HTMLInputElement>('Book_Title'),
    isbn = getElementById<HTMLInputElement>('Book_Isbn'),
    btnSearchISBN = getElementById<HTMLButtonElement>('btnSearchISBN'),
    authorPattern = getElementById<HTMLInputElement>('AuthorPattern'),
    btnSearchAuthors = getElementById<HTMLButtonElement>('btnSearchAuthors'),
    listPattern = getElementById<HTMLInputElement>('filterlists'),
    genrePattern = getElementById<HTMLInputElement>('filtergenres'),
    token = document.querySelector<HTMLInputElement>('[name="__RequestVerificationToken"]').value,
    assignVolBtn = getElementById<HTMLButtonElement>('assignVolume'),

    authorsPlaceholder = getElementById<HTMLSpanElement>('AuthorsPlaceholder'),
    listsPlaceholder = getElementById<HTMLSpanElement>('ListsPlaceholder'),
    genresPlaceholder = getElementById<HTMLSpanElement>('GenresPlaceholder'),
    assignedAuthorsInput = getElementById<HTMLInputElement>('jsonAssignedAuthors'),
    assignedListsInput = getElementById<HTMLInputElement>('jsonAssignedLists'),
    assignedGenresInput = getElementById<HTMLInputElement>('jsonAssignedGenres'),

    listsContainer = getElementById<HTMLDivElement>('listsContainer'),
    tblLists = getElementById<HTMLTableElement>('tblBookList'),
    tblGenres = getElementById<HTMLTableElement>('tblGenres'),
    tblAuthors = getElementById<HTMLTableElement>('tblAuthors'),

    nameHeader = getElementById<HTMLButtonElement>('listname'),
    dateHeader = getElementById<HTMLButtonElement>('listdate'),

    filterListsEl = getElementById<HTMLInputElement>("filterlists"),
    filterGenresEl = getElementById<HTMLInputElement>("filtergenres"),
    jsontype = 'application/json';

//Listeners

bcDataChanged.onmessage = (messageEvent) => {
    const birlMsg = messageEvent.data as BIRLMessage
    switch (birlMsg.item) {
        case dataItems.Author: RefreshAuthors(birlMsg.action); break;
        case dataItems.Booklist: RefreshLists(birlMsg.action); break;
        case dataItems.Genre: RefreshGenres(birlMsg.action); break;
        default:
    };
}

bcConfigChanged.onmessage = (messageEvent) => {
    const configMsg = messageEvent.data as ConfigMessage;
    switch (configMsg.item) {
        case configItems.BookCover: ShowBookcover(configMsg.checked); break;
        case configItems.Banner: setBanner(); break;
    };
};

function Initialize() {
    ShowBookcover();
    ActivateTooltips();
    setAssignedListsHeight();
    ShowListsList();
    ShowGenresList();
    btnSearchISBN.disabled = (isbn.value.trim() === '');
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
tblLists.tBodies[0].onclick = UnassignListEvt
tblLists.tBodies[0].onchange = ListRankChanged; //Monitor dynamic rank inputs for changes
tblGenres.onclick = UnassignGenreEvt

authorsPlaceholder.onchange = AuthorSelectedEvt
listsPlaceholder.onchange = ListSelectedEvt
genresPlaceholder.onchange = GenreSelectedEvt

listPattern.onblur = filterLists
genrePattern.onblur = filterGenres

nameHeader.onclick = SortEvt
dateHeader.onclick = SortEvt

//Add change listeners for static data input fields, except non-data pattern fields and dynamic rank inputs
const inputEls = document.querySelectorAll<HTMLInputElement>('input:not(#AuthorPattern,#filterlists,#filtergenres,#chkBriefSummary,[data-ranklist]), textarea')
inputEls.forEach(input => input.onchange = () => setDirty())

const submitBtns = document.querySelectorAll<HTMLButtonElement>(`button[type="submit"]:not(#logout,#btnSearchISBN`)
submitBtns.forEach(btn => btn.onclick = notLeaving)

document.querySelector<HTMLButtonElement>(`button.btn-cancel`).onclick = Cancel

getElementById<HTMLButtonElement>('btnGoodReads').onclick = () => {
    let AuthorName: string;
    try {
        let authorArray = JSON.parse(assignedAuthorsInput.value.trim()) as Author[]
        if (authorArray.length > 0) {
            AuthorName = authorArray[0].name
        }
    }
    catch (e) { }

    BookSearch(bookTitle.value, AuthorName)
}

function SortEvt() {
    SortAssignedLists(this.textContent)
}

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
}

btnSearchISBN.onclick = () => {
    // If no Title has yet been entered,
    // put a placeholder in the Title field to appease the Title Required client-side validation.
    // The search should return the proper Title and replace the placeholder.

    notLeaving()

    if (bookTitle.value.trim() === '') {
        bookTitle.value = 'Searching for Title'
    }
}

//When multiple volumes are returned for an ISBN search, the "Assign Volume" button
//is initially disabled, as no volume is yet selected.
//Enable it when one of the volumes is selected with the radio button on its left.
const radios = document.querySelectorAll<HTMLInputElement>("input[type='radio']")
radios.forEach(radio => radio.onclick = () => { assignVolBtn.disabled = false })

btnSearchAuthors.onclick = () => ShowAuthorsList()

//end listeners

//Called at page load, and whenever a list is added or removed
function setAssignedListsHeight() {
    if (tblLists.tBodies[0].rows.length > 0) {
        const rowHeight = tblLists.tBodies[0].rows[0].getBoundingClientRect().height;
        const headerHeight = tblLists.tHead.getBoundingClientRect().height + 5; //+5 for padding on bottom row
        const maxRows = 8; //Adjust this to suit
        let containerHeight: number;

        if (tblLists.tBodies[0].rows.length > maxRows) {
            containerHeight = (maxRows * rowHeight) + headerHeight;
            listsContainer.style.height = `${containerHeight}px`;
            listsContainer.style.resize = 'vertical'
        }
        else { //Grow or shrink container within bounds of maxRows
            containerHeight = (tblLists.tBodies[0].rows.length * rowHeight) + headerHeight;
            listsContainer.style.height = `${containerHeight}px`;
            listsContainer.style.resize = 'none'
        }
    }
}

function AuthorSelectedEvt(evt) {
    AssignAuthor(+evt.target.value)
}
function AssignAuthor(AuthorId: number) {
    const url = `/api/books/addauthor/${AuthorId}/${ownerId}`
    fetch(url, {
        method: 'put',
        headers: {
            "Content-type": jsontype,
        },
        body: assignedAuthorsInput.value
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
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
        UnassignAuthor(+btnRemove.dataset.authorid)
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
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
    ).then((data) => {
        assignedAuthorsInput.value = data;
        ShowAssignedAuthors();
        ShowAuthorsList(false);
        setDirty();
        authorPattern.value = ''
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
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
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
    AssignList(+evt.target.value)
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
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
    ).then((data) => {
        assignedListsInput.value = data;
        ShowAssignedLists().then(() => setAssignedListsHeight())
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
        UnassignList(+btn.dataset.listid)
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
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
    ).then((data) => {
        assignedListsInput.value = data;
        ShowAssignedLists().then(() => setAssignedListsHeight())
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
        RankChanged(parseInt(rankEl.value), +rankEl.dataset.ranklist)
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
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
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
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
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
    AssignGenre(+evt.target.value)
}
function AssignGenre(GenreId: number) {
    const url = `/api/books/addgenre/${GenreId}/${ownerId}`
    fetch(url, {
        method: 'put',
        headers: {
            "Content-type": jsontype,
        },
        body: assignedGenresInput.value
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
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
        UnassignGenre(+btnRemove.dataset.genreid)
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
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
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
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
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
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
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
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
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
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
    ).then((html) => {
        listsPlaceholder.innerHTML = html
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

let AssignedListsSortCol: string, AssignedListsSortDir: string;
function ShowAssignedLists(SortCol?: string, SortDir?: string) {
    if (SortCol == null && SortDir == null) {
        AssignedListsSortCol = 'Name'; AssignedListsSortDir = 'Asc'; //reset to initial values
    }
    const url = `?handler=AssignedListsPartial&SortCol=${SortCol}&SortDir=${SortDir}`
    return fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
            "RequestVerificationToken": token
        },
        body: assignedListsInput.value
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
    ).then((html) => {
        tblLists.tBodies[0].innerHTML = html
        tblLists.tBodies[0].scrollTo(0, 0)
        nameHeader.classList.remove('up', 'down'); dateHeader.classList.remove('up', 'down'); //Clear sort direction indicators
        const className = SortDir == 'Asc' ? 'up' : 'down';
        if (SortCol == 'Date') {
            dateHeader.classList.add(className); //Append sort direction indicator to Date header
        }
        else if (SortCol == 'Name') {
            nameHeader.classList.add(className); //Append sort direction indicator to Name header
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
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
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
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
    ).then((html) => {
        tblGenres.innerHTML = html
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function ShowBookcover(show?: boolean) {
    const bookCover = getElementById<HTMLDivElement>('bookcoverPlaceholder');
    const previewUrl = getElementById<HTMLInputElement>('Book_PreviewUrl').value;
    const thumbnailUrl = getElementById<HTMLInputElement>('Book_ThumbnailUrl').value;
    if (show == null) {
        show = parseBool(bookCover.dataset.showBookcover);
    }
    bookCover.innerHTML = (show && previewUrl.trim().length > 0) ?
        `<a href="${previewUrl}" target = "_blank" title = "Preview Book" rel = "noreferrer nofollow noopener external" >
                <img style="border-style:outset; width:132px; height:200px;" alt = "Bookcover" src = "${thumbnailUrl}" /></a>`
        : '';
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

function BookSearch(title: string, AuthorName: string) {
    const url = 'https:////www.google.com/search?q='
    const Title = encodeTitle(title);
    const fullName = getFullName(AuthorName);
    const suffix = getElementById<HTMLInputElement>('chkBriefSummary').checked ? ' brief summary' : ' goodreads';

    const query = (fullName.length > 0 ? `${Title} ${fullName}` : Title) + suffix;

    if (SearchWindow == null || SearchWindow.closed) {
        SearchWindow = window.open(url + query);
    }
    else {
        //This block will never be entered when targeting a Google url as Google returns a closed window
        SearchWindow.location = url + query;
        SearchWindow.focus();
    }
    return false;

};
