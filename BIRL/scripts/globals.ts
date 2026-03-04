//Manual versioning is necessary due to framework limitations
//v1.4: When changes are made to this file, update the version here and in _Layout in the importmap
const broadcastChannel = 'DataChanged'
const configChannel = 'ConfigChanged'

let SearchWindow: Window

//These are in site.js
declare global {
    function setDirty(dirty?: boolean): void
    function isDirty(): boolean
    function notLeaving(): void
    function Cancel(): void
    function setBanner(): void
    function BeforeWeGo(): void
    function GetToast(element: any): any
    function GetTooltip(element: any, create?: boolean): any
    function GetCollapse(element: HTMLElement): any
    function GetModal(element: HTMLElement): any
    function ActivateTooltips(): void
    function ActivatePopovers(): void
    function displayBusyIndicator(): void
    function getCookie(cname: string): string
}

//Manually synchronize dataItems with DataItems in BasePageModel.cs
const
    dataItems = Object.freeze({
        DataOwner: "DataOwner",
        Book: "Book",
        Author: "Author",
        Booklist: "Booklist",
        ListQty: "ListQty",
        Genre: "Genre",
        FilterGroup: "FilterGroup",
        BooksAuthorsLink: "BooksAuthorsLink",
        BooksListsLink: "BooksListsLink",
        BooksGenresLink: "BooksGenresLink",
        BookAttribute: "data-updatebooks"
    }),

    configItems = Object.freeze({
        MaxAuthors: "MaxAuthors",
        MaxBooks: "MaxBooks",
        QueryPopup: "QueryPopup",
        DescPopup: "DescPopup",
        BookCover: "BookCover",
        Banner: "Banner",
        ShowColumnCounts: "ShowColumnCounts",
        ShowFilterGroup: "ShowFilterGroup",
        Sorting: "Sorting",
        Filters: "Filters"
    }),

    //Manually synchronize dataActions with DataActions in BasePageModel.cs
    dataActions = Object.freeze({
        Added: 'Added',
        Updated: 'Updated',
        Deleted: 'Deleted'
    }),

    SortType = Object.freeze({
        Generic: "Generic",
        Alpha: "Alpha",
        Numeric: "Numeric"
    })
    ;

class BIRLMessage {

    item: string
    action: string
    id: number
    owner: string
    constructor(item: string, action?: string, id?: number, owner?: string) {
        this.item = item;
        this.action = action;
        this.id = id;
        this.owner = owner;
    }
}

class ConfigMessage {
    item: string
    checked: boolean
    value: string
    owner: string

    constructor(item: string, checked?: boolean, value?: string, owner?: string) {
        this.item = item;
        this.checked = checked;
        this.value = value;
        this.owner = owner;
    }
}
function rejectPromise(response: Response, url: string) {
    // check if there was JSON
    const contentType = response.headers.get('Content-Type')
    if (contentType && contentType.includes('application/json')) {
        // return a rejected Promise that includes the JSON
        return response.json().then((json) => Promise.reject(json))
    }
    // no JSON, return standard error
    return Promise.reject(`${url} failed with status code: ${response.status}`)
}

function getElementById<T extends HTMLElement>(id: string): T | null {
    return document.getElementById(id) as T | null;
}

function setCookie(name: string, val: string, expMins: number) {
    let cookieExp = new Date(); //current date/time
    cookieExp.setTime(cookieExp.getTime() + expMins * 60000); //ms
    document.cookie = `${name}=${val};expires=${cookieExp.toUTCString()};path=/`
}

function parseBool(val: string): boolean {
    return val?.trim().toLowerCase() === 'true';
}

function IndicatorClass(colType: string, sortDir: string) {
    let iClass: string;

    switch (colType) {
        case SortType.Numeric:
            iClass = sortDir == 'asc' ? 'up-numeric' : 'down-numeric'; break;
        case SortType.Alpha:
            iClass = sortDir == 'asc' ? 'up-alpha' : 'down-alpha'; break;
        default:
            iClass = sortDir == 'asc' ? 'up' : 'down'; break;
    }

    return iClass;
}

function sortTable(btn: HTMLButtonElement) {
    //Sort the table by column
    const url = new URL(window.location.href);
    const btnCol = btn.dataset.colName;
    let sortCol = url.searchParams.get('sortCol');
    let sortDir = url.searchParams.get('sortDir');

    if (!sortCol || btnCol != sortCol) {
        //No previous sort, or different sort column clicked.  Initialize to clicked button defaults
        sortCol = btnCol;
        sortDir = btn.dataset.sortDir;
    }
    else {
        //Previous sort of same column.  Flip direction
        sortDir = sortDir == 'asc' ? 'desc' : 'asc';
    }

    url.searchParams.set('sortCol', sortCol);
    url.searchParams.set('sortDir', sortDir);

    location.replace(url);

}

function WikiName(AuthorName: string) {
    const url = 'https:////en.wikipedia.org/wiki/';
    let lastName, firstName, fullName;

    //Do the work of converting the name to Wiki - speak(first_last)

    if (AuthorName.length > 0) {

        let comma = AuthorName.indexOf(',')

        if (comma != -1) {
            lastName = AuthorName.substring(0, comma)
            firstName = AuthorName.substring(comma + 2)
            fullName = firstName + `_` + lastName
        }
        else {
            fullName = AuthorName
        }

        //Reuse an existing window on Wiki if open
        if (SearchWindow == null || SearchWindow.closed) {
            SearchWindow = window.open(url + encodeURIComponent(fullName))
        }
        else {
            SearchWindow.location = url + encodeURIComponent(fullName)
            SearchWindow.focus()
        }
    }
};

function getFullName(authorName: string) {
    let fullName = '';
    if (authorName != null && authorName.length > 0) {
        let arName = authorName.split(',');
        fullName = arName.length > 1 ? `${arName[1].trim()} ${arName[0].trim()}` : arName[0];
    }

    return fullName.replace(/\s+/g, "+");
}

function encodeTitle(title: string) {
    return encodeURIComponent(title.replace(/\s+|(\r?\n)+/g, " ")).replace(/(%20)+/g, "+");
}

function GoodReads(title: string, AuthorName: string) {
    const url = 'https:////www.goodreads.com/search?utf8=%E2%9C%93&query=';
    const Title = encodeTitle(title);
    const fullName = getFullName(AuthorName);

    const query = fullName.length > 0 ? `${Title}%2F${fullName}` : Title;

    if (SearchWindow == null || SearchWindow.closed) {
        SearchWindow = window.open(url + query);
    }
    else {
        SearchWindow.location = url + query;
        SearchWindow.focus();
    }
};

export { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, rejectPromise, setCookie, parseBool, IndicatorClass, sortTable, WikiName, GoodReads, encodeTitle, getFullName }
