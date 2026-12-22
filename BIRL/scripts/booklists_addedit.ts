import { getElementById, rejectPromise, broadcastChannel, dataActions, BIRLMessage, dataItems, jsontype, getPathFromApiName, ReplaceStrings } from "globals";

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    jsonQtys = getElementById<HTMLInputElement>('jsonQtys')!,
    tblQtysBody = getElementById<HTMLTableElement>('tblQtys')!.tBodies[0],
    addQtyBtn = getElementById<HTMLButtonElement>('addQty')!,
    modalQty = getElementById<HTMLDivElement>('modalQty')!,
    modalTitle = getElementById('modalTitle')!,
    listId = +getElementById<HTMLInputElement>('booklist_ListId')!.value,
    ownerId = getElementById<HTMLInputElement>('booklist_OwnerId')!.value,
    rankEl = getElementById<HTMLInputElement>('rank')!,
    qtyEl = getElementById<HTMLInputElement>('qty')!,
    btnOk = getElementById<HTMLButtonElement>('btnOk')!
    ;

let lastFocused: HTMLElement | null = document.querySelector('[autofocus]');

let action: string;

function Initialize() {
    tblQtysBody.onclick = TblClicked;
    addQtyBtn.onclick = addQty;
    btnOk.onclick = add_update_qtys;
    rankEl.onblur = inputBlur;
    qtyEl.onblur = inputBlur;
    document.querySelectorAll<HTMLElement>('input:not(#rank, #qty), textarea, select').forEach(el => {
        el.addEventListener('focus', () => { lastFocused = el });
        el.addEventListener('change', () => setDirty());
    });
    document.querySelector<HTMLButtonElement>('button.btn-save')!.onclick = notLeaving;
    document.querySelector<HTMLButtonElement>('button.btn-cancel')!.onclick = Cancel;

    window.addEventListener('focus', () => { setTimeout(() => { lastFocused?.focus() }, 100) });

    window.addEventListener('beforeunload', BeforeWeGo);
}

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", Initialize)
}
else {
    // `DOMContentLoaded` has already fired
    Initialize()
}

function inputBlur(evt: Event) {
    const el = evt.target as HTMLInputElement;
    el.reportValidity();
}

function TblClicked(evt: Event) {
    const target = evt.target as Element | null;
    if (!target) return;
    let btn = target.closest(`button`) as HTMLButtonElement;
    let rankBtn = btn;

    if (btn) {
        if (btn.dataset?.listId == undefined) { //Delete button clicked
            rankBtn = btn.parentElement!.previousElementSibling!.previousElementSibling!.firstElementChild as HTMLButtonElement;
            deleteQty(+rankBtn.dataset.listId!, +rankBtn.textContent);
        }
        else {
            let qty = parseInt(rankBtn.parentElement!.nextElementSibling!.textContent);
            editQty(+rankBtn.dataset.listId!, +rankBtn.textContent, qty);
        }
    }
}
async function add_update_qtys() {
    if (rankEl.checkValidity() && qtyEl.checkValidity()) {
        GetModal(modalQty).hide();

        const path = await getPathFromApiName('UpdateQtys');
        let url = ReplaceStrings(path!, [['{ListId}', listId.toString()], ['{OwnerId}', ownerId], ['{Rank}', rankEl.value], ['{Qty}', '']]);
        const qty = parseInt(qtyEl.value);
        if (!isNaN(qty)) {
            url += qty.toString();
        }

        fetch(url, {
            method: 'put',
            headers: {
                "Content-type": jsontype,
            },
            body: jsonQtys.value
        }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
        ).then((data) => {
            jsonQtys.value = data

            //See if this was an edit
            let editRow: HTMLTableRowElement | null = null;
            const editBtns = document.querySelectorAll<HTMLButtonElement>('button[title="Edit"]');
            editBtns.forEach(btn => {
                if (btn.textContent === rankEl.value) {
                    editRow = btn.closest('tr')!;
                    editRow.cells[1].textContent = qtyEl.value; //Update the qty
                    return;
                }
            })

            if (!editRow) { //Add row off-DOM to table body

                const newRow = document.createElement('tr');
                newRow.innerHTML =
                    `<td><button type="button" title="Edit" data-list-id="${listId.toString()}">${rankEl.value}</button></td>` +
                    `<td>${qtyEl.value}</td>` +
                    '<td><button type="button" class="btn btn-trash" aria-label="Delete" title="Delete"><svg class="icon"><use href="#trash"></use></svg></button></td>'

                tblQtysBody.appendChild(newRow); //Bring the new row into the DOM

                //Re-sort the rows by Rank to position the new row
                const rows = Array.from(tblQtysBody.rows);

                rows.sort((a, b) => {
                    const x = a.cells[0].firstElementChild!.textContent;
                    const y = b.cells[0].firstElementChild!.textContent;
                    return x.localeCompare(y);
                });

                rows.forEach(row => tblQtysBody.appendChild(row));

                newRow.scrollIntoView();
            }

            bcDataChanged.postMessage(new BIRLMessage(dataItems.ListQty, dataActions.Updated, listId, ownerId));

        }).catch((error) => {
            console.error(error)
            alert(error)
        });
    }
}

function addQty() {
    modalTitle.textContent = 'Add Qty';
    rankEl.disabled = false;
    rankEl.value = '';
    qtyEl.value = '';
    GetModal(modalQty).show();
    rankEl.focus();
    action = dataActions.Added;
}

function editQty(listId: number, rank: number, qty: number) {
    modalTitle.textContent = 'Edit Qty';
    GetModal(modalQty).show();
    qtyEl.focus();
    rankEl.value = rank.toString();
    rankEl.disabled = true;
    qtyEl.value = isNaN(qty) ? '' : qty.toString();
    action = dataActions.Updated;
}

async function deleteQty(listId: number, rank: number) {
    const path = await getPathFromApiName('DeleteQty');
    let url = ReplaceStrings(path!, [['{ListId}', listId.toString()], ['{OwnerId}', ownerId], ['{Rank}', rank.toString()]]);

    fetch(url, {
        method: 'put',
        headers: {
            "Content-type": jsontype,
        },
        body: jsonQtys.value
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
    ).then((data) => {
        jsonQtys.value = data

        let deleteRow: HTMLTableRowElement;
        const editBtns = document.querySelectorAll<HTMLButtonElement>('button[title="Edit"');
        editBtns.forEach(btn => {
            if (btn.textContent === rank.toString()) {
                deleteRow = btn.parentElement!.parentElement as HTMLTableRowElement;
                deleteRow.remove();
                return;
            }
        })

        bcDataChanged.postMessage(new BIRLMessage(dataItems.ListQty, dataActions.Deleted, listId, ownerId));

    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

