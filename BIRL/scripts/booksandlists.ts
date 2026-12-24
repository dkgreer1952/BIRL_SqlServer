import {
    broadcastChannel, configChannel, dataItems, configItems, getElementById, rejectPromise, dataActions, BIRLMessage, ConfigMessage, InitSort,
    AuthorRecord, getPathFromApiName, ReplaceStrings
} from 'globals'
import { GoodReads } from 'search_lib';

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),
    maxModAgeEl = getElementById<HTMLInputElement>('maxModAge')!,
    oldListAgeEl = getElementById<HTMLInputElement>('OldListAge')!,
    searchEl = getElementById<HTMLInputElement>('Search')!,
    booksTbl = getElementById<HTMLTableElement>('tblBooks')!,
    numBooks = getElementById<HTMLSpanElement>('numbooks')!;

function BooksClicked(evt: Event) {
    const target = evt.target as Element | null;
    if (target == null) return;

    const el = target.closest(`span[data-authorname]`) as HTMLElement | null;
    if (el != null) GoodReads(el.textContent ?? '', el.dataset.authorname ?? '');
}

document.getElementById('tblBooks')!.onclick = BooksClicked

const btnSearchIn = document.querySelectorAll<HTMLButtonElement>('button.dropdown-item:not(button.btn-theme)')
btnSearchIn.forEach(btn => btn.onclick = displayBusyIndicator)

const chkBox = getElementById<HTMLInputElement>('chkAllLists')!
chkBox.onchange = () => {
    let oldLists = document.querySelectorAll<HTMLTableRowElement>('.old-list')
    if (chkBox.checked) {
        oldLists.forEach(list => list.style.display = 'table-row')
        document.getElementById('heading')!.textContent = 'Books and All Lists'
    }
    else {
        oldLists.forEach(list => list.style.display = 'none')
        document.getElementById('heading')!.textContent = 'Books and Recent Lists'
    }
}

document.querySelector<HTMLButtonElement>('*.btn-save')!.onclick = async () => {
    let oldListAge = parseInt(oldListAgeEl.value);
    if (!isNaN(oldListAge) && oldListAge > 0) {
        const OwnerId = getCookie(booksTbl.dataset.cookieName!)!;
        //Persist the values
        try {
            const path = await getPathFromApiName('SaveListsReportSettings');
            const params = [['{OwnerId}', OwnerId], ['{oldListAge}', oldListAgeEl.value], ['{maxModAge}', maxModAgeEl.value]];
            const url = ReplaceStrings(path, params);

            await fetch(url, {
                method: 'put'
            }).then((response) => {
                if (response.ok) {
                    location.reload();
                    document.querySelector<HTMLButtonElement>(`*.btn-close`)!.click();
                }
                else {
                    return rejectPromise(response, url);
                }
            }
            );
        } catch (error) {
            console.error(error)
            alert(error)
        }
    }
    else {
        const labelOldListAge = document.querySelector(`[for="OldListAge"]`)!.textContent;
        getElementById('invalid')!.textContent = `${labelOldListAge} must be >= to 1`;
    }
}

function Initialize() {

    window.addEventListener('focus', () => {
        setTimeout(() => {
            searchEl.focus();
        }, 100)

    });

    ActivateTooltips();
    ActivatePopovers();

    const searchInBtns = document.querySelectorAll<HTMLButtonElement>('button[data-search-in]');
    searchInBtns.forEach(btn => {
        btn.onclick = () => search(btn.dataset.searchIn!);
    })

    const inputs = document.querySelectorAll<HTMLInputElement>('input');
    inputs.forEach(inputEl => {
        inputEl.onkeydown = (e) => {
            if (e.key === 'Enter') {
                search();
            }
        }
    })

    InitSort();

}

if (document.readyState === 'loading') {
    // Loading hasn't finished yet
    document.addEventListener("DOMContentLoaded", Initialize)
}
else {
    // `DOMContentLoaded` has already fired
    Initialize()
}
function buildUrl(searchIn?: string): string {
    const url = '/Reports/BooksAndLists';
    const searchParams = new URLSearchParams();

    if (searchEl.value.length > 0) {
        searchParams.append('Search', searchEl.value);

        if (searchIn && searchIn.length > 0) {
            searchParams.append('SearchIn', searchIn);
        }
    }

    return searchParams.size > 0 ? `${url}?${searchParams.toString()}` : url;
}

function search(searchIn?: string) {
    location.replace(buildUrl(searchIn));
}

async function UpdateAuthor(id: number, owner: string) {
    try {
        const path = await getPathFromApiName('GetAuthor');
        const params = [['{Id}', id.toString()], ['{OwnerId}', owner]];
        const url = ReplaceStrings(path!, params);
        const authorRecord: AuthorRecord = await fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url));
        let authors = document.querySelectorAll(`*[data-authorid="${id}"]`)
        authors.forEach(author => {
            author.textContent = authorRecord.nameAndRole
        })
    }
    catch (error) {
        console.error(error);
        alert(error);
    }
}

