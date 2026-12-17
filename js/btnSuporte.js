const chat = document.querySelector(".chat");
const topoChat = document.querySelector(".chat-topo");
const fecharChat = document.querySelector(".fechar-chat");

topoChat.addEventListener("click", function () {
    chat.classList.add("aberto");
});

fecharChat.addEventListener("click", function (event) {
    event.stopPropagation();
    chat.classList.remove("aberto");
});