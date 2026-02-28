// @ts-check
let Leaving = true;
let WikiWindow;
let GoodreadsWindow;

function globalInit() {
    setBanner()
}

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", globalInit)
}
else {
    // `DOMContentLoaded` has already fired
    globalInit()
}

function getCookie(cname) {

    const cookies = document.cookie.split('; ');
    let result;

    for (let cookie of cookies) {
        const [key, value] = cookie.split('=');
        if (key === cname) {
            result = decodeURIComponent(value); break;
        }
    };

    return result;
}

function setBanner() {
    const bannerplaceholder = document.getElementById('bannerplaceholder')
    if (bannerplaceholder != null) {
        let banner = getCookie('Banner')
        if (banner != null) {
            bannerplaceholder.innerHTML = (banner.trim() != '') ? `<div class="banner fixed-bottom"><span>${banner}</span></div>` : ''
        }
    }
}

function setDirty(dirty = true) {
    const elem = document.getElementById('IsDirty')
    if (elem != null) {
        elem.checked = dirty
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
    document.querySelectorAll('[data-bs-toggle="tooltip"]')
        .forEach(tooltipTriggerEl => bootstrap.Tooltip.getOrCreateInstance(tooltipTriggerEl))
}
function ActivatePopovers() {
    const popoverTriggerList = document.querySelectorAll('[data-bs-toggle="popover"]')
    const popoverList = [...popoverTriggerList].map(popoverTriggerEl => new bootstrap.Popover(popoverTriggerEl, { trigger: 'focus' }))
}

function GetToast(element) {
    return bootstrap.Toast.getOrCreateInstance(element)
}

function GetTooltip(element, create = false) {
    return create ? new bootstrap.Tooltip(element) : bootstrap.Tooltip.getOrCreateInstance(element)
}

function GetCollapse(element) {
    return bootstrap.Collapse.getOrCreateInstance(element, {toggle: false})
}
function GetModal(element) {
    return bootstrap.Modal.getOrCreateInstance(element)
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

function getFullName(authorName) {
    let fullName = '';
    if (authorName != null && authorName.length > 0) {
        let arName = authorName.split(',');
        fullName = arName.length > 1 ? `${arName[1].trim()} ${arName[0].trim()}` : arName[0];
    }

    return fullName.replace(/\s+/g, "+");
}

function encodeTitle(title) {
    return encodeURIComponent(title.replace(/\s+|(\r?\n)+/g, " ")).replace(/(%20)+/g, "+");
}

function sortTable(sortCol) {
    const url = new URL(window.location.href);

    url.searchParams.set('sortOrder', sortCol);

    location.replace(url);
}

function GoodReads(title, AuthorName) {
    const url = 'https:////www.goodreads.com/search?utf8=%E2%9C%93&query=';
    const Title = encodeTitle(title);
    const fullName = getFullName(AuthorName);

    const query = fullName.length > 0 ? `${Title}%2F${fullName}` : Title;

    if (GoodreadsWindow == null || GoodreadsWindow.closed) {
        GoodreadsWindow = window.open(url + query);
    }
    else {
        GoodreadsWindow.location = url + query;
        GoodreadsWindow.focus();
    }
    return false;

};

function BookSearch(title, AuthorName) {
    const url = 'https:////www.google.com/search?q='
    const Title = encodeTitle(title);
    const fullName = getFullName(AuthorName);
    const suffix = document.getElementById('chkBriefSummary').checked ? ' brief summary' : ' goodreads';

    const query = (fullName.length > 0 ? `${Title} ${fullName}` : Title) + suffix;

    if (GoodreadsWindow == null || GoodreadsWindow.closed) {
        GoodreadsWindow = window.open(url + query);
    }
    else {
        //This block will never be entered when targeting a Google url as Google returns a closed window
        GoodreadsWindow.location = url + query;
        GoodreadsWindow.focus();
    }
    return false;

};
