window.addEventListener("beforeunload", BeforeWeGo)

document.querySelectorAll('input, textarea').forEach(input => {
    input.addEventListener("change", setDirty)
})

document.querySelectorAll(`button[type="submit"]`).forEach(btn => {
    btn.addEventListener('click', notLeaving)
})

document.querySelectorAll(`button.btn-cancel`).forEach(btn => {
    btn.addEventListener('click', Cancel)
})
