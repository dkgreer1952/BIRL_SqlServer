declare module 'globals' {
    //These are in site.js
    global {
        /**
         * Marks a form dirty
         * @param {any} dirty - Optional (default: true)
         */
        function setDirty(dirty?: boolean): void
        /**
        * Gets the current dirty state of a form
        * @returns true | false
        */
        function isDirty(): boolean
        /**
        * Called by some submit buttons on a form when clicked to
        * set a flag indicating that they are invoking their post handler
        * and that the form is not being closed.
        */
        function notLeaving(): void
        /**
        * Closes a window
        */
        function Cancel(): void
        /**
         * Sets a scrolling marquee message from the value of the 'Banner' cookie
         */
        function setBanner(): void
        /**
        * Called by some form windows to handle their beforeunload event
        * to warn the user if the form is 'dirty'
        * @param {any} event
        */
        function BeforeWeGo(): void
        /**
         * Get an existing or create new Bootstrap toast object for a specified element
         * @param {any} element
         * @returns Bootstrap toast object
         */
        function GetToast(element: any): any
        /**
         * Get an existing or create new Bootstrap tooltip object for a specified element
         * @param {any} element
         * @param {any} create - true to force new tooltip
         * @returns Bootstrap tooltip object
         */
        function GetTooltip(element: any, create?: boolean): any
        /**
         * Get an existing or create new Bootstrap Collapse object for a specified element
         * @param {any} element
         * @returns Bootstrap Collapse object
         */
        function GetCollapse(element: HTMLElement): any
        /**
         * Get an existing or create new Bootstrap Modal object for a specified element
         * @param {any} element
         * @returns Bootstrap Modal object
         */
        function GetModal(element: HTMLElement): any
        /**
         * Turn on all Bootstrap tooltips on the page
         */
        function ActivateTooltips(): void
        /**
        * Turn on all Bootstrap popovers on the page
        */
        function ActivatePopovers(): void
        /**
         * Called to manually activate a "busy indicator" while a lengthy process is running
         * to block user interactions with the UI
         */
        function displayBusyIndicator(): void
        /**
         * Gets the value of the cookie named cname if found, else null
         * @param {any} cname
         * @returns Cookie value | null
         */
        function getCookie(cname: string): string | null
    }

    const broadcastChannel: string;
    const configChannel: string;
    const jsontype: string;

    //Manually synchronize this with AuthorRecord in BasePageModel.cs
    interface AuthorRecord {
        id: number,
        name: string,
        aka: string,
        role: string,
        born: string,
        died: string,
        nameAndRole: string,
    }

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
    }
    interface IconfigItems {
        readonly MaxAuthors: string;
        readonly MaxBooks: string;
        readonly QueryPopup: string;
        readonly DescPopup: string;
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

    /**
     * Builds a rejected Promise containing the url that failed, and a status code.
     * If a json message was passed back from the server, it is included in the Promise
     * @param response
     * @param url
     */
    function rejectPromise(response: Response, url: string): Promise<never>;

    /**
     * Returns an element of the specified type if found, else null
     * @param id
     */
    function getElementById<T extends HTMLElement>(id: string): T | null;

    /**
     * Sets the cookie having the specified name to val, and the cookie expiration in minutes
     * @param name - The name of the cookie
     * @param val - The value to assign the cookie
     * @param expMins - The cookie expiration in minutes
     */
    function setCookie(name: string, val: string, expMins: number): void;

    /**
     * Returns true if the lower case val equates to "true", else false
     * @param val - A string
     * @returns boolean
     */
    function parseBool(val: string): boolean;

    /**
     * Returns the elements in arr1 that are not in arr2
     * @param arr1
     * @param arr2
     * @returns - Promise<T[]>
     */
    function ArrayDifference<T>(arr1: T[], arr2: T[]): Promise<T[]>;

    /**
     * Returns the path from the OpenAPI spec that corresponds to the specified apiName, or null if not found
     * @param apiName
     * @returns OpenAPI path string or null
     */
    function getPathFromApiName(apiName: string): Promise<string | null>;

    /**
     * Replaces all occurrences of specified substrings in the input string with their corresponding replacements.
     * @param instr
     * @param replacements - An array of pairs, where each pair consists of a substring to be replaced and its replacement.
     * @returns The input string with all specified substrings replaced by their corresponding replacements.
     */
    function ReplaceStrings(instr: string, replacements: string[][]): string;

    /**
     * Initializes sort functionality on table column headers
     */
    function InitSort(): void;
    export {
        broadcastChannel, configChannel, jsontype, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, rejectPromise,
        getPathFromApiName, ReplaceStrings, setCookie, parseBool, ArrayDifference, InitSort, AuthorRecord
    };
}