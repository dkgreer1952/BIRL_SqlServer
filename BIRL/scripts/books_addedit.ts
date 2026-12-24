import {
    broadcastChannel, configChannel, jsontype, dataItems, configItems, dataActions, BIRLMessage, ConfigMessage, getElementById, rejectPromise,
    getPathFromApiName, ReplaceStrings
} from 'globals';
import { BookSearch, GoodReads } from 'search_lib';

//Manually synchronize with Author class in Books.BaseBooksPageModel.cs
interface Author {
    id: number,
    name: string,
    role: string,
    ownerId: string
}

interface Booklist {
    listid: number,
    listName: string,
}

interface Genre {
    genreId: number,
    genreName: string
}

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    ownerId = getElementById<HTMLInputElement>('Book_OwnerId')!.value,
    bookTitle = getElementById<HTMLInputElement>('Book_Title')!,
    isbn = getElementById<HTMLInputElement>('Book_Isbn')!,
    authorPattern = getElementById<HTMLInputElement>('AuthorPattern')!,
    btnSearchAuthors = getElementById<HTMLButtonElement>('btnSearchAuthors')!,
    listPattern = getElementById<HTMLInputElement>('filterlists')!,
    genrePattern = getElementById<HTMLInputElement>('filtergenres')!,
    token = document.querySelector<HTMLInputElement>('[name="__RequestVerificationToken"]')!.value,
    assignVolBtn = getElementById<HTMLButtonElement>('assignVolume')!,
    isbnSearchBtn = getElementById<HTMLButtonElement>('isbnSearch')!,

    authorsSelect = getElementById<HTMLSelectElement>('SelectedAuthorId')!,
    listsSelect = getElementById<HTMLSelectElement>('SelectedListId')!,
    genresSelect = getElementById<HTMLSelectElement>('SelectedGenreId')!,
    assignedAuthorsInput = getElementById<HTMLInputElement>('jsonAssignedAuthors')!,
    assignedListsInput = getElementById<HTMLInputElement>('jsonAssignedLists')!,
    assignedGenresInput = getElementById<HTMLInputElement>('jsonAssignedGenres')!,

    listsContainer = getElementById<HTMLDivElement>('listsContainer')!,
    tblLists = getElementById<HTMLTableElement>('tblBookList')!,
    tblGenres = getElementById<HTMLTableElement>('tblGenres')!,
    tblAuthors = getElementById<HTMLTableElement>('tblAuthors')!,

    nameHeader = getElementById<HTMLElement>('listname')!,
    dateHeader = getElementById<HTMLElement>('listdate')!,

    filterListsEl = getElementById<HTMLInputElement>("filterlists")!,
    filterGenresEl = getElementById<HTMLInputElement>("filtergenres")!,

    bookCoverModal = GetModal(getElementById<HTMLElement>("editbookcovermodal")!),
    bookLink = getElementById<HTMLInputElement>("booklink")!,
    imageUrl = getElementById<HTMLInputElement>("imageurl")!,
    btnSaveBookCover = getElementById<HTMLElement>("savebookcover")!,

    ThumbnailUrl = getElementById<HTMLInputElement>("Book_ThumbnailUrl")!,
    PreviewUrl = getElementById<HTMLInputElement>("Book_PreviewUrl")!,
    BookCoverBase64 = getElementById<HTMLInputElement>("BookCover_bookCoverBase64")!,
    editBookCover = getElementById<HTMLElement>("editbookcover")!
    ;

let lastFocused: HTMLElement | null = document.querySelector('[autofocus]');

//Listeners

bcDataChanged.onmessage = (messageEvent) => {
    const birlMsg = messageEvent.data as BIRLMessage
    switch (birlMsg.item) {
        case dataItems.Author: RefreshAssignedAuthors(birlMsg.action!); LoadUnassignedAuthors(); break;
        case dataItems.Booklist: RefreshLists(birlMsg.action!); break;
        case dataItems.Genre: RefreshGenres(birlMsg.action!); break;
        default:
    };
}

