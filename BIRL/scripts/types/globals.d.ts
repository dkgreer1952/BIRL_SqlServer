declare module 'globals' {
    export const broadcastChannel: string;
    export const configChannel: string;

    export const dataItems: {
        DataOwner: string,
        Book: string,
        Author: string,
        Booklist: string,
        ListQty: string,
        Genre: string,
        FilterGroup: string,
        BooksAuthorsLink: string,
        BooksListsLink: string,
        BooksGenresLink: string,
        BookAttribute: string
    };

    export const configItems: {
        MaxAuthors: string,
        MaxBooks: string,
        QueryPopup: string,
        DescPopup: string,
        BookCover: string,
        Banner: string,
        ShowColumnCounts: string,
        ShowFilterGroup: string,
        Sorting: string,
        Filters: string
    };

    export const dataActions: {
        Added: string,
        Updated: string,
        Deleted: string
    };

    export class BIRLMessage {
        item: string;
        action: string | undefined;
        id: number | undefined;
        owner: string | undefined;

        constructor(item: string, action?: string, id?: number, owner?: string);
    }

    export class ConfigMessage {
        item: string;
        checked: boolean | undefined;
        value: string | undefined;
        owner: string | undefined;

        constructor(item: string, checked?: boolean, value?: string, owner?: string);
    }

    export function rejectPromise(response: Response, url: string) : Promise<never>;
    export function getElementById<T extends HTMLElement>(id: string): T | null;
    export function setCookie(name: string, val: string, expMins: number): void;
    export function parseBool(val: string): boolean;
    export function InitSort(): void;
}