import { broadcastChannel, configChannel, dataItems, configItems, BIRLMessage, ConfigMessage, getElementById, rejectPromise } from 'globals'
const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    selectedList = getElementById<HTMLSelectElement>('selectedList'),
    rankList = getElementById<HTMLSelectElement>('rankList'),
    qtyList = getElementById<HTMLSelectElement>('qtyList'),
    reportUrl = '/Reports/BooksByListAndRank/',
    token = document.querySelector<HTMLInputElement>('[name="__RequestVerificationToken"]').value;
class BooksByListAndRankModelItem {
    listName: string
    listId: string
    listDescription: string
    rank?: number
    numBooks: number
    qty: number
    ownerId: string
}

function Initialize() {
    ActivateTooltips();

    bcConfigChanged.onmessage = (messageEvent) => {
        const data = messageEvent.data as ConfigMessage
        switch (data.item) {
            case configItems.Banner: setBanner(); break;
        };
    };

    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data as BIRLMessage;
        switch (birlMsg.item) {
            case dataItems.DataOwner: location.href = reportUrl + selectedList.value + '/' + rankList.value + '/' + qtyList.value; break;
            case dataItems.Book: BookUpdated(birlMsg.id, birlMsg.owner); break;
            case dataItems.Booklist: ListUpdated(birlMsg.id, birlMsg.owner); break;
            default:
        }
    }

    selectedList.onchange = () => {
        location.href = reportUrl + selectedList.value + '/' + rankList.value + '/' + qtyList.value;
    };

    rankList.onchange = () => {
        location.href = reportUrl + selectedList.value + '/' + rankList.value + '/' + qtyList.value;
    }

    qtyList.onchange = () => {
        location.href = reportUrl + selectedList.value + '/' + rankList.value + '/' + qtyList.value;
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
function ListUpdated(ListId: number, Owner: string) {
    //Fetch new row data for all rows with this ListId...
    const url = `/api/lists/updatebooksandqtys/${Owner}/${ListId}`
    fetch(url, {
        method: 'get',
    }).then((response) => response.ok ? response.json() : rejectPromise(response, url)
    ).then((data) => {
        const results = data as BooksByListAndRankModelItem[]
        //Then locate and update each row with the new data.

        const rows = document.querySelectorAll<HTMLTableRowElement>(`tr[data-list-id="${ListId}"]`)

        rows.forEach(row => {
            if (row.cells[1].textContent.length > 0) {
                const newVals = results.find((item) => item.rank == +row.cells[1].textContent);
                if (newVals != null) {
                    row.cells[2].textContent = newVals.numBooks.toString();
                    row.cells[3].textContent = newVals.qty?.toString();
                }
            }
        })
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}
function BookUpdated(BookId: number, Owner: string) {
    //Refresh the entire table

    const theTable = getElementById<HTMLTableElement>('theTbl');

    const listId = +selectedList.value;
    const rank = +rankList.value
    const qty = +qtyList.value

    let url = `?handler=Report&ownerId=${Owner}&listId=${listId}&rank=${rank}&qty=${qty}`;
    return fetch(url, {
        method: 'post',
        headers: {
            "Content-type": 'application/json',
            "RequestVerificationToken": token
        },
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
    ).then((html) => {
        theTable.innerHTML = html
        ActivateTooltips()
    }).catch((error) => {
        console.error(error)
        alert(error)
    });

}