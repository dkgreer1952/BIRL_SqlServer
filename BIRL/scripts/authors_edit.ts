import { broadcastChannel, BIRLMessage, dataItems, dataActions } from "./globals.js"

const bcDataChanged = new BroadcastChannel(broadcastChannel);

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as BIRLMessage

    if (data.item == dataItems.Book) {
        ShowNumBooks();
    }
};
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
