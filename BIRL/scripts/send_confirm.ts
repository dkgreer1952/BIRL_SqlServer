import { broadcastChannel, BIRLMessage } from "./globals.js"

const bcDataChanged = new BroadcastChannel(broadcastChannel);

const theDiv = document.getElementById('confirm');

document.addEventListener("DOMContentLoaded", () => {
    bcDataChanged.postMessage(new BIRLMessage(theDiv.dataset.item, theDiv.dataset.action, parseInt(theDiv.dataset.id), theDiv.dataset.owner ));

    setTimeout(function () { self.close(); }, 1000);
});

