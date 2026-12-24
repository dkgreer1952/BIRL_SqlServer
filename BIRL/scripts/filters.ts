import {
    broadcastChannel, configChannel, BIRLMessage, ConfigMessage, dataItems, configItems, dataActions, parseBool, rejectPromise,
    getElementById, getPathFromApiName, ReplaceStrings
} from 'globals'

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),
    accordion = document.getElementById('filtersAccordion')!,
    cookieName = document.querySelector<HTMLElement>(`[data-cookie-name]`)!.dataset.cookieName!,
    dataOwner = getCookie(cookieName),
    addEditFilterModal = document.getElementById('addeditfiltermodal')!,
    addeditFilterGroupModal = document.getElementById('addeditfiltergroupmodal')!,
    deleteFilterModal = document.getElementById('deletefiltermodal')!,
    filterOrder = getElementById<HTMLInputElement>('filterorder')!,
    filterDescription = getElementById<HTMLInputElement>('filterdescription')!,
    filterQuery = getElementById<HTMLTextAreaElement>('filterquery')!,
    groupIdInput = getElementById<HTMLInputElement>('editgroupid')!,
    groupName = getElementById<HTMLInputElement>('groupname')!,
    groupOrder = getElementById<HTMLInputElement>('grouporder')!,
    addeditFilterModalTitle = getElementById<HTMLElement>('addeditfiltermodaltitle')!,
    addeditFilterGroupModalTitle = getElementById<HTMLElement>('addeditfiltergroupmodaltitle')!,
    groupSelect = getElementById<HTMLSelectElement>('selectfiltergroup')!,
    saveFilterButton = getElementById<HTMLButtonElement>('savefilter')!,
    deleteFilterButton = getElementById<HTMLButtonElement>('deleteFilter')!,
    saveGroupButton = getElementById<HTMLButtonElement>('savefiltergroup')!,
    chkExpandAll = getElementById<HTMLInputElement>('chkExpandAll')!
    ;

let showGroup = parseBool(document.querySelector<HTMLElement>(`[data-show-filter-group]`)!.dataset.showFilterGroup!);
let openGroup: any;

