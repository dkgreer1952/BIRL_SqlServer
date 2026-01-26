// @ts-check
window.onbeforeunload = BeforeWeGo

document.querySelectorAll('input, textarea').forEach(input => input.onchange = setDirty)

document.querySelector('button.btn-save').onclick = notLeaving
document.querySelector('button.btn-cancel').onclick = () => window.location = '../'