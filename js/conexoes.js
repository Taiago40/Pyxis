async function Login() {

    const usuario = {
        email: document.getElementById('email').value,
        senha: document.getElementById('senha').value
    };

    try {

        const resposta = await fetch('php/login.php', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(usuario)
        });

        const resultado = await resposta.json();

        if (resultado.sucesso) {

            window.location.href = 'index.html';

        } else {

            alert(resultado.mensagem);
        }

    } catch (erro) {

        console.error(erro);

        alert("Erro ao conectar com o servidor.");
    }
}


async function cadastro() {

    const usuario = {

        usu: document.getElementById('usu').value,
        nome: document.getElementById('nome').value,
        email: document.getElementById('email').value,
        senha: document.getElementById('senha').value,
        telefone: document.getElementById('telefone').value,
        cep: document.getElementById('cep').value,
        endereco: document.getElementById('endereco').value
    };

    try {

        const resposta = await fetch('php/cad.php', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(usuario)
        });

        const resultado = await resposta.json();

        if (resultado.sucesso) {

            alert(resultado.mensagem);

            window.location.href = 'index.html';

        } else {

            alert(resultado.mensagem);
        }

    } catch (erro) {

        console.error(erro);

        alert("Erro ao conectar com o servidor.");
    }
}

async function atualizarCliente() {

    const cliente = {

        usu: document.getElementById('usu').value,
        nome: document.getElementById('nome').value,
        senha: document.getElementById('senha').value,
        telefone: document.getElementById('telefone').value,
        cep: document.getElementById('cep').value,
        endereco: document.getElementById('endereco').value,
        email: document.getElementById('email').value

    };

    try {

        const resposta = await fetch(
            'php/cliente/atualizar.php',
            {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(cliente)
            }
        );

        const resultado = await resposta.json();

        if (resultado.sucesso) {

            alert(resultado.mensagem);

        } else {

            alert(resultado.mensagem);
        }

    } catch (erro) {

        console.error(erro);

        alert("Erro ao atualizar cliente.");
    }
}

async function excluirCliente() {

    const confirmar = confirm(
        "Tem certeza que deseja excluir sua conta?"
    );

    if (!confirmar) {
        return;
    }

    try {

        const resposta = await fetch(
            'php/cliente/excluir.php',
            {
                method: 'POST'
            }
        );

        const resultado = await resposta.json();

        if (resultado.sucesso) {

            alert(resultado.mensagem);

            window.location.href = 'index.html';

        } else {

            alert(resultado.mensagem);
        }

    } catch (erro) {

        console.error(erro);

        alert("Erro ao excluir cliente.");
    }
}
















































































async function excluirPedido(idPedido) {

    const confirmar = confirm(
        "Deseja realmente excluir este pedido?"
    );

    if (!confirmar) {
        return;
    }

    try {

        const resposta = await fetch(
            'php/pedido/excluir.php',
            {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({
                    idPedido: idPedido
                })
            }
        );

        const resultado = await resposta.json();

        if (resultado.sucesso) {

            alert(resultado.mensagem);

            listarPedidos();

        } else {

            alert(resultado.mensagem);
        }

    } catch (erro) {

        console.error(erro);

        alert("Erro ao excluir pedido.");
    }
}