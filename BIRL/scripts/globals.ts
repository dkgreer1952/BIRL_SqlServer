const broadcastChannel = 'DataChanged'
const jsontype = 'application/json'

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
    constructor(item: string, action: string, id?: number, owner?: string) {
        this.item = item;
        this.action = action;
        this.id = id;
        this.owner = owner;
    }
}

function FetchError(url: string, status: number): string {
    return `${url} failed with status code: ${status}`
}

export { broadcastChannel, BIRLMessage, dataItems, dataActions, jsontype, FetchError }
