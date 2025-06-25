import { broadcastChannel, BIRLMessage, dataItems, dataActions } from "./globals.js"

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

function ShowNumBooks() {
    const theLink = document.getElementById('numBooks') as HTMLAnchorElement;
    const ownerEl = document.getElementById('Author_Ownerid') as HTMLInputElement;
    const authorEl = document.getElementById('Author_Authorid') as HTMLInputElement;
    const url = `/api/authors/updatebooks/${authorEl.value}/${ownerEl.value}`
    fetch(url, {
        method: 'get',
    }).then((response) => {
        if (response.ok) {
            return response.text();
        }
        throw new Error(`${url} failed with status code: ${response.status}`)
    }).then((numbooks) => {
        theLink.textContent = numbooks;
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}
