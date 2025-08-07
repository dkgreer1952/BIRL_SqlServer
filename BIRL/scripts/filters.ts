import { broadcastChannel, BIRLMessage, dataItems } from "./globals.js"

const bcDataChanged = new BroadcastChannel(broadcastChannel);

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as BIRLMessage
    switch (data.item) {
        case dataItems.FilterGroup: setTimeout(function () { location.reload(); }, 1000); break;
    }
}

const submitBtns = document.querySelectorAll(`button[type="submit"]`) as NodeListOf<HTMLButtonElement>
submitBtns.forEach(btn => btn.onclick = notLeaving)

const inputs = document.querySelectorAll('input, textarea, select') as NodeListOf<HTMLInputElement>
inputs.forEach(input => input.onchange = setDirty)

//Use event delegation to copy any filter query with a single listener and handler
//https://www.geeksforgeeks.org/javascript/event-delegation-in-javascript/

function accordionClicked(evt) {
    const btn = evt.target.closest(`button[data-group]`)
    if (btn != null) {
        const group = btn.dataset.group
        const filter = btn.dataset.filter
        if (group != null && filter != null) {
            const id = `Groups_${group}__LstFilterEx_${filter}__Query`
            const elem = document.getElementById(id) as HTMLTextAreaElement

            if (elem != null) {
                navigator.clipboard.writeText(elem.value)

                const theToast = GetToast(document.getElementById('clipboardToast'))

                theToast.show()
            }
        }
    }
}

document.getElementById('accordionPanelsStayOpen').onclick = accordionClicked

window.onbeforeunload = BeforeWeGo
