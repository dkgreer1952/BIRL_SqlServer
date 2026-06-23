import { configChannel, ConfigMessage, configItems } from 'globals'
const bcConfigChanged = new BroadcastChannel(configChannel);

bcConfigChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data;
    switch (data.item) {
        case configItems.Banner: setBanner(); break;
    };
};

function Initialize() {
    if (document.getElementById('IsPostBack')!) {
        setDirty(false);

        bcConfigChanged.postMessage(new ConfigMessage(configItems.Sorting));

        setTimeout(function () { self.close(); }, 1000); //Allow time to send the messages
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

document.querySelector<HTMLTableElement>('#tblContainer table')!.tBodies[0].onchange = () => setDirty();
document.querySelector<HTMLButtonElement>('button.btn-save')!.onclick = notLeaving
document.querySelector<HTMLButtonElement>('button.btn-cancel')!.onclick = Cancel

window.onbeforeunload = BeforeWeGo