bcConfigChanged.onmessage = (messageEvent) => {
    const configMsg = messageEvent.data as ConfigMessage;
    switch (configMsg.item) {
        case configItems.Banner: setBanner(); break;
    };
};

function Initialize() {
    ActivateTooltips();
    setAssignedListsHeight();
    LoadUnassignedLists();
    LoadUnassignedGenres();

    isbnSearchBtn.onclick = () => {
        GoodReads(undefined, undefined, isbn.value.replace(/-/g, ""));
    }

    //Allow the escape key to clear these two inputs instead of closing the modal
    imageUrl.onkeydown = (e) => {
        if (e.key === 'Escape') {
            e.stopPropagation();
        }
    }

    bookLink.onkeydown = (e) => {
        if (e.key === 'Escape') {
            e.stopPropagation();
        }
    }

    editBookCover.onclick = () => {
        bookLink.value = PreviewUrl.value;
        imageUrl.value = ThumbnailUrl.value;
        bookCoverModal.show();
        imageUrl.focus();
    }

    btnSaveBookCover.onclick = () => {
        UpdateBookCover(bookLink.value, imageUrl.value);
        bookCoverModal.hide();
    }

    let inputEls = document.querySelectorAll<HTMLElement>('input:not(#imageurl,#booklink), textarea');
    inputEls.forEach(input => input.addEventListener('focus', () => { lastFocused = input }));

    window.addEventListener('focus', () => { setTimeout(() => { lastFocused?.focus() }, 100) });

    /**
     * Handles keyboard events for the lists table
     * @remarks
     * If Tab is pressed while a rank input if focused, do nothing.
     * If Enter is pressed while a rank input is focused, move focus to the list pattern input.
     */
    tblLists.tBodies[0].addEventListener('keydown', (e) => {
        if (e.key === 'Tab') {
            e.preventDefault();
        }
        else if (e.key === 'Enter') {
            listPattern.focus();
        }
    })

    tblAuthors.onclick = UnassignAuthorEvt;
    tblLists.tBodies[0].onclick = UnassignListEvt;
    tblLists.tBodies[0].onchange = ListRankChanged; //Monitor dynamic rank inputs for changes
    tblGenres.onclick = UnassignGenreEvt;

    authorsSelect.onchange = () => AssignAuthor(+authorsSelect.value);
    listsSelect.onchange = () => AssignList(+listsSelect.value);
    genresSelect.onchange = () => AssignGenre(+genresSelect.value);

    authorPattern.onblur = LoadUnassignedAuthors;
    listPattern.onblur = filterLists;
    genrePattern.onblur = filterGenres;

    nameHeader.onclick = () => SortAssignedLists(nameHeader.textContent);
    dateHeader.onclick = () => SortAssignedLists(dateHeader.textContent);

    //Add change listeners for static data input fields, except non-data pattern fields and dynamic rank inputs
    inputEls = document.querySelectorAll<HTMLInputElement>('input:not(#AuthorPattern,#filterlists,#filtergenres,#chkBriefSummary,#imageurl,#booklink,#NoUpdateModDate,[data-ranklist]), textarea')
    inputEls.forEach(input => input.onchange = () => setDirty())

    const submitBtns = document.querySelectorAll<HTMLButtonElement>(`button[type="submit"]:not(#logout)`)
    submitBtns.forEach(btn => btn.onclick = notLeaving)

    document.querySelector<HTMLButtonElement>(`button.btn-cancel`)!.onclick = Cancel

    getElementById<HTMLButtonElement>('btnGoogle')!.onclick = () => {
        let AuthorName = '';
        try {
            let authorArray = JSON.parse(assignedAuthorsInput.value.trim()) as Author[]
            if (authorArray.length > 0) {
                AuthorName = authorArray[0].name
            }
        }
        catch (e) { }

        BookSearch(bookTitle.value, AuthorName)

        setTimeout(() => {
            lastFocused?.focus();
        }, 500);
    }

    authorPattern.onkeydown = (e) => {
        if (e.key === 'Enter') {
            authorsSelect.focus()
        }
        else if (e.key === 'Tab' && !e.shiftKey) {
            authorsSelect.focus()
            e.preventDefault()
        }
    }

    listPattern.onkeydown = (e) => {
        if (e.key === 'Enter') {
            listsSelect.focus()
        }
    }

    genrePattern.onkeydown = (e) => {
        if (e.key === 'Enter') {
            genresSelect.focus()
        }
    }

    //When multiple volumes are returned for an ISBN search, the "Assign Volume" button
    //is initially disabled, as no volume is yet selected.
    //Enable it when one of the volumes is selected with the radio button on its left.
    const radios = document.querySelectorAll<HTMLInputElement>("input[type='radio']")
    radios.forEach(radio => radio.onclick = () => { assignVolBtn.disabled = false })

    btnSearchAuthors.onclick = LoadUnassignedAuthors;

    //end listeners

    window.addEventListener('beforeunload', BeforeWeGo)
}

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", Initialize)
}
else {
    // `DOMContentLoaded` has already fired
    Initialize()
}

