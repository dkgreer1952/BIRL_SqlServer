import { getElementById, FetchError } from "globals";

const
    jsonQtys = getElementById<HTMLInputElement>('jsonQtys'),
    tblQtysBody = getElementById<HTMLTableElement>('tblQtys').tBodies[0],
    addQtyBtn = getElementById<HTMLButtonElement>('addQty'),
    modalQty = getElementById<HTMLDivElement>('modalQty'),
    modalTitle = getElementById('modalTitle'),
    listId = +getElementById<HTMLInputElement>('booklist_ListId')?.value,
    ownerId = getElementById<HTMLInputElement>('booklist_OwnerId').value,
    rankEl = getElementById<HTMLInputElement>('rank'),
    qtyEl = getElementById<HTMLInputElement>('qty'),
    btnOk = getElementById<HTMLButtonElement>('btnOk'),
    token = document.querySelector<HTMLInputElement>('[name="__RequestVerificationToken"]').value
    ;

function Initialize() {
    tblQtysBody.onclick = TblClicked;
    addQtyBtn.onclick = addQty;
    btnOk.onclick = add_update_qtys;
    rankEl.onblur = inputBlur;
    qtyEl.onblur = inputBlur;
}

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", Initialize)
}
else {
    // `DOMContentLoaded` has already fired
    Initialize()
}
function inputBlur(evt) {
    const el = evt.target as HTMLInputElement;
    el.reportValidity();
}
function TblClicked(evt) {
    let btn = evt.target.closest(`button`) as HTMLButtonElement;
    let rankBtn = btn;

    if (btn) {
        if (btn.dataset?.listId == undefined) { //Delete button clicked
            rankBtn = btn.parentElement.previousElementSibling.previousElementSibling.firstElementChild as HTMLButtonElement;
            deleteQty(+rankBtn.dataset.listId, +rankBtn.textContent);
        }
        else {
            let qty = parseInt(rankBtn.parentElement.nextElementSibling.textContent);
            qty = isNaN(qty) ? null : qty;
            editQty(+rankBtn.dataset.listId, +rankBtn.textContent, qty);
        }
    }
}

function ShowQtys() {
    const url = '?handler=ShowQtysPartial'
    fetch(url, {
        method: 'post',
        headers: {
            "Content-type": 'application/json',
            "RequestVerificationToken": token
        },
        body: jsonQtys.value
    }).then((response) => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
    ).then((html) => {
        tblQtysBody.innerHTML = html
        tblQtysBody.scrollTo(0, 0)
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}
function add_update_qtys() {
    if (rankEl.checkValidity() && qtyEl.checkValidity()) {
        setDirty();
        GetModal(modalQty).hide();

        let url = `/api/lists/updateqtys/${listId}/${ownerId}/${+rankEl.value}`;
        const qty = parseInt(qtyEl.value);
        if (!isNaN(qty)) {
            url += `/${qty}`
        }

        fetch(url, {
            method: 'put',
            headers: {
                "Content-type": 'application/json',
            },
            body: jsonQtys.value
        }).then((response) => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
        ).then((data) => {
            jsonQtys.value = data
            ShowQtys();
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
}

function editQty(listId: number, rank: number, qty?: number) {
    modalTitle.textContent = 'Edit Qty';
    GetModal(modalQty).show();
    qtyEl.focus();
    rankEl.value = rank.toString();
    rankEl.disabled = true;
    qtyEl.value = qty != null ? qty.toString() : '';
}

function deleteQty(listId: number, rank: number) {
    setDirty();

    let url = `/api/lists/deleteqty/${listId}/${ownerId}/${rank}`;

    fetch(url, {
        method: 'put',
        headers: {
            "Content-type": 'application/json',
        },
        body: jsonQtys.value
    }).then((response) => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
    ).then((data) => {
        jsonQtys.value = data
        ShowQtys();
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