function DeleteAuthor(id: number) {
    let authors = document.querySelectorAll(`*[data-authorid="${id}"]`)
    authors.forEach(author => {
        author.parentElement!.remove();
    })
}
async function UpdateList(id: number, owner: string) {
    try {
        const path = await getPathFromApiName('GetList');
        const params = [['{Id}', id.toString()], ['{OwnerId}', owner]];
        const url = ReplaceStrings(path!, params);
        const json = await fetch(url).then((response) => response.ok ? response.json() : rejectPromise(response, url));
        let lists = document.querySelectorAll<HTMLAnchorElement>(`*[data-listid="${id}"]`)
        lists.forEach(list => {
            list.textContent = json.listname;
            list.dataset.bsTitle = json.description;
            GetTooltip(list, true); //Replace any existing tooltip
        })
    }
    catch (error) {
        console.error(error);
        alert(error);
    }
}

function DeleteList(id: number) {
    let lists = document.querySelectorAll(`*[data-listid="${id}"]`)
    lists.forEach(list => {
        const row = list.closest('tr');
        if (row != null) {
            row.remove();
        }
    })
}

function AddBook(id: number, owner: string) {
    const bookRow = document.createElement('tr') as HTMLTableRowElement;
    const oldListAgeEl = document.querySelector<HTMLTableElement>(`*[data-old-list-age]`);
    const url = `?handler=BookRowPartial&id=${id}&owner=${owner}&oldListAge=${oldListAgeEl?.dataset.oldListAge}`
    fetch(url)
        .then(response => response.ok ? response.text() : rejectPromise(response, url)
        ).then((html) => {
            bookRow.innerHTML = html;
            bookRow.id = `BookId${id}`;
            booksTbl.tBodies[0].prepend(bookRow);
            numBooks.textContent = booksTbl.tBodies[0].rows.length.toString();
            const listTbl = bookRow.querySelector<HTMLTableElement>('*.list-table')!;
            for (const listRow of listTbl.rows) {
                if (chkBox.checked) {
                    listRow.style.display = 'table-row'
                }
                GetTooltip(listRow.querySelector(`[data-bs-title]`));
            }
        }).catch((error) => {
            console.error(error)
            alert(error)
        });
}

function UpdateBook(id: number, owner: string) {
    let bookRow = getElementById<HTMLTableRowElement>(`BookId${id}`);
    const oldListAgeEl = document.querySelector<HTMLTableElement>(`*[data-old-list-age]`);
    const url = `?handler=BookRowPartial&id=${id}&owner=${owner}&oldListAge=${oldListAgeEl?.dataset.oldListAge}`;
    fetch(url)
        .then(response => response.ok ? response.text() : rejectPromise(response, url)
        ).then((html) => {
            if (bookRow) {
                bookRow.innerHTML = html;
            }
            else {
                bookRow = document.createElement('tr') as HTMLTableRowElement;
                bookRow.innerHTML = html;
                bookRow.id = `BookId${id}`;
                booksTbl.tBodies[0].prepend(bookRow);
                numBooks.textContent = booksTbl.tBodies[0].rows.length.toString();
            }

            const listTbl = bookRow.querySelector<HTMLTableElement>('*.list-table')!;
            for (const listRow of listTbl.rows) {
                if (chkBox.checked) {
                    listRow.style.display = 'table-row'
                }
                GetTooltip(listRow.querySelector(`[data-bs-title]`));
            }
        }).catch((error) => {
            console.error(error)
            alert(error)
        });
}

function DeleteBook(id: number) {
    const row = getElementById<HTMLTableRowElement>(`BookId${id}`);
    if (row != null) {
        row.remove();
        numBooks.textContent = booksTbl.tBodies[0].rows.length.toString();
    }
}

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as BIRLMessage;
    switch (data.item) {
        case dataItems.DataOwner: location.reload(); break;
        case dataItems.Book:
            switch (data.action) {
                case dataActions.Added: AddBook(data.id!, data.owner!); break;
                case dataActions.Updated: UpdateBook(data.id!, data.owner!); break;
                case dataActions.Deleted: DeleteBook(data.id!); break;
            }
            break;
        case dataItems.Author:
            switch (data.action) {
                case dataActions.Updated: UpdateAuthor(data.id!, data.owner!); break;
                case dataActions.Deleted: DeleteAuthor(data.id!); break;
            }
            break;
        case dataItems.Booklist:
            switch (data.action) {
                case dataActions.Updated: UpdateList(data.id!, data.owner!); break;
                case dataActions.Deleted: DeleteList(data.id!); break;
            }
            break;
    };
};

bcConfigChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as ConfigMessage
    switch (data.item) {
        case configItems.Banner: setBanner(); break;
    };
};