/**
 * Calls server code to obtain a Base64 version of the image at imageUrl
 * @param imageUrl - the url of an image
 * @returns - string containing the Base64 version of the image
 */
async function GetBase64Image(imageUrl: string): Promise<string> {
    try {
        const url = await getPathFromApiName("ImageBase64");
        return fetch(url, {
            method: 'post',
            headers: {
                "Content-type": jsontype,
            },
            body: JSON.stringify({
                imageUrl: imageUrl,
                bookLink: '',
                bookCoverBase64: ''
            })
        }).then(response => response.ok ? response.text() : rejectPromise(response, url))
    }
    catch (error) {
        console.error(error);
        alert(error);
        return '';
    }
}

/**
 * Gets the html for the book cover based on the parameters
 * @param bookLinkUrl - A link to the book details (optional)
 * @param imageBase64 - The base64 version of the cover image
 * @returns html
 */
async function GetBookCoverHTML(bookLinkUrl: string, imageBase64: string) {
    const url = '?handler=BookCoverPartial';
    return fetch(url, {
        method: 'post',
        headers: {
            "Content-type": jsontype,
            "RequestVerificationToken": token
        },
        body: JSON.stringify({
            imageUrl: '',
            bookLink: bookLinkUrl,
            bookCoverBase64: imageBase64
        })
    }).then(response => response.ok ? response.text() : rejectPromise(response, url))
}

/**
 * Downloads a Base64 version of the image at bookImageUrl
 * and creates a bookcover, optionally with a link to bookLinkUrl
 * @param bookLinkUrl - optional url to target if the bookcover is clicked
 * @param bookImageUrl - the url of an image to copy for the bookcover
 */
async function UpdateBookCover(bookLinkUrl: string, bookImageUrl: string) {

    const bookCover = getElementById<HTMLDivElement>('bookcoverPlaceholder')!;

    try {
        const imageBase64 = bookImageUrl ? await GetBase64Image(bookImageUrl) : '';
        bookCover.innerHTML = await GetBookCoverHTML(bookLinkUrl, imageBase64);

        //Save values in the form for later saving to the database
        ThumbnailUrl.value = bookImageUrl;
        PreviewUrl.value = bookLinkUrl;
        BookCoverBase64.value = imageBase64;

        setDirty();
    }
    catch (error) {
        console.error(error)
        alert(error)
    }
}

/**
 * Called at page load, and whenever a list is added or removed
 * to dynamically set the height of the Assigned Lists table
 */
