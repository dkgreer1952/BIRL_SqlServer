import { broadcastChannel, configChannel, dataItems, configItems, BIRLMessage, ConfigMessage, getElementById, rejectPromise, sortIndicator } from 'globals'
const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),

    selectedList = getElementById<HTMLSelectElement>('selectedList'),
    rankList = getElementById<HTMLSelectElement>('rankList'),
    qtyList = getElementById<HTMLSelectElement>('qtyList'),

    reportUrl = '/Reports/BooksByListAndRank'
    ;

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
            case dataItems.DataOwner:
                selectedList.value = rankList.value = qtyList.value = '0';
                ReloadReport();
                break;
            case dataItems.ListQty:
            case dataItems.Booklist:
            case dataItems.Book: UpdateReport(birlMsg.owner); break;
            default:
        }
    }

    selectedList.onchange = ReloadReport;
    rankList.onchange = ReloadReport;
    qtyList.onchange = ReloadReport;

    const sortHeaders = document.querySelectorAll<HTMLButtonElement>(`table thead button`);
    sortHeaders.forEach(btn => {
        btn.onclick = () => sortTable(btn.dataset.sortOrder);
    })

    const url = new URL(window.location.href);
    const currentSortOrder = url.searchParams.get('sortOrder');

    const sortBtn = document.querySelector<HTMLButtonElement>(`[data-sort-asc="${currentSortOrder}"], [data-sort-desc="${currentSortOrder}"]`);
    if (sortBtn) {
        sortBtn.classList.add(sortIndicator(currentSortOrder, sortBtn.dataset.sortAsc, sortBtn.dataset.sortDesc, sortBtn.dataset.sortType))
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

function ReloadReport() {
    let url = `${reportUrl}/${selectedList.value}/${rankList.value}/${qtyList.value}`;

    location.replace(url);
}

function UpdateReport(Owner: string) {
    //re-draw the entire table in situ (not the same as a reload. Scroll position remains intact)

    const theTable = getElementById<HTMLTableElement>('theTbl');

    //Gather and pass current filter values
    const listId = +selectedList.value;
    const rank = +rankList.value
    const qty = +qtyList.value

    let url = `?handler=BooksByListAndRankUpdate&ownerId=${Owner}&listId=${listId}&rank=${rank}&qty=${qty}`;
    return fetch(url)
        .then((response) => response.ok ? response.text() : rejectPromise(response, url)
        ).then((html) => {
            theTable.innerHTML = html
            ActivateTooltips()
        }).catch((error) => {
            console.error(error)
            alert(error)
        });
}