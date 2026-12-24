/*! 
    Book Inventory and Reading List (BIRL)
    module-scoped scripts
    Author: Keith Greer
*/
//IMPORTANT: Manual versioning is necessary due to framework limitations
//When changes are made to this file, update the version in Shared/_globals.cshtml in the importmap
//This will "bust the cache" in the browser and force a reload of the changes
const
    broadcastChannel = 'DataChanged',
    configChannel = 'ConfigChanged',
    jsontype = 'application/json';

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

//Manually synchronize dataItems with DataItems in BasePageModel.cs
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

//Manually synchronize dataActions with DataActions in BasePageModel.cs
interface IdataActions {
    readonly Added: string;
    readonly Updated: string;
    readonly Deleted: string;
}

const
    dataItems: IdataItems = Object.freeze({
        DataOwner: "DataOwner",
        Book: "Book",
        Author: "Author",
        Booklist: "Booklist",
        ListQty: "ListQty",
        Genre: "Genre",
        FilterGroup: "FilterGroup",
        BooksAuthorsLink: "BooksAuthorsLink",
        BooksListsLink: "BooksListsLink",
        BooksGenresLink: "BooksGenresLink"
    }),

    configItems: IconfigItems = Object.freeze({
        MaxAuthors: "MaxAuthors",
        MaxBooks: "MaxBooks",
        QueryPopup: "QueryPopup",
        DescPopup: "DescPopup",
        Banner: "Banner",
        ShowColumnCounts: "ShowColumnCounts",
        ShowFilterGroup: "ShowFilterGroup",
        Sorting: "Sorting",
        Filters: "Filters"
    }),

    dataActions: IdataActions = Object.freeze({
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
    item: string;
    action: string;
    id: number;
    owner: string | undefined;
    constructor(item: string, action: string, id = 0, owner?: string) {
        this.item = item;
        this.action = action;
        this.id = id;
        this.owner = owner;
    }
}

class ConfigMessage {
    item: string;
    checked: boolean | undefined;
    value: string | undefined;
    owner: string | undefined;

    constructor(item: string, checked?: boolean, value?: string, owner?: string) {
        this.item = item;
        this.checked = checked;
        this.value = value;
        this.owner = owner;
    }
}

let apiSpec: any = null;

/**
 * Builds a rejected Promise containing the url that failed, and a status code.
 * If a json message was passed back from the server, it is included in the Promise
 * @param response
 * @param url
 */
function rejectPromise(response: Response, url: string): Promise<never> {
    // check if there was JSON
    const contentType = response.headers.get('Content-Type')
    if (contentType && contentType.includes('json')) {
        // return a rejected Promise that includes the JSON
        return response.json().then((json) => {
            if (json.detail) {
                //This is returned by the API when it returns a Problem object
                return Promise.reject(`${url} failed with status code: ${response.status}\ndetails: ${json.detail}`)
            }
            else if (json.errors) {
                //This is returned by the API when it returns a ValidationProblem object
                let messages: string[] = [];
                for (const [key, value] of Object.entries(json.errors)) {
                    messages.push(value as string);
                }

                return Promise.reject(`${url} failed with status code: ${response.status}\nmessage(s): ${messages.join('\n ')}`)
            }
            else return Promise.reject(`${url} failed with status code: ${response.status}\nmessage: ${JSON.stringify(json)}`)
        });
    }
    // no JSON, return standard error
    return Promise.reject(`${url} failed with status code: ${response.status}`)
}

/**
 * Returns an element of the specified type if found, else null
 * @param id
 */
function getElementById<T extends HTMLElement>(id: string): T | null {
    return document.getElementById(id) as T | null;
}

/**
 * Sets the cookie having the specified name to val, and the cookie expiration in minutes
 * @param name - The name of the cookie
 * @param val - The value to assign the cookie
 * @param expMins - The cookie expiration in minutes
 */
function setCookie(name: string, val: string, expMins: number) {
    let cookieExp = new Date(); //current date/time
    cookieExp.setTime(cookieExp.getTime() + expMins * 60000); //ms
    document.cookie = `${name}=${val};expires=${cookieExp.toUTCString()};path=/`
}

/**
 * Returns true if the lower case val equates to "true", else false
 * @param val - A string
 * @returns boolean
 */
function parseBool(val: string): boolean {
    return val?.trim().toLowerCase() === 'true';
}

/**
 * Returns the elements in arr1 that are not in arr2
 * @param arr1
 * @param arr2
 * @returns - Promise<T[]>
 */
async function ArrayDifference<T>(arr1: T[], arr2: T[]): Promise<T[]> {
    const set2 = new Set(arr2);
    return arr1.filter(item => !set2.has(item));
}

/**
 * Returns the path from the OpenAPI spec that corresponds to the specified apiName, or null if not found
 * @param apiName
 * @returns OpenAPI path string or null
 */
async function getPathFromApiName(apiName: string): Promise<string | null> {
    let result: string | null = null;
    try {
        if (!apiSpec) {
            apiSpec = await fetch('/openapi/v1.json').then((response) => response.ok ? response.json() : rejectPromise(response, '/openapi/v1.json')).then((spec) => spec);
        }

        const paths = apiSpec.paths;
        outerLoop:
        for (const path in paths) {
            for (const method in paths[path]) {
                if (paths[path][method].operationId === apiName) {
                    result = path; // return the path
                    break outerLoop;
                }
            }
        }

        if (!result) {
            throw new Error(`Could not find a url for "${apiName}"`);
        }
}
    catch (error) {
        console.error(error);
        throw error;
    }
    return result;
}

/**
 * Replaces all occurrences of specified substrings in the input string with their corresponding replacements.
 * @param instr
 * @param replacements - An array of pairs, where each pair consists of a substring to be replaced and its replacement.
 * @returns The input string with all specified substrings replaced by their corresponding replacements.
 */
function ReplaceStrings(instr: string, replacements: string[][]): string {
    return replacements.reduce((acc, [oldStr, newStr]) =>
        acc.replaceAll(oldStr, newStr), instr);
}

function IndicatorClass(colType: string | undefined, sortDir: string | null) {
    let iClass: string;

    switch (colType) {
        case SortType.Numeric:
            iClass = sortDir == 'asc' ? 'up-numeric' : 'down-numeric'; break;
        case SortType.Alpha:
            iClass = sortDir == 'asc' ? 'up-alpha' : 'down-alpha'; break;
        default:
            iClass = sortDir == 'asc' || sortDir == null ? 'up' : 'down'; break;
    }

    return iClass;
}

function sortTable(btn: HTMLElement) {
    //Sort the table by column
    const url = new URL(window.location.href);
    const btnCol = btn.dataset.sortCol;
    let sortCol: string | null | undefined = url.searchParams.get('sortCol');
    let sortDir: string | null | undefined = url.searchParams.get('sortDir');

    if (!sortCol || btnCol != sortCol) {
        //No previous sort, or different sort column clicked.  Initialize to clicked button defaults
        sortCol = btnCol;
        sortDir = btn.dataset.sortDir;
    }
    else {
        //Previous sort of same column.  Flip direction
        sortDir = sortDir == 'asc' ? 'desc' : 'asc';
    }

    url.searchParams.set('sortCol', sortCol as string);
    url.searchParams.set('sortDir', sortDir as string);

    displayBusyIndicator();

    location.replace(url);

}

/**
 * Initializes sort functionality on table column headers
 */
function InitSort() {
    const sortHeaders = document.querySelectorAll<HTMLElement>('[data-sort-col]');
    sortHeaders.forEach(btn => {
        btn.onclick = () => sortTable(btn);
    })

    //Apply the up or down sort direction indicator to the current sort column header
    const url = new URL(window.location.href);
    const sortCol = url.searchParams.get('sortCol');

    const sortBtn = document.querySelector<HTMLElement>(`[data-sort-col="${sortCol}"]`);
    if (sortBtn) {
        const sortDir = url.searchParams.get('sortDir');
        sortBtn.classList.add(IndicatorClass(sortBtn.dataset.colType, sortDir));
    }
}

export {
    broadcastChannel, configChannel, jsontype, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, getElementById, rejectPromise,
    getPathFromApiName, ReplaceStrings, setCookie, parseBool, ArrayDifference, InitSort, AuthorRecord
}
