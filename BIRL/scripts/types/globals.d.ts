declare module 'globals' {
    //These are in site.js
    global {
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

    const broadcastChannel: string;
    const configChannel: string;
    const jsontype: string;
    const DataOwnerCookie: string;

    interface IdataItems {
        readonly DataOwner: string;
        readonly Book: string;
        readonly Author: string;
        readonly Booklist: string;
        readonly ListQty: string;
        readonly Genre: string;
        readonly FilterGroup: string;
        readonly BooksAuthorsLink: string;
        readonly BooksListsLink: string;
        readonly BooksGenresLink: string;
        readonly BookAttribute: string;
    }
    interface IconfigItems {
        readonly MaxAuthors: string;
        readonly MaxBooks: string;
        readonly QueryPopup: string;
        readonly DescPopup: string;
        readonly BookCover: string;
        readonly Banner: string;
        readonly ShowColumnCounts: string;
        readonly ShowFilterGroup: string;
        readonly Sorting: string;
        readonly Filters: string;
    }
    interface IdataActions {
        readonly Added: string;
        readonly Updated: string;
        readonly Deleted: string;
    }

    const dataItems: IdataItems, configItems: IconfigItems, dataActions: IdataActions;
    class BIRLMessage {
        item: string;
        action: string;
        id: number;
        owner: string | undefined;

        constructor(item: string, action: string, id?: number, owner?: string);
    }

    class ConfigMessage {
        item: string;
        checked: boolean | undefined;
        value: string | undefined;
        owner: string | undefined;

        constructor(item: string, checked?: boolean, value?: string, owner?: string);
    }

    function rejectPromise(response: Response, url: string): Promise<never>;
    function getElementById<T extends HTMLElement>(id: string): T | null;
    function setCookie(name: string, val: string, expMins: number): void;
    function parseBool(val: string): boolean;
    function InitSort(): void;
    export { broadcastChannel, configChannel, jsontype, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, rejectPromise, setCookie, DataOwnerCookie, parseBool, InitSort };
}