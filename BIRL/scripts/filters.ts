import { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems } from "./globals.js"

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    accordion = document.getElementById('filtersAccordion');

bcDataChanged.onmessage = (messageEvent) => {
    const birlMsg = messageEvent.data as BIRLMessage
    switch (birlMsg.item) {
        case dataItems.FilterGroup: setTimeout(function () { location.reload(); }, 1000); break;
    }
}

bcConfigChanged.onmessage = (messageEvent) => {
    const configMsg = messageEvent.data as ConfigMessage;
    switch (configMsg.item) {
        case configItems.Banner: setBanner(); break;
    };
};

const submitBtns = document.querySelectorAll(`button[type="submit"]`) as NodeListOf<HTMLButtonElement>
submitBtns.forEach(btn => btn.onclick = notLeaving)

//Use event delegation to copy any filter query with a single listener and handler
//https://www.geeksforgeeks.org/javascript/event-delegation-in-javascript/

accordion.onchange = () => setDirty();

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

function Initialize() {
    if (document.getElementById('IsPostBack')) {
        setDirty(false);

        bcConfigChanged.postMessage(new ConfigMessage(configItems.Filters));

        setTimeout(function () { self.close(); }, 1000); //Allow time to send the messages
    }
}

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", Initialize)
}
else {
    // `DOMContentLoaded` has already fired
    Initialize()
}

window.onbeforeunload = BeforeWeGo
