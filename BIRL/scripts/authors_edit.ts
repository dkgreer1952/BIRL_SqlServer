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
    const url = `?handler=StripRefs`;
    let outstr = '';
    await fetch(url, {
        method: 'post',
        headers: {
            "Content-type": 'application/json',
            "RequestVerificationToken": token
        },
        body: JSON.stringify(instr)
    }).then((response) => response.ok ? response.json() : Promise.reject(FetchError(url, response.status))
    ).then((noRefs) => {
        outstr = noRefs;
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
    return outstr;
}

descriptionEl.onpaste = (event) => {
    event.preventDefault();
    stripRefs(event.clipboardData.getData('text')).then((noRefs) => {
        descriptionEl.value = noRefs;
        setDirty();
    })
}

descriptionEl.ondrop = (event) => {
    event.preventDefault();
    stripRefs(event.dataTransfer.getData('text')).then((noRefs) => {
        descriptionEl.value = noRefs;
        setDirty();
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
