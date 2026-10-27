//IMPORTANT: Manual versioning is necessary due to framework limitations
//When changes are made to this file, update the version in Shared/_search_lib.cshtml in the importmap
//This will "bust the cache" in the browser and force a reload of the changeslet SearchWindow: Window | null;
let SearchWindow: Window | null;
function getFullName(authorName: string) {
    let fullName = '';
    if (authorName.length > 0) {
        let arName = authorName.split(',');
        fullName = arName.length > 1 ? `${arName[1].trim()} ${arName[0].trim()}` : arName[0];
    }

    return fullName.replace(/\s+/g, "+");
}

function encodeTitle(title: string) {
    return encodeURIComponent(title.replace(/\s+|(\r?\n)+/g, " ")).replace(/(%20)+/g, "+");
}

async function GoodReads(title: string | undefined, AuthorName: string | undefined, ISBN?: string) {
    const url = 'https:////www.goodreads.com/search?tab=books';
    let query = '';

    if (ISBN && ISBN.trim().length > 0) { //Prefer ISBN if available
        query = `&filter=all&page=1&q=${ISBN}`;
    }
    else if (title && AuthorName) {
        const Title = encodeTitle(title);
        const fullName = getFullName(AuthorName);

        query = fullName.length > 0 ?
            `&filter=all&page=1&q=${Title}+${fullName}`
            : `&filter=title&page=1&q=${Title}`;
    }
    else if (title) {
        query = `&filter=title&page=1&q=${encodeTitle(title)}`
    }
    else if (AuthorName) {
        query = `&filter=author&page=1&q=${getFullName(AuthorName)}`
    }

    if (SearchWindow == null || SearchWindow.closed) {
        SearchWindow = window.open(url + query);
    }
    else {
        //This block will never be entered when targeting a Goodreads url as Goodreads returns a closed window
        SearchWindow.location = url + query;
        SearchWindow.focus();
    }
};

async function WikiName(AuthorName: string) {
    const url = 'https:////en.wikipedia.org/wiki/';

    //Convert the name to Wiki-speak (first_last)

    if (AuthorName?.length > 0) {

        const arName = AuthorName.split(',');

        const fullName = arName.length > 1 ? `${arName[1].trim()}_${arName[0].trim()}` : arName[0].trim();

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

async function BookSearch(title: string, AuthorName: string) {
    const url = 'https:////www.google.com/search?q='
    const Title = encodeTitle(title);
    const fullName = getFullName(AuthorName);
    const chkBriefSummary = document.getElementById('chkBriefSummary')! as HTMLInputElement;
    const suffix = chkBriefSummary.checked ? ' brief summary' : ' goodreads';

    const query = (fullName.length > 0 ? `${Title} ${fullName}` : Title) + suffix;

    if (SearchWindow == null || SearchWindow.closed) {
        SearchWindow = window.open(url + query);
    }
    else {
        //This block will never be entered when targeting a Google url as Google returns a closed window
        SearchWindow.location = url + query;
        SearchWindow.focus();
    }
};

export { GoodReads, WikiName, BookSearch }
