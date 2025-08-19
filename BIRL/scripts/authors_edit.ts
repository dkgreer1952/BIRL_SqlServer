import { broadcastChannel, configChannel, BIRLMessage, dataItems, configItems, getElementById, FetchError, ConfigMessage } from "./globals.js"

const bcDataChanged = new BroadcastChannel(broadcastChannel);
const bcConfigChanged = new BroadcastChannel(configChannel);

bcDataChanged.onmessage = (messageEvent) => {
    const birlMsg = messageEvent.data as BIRLMessage
    switch (birlMsg.item) {
        case dataItems.Book: ShowNumBooks(); break;
    }
};

bcConfigChanged.onmessage = (messageEvent) => {
    const configMsg = messageEvent.data as ConfigMessage;
    switch (configMsg.item) {
        case configItems.Banner: setBanner(); break;
    };
};

window.onbeforeunload = BeforeWeGo;

const inputEls = document.querySelectorAll('input, textarea') as NodeListOf<HTMLInputElement>
inputEls.forEach(input => input.onchange = () => setDirty())

const submitBtns = document.querySelectorAll(`button[type="submit"]`) as NodeListOf<HTMLButtonElement>
submitBtns.forEach(btn => btn.onclick = notLeaving)

document.querySelector<HTMLButtonElement>('button.btn-cancel').onclick = Cancel

getElementById<HTMLButtonElement>('btnWiki').onclick = () => {
    WikiName(getElementById<HTMLInputElement>('Author_Authorname').value)
}

function ShowNumBooks() {
    const theLink = getElementById<HTMLAnchorElement>('numBooks');
    const ownerEl = getElementById<HTMLInputElement>('Author_Ownerid');
    const authorEl = getElementById<HTMLInputElement>('Author_Authorid');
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
