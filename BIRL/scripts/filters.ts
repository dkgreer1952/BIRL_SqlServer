import { broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, parseBool, rejectPromise } from 'globals'

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),
    accordion = document.getElementById('filtersAccordion')!,
    cookieName = document.querySelector<HTMLElement>(`[data-cookie-name]`)!.dataset.cookieName!,
    dataOwner = getCookie(cookieName);

let showGroup = parseBool(document.querySelector<HTMLElement>(`[data-show-filter-group]`)!.dataset.showFilterGroup!);
let openGroup: any;

bcDataChanged.onmessage = (messageEvent) => {
    const birlMsg = messageEvent.data as BIRLMessage
    switch (birlMsg.item) {
        case dataItems.FilterGroup:
            if (getCookie(cookieName) == dataOwner) { //If the DataOwner has changed since this page was loaded, ignore this message
                if (birlMsg.action == dataActions.Deleted) {
                    location.reload();
                }
                else {
                    setCurrentBookFilter();
                }
            }
            break;
    }
}


bcConfigChanged.onmessage = (messageEvent) => {
    const configMsg = messageEvent.data as ConfigMessage;
    switch (configMsg.item) {
        case configItems.ShowFilterGroup: showGroup = configMsg.checked!; setCurrentBookFilter(); break;
        case configItems.Banner: setBanner(); break;
    };
};

const submitBtns = document.querySelectorAll<HTMLButtonElement>(`button[type="submit"]`)
submitBtns.forEach(btn => btn.onclick = notLeaving)

//Use event delegation to copy any filter query with a single listener and handler
//https://www.geeksforgeeks.org/javascript/event-delegation-in-javascript/

accordion.onchange = () => setDirty();

accordion.onclick = (evt) => {
    const btn = (evt.target as HTMLElement).closest(`button[data-group]`)
    if (btn != null) {
        const query = btn.parentElement!.previousElementSibling!.firstElementChild as HTMLTextAreaElement

        if (query != null) {
            navigator.clipboard.writeText(query.value)

            GetToast(document.getElementById('clipboardToast')).show();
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

    //Get the current Books filter, if any, from the database
    const url = `/api/getfilter/${dataOwner}`;
    fetch(url, {
        method: 'get'
    }).then((response) => response.ok ? response.status == 204 ? null : response.json() : rejectPromise(response, url))
    .then((filter) => {

        //Make everything visible
        let invisibles = document.querySelectorAll('*.invisible');
        invisibles.forEach(el => {
            el.classList.remove('invisible')
        })

        //Clear the original filter row indicator
        document.querySelector(`tr.currentrow`)?.classList.remove('currentrow');

        if (filter) {
            //There's a filter
            const collapseEl = document.getElementById(`collapse${filter.groupId}`)!;
            if (showGroup) {
                const collapseObj = GetCollapse(collapseEl); //Get the Bootstrap wrapper object for this element
                if (collapseObj != openGroup) {
                    openGroup?.hide(); //Collapse any previously opened group
                    openGroup = collapseObj;
                }
                collapseObj.show();  //Expand the accordion for this group
            }

            //Prevent parent group deletion
            collapseEl.querySelector('a')?.classList.add('invisible');

            //locate the filter row
            const filterRow = document.getElementById(`filterRowId_${filter.groupId}_${filter.filterId}`);

            if (filterRow != null) {
                //Disappear the filter's select element and delete button
                filterRow.querySelectorAll(`select,button.btn-trash`).forEach(el => el.classList.add('invisible'));

                //Set the indicator on this row
                filterRow.classList.add('currentrow');
            }
        }
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function Initialize() {
    if (document.getElementById('IsPostBack')) {
        setDirty(false);

        bcConfigChanged.postMessage(new ConfigMessage(configItems.Filters));

        self.close();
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
