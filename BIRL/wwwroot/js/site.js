
let Leaving = true;
let WikiWindow;
let GoogleWindow;

document.addEventListener("DOMContentLoaded", () => {
    const bannerplaceholder = document.getElementById('bannerplaceholder')
    if (bannerplaceholder !== null) {
        let banner = getCookie('Banner')
        if (banner !== null && banner !== "None") {
            bannerplaceholder.innerHTML = [
                `<div class="banner fixed-bottom"><span>${banner}</span></div>`
            ].join()
        }
    }
})


function getCookie(cname) {
    let name = cname + "=";
    let decodedCookie = decodeURIComponent(document.cookie);
    let ca = decodedCookie.split(';');
    for (let i = 0; i < ca.length; i++) {
        let c = ca[i];
        while (c.charAt(0) == ' ') {
            c = c.substring(1);
        }
        if (c.indexOf(name) == 0) {
            return c.substring(name.length, c.length);
        }
    }
    return "";
}

function setDirty() {
    const elem = document.getElementById('IsDirty')
    if (elem != null) {
        elem.checked = true
    }
};

function isDirty() {
    const elem = document.getElementById('IsDirty')
    return elem == null ? false : elem.checked
}

function notLeaving() {
    Leaving = false;
};

function BeforeWeGo(event) {
    if (isDirty() && Leaving) {
        event.preventDefault();
    }
};

function displayBusyIndicator() {
    document.querySelector('.loading').style.display = 'block'
}

function hideBusyIndicator() {
    document.querySelector('.loading').style.display = 'none'
}
function Cancel() {
    Leaving = true
    window.close();
};
function saveLocal(key, item) {
    localStorage.setItem(key, item)
}
function getLocal(key) {
    return localStorage.getItem(key)
}

function removeLocal(key) {
    localStorage.removeItem(key)
}

function setTheme(theme) {
    switch (theme) {
        case 'light':
        case 'dark': document.documentElement.setAttribute('data-bs-theme', theme); break;
        default:
    }
};

/* Persist the theme to browser storage, or remove it to default to the Windows mode */
function saveTheme(theme) {
    switch (theme) {
        case 'light':
        case 'dark': localStorage.setItem('Theme', theme); break;
        case 'system': localStorage.removeItem('Theme'); break;
        default:
    }

    setTheme(getTheme());
};

window.addEventListener('storage', (event) => {
    if (event.storageArea != localStorage) return;
    if (event.key == 'Theme') {
        setTheme(getTheme());
    }
});

window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', (event) => {
    if (localStorage.getItem('Theme') == null) {
        if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
            setTheme('dark');
        } else {
            setTheme('light');
        }
    }
});

//Bootstrap wrappers to be called as globals from Typescript modules
function ActivateTooltips() {
    const tooltipTriggerList = document.querySelectorAll('[data-bs-toggle="tooltip"]')
    tooltipTriggerList.forEach(tooltipTriggerEl => new bootstrap.Tooltip(tooltipTriggerEl))
}

function GetToast(element) {
    return bootstrap.Toast.getOrCreateInstance(element)
}

function GetTooltip(element) {
    return new bootstrap.Tooltip(element)
}

function WikiName(AuthorName) {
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
        if (WikiWindow == null || WikiWindow.closed) {
            WikiWindow = window.open(url + encodeURIComponent(fullName))
        }
        else {
            WikiWindow.location = url + encodeURIComponent(fullName)
            WikiWindow.focus()
        }
    }

    return false;
};

function GoodReads(title, AuthorName) {
    if (AuthorName == null) {
        const json = document.getElementById('jsonAssignedAuthors').value.trim()
        try {
            let authorArray = JSON.parse(json)
            if (authorArray.length > 0) {
                AuthorName = authorArray[0].Name
            }
        }
        catch (e) { }
    }
    const url = 'https:////www.google.com/search?q='
    //const url = 'https://www.goodreads.com/search?utf8=%E2%9C%93&query='
    let Title = encodeURIComponent(title.replace('\n', ' '))
    let query, lastName;

    if (AuthorName != null && AuthorName.length > 0) {
        let comma = AuthorName.indexOf(',')
        lastName = comma != -1 ? AuthorName.substring(0, comma) : AuthorName
    }

    if (lastName != null && lastName.length > 0) {
        query = Title + '+' + lastName;
    }
    else {
        query = Title;
    }

    query += '+goodreads'

    if (GoogleWindow == null || GoogleWindow.closed) {
        GoogleWindow = window.open(url + query);
    }
    else {
        //This block will never be entered when targeting a Google url as Google returns a closed window
        GoogleWindow.location = url + query;
        GoogleWindow.focus();
    }
    return false;

};