function setAssignedListsHeight() {
    if (tblLists.tBodies[0].rows.length > 0) {
        const rowHeight = tblLists.tBodies[0].rows[0].getBoundingClientRect().height;
        const headerHeight = tblLists.tHead!.getBoundingClientRect().height + 5; //+5 for padding on bottom row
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

/**
 * Called whenever an author is selected from the Unassigned Authors droplist
 * to move it to the Assigned Authors table
 * @param AuthorId - The author id
 */
async function AssignAuthor(AuthorId: number) {
    try {
        const path = await getPathFromApiName("AddAuthor");
        const url = ReplaceStrings(path!, [['{id}', AuthorId.toString()], ['{DataOwner}', ownerId]]);

        assignedAuthorsInput.value = await fetch(url, {
            method: 'put',
            headers: {
                "Content-type": jsontype,
            },
            body: assignedAuthorsInput.value
        }).then((response) => response.ok ? response.text() : rejectPromise(response, url));

        ShowAssignedAuthors();
        ClearUnassignedAuthors();
        setDirty();
        authorPattern.value = ''
    }
    catch (error) {
        console.error(error);
        alert(error);
    }
}

function UnassignAuthorEvt(evt: Event) {
    const target = evt.target as Element | null;
    if (!target) return;
    const btnRemove = target.closest('button[data-authorid]') as HTMLButtonElement
    if (btnRemove != null) {
        UnassignAuthor(+btnRemove.dataset.authorid!);
    }
}

/**
 * Called when a delete button is clicked in the Assigned Authors table
 * to remove an author
 * @param id - The author id
 */
async function UnassignAuthor(id: number) {
    try {
        const path = await getPathFromApiName("RemoveAuthor");
        const url = ReplaceStrings(path, [['{id}', id.toString()], ['{DataOwner}', ownerId]]);

        assignedAuthorsInput.value = await fetch(url, {
            method: 'delete',
            headers: {
                "Content-type": jsontype,
            },
            body: assignedAuthorsInput.value
        }).then((response) => response.ok ? response.text() : rejectPromise(response, url));

        ShowAssignedAuthors();
        ClearUnassignedAuthors();
        setDirty();
        authorPattern.value = ''
    }
    catch (error) {
        console.error(error);
        alert(error);
    }
}

/**
 * Called when an author is updated or deleted to refresh the Assigned Authors
 * @param action - Updated | Deleted
 */
async function RefreshAssignedAuthors(action: string) {
    if (action === dataActions.Updated || action === dataActions.Deleted) {
        try {
            const url = await getPathFromApiName("RefreshAssignedAuthors");

            assignedAuthorsInput.value = await fetch(url!, {
                method: 'post',
                headers: {
                    "Content-type": jsontype,
                },
                body: assignedAuthorsInput.value
            }).then((response) => response.ok ? response.text() : rejectPromise(response, url!));

            ShowAssignedAuthors();
        }
        catch (error) {
            console.error(error)
            alert(error)

        }
    }
}

let focusList = 0;

/**
 * Called when a list is selected from the Unassigned Lists droplist
 * to move it to the Assigned Lists
 * @param ListId
 */
async function AssignList(ListId: number) {
    focusList = ListId

    try {
        const path = await getPathFromApiName("AddList");
        const url = ReplaceStrings(path, [['{id}', ListId.toString()], ['{DataOwner}', ownerId]]);
        assignedListsInput.value = await fetch(url, {
            method: 'put',
            headers: {
                "Content-type": jsontype,
            },
            body: assignedListsInput.value
        }).then((response) => response.ok ? response.text() : rejectPromise(response, url));

        ShowAssignedLists().then(() => setAssignedListsHeight())
        RemoveUnassignedList(ListId);
        setDirty();
        filterListsEl.value = ''
    }
    catch (error) {
        console.error(error)
        alert(error)
    }
}

/**
 * Called when the delete button for an Assigned List is clicked
 * to put it back in the Unassigned Lists droplist
 * @param id -  The list id
 * @param name - The list name
 */
function InsertUnassignedList(id: number, name: string) {

    listsSelect.add(new Option(name, id.toString()));

    const options = Array.from(listsSelect.options);
    options.sort((a, b) => a.text.localeCompare(b.text));

    listsSelect.innerHTML = '';
    const fragment = document.createDocumentFragment();
    options.forEach(option => fragment.appendChild(option));

    listsSelect.appendChild(fragment);
    listsSelect.selectedIndex = 0;
}

function UnassignListEvt(evt: Event) {
    const target = evt.target as Element | null;
    if (!target) return;
    const btn = target.closest(`button[data-listid]`) as HTMLButtonElement
    if (btn != null) {
        UnassignList(+btn.dataset.listid!);
        InsertUnassignedList(+btn.dataset.listid!, btn.dataset.listName!);
    }
}

/**
 * Called when the delete button for an Assigned List is clicked
 * to remove it from the Assigned Lists table
 * @param id
 */
async function UnassignList(id: number) {
    try {
        const path = await getPathFromApiName("RemoveList");
        const url = ReplaceStrings(path, [['{id}', id.toString()], ['{DataOwner}', ownerId]]);
        assignedListsInput.value = await fetch(url, {
            method: 'delete',
            headers: {
                "Content-type": jsontype,
            },
            body: assignedListsInput.value
        }).then((response) => response.ok ? response.text() : rejectPromise(response, url));

        ShowAssignedLists().then(() => setAssignedListsHeight())
        setDirty();
    }
    catch (error) {
        console.error(error)
        alert(error)
    }
}
function ListRankChanged(evt: Event) {
    const rankEl = evt.target as HTMLInputElement | null;
    if (!rankEl) return;
    if (rankEl.reportValidity()) {
        setDirty();
        RankChanged(parseInt(rankEl.value), +rankEl.dataset.ranklist!);
    }
}

/**
 * Called when the rank for an assigned list changes
 * to update the assigned lists json
 * @param rank
 * @param listid
 */
async function RankChanged(rank: number, listid: number) {
    try {
        const path = await getPathFromApiName("RankChanged");
        let url = ReplaceStrings(path, [['{id}', listid.toString()], ['{Ownerid}', ownerId], ['{rank}', '']]);

        if (!isNaN(rank)) {
            url += rank.toString();
        }

        assignedListsInput.value = await fetch(url, {
            method: 'put',
            headers: {
                "Content-type": jsontype,
            },
            body: assignedListsInput.value
        }).then((response) => response.ok ? response.text() : rejectPromise(response, url));
    }
    catch (error) {
        console.error(error)
        alert(error)
    }
}

/**
 * Called when a list is added, updated, or deleted
 * to rebuild the Assigned Lists table and Unassigned Lists droplist
 * @param action - Added | Updated | Deleted
 */
async function RefreshLists(action: string) {
    try {
        const url = await getPathFromApiName("RefreshAssignedLists");

        assignedListsInput.value = await fetch(url, {
            method: 'post',
            headers: {
                "Content-type": jsontype,
            },
            body: assignedListsInput.value
        }).then(response => response.ok ? response.text() : rejectPromise(response, url));

        if (action === dataActions.Updated || action === dataActions.Deleted) {
            ShowAssignedLists();
        }
        LoadUnassignedLists();
    } catch (error) {
        console.error(error)
        alert(error)
    }
}

/**
 * Called when a genre is selected from the droplist
 * to move it to the Assigned Genres table
 * @param GenreId
 */
async function AssignGenre(GenreId: number) {
    try {
        const path = await getPathFromApiName("AddGenre");
        const url = ReplaceStrings(path, [['{id}', GenreId.toString()], ['{DataOwner}', ownerId]]);
        assignedGenresInput.value = await fetch(url, {
            method: 'put',
            headers: {
                "Content-type": jsontype,
            },
            body: assignedGenresInput.value
        }).then((response) => response.ok ? response.text() : rejectPromise(response, url));

        ShowAssignedGenres();
        RemoveUnassignedGenre(GenreId);
        setDirty();
        filterGenresEl.value = '';
    }
    catch (error) {
        console.error(error)
        alert(error)
    }
}

/**
 * Called when the delete button for an Assigned Genre is clicked
 * to put it back in the Unassigned Genres droplist
 * @param id -  The genre id
 * @param name - The genre name
 */
function InsertUnassignedGenre(id: number, name: string) {

    genresSelect.add(new Option(name, id.toString()));

    const options = Array.from(genresSelect.options);
    options.sort((a, b) => a.text.localeCompare(b.text));

    genresSelect.innerHTML = '';
    const fragment = document.createDocumentFragment();
    options.forEach(option => fragment.appendChild(option));

    genresSelect.appendChild(fragment);
    genresSelect.selectedIndex = 0;
}

function UnassignGenreEvt(evt: Event) {
    const target = evt.target as Element | null;
    if (!target) return;
    const btnRemove = target.closest(`button[data-genreid]`) as HTMLButtonElement
    if (btnRemove != null) {
        UnassignGenre(+(btnRemove.dataset.genreid!));
        InsertUnassignedGenre(+(btnRemove.dataset.genreid!), btnRemove.dataset.genreName!)
    }
}

/**
 * Called when the delete button for an assigned genre is clicked
 * to remove it from the Assigned Genres table
 * @param id
 */
async function UnassignGenre(id: number) {
    try {
        const path = await getPathFromApiName("RemoveGenre");
        const url = ReplaceStrings(path, [['{id}', id.toString()], ['{DataOwner}', ownerId]]);
        assignedGenresInput.value = await fetch(url, {
            method: 'delete',
            headers: {
                "Content-type": jsontype,
            },
            body: assignedGenresInput.value
        }).then((response) => response.ok ? response.text() : rejectPromise(response, url));

        ShowAssignedGenres();
        setDirty();
    }
    catch (error) {
        console.error(error)
        alert(error)
    }
}

/**
 * Called when a genre is added, updated, or deleted
 * to rebuild the Assigned Genres table and Unassigned Genres droplist
 * @param action - Added | Updated | Deleted
 */
async function RefreshGenres(action: string) {
    try {
        const url = await getPathFromApiName("RefreshAssignedGenres");

        assignedGenresInput.value = await fetch(url, {
            method: 'post',
            headers: {
                "Content-type": jsontype,
            },
            body: assignedGenresInput.value
        }).then((response) => response.ok ? response.text() : rejectPromise(response, url));

        if (action === dataActions.Updated || action === dataActions.Deleted) {
            ShowAssignedGenres();
        }
        LoadUnassignedGenres();
    } catch (error) {
        console.error(error)
        alert(error)
    }
}

/**
 * Called to fetch an array of unassigned authors
 * that match the author pattern and rebuild the droplist
 */
async function LoadUnassignedAuthors() {
    const fragment = document.createDocumentFragment();

    authorsSelect.innerHTML = ''; //Remove all options

    //Add the default option at the top
    fragment.appendChild(new Option('---', '0'));

    const pattern = encodeURIComponent(authorPattern.value.trim() == '' ? '*' : authorPattern.value.trim());

    try {
        const path = await getPathFromApiName("UnassignedAuthors");
        const url = ReplaceStrings(path, [['{OwnerId}', ownerId], ['{AuthorPattern}', pattern]]);

        const unassignedAuthors: Author[] = await fetch(url, {
            method: 'post',
            headers:
            {
                "Content-type": jsontype,
            },
            body: assignedAuthorsInput.value
        }).then((response) => response.ok ? response.json() : rejectPromise(response, url));

        //Populate options off-DOM to preclude reflow
        unassignedAuthors.forEach(author => {
            fragment.appendChild(new Option(author.name, author.id.toString()));
        })

        authorsSelect.appendChild(fragment); //Add all the options to the DOM at once

        if (pattern.length > 1 && pattern[0] != '*') {
            //Hide the default option if a pattern was entered, so the first matching author is selected by default
            authorsSelect.options[0].style.display = 'none';
        }
    } catch (error) {
        console.error(error)
        alert(error)
    }
}

function ClearUnassignedAuthors() {
    authorsSelect.innerHTML = '';
    authorsSelect.appendChild(new Option('---', '0'));
}

/**
 * Called when a list is selected from the droplist
 * to remove it 
 */
function RemoveUnassignedList(id: number) {
    const options = listsSelect.options;
    const theId = id.toString();

    for (let i = 0; i < options.length; i++) {
        if (options[i].value == theId) {
            listsSelect.remove(i);
            break;
        }
    }
}

/**
 * Called at page initialization and when a list is added, updated, or deleted
 * to rebuild the unassigned lists droplist
 */
async function LoadUnassignedLists() {
    const fragment = document.createDocumentFragment();

    listsSelect.innerHTML = ''; //Remove all options

    //Add the default option at the top
    fragment.appendChild(new Option('---', '0'));

    try {
        const path = await getPathFromApiName("UnassignedLists");
        const url = ReplaceStrings(path, [['{OwnerId}', ownerId]]);
        const ul: Booklist[] = await fetch(url, {
            method: 'post',
            headers:
            {
                "Content-type": jsontype,
            },
            body: assignedListsInput.value
        }).then((response) => response.ok ? response.json() : rejectPromise(response, url));

        //Populate options off-DOM to preclude reflow
        ul.forEach(list => {
            fragment.appendChild(new Option(list.listName, list.listid.toString()))
        })

        listsSelect.appendChild(fragment); //Add all the options to the DOM at once
    }
    catch (error) {
        console.error(error)
        alert(error)
    }
}

/**
 * Called when a genre is selected from the droplist
 * to remove it
 */
function RemoveUnassignedGenre(id: number) {
    const options = genresSelect.options;
    const theId = id.toString();

    for (let i = 0; i < options.length; i++) {
        if (options[i].value == theId) {
            genresSelect.remove(i);
            break;
        }
    }
}

/**
 * Called at page initialization and when a genre is added, updated, or deleted
 * to rebuild the unassigned genres droplist
 */
async function LoadUnassignedGenres() {
    const fragment = document.createDocumentFragment();

    genresSelect.innerHTML = ''; //Remove all options

    //Add the default option at the top
    fragment.appendChild(new Option('---', '0'));

    try {
        const path = await getPathFromApiName("UnassignedGenres");
        const url = ReplaceStrings(path, [['{OwnerId}', ownerId]]);
        const ug: Genre[] = await fetch(url, {
            method: 'post',
            headers:
            {
                "Content-type": jsontype,
            },
            body: assignedGenresInput.value
        }).then((response) => response.ok ? response.json() : rejectPromise(response, url));

        //Populate options off-DOM to preclude reflow
        ug.forEach(genre => {
            fragment.appendChild(new Option(genre.genreName, genre.genreId.toString()));
        })

        genresSelect.appendChild(fragment); //Add all the options to the DOM at once

    }
    catch (error) {
        console.error(error)
        alert(error)
    }
}

/**
 * Redraws the Assigned Authors table
 */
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

let AssignedListsSortCol: string, AssignedListsSortDir: string;

/**
 * Redraws the Assigned Lists table with optional column sorting
 * @param SortCol - name of column to sort by: Name | Date
 * @param SortDir - sort direction: Asc | Desc
 * @returns
 */
async function ShowAssignedLists(SortCol?: string, SortDir?: string) {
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
        listsContainer.scrollTo(0, 0)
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

/**
 * Toggle Assigned Lists sort direction for Col
 * @param Col - Name | Date
 */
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

/**
 * Redraws the Asssigned Genres table
 */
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

/**
 * Filters the Unassigned Lists droplist when the pattern loses focus
 */
function filterLists() {
    const filter = filterListsEl.value.toUpperCase();
    const options = listsSelect.options;

    for (let i = 0; i < options.length; i++) {
        if (options[i].text.toUpperCase().startsWith(filter)) {
            options[i].style.display = "";
        } else {
            options[i].style.display = "none";
        }
    }
}

/**
 * Filters the Unassigned Genres droplist when the pattern loses focus
 */
function filterGenres() {
    const filter = filterGenresEl.value.toUpperCase();
    const options = genresSelect.options;

    for (let i = 0; i < options.length; i++) {
        if (options[i].text.toUpperCase().startsWith(filter)) {
            options[i].style.display = "";
        } else {
            options[i].style.display = "none";
        }
    }
}
