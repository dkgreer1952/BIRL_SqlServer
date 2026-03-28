import { configChannel, configItems, ConfigMessage, getElementById } from 'globals'

const bcConfigChanged = new BroadcastChannel(configChannel);

document.querySelector<HTMLTableElement>('table.options')!.onchange = () => setDirty()
document.getElementById('btnConfigSave')!.onclick = notLeaving
document.querySelector<HTMLButtonElement>('button.btn-cancel')!.onclick = Cancel

window.onbeforeunload = BeforeWeGo

function Initialize() {
    const postBack = document.getElementById('IsPostBack');
    if (postBack) {
        setDirty(false);
        const chkBoxes = document.querySelectorAll<HTMLInputElement>(`input[type="checkbox"]:not([hidden])`);
        let origVal;
        chkBoxes.forEach(chkBox => {
            origVal = getElementById<HTMLInputElement>(`${chkBox.id + 'Original'}`)!.checked
            if (chkBox.checked != origVal) {
                switch (chkBox.id) {
                    case 'chkDescriptions': bcConfigChanged.postMessage(new ConfigMessage(configItems.DescPopup, chkBox.checked)); break;
                    case 'chkQueries': bcConfigChanged.postMessage(new ConfigMessage(configItems.QueryPopup , chkBox.checked)); break;
                    case 'chkBookCover': bcConfigChanged.postMessage(new ConfigMessage(configItems.BookCover, chkBox.checked)); break;
                    case 'chkShowFilterGroup': bcConfigChanged.postMessage(new ConfigMessage(configItems.ShowFilterGroup, chkBox.checked)); break;
                    case 'chkColumnCounts': bcConfigChanged.postMessage(new ConfigMessage(configItems.ShowColumnCounts, chkBox.checked, undefined, postBack.dataset.owner)); break;
              };
            }
        });

        const inputs = document.querySelectorAll<HTMLInputElement>(`input[id]:not([type="checkbox"],[hidden])`);
        inputs.forEach(input => {
            origVal = getElementById<HTMLInputElement>(`${input.id + 'Original'}`)!.value
            if (input.value != origVal) {
                switch (input.id) {
                    case 'MaxAuthorsFetch': bcConfigChanged.postMessage(new ConfigMessage(configItems.MaxAuthors, false, input.value)); break;
                    case 'MaxBooksFetch': bcConfigChanged.postMessage(new ConfigMessage(configItems.MaxBooks, false, input.value)); break;
                    case 'Banner': bcConfigChanged.postMessage(new ConfigMessage(configItems.Banner, false, input.value)); break;
                };
            }
        })

        self.close();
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
