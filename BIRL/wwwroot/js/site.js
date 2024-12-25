///<reference path="../lib/jquery/jquery.js" />

let Leaving = true;

$(function () {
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
    $("#IsDirty").prop("checked", true);
};

function isDirty() {
    return $("#IsDirty").prop("checked");
}

function setLeaving(IsLeaving = false) {
    Leaving = IsLeaving;
};

function BeforeWeGo(event) {
    if (isDirty() && Leaving) {
        event.preventDefault();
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
