window.addEventListener("beforeunload", BeforeWeGo)

document.querySelectorAll('input, select').forEach(input => {
    input.addEventListener("change", setDirty)
})

document.querySelector(`button.btn-save`).addEventListener('click', notLeaving)

document.querySelector(`button.btn-cancel`).addEventListener('click', Cancel)
