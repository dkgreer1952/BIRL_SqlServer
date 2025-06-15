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
    fetch(`/api/authors/updatebooks/${authorEl.value}/${ownerEl.value}`, {
        method: 'get',
    }).then((response) => {
        return response.text();
    }).then((numbooks) => {
        theLink.textContent = numbooks;
    });
}