interface FilterGroup {
    createDate: string,
    filters: Date,
    groupId: number,
    groupName: string,
    modDate: Date,
    ownerId: string,
    sortOrder: number,
}
function Initialize() {
    setCurrentBookFilter();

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

    const collapses = document.querySelectorAll<HTMLElement>(".accordion-collapse");

    collapses.forEach((collapseEl) => {
        // 1. Apply hidden="until-found" to initially closed panels
        if (!collapseEl.classList.contains("show")) {
            collapseEl.setAttribute("hidden", "until-found");
        }

        // 2. Open the Bootstrap accordion when Ctrl+F finds a match inside
        collapseEl.addEventListener("beforematch", () => {
            GetCollapse(collapseEl).show();
        });

        // 3. Remove the attribute when opened manually or via search
        collapseEl.addEventListener("show.bs.collapse", () => {
            collapseEl.removeAttribute("hidden");
        });

        // 4. Re-apply the attribute once fully closed
        collapseEl.addEventListener("hidden.bs.collapse", () => {
            collapseEl.setAttribute("hidden", "until-found");
        });
    });

    bcConfigChanged.onmessage = (messageEvent) => {
        const configMsg = messageEvent.data as ConfigMessage;
        switch (configMsg.item) {
            case configItems.ShowFilterGroup: showGroup = configMsg.checked!; setCurrentBookFilter(); break;
            case configItems.Banner: setBanner(); break;
        };
    };

    chkExpandAll.onchange = (evt) => {
        console.log(`Expand all changed to ${chkExpandAll.checked}`);
        if (chkExpandAll.checked) {
            ExpandAll();
        } else {
            CollapseAll();
        }
    }

    //Use event delegation to copy any filter query with a single listener and handler
    //https://www.geeksforgeeks.org/javascript/event-delegation-in-javascript/

    accordion.onclick = async (evt) => {
        const btn = (evt.target as HTMLElement).closest('button:not(*.accordion-button),[data-clipboard]') as HTMLButtonElement;

        if (btn != null) {

            if (btn.dataset.editGroup) {

                const groupId = +btn.dataset.editGroup!;
                groupIdInput.value = groupId.toString();

                const accordianHeader = getElementById(`heading${groupId}`)!;
                const accordianCollapse = getElementById(`collapse${groupId}`)!;
                groupName.value = accordianHeader.querySelector('span')!.textContent;
                groupOrder.value = accordianCollapse.querySelector('span.group-order')!.textContent;

                const groupOrderRow = groupOrder.closest('tr')!;
                groupOrderRow.style.display = btn.dataset.groupOrder == "1" ? 'none' : 'table-row';

                addeditFilterGroupModalTitle.textContent = 'Edit Group';

                GetModal(addeditFilterGroupModal).show();
                groupName.focus();
            }
            else if (btn.dataset.editFilter) {

                getElementById<HTMLInputElement>('editgroupid')!.value = btn.dataset.group!;
                getElementById<HTMLInputElement>('editfilterid')!.value = btn.dataset.editFilter!;
                const groupRow = getElementById<HTMLTableRowElement>('grouprow')!;
                groupRow.classList.remove('d-none');

                const row = btn.closest('tr')!;

                filterOrder.value = row.cells[0].textContent;
                filterDescription.value = row.cells[1].textContent;
                filterQuery.value = row.cells[2].textContent;

                addeditFilterModalTitle.textContent = 'Edit Filter';

                //Get the current Books filter, if any, from the database
                try {
                    const path = await getPathFromApiName('GetFilter');
                    const url = ReplaceStrings(path!, [['{OwnerId}', dataOwner!]]);
                    const filter = await fetch(url).then((response) => response.ok ? response.status == 204 ? null : response.json() : rejectPromise(response, url));
                    if (filter) {
                        if (+btn.dataset.group! == filter.groupId && +btn.dataset.editFilter! == filter.filterId) {
                            groupRow.classList.add('d-none'); //This is the active filter.  Hide the group row
                        }
                    }
                }
                catch (error) {
                    console.error(error)
                    alert(error)
                }

                populateGroupsSelect()
                    .then(() => {
                        groupSelect.value = btn.dataset.group!;
                    })
                    .catch((error) => {
                        console.error(error)
                        alert(error)
                    });

                GetModal(addEditFilterModal).show();
                filterOrder.focus();
            }
            else if (btn.dataset.addFilter) {

                getElementById<HTMLInputElement>('editgroupid')!.value = btn.dataset.group!;
                getElementById<HTMLInputElement>('editfilterid')!.value = '';

                filterOrder.value = '';
                filterDescription.value = '';
                filterQuery.value = '';
                filterOrder.value = '50';

                addeditFilterModalTitle.textContent = 'Add Filter';

                populateGroupsSelect()
                    .then(() => {
                        groupSelect.value = btn.dataset.group!;
                    })
                    .catch((error) => {
                        console.error(error)
                        alert(error)
                    });

                GetModal(addEditFilterModal).show();
                filterOrder.focus();
            }
            else if (btn.dataset.deleteFilter) {

                getElementById<HTMLInputElement>('editgroupid')!.value = btn.dataset.group!;
                getElementById<HTMLInputElement>('editfilterid')!.value = btn.dataset.deleteFilter!;
                getElementById<HTMLSpanElement>('deletefilterdescription')!.textContent = btn.closest('tr')!.cells[1].textContent;

                GetModal(deleteFilterModal).show();
            }
            else if (btn.dataset.clipboard) {

                const query = btn.textContent;

                if (query != null) {
                    navigator.clipboard.writeText(query)

                    GetToast(document.getElementById('clipboardToast')!).show();
                }
            }
        }
    }

    saveFilterButton.onclick = () => {
        //Gather required data
        const originalGroupId = +getElementById<HTMLInputElement>('editgroupid')!.value;
        const filterId = +getElementById<HTMLInputElement>('editfilterid')!.value;
        const newGroupId = +getElementById<HTMLSelectElement>('selectfiltergroup')!.value;

        const order = +filterOrder.value;
        const description = filterDescription.value;
        const query = filterQuery.value;

        saveFilter(originalGroupId, filterId, order, description, query, newGroupId)
            .then((_) => {
                if (newGroupId == originalGroupId) {
                    redrawGroupFilters(originalGroupId);
                }
                else {
                    location.reload(); //If the filter was moved to a different group, reload the page to show it in the new group
                }
            })
            .then((_) => setCurrentBookFilter())
            .catch((error) => {
                console.error(error)
                alert(error)
            });

        GetModal(addEditFilterModal).hide();
    }

    deleteFilterButton.onclick = () => {
        //Gather required data
        const groupId = +getElementById<HTMLInputElement>('editgroupid')!.value;
        const filterId = +getElementById<HTMLInputElement>('editfilterid')!.value;

        deleteFilter(groupId, filterId)
            .then((_) => redrawGroupFilters(groupId))
            .catch((error) => {
                console.error(error)
                alert(error)
            });

        GetModal(deleteFilterModal).hide();
    }

    saveGroupButton.onclick = () => {
        //Gather required data
        const groupId = groupIdInput.value == '' ? 0 : +groupIdInput.value;
        const accordianHeader = getElementById(`heading${groupId}`)!;
        const accordianCollapse = getElementById(`collapse${groupId}`)!;

        saveFilterGroup(groupId, groupName.value, +groupOrder.value)
            .then((_) => {
                if (groupId == 0) { //Adding new group
                    location.reload()
                }
                else { //Edit existing group
                    const originalGroupOrder = accordianCollapse.querySelector('.group-order')!.textContent;

                    if (originalGroupOrder != groupOrder.value) {
                        location.reload(); //Order changed
                    }
                    else {
                        //Order hasn't changed, so just update the group name in the header
                        accordianHeader.querySelector('span')!.textContent = groupName.value;
                        GetModal(addeditFilterGroupModal).hide();
                    }
                }
            })
            .catch((error) => {
                console.error(error)
                alert(error)
            });
    }

    getElementById<HTMLButtonElement>('addgroup')!.onclick = () => {
        getElementById<HTMLInputElement>('editgroupid')!.value = '';
        const groupOrderRow = groupOrder.closest('tr')!;
        groupOrderRow.style.display = 'table-row';

        groupName.value = '';
        groupOrder.value = '50';

        addeditFilterGroupModalTitle.textContent = 'Add Group';
        GetModal(addeditFilterGroupModal).show();
        groupName.focus();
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

/**
 * Expands all accordion groups
 */
function ExpandAll() {
    // Select all accordion collapse elements within the accordion
    const collapses = document.querySelectorAll<HTMLElement>(".accordion-collapse");

    // Show all of them
    collapses.forEach((collapse) => {
        GetCollapse(collapse).show();
    });
}

/**
 * Collapses all accordion groups
 */
function CollapseAll() {
    // Select all accordion collapse elements within the accordion
    const collapses = document.querySelectorAll<HTMLElement>(".accordion-collapse");

    // Hide all of them
    collapses.forEach((collapse) => {
        GetCollapse(collapse).hide();
    });
}

/**
 * Populates the groups select element in the modal with options from the server.
 */
async function populateGroupsSelect() {
    try {
        const path = await getPathFromApiName('GetGroups');
        const url = ReplaceStrings(path!, [['{OwnerId}', dataOwner!]]);

        groupSelect.innerHTML = ''; //Clear any existing options

        const fragment = document.createDocumentFragment();

        const groups: FilterGroup[] = await fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url));

        groups.forEach((group) => {
            fragment.appendChild(new Option(group.groupName, group.groupId.toString()));
        })

        groupSelect.appendChild(fragment);
    }
    catch (error) {
        console.error(error)
        alert(error)
    }
}

