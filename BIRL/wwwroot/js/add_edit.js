window.onbeforeunload = BeforeWeGo

document.querySelectorAll('input, select').forEach(input => input.onchange = setDirty)

document.querySelector(`button.btn-save`).onclick = notLeaving

document.querySelector(`button.btn-cancel`).onclick = Cancel
