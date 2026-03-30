import { broadcastChannel, configChannel, dataItems, configItems, BIRLMessage, ConfigMessage, setCookie, getElementById, dataActions } from 'globals'

const bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),
    appTitle = getElementById('appTitle')!,
    select = getElementById<HTMLSelectElement>('DataOwner');

function Initialize() {

    bcDataChanged.onmessage = (messageEvent) => {
        const data = messageEvent.data as BIRLMessage;
        switch (data.item) {
            case dataItems.DataOwner: location.reload(); break; //in case another instance of this page changes the DataOwner
        }
    }

    bcConfigChanged.onmessage = (messageEvent) => {
        const data = messageEvent.data as ConfigMessage;
        switch (data.item) {
            case configItems.Banner: setBanner(); break;
        };
    };

    //Allow the initial full title to be displayed for 3 seconds,
    //then fade it out, replace it with the acronym, and fade back in
    setTimeout(function () {
        appTitle.style.opacity = '0';

        appTitle.addEventListener('transitionend', function swapTitle() {
            appTitle.textContent = 'BIRL';
            appTitle.style.opacity = '1';
            appTitle.removeEventListener('transitionend', swapTitle);
        });
    }, 3000);

    if (select) {
        select.onchange = () => {
            setCookie(select.dataset.cookieName!, select.value, +select.dataset.cookieExp!);
            bcDataChanged.postMessage(new BIRLMessage(dataItems.DataOwner, dataActions.Updated));
            location.reload();
        }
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