/**
 * Saves a filter.
 * 
 * @param groupId
 * @param filterId
 * @param order
 * @param description
 * @param query
 * @param newGroup
 * @returns
 */
async function saveFilter(groupId: number, filterId: number, order: number, description: string, query: string, newGroup: number) {
    //Call server code to save filter.
    try {
        const path = await getPathFromApiName('SaveFilter');
        const url = ReplaceStrings(path!, [['{OwnerId}', dataOwner!], ['{GroupId}', groupId.toString()], ['{FilterId}', filterId.toString()], ['{NewGroup}', newGroup.toString()]]);

        return await fetch(url, {
            method: 'put',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                order: order,
                description: description,
                query: query
            })
        }).then((response) => {
            if (response.ok) {
                bcConfigChanged.postMessage(new ConfigMessage(configItems.Filters)); //Notify other pages that the filter list has changed
                return Promise.resolve();
            }
            else {
                return rejectPromise(response, url);
            }
        });
    }
    catch (error) {
        console.error(error);
        alert(error);
    }
}

/**
 * Deletes a filter.
 * 
 * @param groupId
 * @param filterId
 * @returns
 */
async function deleteFilter(groupId: number, filterId: number) {
    //Call server code to delete filter.
    try {
        const path = await getPathFromApiName('DeleteFilter');
        const url = ReplaceStrings(path!, [['{OwnerId}', dataOwner!], ['{GroupId}', groupId.toString()], ['{FilterId}', filterId.toString()]]);
        return await fetch(url, {
            method: 'delete',
        }).then((response) => {
            return response.ok ? Promise.resolve() : rejectPromise(response, url);
        });
    }
    catch (error) {
        console.error(error);
        alert(error);
    }
}

