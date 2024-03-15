///<reference path="../lib/jquery/jquery.js" />

let Leaving = true;

function setDirty() {
    $("#IsDirty").prop("checked", true);
};

function isDirty() {
    return $("#IsDirty").prop("checked");
}

function setLeaving(IsLeaving = false) {
    Leaving = IsLeaving;
};

function BeforeWeGo() {
    if (isDirty() && Leaving) {
        return 'You have unsaved changes, are you sure you want to discard them?';
    }
};

function displayBusyIndicator() {
    $('.loading').show();
}

function hideBusyIndicator() {
    $('.loading').hide();
}
function Cancel() {
    window.close();
};

function Save() {
    setLeaving();
};

function setTheme(theme) {
    switch (theme) {
        case 'light':
        case 'dark':
        case 'spacelab':
        case 'pulse':
        case 'minty':
        case 'simplex': document.documentElement.setAttribute('data-bs-theme', theme); break;
        default:
    }
};

/* Persist the theme to browser storage, or remove it to default to the Windows mode */
function saveTheme(theme) {
    switch (theme) {
        case 'light':
        case 'dark':
        case 'spacelab':
        case 'pulse':
        case 'minty':
        case 'simplex': localStorage.setItem('Theme', theme); break;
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
