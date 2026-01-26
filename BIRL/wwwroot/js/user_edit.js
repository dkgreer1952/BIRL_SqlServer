// @ts-check
window.onbeforeunload = BeforeWeGo

document.querySelectorAll('input').forEach(input => input.onchange = setDirty)

document.querySelector(`button.btn-save, button.btn-delete`).onclick = notLeaving

document.querySelector(`button.btn-cancel`).onclick = () => { window.location.href = '/Identity/Admin' }