/**
 * Saves a filter group.
 * 
 * @param groupId
 * @param name
 * @param order
 * @returns
 */
async function saveFilterGroup(groupId: number, name: string, order: number) {
    //Call server code to save filter group.
    try {
        const path = await getPathFromApiName('SaveFilterGroup');
        const url = ReplaceStrings(path!, [['{OwnerId}', dataOwner!], ['{GroupId}', groupId.toString()]]);
        return await fetch(url, {
            method: 'put',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                order: order,
                groupname: name
            })
        }).then((response) => {
            return response.ok ? Promise.resolve() : rejectPromise(response, url);
        });
    }
    catch (error) {
        console.error(error);
        alert(error);
    }
}

/**
 * Redraws the filters for a specific group.
 * 
 * @param groupId
 * @returns
 */
async function redrawGroupFilters(groupId: number) {
    //Get the parent div for this group

    const div = getElementById(`collapse${groupId}`) as HTMLDivElement;

    if (div != null) {
        //Locate the tbody for this group's filters
        const tbody = div.querySelector('tbody') as HTMLTableSectionElement;

        if (tbody != null) {
            //Call the server to generate the HTML for this group's filters, and replace the tbody with the new HTML
            return await fetch(`?handler=GroupFilters&ownerId=${dataOwner}&groupId=${groupId}`)
                .then((response) => response.ok ? response.text() : Promise.reject(new Error(`Failed to fetch filter list for group ${groupId}`)))
                .then((html) => {
                    tbody.innerHTML = html;
                    return Promise.resolve();
                });
        }
    }
    else {
        return Promise.reject(new Error(`Could not locate screen element for group ${groupId}`));
    }
}

/**
 * Sets the current Books filter, if any, from the database
 * @remarks
 * If the Books page is currently using a filter, this page may not change the group
 * to which the filter is assigned, nor may the filter be deleted.  
 * Additionally, the filter's parent group may not be deleted.
 * Doing so would "orphan" the Books page filter, however, the filter description and/or query
 * may be edited while the Books page is using it. The Books page will be reloaded
 * using the updated query.
 */
async function setCurrentBookFilter() {

    try {
        //Get the current Books filter, if any, from the database
        const path = await getPathFromApiName('GetFilter');
        const url = ReplaceStrings(path!, [['{OwnerId}', dataOwner!]]);
        const filter = await fetch(url).then((response) => response.ok ? response.status == 204 ? null : response.json() : rejectPromise(response, url));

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
    }
    catch (error) {
        console.error(error)
        alert(error)
    }
}

