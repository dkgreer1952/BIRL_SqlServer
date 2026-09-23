/*! 
    Book Inventory and Reading List (BIRL) 
    window-scoped scripts
    Author: Keith Greer
*/
let Leaving = true;
let WikiWindow;
let GoodreadsWindow;

function globalInit() {
    setBanner()
};

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", globalInit)
}
else {
    // `DOMContentLoaded` has already fired
    globalInit()
};

/**
 * Gets the value of the cookie named cname if found, else null
 * @param {any} cname
 * @returns Cookie value | null
 */
function getCookie(cname) {

    const cookies = document.cookie.split('; ');
    let result = null;

    for (let cookie of cookies) {
        const [key, value] = cookie.split('=');
        if (key === cname) {
            result = decodeURIComponent(value); break;
        }
    };

    return result;
};

/**
 * Sets a scrolling marquee message from the value of the 'Banner' cookie
 */
function setBanner() {
    const bannerplaceholder = document.getElementById('bannerplaceholder')
    if (bannerplaceholder != null) {
        let banner = getCookie('Banner')
        if (banner != null) {
            bannerplaceholder.innerHTML = (banner != 'None') ? `<div class="banner fixed-bottom"><span>${banner}</span></div>` : ''
        }
    }
};

/**
 * Marks a form dirty
 * @param {any} dirty - Optional (default: true)
 */
function setDirty(dirty = true) {
    const elem = document.getElementById('IsDirty')
    if (elem != null) {
        elem.checked = dirty
    }
};

/**
 * Gets the current dirty state of a form
 * @returns true | false
 */
function isDirty() {
    const elem = document.getElementById('IsDirty')
    return elem == null ? false : elem.checked
};

/**
 * Called by some submit buttons on a form when clicked to
 * set a flag indicating that they are invoking their post handler
 * and that the form is not being closed.
 */
function notLeaving() {
    Leaving = false;
};

/**
 * Called by some form windows to handle their beforeunload event
 * to warn the user if the form is 'dirty'
 * @param {any} event
 */
function BeforeWeGo(event) {
    if (isDirty() && Leaving) {
        event.preventDefault();
    }
};

/**
 * Called to manually activate a "busy indicator" while a lengthy process is running
 * to block user interactions with the UI
 */
function displayBusyIndicator() {
    document.querySelector('.loading').style.display = 'block'
};

/**
 * Called to clear the busy indicator and restore user interactions with the UI
 */
function hideBusyIndicator() {
    document.querySelector('.loading').style.display = 'none'
};

/**
 * Closes a window
 */
function Cancel() {
    Leaving = true
    window.close();
};

/**
 * Sets the UI theme to light or dark
 * @param {any} theme
 */
function setTheme(theme) {
    switch (theme) {
        case 'light':
        case 'dark': document.documentElement.setAttribute('data-bs-theme', theme); break;
        default:
    }
};

/**
 * Persist the theme to browser storage, or remove it to default to the Windows mode
 * @param {any} theme 'light' | 'dark' | 'system'
 */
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
/**
 * Turn on all Bootstrap tooltips on the page
 */
function ActivateTooltips() {
    document.querySelectorAll('[data-bs-toggle="tooltip"]')
        .forEach(tooltipTriggerEl => bootstrap.Tooltip.getOrCreateInstance(tooltipTriggerEl))
}

/**
 * Turn on all Bootstrap popovers on the page
 */
function ActivatePopovers() {
    const popoverTriggerList = document.querySelectorAll('[data-bs-toggle="popover"]')
    const popoverList = [...popoverTriggerList].map(popoverTriggerEl => new bootstrap.Popover(popoverTriggerEl, { trigger: 'focus' }))
}

/**
 * Get an existing or create new Bootstrap toast object for a specified element
 * @param {any} element
 * @returns Bootstrap toast object
 */
function GetToast(element) {
    return bootstrap.Toast.getOrCreateInstance(element)
}

/**
 * Get an existing or create new Bootstrap tooltip object for a specified element
 * @param {any} element
 * @param {any} create - true to force new tooltip
 * @returns Bootstrap tooltip object
 */
function GetTooltip(element, create = false) {
    return create ? new bootstrap.Tooltip(element) : bootstrap.Tooltip.getOrCreateInstance(element)
}

/**
 * Get an existing or create new Bootstrap Collapse object for a specified element
 * @param {any} element
 * @returns Bootstrap Collapse object
 */
function GetCollapse(element) {
    return bootstrap.Collapse.getOrCreateInstance(element, { toggle: false })
}

/**
 * Get an existing or create new Bootstrap Modal object for a specified element
 * @param {any} element
 * @returns Bootstrap Modal object
 */
function GetModal(element) {
    return bootstrap.Modal.getOrCreateInstance(element)
}

