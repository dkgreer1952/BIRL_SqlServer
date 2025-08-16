const broadcastChannel = 'DataChanged'

//These are in site.js
declare global {
    function setDirty(): void
    function notLeaving(): void
    function Cancel(): void
    function setBanner(): void
    function BeforeWeGo(): void
    function GetToast(element: any): any
    function GetTooltip(element: any): any
    function ActivateTooltips(): void
    function WikiName(AuthorName: string): void
    function GoodReads(title: string, AuthorName: string): void
    function displayBusyIndicator(): void
}

//Manually synchronize dataItems with DataItems in BasePageModel.cs
const dataItems = Object.freeze({
    DataOwner: "DataOwner",
    Book: "Book",
    Author: "Author",
    Booklist: "Booklist",
    Genre: "Genre",
    Configuration: "Configuration",
    FilterGroup: "FilterGroup",
    BooksAuthorsLink: "BooksAuthorsLink",
    BooksListsLink: "BooksListsLink",
    BooksGenresLink: "BooksGenresLink",
    BookAttribute: "data-updatebooks"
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

//Manually synchronize with Author class in BaseBooksPageModel.cs
class Author {
    Id: number
    Name: string
    OwnerId: string

    constructor(Id: number, Name: string, OwnerId: string) {
        this.Id = Id;
        this.Name = Name;
        this.OwnerId = OwnerId;
    }
}

function FetchError(url: string, status: number): string {
    return `${url} failed with status code: ${status}`
}
function getElementById<T extends HTMLElement>(id: string): T | null {
    return document.getElementById(id) as T | null;
}

export { broadcastChannel, BIRLMessage, Author, dataItems, dataActions, getElementById, FetchError }
