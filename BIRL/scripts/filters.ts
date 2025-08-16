import { broadcastChannel, BIRLMessage, dataItems } from "./globals.js"

const bcDataChanged = new BroadcastChannel(broadcastChannel);

const accordion = document.getElementById('filtersAccordion')

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as BIRLMessage
    switch (data.item) {
        case dataItems.Configuration: setBanner(); break;
        case dataItems.FilterGroup: setTimeout(function () { location.reload(); }, 1000); break;
    }
}

const submitBtns = document.querySelectorAll(`button[type="submit"]`) as NodeListOf<HTMLButtonElement>
submitBtns.forEach(btn => btn.onclick = notLeaving)

//Use event delegation to copy any filter query with a single listener and handler
//https://www.geeksforgeeks.org/javascript/event-delegation-in-javascript/

accordion.onchange = setDirty

accordion.onclick = (evt) => {
    const btn = (evt.target as HTMLElement).closest(`button[data-group]`) as HTMLButtonElement
    if (btn != null) {
        const elem = btn.parentElement.previousElementSibling.firstElementChild as HTMLTextAreaElement

        if (elem != null) {
            navigator.clipboard.writeText(elem.value)

            const theToast = GetToast(document.getElementById('clipboardToast'))

            theToast.show()
        }
    }
}

window.onbeforeunload = BeforeWeGo
