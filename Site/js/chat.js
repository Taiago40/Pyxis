async function carregarMensagens() {
    const resposta = await fetch(
        "php/cliente/mensagens.php?idConversa=1"
    );

    const mensagens = await resposta.json();

    const areaMensagens = document.querySelector(".chat-mensagens");

    areaMensagens.innerHTML = "";

    mensagens.forEach(mensagem => {
        const div = document.createElement("div");

        div.classList.add("mensagem");

        if (mensagem.tipoRemetente === "Cliente") {
            div.classList.add("cliente");
        } 
        else if (mensagem.tipoRemetente === "Funcionario") {
            div.classList.add("funcionario");
        }

        div.textContent = mensagem.conteudo;

        areaMensagens.appendChild(div);
    });

    areaMensagens.scrollTop = areaMensagens.scrollHeight;
}


const formChat = document.getElementById("formChat");

formChat.addEventListener("submit", async function(event) {
    event.preventDefault();

    const campoMensagem = formChat.querySelector(
        "input[name='mensagem']"
    );

    const mensagem = campoMensagem.value.trim();

    if (mensagem === "") {
        return;
    }

    const dados = new FormData();

    dados.append("idConversa", "1");
    dados.append("mensagem", mensagem);

    await fetch("php/cliente/enviar.php", {
        method: "POST",
        body: dados
    });

    campoMensagem.value = "";

    await carregarMensagens();
});


carregarMensagens();

setInterval(carregarMensagens, 2000);