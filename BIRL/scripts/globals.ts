const broadcastChannel = 'DataChanged'
const configChannel = 'ConfigChanged'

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
    function WikiName(AuthorName: string): void
    function GoodReads(title: string, AuthorName: string): void
    function BookSearch(title: string, AuthorName: string): void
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
    });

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

//Manually synchronize with the ColumnCounts class in Books.Index.cshtml.cs
class ColumnCounts {
    showColumnCounts: boolean
    numHardcover: number
    numPaperback: number
    numKindle: number
    numNook: number
    numAcquired: number
    numRead: number
    constructor(showColumnCounts: boolean, numHardcover: number, numPaperback: number, numKindle: number, numNook: number, numAcquired: number, numRead: number) {
        this.showColumnCounts = showColumnCounts;
        this.numHardcover = numHardcover;
        this.numPaperback = numPaperback;
        this.numKindle = numKindle;
        this.numNook = numNook;
        this.numAcquired = numAcquired;
        this.numRead = numRead;
    }
}

//Manually synchronize with Author class in Books.BaseBooksPageModel.cs
class Author {
    id: number
    name: string
    ownerId: string

    constructor(id: number, name: string, ownerId: string) {
        this.id = id;
        this.name = name;
        this.ownerId = ownerId;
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

export { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, ColumnCounts, Author, dataItems, configItems, dataActions, getElementById, rejectPromise, setCookie, parseBool }
