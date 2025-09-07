import { broadcastChannel, configChannel, dataItems, configItems, getElementById, FetchError } from 'globals'
const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),
    labelOldListAge = document.querySelector(`[for="OldListAge"]`),
    labelMaxModAge = document.querySelector(`[for="maxModAge"]`),
    maxModAgeEl = getElementById<HTMLInputElement>('maxModAge'),
    oldListAgeEl = getElementById<HTMLInputElement>('OldListAge');

function BooksClicked(evt) {
    const el = evt.target.closest(`span[data-authorname]`)
    if (el != null) {
        GoodReads(el.textContent, el.dataset.authorname)
    }
}

document.getElementById('tblBooks').onclick = BooksClicked

const btnSearchIn = document.querySelectorAll<HTMLButtonElement>('button.dropdown-item:not(button.btn-theme)')
btnSearchIn.forEach(btn => btn.onclick = displayBusyIndicator)

const chkBox = getElementById<HTMLInputElement>('chkAllLists')
chkBox.onchange = () => {
    let oldLists = document.querySelectorAll<HTMLTableRowElement>('.old-list')
    if (chkBox.checked) {
        oldLists.forEach(list => list.style.display = 'table-row')
        document.getElementById('heading').textContent = 'Books and All Lists'
    }
    else {
        oldLists.forEach(list => list.style.display = 'none')
        document.getElementById('heading').textContent = 'Books and Recent Lists'
    }
}

document.querySelector<HTMLButtonElement>('*.btn-save').onclick = () => {
    let oldListAge = parseInt(oldListAgeEl.value);
    if (!isNaN(oldListAge) && oldListAge > 0) {
        //Persist the values
        const url = `/api/listsreport/${getCookie('BIRL_DataOwner')}/${oldListAge}/${maxModAgeEl.value}`
        fetch(url, {
            method: 'put'
        }).then((response) => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
        ).then(() => {
            location.reload();
            document.querySelector<HTMLButtonElement>(`*.btn-close`).click();
        }).catch((error) => {
            console.error(error)
            alert(error)
        });
    }
    else {
        getElementById('invalid').textContent = `${labelOldListAge.textContent} must be >= to 1`;
    }
}

document.addEventListener("DOMContentLoaded", () => {
    ActivateTooltips()
});

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data;
    switch (data.item) {
        case dataItems.DataOwner:
        case dataItems.Author:
        case dataItems.Booklist:
        case dataItems.Book: location.reload(); break;
    };
};

bcConfigChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data
    switch (data.item) {
        case configItems.Banner: setBanner(); break;
    };
};
