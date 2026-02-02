import { broadcastChannel, configChannel, dataItems, configItems, getElementById } from 'globals'
const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel);

const selectedList = getElementById<HTMLSelectElement>('selectedList');
const rankList = getElementById<HTMLSelectElement>('rankList');
const qtyList = getElementById<HTMLSelectElement>('qtyList');
const reportUrl = '/Reports/BooksByListAndRank/';

function Initialize() {
    ActivateTooltips();

    bcConfigChanged.onmessage = (messageEvent) => {
        const data = messageEvent.data
        switch (data.item) {
            case configItems.Banner: setBanner(); break;
        };
    };

    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data;
        switch (birlMsg.item) {
            case dataItems.DataOwner:
            case dataItems.Book:
            case dataItems.Booklist: location.href = reportUrl + selectedList.value + '/' + rankList.value + '/' + qtyList.value; break;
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
