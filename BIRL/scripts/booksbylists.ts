import { broadcastChannel, configChannel, getElementById, dataItems, configItems, BIRLMessage, ConfigMessage } from 'globals'

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),
    haveEl = getElementById<HTMLSelectElement>('HaveType'),
    readEl = getElementById<HTMLSelectElement>('ReadType'),
    minListsEl = getElementById<HTMLInputElement>('MinLists'),
    maxListsEl = getElementById<HTMLInputElement>('MaxLists');

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as BIRLMessage;
    switch (data.item) {
        case dataItems.DataOwner:
        case dataItems.Booklist:
        case dataItems.Book:
        case dataItems.Author: location.reload(); break;
    };
};

bcConfigChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as ConfigMessage
    switch (data.item) {
        case configItems.Banner: setBanner(); break;
    };
};

function buildUrl() {
    const url = `/Reports/BooksByLists/${haveEl.value}/${readEl.value}/true`;
    const searchParams = new URLSearchParams();

    if (minListsEl.value.length > 0) {
        searchParams.append('MinLists', minListsEl.value);
    }

    if (maxListsEl.value.length > 0) {
        searchParams.append('MaxLists', maxListsEl.value);
    }

    return searchParams.size > 0 ? `${url}?${searchParams.toString()}` : url;
}


function search() {
    location.replace(buildUrl());
}

function sortReport(sortCol: string) {

    // Get the current page URL
    const currentUrl = window.location.href;

    // Create a URL object
    const url = new URL(currentUrl);

    url.searchParams.set('sortOrder', sortCol);

    location.replace(url);
}

function Initialize() {

    const inputs = document.querySelectorAll<HTMLInputElement>('input[type="number"]');
    inputs.forEach(inputEl => {
        inputEl.onkeydown = (e) => {
            if (e.key === 'Enter') {
                search();
            }
        }
    });

    const btnSearch = getElementById<HTMLButtonElement>('btnSearch');
    btnSearch.onclick = search

    const sortHeaders = document.querySelectorAll<HTMLButtonElement>(`table thead button`);
    sortHeaders.forEach(btn => {
        btn.onclick = () => sortReport(btn.dataset.sortOrder);
    })
}

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", Initialize)
}
else {
    // `DOMContentLoaded` has already fired
    Initialize()
}
