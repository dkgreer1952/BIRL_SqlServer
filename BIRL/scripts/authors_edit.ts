import { broadcastChannel, configChannel, jsontype, BIRLMessage, dataItems, configItems, getElementById, ConfigMessage, rejectPromise, getPathFromApiName, ReplaceStrings } from 'globals';
import { WikiName, GoodReads } from 'search_lib';

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),
    descriptionEl = getElementById<HTMLTextAreaElement>('Author_Description')!;

let lastFocused: HTMLElement | null = document.querySelector('[autofocus]');

function Initialize() {
    bcDataChanged.onmessage = (messageEvent) => {
        const birlMsg = messageEvent.data as BIRLMessage
        switch (birlMsg.item) {
            case dataItems.Book: UpdateNumBooks(birlMsg.owner!); break;
        }
    };

    bcConfigChanged.onmessage = (messageEvent) => {
        const configMsg = messageEvent.data as ConfigMessage;
        switch (configMsg.item) {
            case configItems.Banner: setBanner(); break;
        };
    };

    descriptionEl.onpaste = (event) => {
        event.preventDefault();
        stripRefs(event.clipboardData!.getData('text')).then((noRefs) => {
            pasteText(noRefs);
        })
    }

    descriptionEl.ondrop = (event) => {
        event.preventDefault();
        stripRefs(event.dataTransfer!.getData('text')).then((noRefs) => {
            pasteText(noRefs);
        })
    }

    const inputEls = document.querySelectorAll<HTMLElement>('input:not(#NoUpdateModDate), textarea');
    inputEls.forEach(input => {
        input.addEventListener('focus', () => { lastFocused = input });
        input.addEventListener('change', () => setDirty());
    });

    const submitBtns = document.querySelectorAll<HTMLButtonElement>(`button[type="submit"]`)
    submitBtns.forEach(btn => btn.onclick = notLeaving)

    document.querySelector<HTMLButtonElement>('button.btn-cancel')!.onclick = Cancel;

    getElementById<HTMLButtonElement>('btnWiki')!.onclick = () => 
        WikiName(getElementById<HTMLInputElement>('Author_AuthorName')!.value)

    getElementById<HTMLButtonElement>('btnGoodreads')!.onclick = () =>
        GoodReads(undefined, getElementById<HTMLInputElement>('Author_AuthorName')!.value)

    window.addEventListener('focus', () => { setTimeout(() => { lastFocused?.focus(); }, 100) });
    window.addEventListener('beforeunload', BeforeWeGo);

}

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", Initialize)
}
else {
    // `DOMContentLoaded` has already fired
    Initialize()
}

async function stripRefs(instr: string) {
    let outstr = '';

    try {
        const url = await getPathFromApiName('StripRefs');

        if (url != null) {
            outstr = await fetch(url, {
                method: 'post',
                headers: {
                    "Content-type": jsontype
                },
                body: JSON.stringify(instr)
            }).then((response) => response.ok ? response.text() : rejectPromise(response, url)).then((noRefs) => noRefs)
        }
    }
    catch (error) {
        console.error(error)
        alert(error)
    }
    finally {
        return outstr;
    }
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

async function UpdateNumBooks(owner: string) {
    const theLink = getElementById<HTMLAnchorElement>('numBooks')!;
    const authorId = getElementById<HTMLInputElement>('Author_AuthorId')!.value;

    try {
        const path = await getPathFromApiName('GetNumBooksForAuthor');

        if (path) {
            const params = [['{AuthorId}', authorId], ['{Ownerid}', owner]];
            const url = ReplaceStrings(path, params);
            const numbooks = await fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url))
                .then((num) => num as number)
            theLink.textContent = numbooks.toString();
        }
    }
    catch (error) {
        console.error(error)
        alert(error)
    }
}
