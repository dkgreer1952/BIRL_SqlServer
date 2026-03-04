/*! 
    Book Inventory and Reading List (BIRL) 
    window-scoped scripts
    Author: Keith Greer
*/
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
