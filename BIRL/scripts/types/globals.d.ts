declare module 'globals' {
    export const broadcastChannel: string;
    export const configChannel: string;

    export const dataItems: {
        readonly DataOwner: string,
        readonly Book: string,
        readonly Author: string,
        readonly Booklist: string,
        readonly ListQty: string,
        readonly Genre: string,
        readonly FilterGroup: string,
        readonly BooksAuthorsLink: string,
        readonly BooksListsLink: string,
        readonly BooksGenresLink: string,
        readonly BookAttribute: string
    };

    export const configItems: {
        readonly MaxAuthors: string,
        readonly MaxBooks: string,
        readonly QueryPopup: string,
        readonly DescPopup: string,
        readonly BookCover: string,
        readonly Banner: string,
        readonly ShowColumnCounts: string,
        readonly ShowFilterGroup: string,
        readonly Sorting: string,
        readonly Filters: string
    };

    export const dataActions: {
        readonly Added: string,
        readonly Updated: string,
        readonly Deleted: string
    };

    export class BIRLMessage {
        item: string;
        action: string;
        id: number;
        owner: string | undefined;

        constructor(item: string, action: string, id?: number, owner?: string);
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