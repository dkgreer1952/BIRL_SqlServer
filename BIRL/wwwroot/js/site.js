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
    if (theme == 'light' || theme == 'dark') {
        document.documentElement.setAttribute('data-bs-theme', theme);
    }
};

function saveTheme(theme) {

    if (theme == 'light' || theme == 'dark') {
        localStorage.setItem('Theme', theme);
    }
    else if (theme == 'system') {
        localStorage.removeItem('Theme');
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

