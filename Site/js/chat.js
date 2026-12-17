
async function carregarMensagens() {
    const areaMensagens = document.querySelector(".chat-mensagens");

    if (!areaMensagens) {
        return;
    }

    try {
        const resposta = await fetch(
            "php/cliente/mensagens.php?idConversa=1",
            {
                credentials: "same-origin",
                cache: "no-store"
            }
        );

        const texto = await resposta.text();

        let mensagens;

        try {
            mensagens = JSON.parse(texto);
        } catch {
            console.error(
                "O PHP não retornou JSON válido:",
                texto
            );
            return;
        }

        if (!resposta.ok) {
            console.error("Erro HTTP:", resposta.status, mensagens);
            return;
        }

        if (!Array.isArray(mensagens)) {
            console.error(
                "Resposta inesperada de mensagens.php:",
                mensagens
            );
            return;
        }

        areaMensagens.innerHTML = "";

        mensagens.forEach(mensagem => {
            const div = document.createElement("div");

            div.classList.add("mensagem");

            if (mensagem.tipoRemetente === "Cliente") {
                div.classList.add("cliente");
            } else if (mensagem.tipoRemetente === "Funcionario") {
                div.classList.add("funcionario");
            }

            div.textContent = mensagem.conteudo ?? "";

            areaMensagens.appendChild(div);
        });

        areaMensagens.scrollTop = areaMensagens.scrollHeight;

    } catch (erro) {
        console.error("Erro ao carregar mensagens:", erro);
    }
}

const formChat = document.getElementById("formChat");

if (formChat) {
    formChat.addEventListener("submit", async function(event) {
        event.preventDefault();

        const campoMensagem = formChat.querySelector(
            "input[name='mensagem']"
        );

        const mensagem = campoMensagem.value.trim();

        if (!mensagem) {
            return;
        }

        const dados = new FormData();

        dados.append("idConversa", "1");
        dados.append("mensagem", mensagem);

        try {
            const resposta = await fetch(
                "php/cliente/enviar.php",
                {
                    method: "POST",
                    body: dados,
                    credentials: "same-origin"
                }
            );

            if (!resposta.ok) {
                throw new Error(`Erro HTTP ${resposta.status}`);
            }

            campoMensagem.value = "";

            await carregarMensagens();

        } catch (erro) {
            console.error("Erro ao enviar mensagem:", erro);
            alert("Não foi possível enviar a mensagem.");
        }
    });
}

carregarMensagens();

setInterval(carregarMensagens, 2000);
