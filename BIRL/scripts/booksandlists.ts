import { broadcastChannel, configChannel, dataItems, configItems, getElementById, rejectPromise, dataActions, BIRLMessage, ConfigMessage, sortTable, IndicatorClass } from 'globals'
import { GoodReads } from 'search_lib';

const
    bcDataChanged = new BroadcastChannel(broadcastChannel),
    bcConfigChanged = new BroadcastChannel(configChannel),
    maxModAgeEl = getElementById<HTMLInputElement>('maxModAge'),
    oldListAgeEl = getElementById<HTMLInputElement>('OldListAge'),
    searchEl = getElementById<HTMLInputElement>('Search');

function BooksClicked(evt) {
    const el = evt.target.closest(`span[data-authorname]`)
    if (el != null) {
        GoodReads(el.textContent, el.dataset.authorname)
    }
}

document.getElementById('tblBooks').onclick = BooksClicked

const btnSearchIn = document.querySelectorAll<HTMLButtonElement>('button.dropdown-item:not(button.btn-theme)')
btnSearchIn.forEach(btn => btn.onclick = displayBusyIndicator)

const chkBox = getElementById<HTMLInputElement>('chkAllLists')
chkBox.onchange = () => {
    let oldLists = document.querySelectorAll<HTMLTableRowElement>('.old-list')
    if (chkBox.checked) {
        oldLists.forEach(list => list.style.display = 'table-row')
        document.getElementById('heading').textContent = 'Books and All Lists'
    }
    else {
        oldLists.forEach(list => list.style.display = 'none')
        document.getElementById('heading').textContent = 'Books and Recent Lists'
    }
}

document.querySelector<HTMLButtonElement>('*.btn-save').onclick = () => {
    let oldListAge = parseInt(oldListAgeEl.value);
    if (!isNaN(oldListAge) && oldListAge > 0) {
        //Persist the values
        const url = `/api/listsreport/${getCookie('BIRL_DataOwner') }/${oldListAge}/${maxModAgeEl.value}`
        fetch(url, {
            method: 'put'
        }).then((response) => {
            if (response.ok) {
                location.reload();
                document.querySelector<HTMLButtonElement>(`*.btn-close`).click();
            }
            else {
                return rejectPromise(response, url);
            }
        }
        ).catch((error) => {
            console.error(error)
            alert(error)
        });
    }
    else {
        const labelOldListAge = document.querySelector(`[for="OldListAge"]`).textContent;
        getElementById('invalid').textContent = `${labelOldListAge} must be >= to 1`;
    }
}

function Initialize() {
    ActivateTooltips();
    ActivatePopovers();

    const searchInBtns = document.querySelectorAll<HTMLButtonElement>('button[data-search-in]');
    searchInBtns.forEach(btn => {
        btn.onclick = () => search(btn.dataset.searchIn);
    })

    const inputs = document.querySelectorAll<HTMLInputElement>('input');
    inputs.forEach(inputEl => {
        inputEl.onkeydown = (e) => {
            if (e.key === 'Enter') {
                search();
            }
        }
    })

    const sortHeaders = document.querySelectorAll<HTMLButtonElement>(`button.sort-button`);
    sortHeaders.forEach(btn => {
        btn.onclick = () => sortTable(btn);
    })

    //Apply the up or down sort direction indicator to the current sort column header
    const url = new URL(window.location.href);
    const sortCol = url.searchParams.get('sortCol');

    const sortBtn = document.querySelector<HTMLButtonElement>(`[data-col-name="${sortCol}"]`);
    if (sortBtn) {
        const sortDir = url.searchParams.get('sortDir');
        sortBtn.classList.add(IndicatorClass(sortBtn.dataset.colType, sortDir));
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

function buildUrl(searchIn?: string): string {
    const url = `/Reports/BooksAndLists`;
    const searchParams = new URLSearchParams();

    if (searchEl.value.length > 0) {
        searchParams.append('Search', searchEl.value);
    }

    if (searchIn?.length > 0) {
        searchParams.append('SearchIn', searchIn);
    }

    return searchParams.size > 0 ? `${url}?${searchParams.toString()}` : url;
}

function search(searchIn?: string) {
    location.replace(buildUrl(searchIn));
}

function UpdateAuthor(id: number, owner: string) {
    const url = `/api/authors/authorname/${id}/${owner}`
    fetch(url, {
        method: 'get',
    }).then((response) => response.ok ? response.text() : rejectPromise(response, url)
    ).then((name) => {
        let authors = document.querySelectorAll(`*[data-authorid="${id}"]`)
        authors.forEach(author => {
            author.textContent = name
        })
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
}

function DeleteAuthor(id: number) {
    let authors = document.querySelectorAll(`*[data-authorid="${id}"]`)
    authors.forEach(author => {
        author.parentElement.remove();
    })
}
function UpdateList(id: number, owner: string) {
    const url = `/api/lists/list/${id}/${owner}`
    fetch(url, {
        method: 'get',
    }).then((response) => response.ok ? response.json() : rejectPromise(response, url)
    ).then((listJson) => {
        let lists = document.querySelectorAll<HTMLAnchorElement>(`*[data-listid="${id}"]`)
        lists.forEach(list => {
            list.textContent = listJson.listname;
            list.dataset.bsTitle = listJson.description;
            GetTooltip(list, true); //Replace any existing tooltip
        })
    }).catch((error) => {
        console.error(error)
        alert(error)
    });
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
    const booksTbl = getElementById<HTMLTableElement>('tblBooks');
    const bookRow = document.createElement('tr') as HTMLTableRowElement;
    const oldListAgeEl = document.querySelector<HTMLTableElement>(`*[data-old-list-age]`);
    const url = `?handler=BookRowPartial&id=${id}&owner=${owner}&oldListAge=${oldListAgeEl.dataset.oldListAge}`
    fetch(url)
        .then(response => response.ok ? response.text() : rejectPromise(response, url)
        ).then((html) => {
            bookRow.innerHTML = html;
            booksTbl.prepend(bookRow);
            const listTbl = bookRow.querySelector<HTMLTableElement>('*.list-table');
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
    const bookRow = getElementById<HTMLTableRowElement>(`BookId${id}`);
    const oldListAgeEl = document.querySelector<HTMLTableElement>(`*[data-old-list-age]`);
    const url = `?handler=BookRowPartial&id=${id}&owner=${owner}&oldListAge=${oldListAgeEl.dataset.oldListAge}`
    fetch(url)
        .then(response => response.ok ? response.text() : rejectPromise(response, url)
        ).then((html) => {
            bookRow.innerHTML = html;

            const listTbl = bookRow.querySelector<HTMLTableElement>('*.list-table');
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
    }
}

bcDataChanged.onmessage = (messageEvent) => {
    const data = messageEvent.data as BIRLMessage;
    switch (data.item) {
        case dataItems.DataOwner: location.reload(); break;
        case dataItems.Book:
            switch (data.action) {
                case dataActions.Added: AddBook(data.id, data.owner); break;
                case dataActions.Updated: UpdateBook(data.id, data.owner); break;
                case dataActions.Deleted: DeleteBook(data.id); break;
            }
            break;
        case dataItems.Author:
            switch (data.action) {
                case dataActions.Updated: UpdateAuthor(data.id, data.owner); break;
                case dataActions.Deleted: DeleteAuthor(data.id); break;
            }
            break;
        case dataItems.Booklist:
            switch (data.action) {
                case dataActions.Updated: UpdateList(data.id, data.owner); break;
                case dataActions.Deleted: DeleteList(data.id); break;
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
