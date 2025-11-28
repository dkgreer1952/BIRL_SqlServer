import { broadcastChannel, configChannel, BIRLMessage, dataItems, configItems, getElementById, FetchError, ConfigMessage } from 'globals'

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),
    descriptionEl = getElementById<HTMLTextAreaElement>('Author_Description'),
    token = document.querySelector<HTMLInputElement>('[name="__RequestVerificationToken"]').value;

bcDataChanged.onmessage = (messageEvent) => {
    const birlMsg = messageEvent.data as BIRLMessage
    switch (birlMsg.item) {
        case dataItems.Book: ShowNumBooks(); break;
    }
};

bcConfigChanged.onmessage = (messageEvent) => {
    const configMsg = messageEvent.data as ConfigMessage;
    switch (configMsg.item) {
        case configItems.Banner: setBanner(); break;
    };
};

async function stripRefs(instr: string) {
    const url = `/api/authors/striprefs`;
    let outstr = '';
    await fetch(url, {
        method: 'post',
        headers: {
            "Content-type": 'application/json',
            "RequestVerificationToken": token
        },
        body: JSON.stringify(instr)
    }).then((response) => response.ok ? response.text() : Promise.reject(FetchError(url, response.status))
    ).then((noRefs) => {
        outstr = noRefs;
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
    return outstr;
}
function pasteText(theText: string) {
    const start = descriptionEl.selectionStart; // Get caret start position
    const end = descriptionEl.selectionEnd; // Get caret end position

    // Insert the pasted text at the caret position
    const before = descriptionEl.value.substring(0, start);
    const after = descriptionEl.value.substring(end);

    descriptionEl.value = before + theText + after;

    // Move the caret to the end of the inserted text
    const newCaretPosition = start + theText.length;
    descriptionEl.setSelectionRange(newCaretPosition, newCaretPosition);

    setDirty();
}

descriptionEl.onpaste = (event) => {
    event.preventDefault();
    stripRefs(event.clipboardData.getData('text')).then((noRefs) => {
        pasteText(noRefs);
    })
}

descriptionEl.ondrop = (event) => {
    event.preventDefault();
    stripRefs(event.dataTransfer.getData('text')).then((noRefs) => {
        pasteText(noRefs);
    })
}

window.onbeforeunload = BeforeWeGo;

const inputEls = document.querySelectorAll('input, textarea') as NodeListOf<HTMLInputElement>
inputEls.forEach(input => input.onchange = () => setDirty())

const submitBtns = document.querySelectorAll(`button[type="submit"]`) as NodeListOf<HTMLButtonElement>
submitBtns.forEach(btn => btn.onclick = notLeaving)

document.querySelector<HTMLButtonElement>('button.btn-cancel').onclick = Cancel

getElementById<HTMLButtonElement>('btnWiki').onclick = () => {
    WikiName(getElementById<HTMLInputElement>('Author_AuthorName').value)
}

function ShowNumBooks() {
    const theLink = getElementById<HTMLAnchorElement>('numBooks');
    const ownerEl = getElementById<HTMLInputElement>('Author_Ownerid');
    const authorEl = getElementById<HTMLInputElement>('Author_Authorid');
    const url = `/api/authors/updatebooks/${authorEl.value}/${ownerEl.value}`
    fetch(url).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((numbooks) => {
        theLink.textContent = numbooks;
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}
