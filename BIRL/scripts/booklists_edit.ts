import "./globals.js";

window.addEventListener("beforeunload", BeforeWeGo);

const inputEls = document.querySelectorAll('input, textarea') as NodeListOf<HTMLInputElement>
inputEls.forEach(input => {
    input.addEventListener("change", setDirty)
})

const submitBtns = document.querySelectorAll(`button[type="submit"]`) as NodeListOf<HTMLButtonElement>
submitBtns.forEach(btn => {
    btn.addEventListener('click', notLeaving)
})

const cancelBtns = document.querySelectorAll(`button.btn-cancel`) as NodeListOf<HTMLButtonElement>
cancelBtns.forEach(btn => {
    btn.addEventListener('click', Cancel)
})
