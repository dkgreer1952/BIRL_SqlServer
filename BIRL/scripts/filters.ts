import { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, parseBool } from "./globals.js"

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    accordion = document.getElementById('filtersAccordion');

let showGroup = parseBool(document.querySelector<HTMLElement>(`[data-show-filter-group]`).dataset.showFilterGroup);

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
                setTimeout(function () { setCurrentBookFilter() }, 500);
            }
            break;
    }
}

bcConfigChanged.onmessage = (messageEvent) => {
    const configMsg = messageEvent.data as ConfigMessage;
    switch (configMsg.item) {
        case configItems.ShowFilterGroup: showGroup = configMsg.checked; setCurrentBookFilter(); break;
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

            GetToast(document.getElementById('clipboardToast')).show()
        }
    }
}

/*
*   If the Books page is currently using a filter, this page may not change the group
*   to which the filter is assigned, nor may the filter be deleted.  
*   Additionally, the filter's parent group may not be deleted.
*   Doing so would "orphan" the Books page filter, however, the filter description and/or query
*   may be edited while the Books page is using it. The Books page will be reloaded
*   using the updated query.
*/
function setCurrentBookFilter() {
    const owner = getCookie('BIRL_DataOwner');

    //Get the current Books filter, if any, from the database

    fetch(`/api/books/filter/${owner}`, {
        method: 'get'
    }).then((response) => response.ok ? response.text() : Promise.reject("Could not get filter")
    ).then((response) => {
        //Make everything visible
        let invisibles = document.querySelectorAll('*.invisible') as NodeListOf<HTMLElement>;
        invisibles.forEach(el => {
            el.classList.remove('invisible')
        })

        //Clear the original filter row indicator
        document.querySelector(`tr.currentrow`)?.classList.remove('currentrow');

        if (response != '') {
            //There's a filter
            const filter = JSON.parse(response);
            const collapseId = `collapse${filter.groupId}`;
            const collapse = document.getElementById(collapseId);
            if (showGroup) {
                GetCollapse(collapse).show(); //Expand the accordion for this group
            }

            //Prevent parent group deletion
            collapse.querySelector('a')?.classList.add('invisible');

            //locate the filter row
            const filterRow = document.getElementById(`filterRowId_${filter.groupId}_${filter.filterId}`) as HTMLTableRowElement;

            if (filterRow != null) {
                //Disappear the filter's select element and delete button
                invisibles = filterRow.querySelectorAll(`select,button.btn-trash`);
                invisibles.forEach(el => el.classList.add('invisible'));

                //Set the indicator on this row
                filterRow.classList.add('currentrow');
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
