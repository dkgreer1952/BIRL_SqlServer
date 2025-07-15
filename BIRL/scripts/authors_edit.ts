import { broadcastChannel, BIRLMessage, dataItems, dataActions, FetchError } from "./globals.js"

const bcDataChanged = new BroadcastChannel(broadcastChannel);

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as BIRLMessage

    if (data.item == dataItems.Book) {
        ShowNumBooks();
    }
};

window.addEventListener("beforeunload", BeforeWeGo);

const inputEls = document.querySelectorAll('input, textarea') as NodeListOf<HTMLInputElement>
inputEls.forEach(input => {
    input.addEventListener("change", setDirty)
})

const submitBtns = document.querySelectorAll(`button[type="submit"]`) as NodeListOf<HTMLButtonElement>
submitBtns.forEach(btn => {
    btn.addEventListener('click', notLeaving)
})

const cancelBtns = document.querySelectorAll(`button.btn-cancel`) as NodeListOf<HTMLButtonElement>
cancelBtns.forEach(btn => {
    btn.addEventListener('click', Cancel)
})

const WikiBtn = document.getElementById('btnWiki') as HTMLButtonElement
WikiBtn.addEventListener("click", () => {
    WikiName((document.getElementById('Author_AuthorName') as HTMLInputElement).value)
})

function ShowNumBooks() {
    const theLink = document.getElementById('numBooks') as HTMLAnchorElement;
    const ownerEl = document.getElementById('Author_OwnerId') as HTMLInputElement;
    const authorEl = document.getElementById('Author_AuthorId') as HTMLInputElement;
    const url = `/api/authors/updatebooks/${authorEl.value}/${ownerEl.value}`
    fetch(url, {
        method: 'get',
    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((numbooks) => {
        theLink.textContent = numbooks;
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}
