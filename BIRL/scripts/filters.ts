import { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions } from "./globals.js"

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    accordion = document.getElementById('filtersAccordion');

bcDataChanged.onmessage = (messageEvent) => {
    const birlMsg = messageEvent.data as BIRLMessage
    switch (birlMsg.item) {
        case dataItems.FilterGroup:
            if (birlMsg.action == dataActions.Deleted) {
                location.reload();
            }
            else {
                //This message is sent by the Books page when a new filter is selected,
                //but before the selection is written to the database.
                //Allow time for the write before calling setCurrentBookFilter
                setTimeout(function () { setCurrentBookFilter() }, 1000);
            }
            break;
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

function setCurrentBookFilter() {
    const owner = getCookie('BIRL_DataOwner');

    //Get the current Books filter, if any, from the database

    fetch(`/api/books/filter/${owner}`, {
        method: 'get'
    }).then((response) => response.ok ? response.text() : Promise.reject("Could not get filter")
    ).then((response) => {
        //Make everything visible
        let invisibles = document.querySelectorAll('*.invisible') as NodeListOf<HTMLElement>
        invisibles.forEach(el => {
            el.classList.remove('invisible')
        })

        if (response != '') {
            //There's a filter
            const filter = JSON.parse(response);
            const collapse = document.getElementById(`collapse${filter.groupId}`);
            const deleteLink = collapse.querySelector('a');
            deleteLink?.classList.add('invisible');

            //locate the filter row
            const currentRow = document.getElementById(`filterRowId_${filter.groupId}_${filter.filterId}`) as HTMLTableRowElement

            if (currentRow != null) {
                //Disappear the select element and delete button
                invisibles = currentRow.querySelectorAll(`select,button[type="submit"]`);
                invisibles.forEach(el => el.classList.add('invisible'));
            }
        }
    }).catch((error) => {
        console.error(error)
    });
}

function Initialize() {
    if (document.getElementById('IsPostBack')) {
        setDirty(false);

        bcConfigChanged.postMessage(new ConfigMessage(configItems.Filters));

        setTimeout(function () { self.close(); }, 1000); //Allow time to send the messages
    }
    else {
        setCurrentBookFilter();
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
