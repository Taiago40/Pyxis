// ======================================================
// LOGIN
// ======================================================

async function Login() {

    const campoEmail = document.getElementById("email");
    const campoSenha = document.getElementById("senha");

    if (!campoEmail || !campoSenha) {
        alert("Campos de login não encontrados.");
        return;
    }

    const usuario = {
        email: campoEmail.value.trim(),
        senha: campoSenha.value
    };

    if (usuario.email === "" || usuario.senha === "") {
        alert("Preencha todos os campos.");
        return;
    }

    try {

        const resposta = await fetch(
            "php/cliente/login.php",
            {
                method: "POST",

                headers: {
                    "Content-Type": "application/json"
                },

                body: JSON.stringify(usuario),

                credentials: "same-origin"
            }
        );

        const resultado = await resposta.json();

        if (resultado.sucesso) {

            alert(resultado.mensagem);

            window.location.href = "index.html";

        } else {

            alert(resultado.mensagem);
        }

    } catch (erro) {

        console.error("Erro no login:", erro);

        alert("Erro ao conectar com o servidor.");
    }
}


// ======================================================
// CADASTRO
// ======================================================

async function cadastro() {

    const campoUsuario = document.getElementById("usu");
    const campoNome = document.getElementById("nome");
    const campoEmail = document.getElementById("email");
    const campoSenha = document.getElementById("senha");
    const campoTelefone = document.getElementById("telefone");
    const campoCep = document.getElementById("cep");
    const campoEndereco = document.getElementById("endereco");

    const campoConfirmarSenha =
        document.querySelector(
            'input[name="confirmar_senha"]'
        );

    if (
        !campoUsuario ||
        !campoNome ||
        !campoEmail ||
        !campoSenha ||
        !campoTelefone ||
        !campoCep ||
        !campoEndereco
    ) {
        alert("Não foi possível encontrar todos os campos do cadastro.");
        return;
    }

    const usuario = {

        usu: campoUsuario.value.trim(),

        nome: campoNome.value.trim(),

        email: campoEmail.value.trim(),

        senha: campoSenha.value,

        telefone: campoTelefone.value.trim(),

        cep: campoCep.value.trim(),

        endereco: campoEndereco.value.trim()
    };


    if (
        campoConfirmarSenha &&
        usuario.senha !== campoConfirmarSenha.value
    ) {

        alert("As senhas não coincidem.");
        return;
    }


    if (
        usuario.usu === "" ||
        usuario.nome === "" ||
        usuario.email === "" ||
        usuario.senha === "" ||
        usuario.telefone === "" ||
        usuario.cep === "" ||
        usuario.endereco === ""
    ) {

        alert("Preencha todos os campos.");
        return;
    }


    try {

        const resposta = await fetch(
            "php/cliente/cad.php",
            {
                method: "POST",

                headers: {
                    "Content-Type": "application/json"
                },

                body: JSON.stringify(usuario),

                credentials: "same-origin"
            }
        );


        const resultado = await resposta.json();


        if (resultado.sucesso) {

            alert(resultado.mensagem);

            window.location.href = "index.html";

        } else {

            alert(resultado.mensagem);
        }

    } catch (erro) {

        console.error("Erro no cadastro:", erro);

        alert("Erro ao conectar com o servidor.");
    }
}


// ======================================================
// VERIFICAR LOGIN
// ======================================================

async function verificarLogin() {

    const botaoUsuario =
        document.getElementById("botaoUsuario");


    if (!botaoUsuario) {
        return;
    }


    try {

        const resposta = await fetch(
            "php/cliente/info.php",
            {
                method: "GET",

                credentials: "same-origin",

                cache: "no-store"
            }
        );


        const resultado = await resposta.json();


        if (resultado.logado) {

            botaoUsuario.textContent =
                "👤 Meu Perfil";

            botaoUsuario.href =
                "perfil.html";

        } else {

            botaoUsuario.textContent =
                "👤 Entrar";

            botaoUsuario.href =
                "Entrar.html";
        }


    } catch (erro) {

        console.error(
            "Erro ao verificar login:",
            erro
        );


        botaoUsuario.textContent =
            "👤 Entrar";

        botaoUsuario.href =
            "Entrar.html";
    }
}


// ======================================================
// CARREGAR PERFIL
// ======================================================

async function carregarPerfil() {

    try {

        const resposta =
            await fetch(
                "php/cliente/info.php",
                {
                    method: "GET",

                    credentials:
                        "same-origin",

                    cache:
                        "no-store"
                }
            );


        const resultado =
            await resposta.json();


        if (
            !resultado.logado ||
            !resultado.cliente
        ) {

            window.location.href =
                "Entrar.html";

            return;
        }


        const cliente =
            resultado.cliente;


        const campoUsuario =
            document.getElementById("usu");

        const campoNome =
            document.getElementById("nome");

        const campoEmail =
            document.getElementById("email");

        const campoTelefone =
            document.getElementById("telefone");

        const campoCep =
            document.getElementById("cep");

        const campoEndereco =
            document.getElementById("endereco");


        /*
         * Carregar informações.
         */

        if (campoUsuario) {

            campoUsuario.value =
                cliente.usuario ?? "";

            campoUsuario.disabled =
                true;
        }


        if (campoNome) {

            campoNome.value =
                cliente.nome ?? "";

            campoNome.disabled =
                true;
        }


        if (campoEmail) {

            campoEmail.value =
                cliente.email ?? "";

            campoEmail.disabled =
                true;
        }


        if (campoTelefone) {

            campoTelefone.value =
                cliente.telefone ?? "";

            campoTelefone.disabled =
                true;
        }


        if (campoCep) {

            campoCep.value =
                cliente.cep ?? "";

            campoCep.disabled =
                true;
        }


        if (campoEndereco) {

            campoEndereco.value =
                cliente.endereco ?? "";

            campoEndereco.disabled =
                true;
        }


    } catch (erro) {

        console.error(
            "Erro ao carregar perfil:",
            erro
        );


        alert(
            "Erro ao carregar os dados do perfil."
        );
    }
}


// ======================================================
// HABILITAR CAMPO
// ======================================================

function habilitarCampo(id) {

    const campo =
        document.getElementById(id);


    if (!campo) {
        return;
    }


    campo.disabled = false;

    campo.focus();
}


// ======================================================
// ATUALIZAR CLIENTE
// ======================================================

async function atualizarCliente() {

    const campoUsuario =
        document.getElementById("usu");

    const campoNome =
        document.getElementById("nome");

    const campoTelefone =
        document.getElementById("telefone");

    const campoCep =
        document.getElementById("cep");

    const campoEndereco =
        document.getElementById("endereco");

    const campoEmail =
        document.getElementById("email");


    /*
     * Verificar se os campos existem.
     */

    if (
        !campoUsuario ||
        !campoNome ||
        !campoTelefone ||
        !campoCep ||
        !campoEndereco ||
        !campoEmail
    ) {

        alert(
            "Não foi possível encontrar os campos do perfil."
        );

        return;
    }


    /*
     * Montar os dados.
     */

    const cliente = {

        usu:
            campoUsuario.value.trim(),

        nome:
            campoNome.value.trim(),

        telefone:
            campoTelefone.value.trim(),

        cep:
            campoCep.value.trim(),

        endereco:
            campoEndereco.value.trim(),

        email:
            campoEmail.value.trim()
    };


    try {

        const resposta =
            await fetch(
                "php/cliente/atualizar.php",
                {
                    method: "POST",

                    headers: {
                        "Content-Type":
                            "application/json"
                    },

                    body:
                        JSON.stringify(cliente),

                    credentials:
                        "same-origin"
                }
            );


        const resultado =
            await resposta.json();


        /*
         * Se a atualização foi realizada,
         * bloquear TODOS os campos novamente.
         */

        if (resultado.sucesso) {

            alert(
                resultado.mensagem
            );


            campoUsuario.disabled = true;

            campoNome.disabled = true;

            campoEmail.disabled = true;

            campoTelefone.disabled = true;

            campoCep.disabled = true;

            campoEndereco.disabled = true;


            /*
             * Recarregar os dados do banco.
             */

            await carregarPerfil();


            /*
             * Garantir novamente que todos
             * continuem bloqueados depois
             * de carregar o perfil.
             */

            campoUsuario.disabled = true;

            campoNome.disabled = true;

            campoEmail.disabled = true;

            campoTelefone.disabled = true;

            campoCep.disabled = true;

            campoEndereco.disabled = true;


        } else {

            alert(
                resultado.mensagem
            );
        }


    } catch (erro) {

        console.error(
            "Erro ao atualizar cliente:",
            erro
        );


        alert(
            "Erro ao atualizar cliente."
        );
    }
}


// ======================================================
// EXCLUIR CLIENTE
// ======================================================

async function excluirCliente() {

    const confirmar =
        confirm(
            "Tem certeza que deseja excluir sua conta?"
        );


    if (!confirmar) {
        return;
    }


    try {

        const resposta = await fetch(
            "php/cliente/excluir.php",
            {
                method: "POST",

                credentials: "same-origin"
            }
        );


        const resultado =
            await resposta.json();


        if (resultado.sucesso) {

            alert(
                resultado.mensagem
            );


            window.location.href =
                "index.html";

        } else {

            alert(
                resultado.mensagem
            );
        }


    } catch (erro) {

        console.error(
            "Erro ao excluir cliente:",
            erro
        );


        alert(
            "Erro ao excluir cliente."
        );
    }
}


// ======================================================
// EXCLUIR PEDIDO
// ======================================================

async function excluirPedido(idPedido) {

    const confirmar =
        confirm(
            "Deseja realmente excluir este pedido?"
        );


    if (!confirmar) {
        return;
    }


    try {

        const resposta = await fetch(
            "php/pedido/excluir_ped.php",
            {
                method: "POST",

                headers: {
                    "Content-Type":
                        "application/json"
                },

                body: JSON.stringify({
                    idPedido: idPedido
                }),

                credentials: "same-origin"
            }
        );


        const resultado =
            await resposta.json();


        if (resultado.sucesso) {

            alert(
                resultado.mensagem
            );


            if (
                typeof listarPedidos ===
                "function"
            ) {

                listarPedidos();
            }

        } else {

            alert(
                resultado.mensagem
            );
        }


    } catch (erro) {

        console.error(
            "Erro ao excluir pedido:",
            erro
        );


        alert(
            "Erro ao excluir pedido."
        );
    }
}


// ======================================================
// ALTERAÇÃO DE SENHA PELO PERFIL
// ======================================================

async function solicitarAlteracaoSenha() {

    try {

        const resposta = await fetch(
            "php/cliente/solicitar_senha.php",
            {
                method: "GET",

                credentials: "same-origin"
            }
        );


        const resultado =
            await resposta.json();


        alert(
            resultado.mensagem
        );


    } catch (erro) {

        console.error(
            "Erro ao solicitar alteração de senha:",
            erro
        );


        alert(
            "Não foi possível solicitar a alteração da senha."
        );
    }
}


// ======================================================
// RECUPERAÇÃO DE SENHA
// ======================================================

async function recuperarSenha() {

    const campoEmail =
        document.getElementById("email");


    if (!campoEmail) {

        alert(
            "Campo de e-mail não encontrado."
        );

        return;
    }


    const email =
        campoEmail.value.trim();


    if (email === "") {

        alert(
            'Digite seu e-mail antes de clicar em "Esqueceu a senha?".'
        );


        campoEmail.focus();

        return;
    }


    try {

        const resposta = await fetch(
            "php/cliente/solicitar_recuperacao.php",
            {
                method: "POST",

                headers: {
                    "Content-Type":
                        "application/json"
                },

                body: JSON.stringify({
                    email: email
                }),

                credentials: "same-origin"
            }
        );


        const resultado =
            await resposta.json();


        alert(
            resultado.mensagem
        );


    } catch (erro) {

        console.error(
            "Erro ao solicitar recuperação:",
            erro
        );


        alert(
            "Não foi possível solicitar a recuperação da senha."
        );
    }
}


// ======================================================
// INICIALIZAÇÃO
// ======================================================

document.addEventListener(
    "DOMContentLoaded",
    function() {

        verificarLogin();


        if (
            window.location.pathname
                .toLowerCase()
                .endsWith("perfil.html")
        ) {

            carregarPerfil();
        }
    }
);

// ======================================================
// LISTAR PEDIDOS
// ======================================================

async function listarPedidos() {

    try {

        const resposta =
            await fetch(
                "php/pedido/listar_ped.php",
                {
                    method: "GET",

                    credentials:
                        "same-origin",

                    cache:
                        "no-store"
                }
            );


        const resultado =
            await resposta.json();


        if (!resultado.sucesso) {

            alert(
                resultado.mensagem
            );

            return;
        }


        console.log(
            "Pedidos do cliente:",
            resultado.pedidos
        );


        /*
         * Aqui você pode montar
         * os pedidos na página.
         */


        return resultado.pedidos;


    } catch (erro) {

        console.error(
            "Erro ao listar pedidos:",
            erro
        );


        alert(
            "Erro ao carregar pedidos."
        );
    }
}

// ======================================================
// ATUALIZAR PEDIDO
// ======================================================

async function atualizarPedido(
    idPedido,
    descriPedido,
    dataPedido,
    statusPedido
) {

    try {

        const resposta =
            await fetch(
                "php/pedido/atualizar_ped.php",
                {
                    method: "POST",

                    headers: {
                        "Content-Type":
                            "application/json"
                    },

                    credentials:
                        "same-origin",

                    body:
                        JSON.stringify({

                            idPedido:
                                idPedido,

                            descriPedido:
                                descriPedido,

                            dataPedido:
                                dataPedido,

                            statusPedido:
                                statusPedido
                        })
                }
            );


        const resultado =
            await resposta.json();


        alert(
            resultado.mensagem
        );


        if (resultado.sucesso) {

            await listarPedidos();
        }


    } catch (erro) {

        console.error(
            "Erro ao atualizar pedido:",
            erro
        );


        alert(
            "Erro ao atualizar pedido."
        );
    }
}

// ======================================================
// EXCLUIR PEDIDO
// ======================================================

async function excluirPedido(idPedido) {

    const confirmar =
        confirm(
            "Deseja realmente excluir este pedido?"
        );


    if (!confirmar) {
        return;
    }


    try {

        const resposta =
            await fetch(
                "php/pedido/excluir_ped.php",
                {
                    method: "POST",

                    headers: {
                        "Content-Type":
                            "application/json"
                    },

                    credentials:
                        "same-origin",

                    body:
                        JSON.stringify({

                            idPedido:
                                idPedido
                        })
                }
            );


        const resultado =
            await resposta.json();


        alert(
            resultado.mensagem
        );


        if (resultado.sucesso) {

            await listarPedidos();
        }


    } catch (erro) {

        console.error(
            "Erro ao excluir pedido:",
            erro
        );


        alert(
            "Erro ao excluir pedido."
        );
    }
}

// ======================================================
// PAGAMENTO
// ======================================================

async function realizarPagamento() {

    try {

        // ==========================================
        // PEGAR CARRINHO
        // ==========================================

        const carrinho =
            JSON.parse(
                localStorage.getItem("carrinho") || "[]"
            );


        if (
            !Array.isArray(carrinho) ||
            carrinho.length === 0
        ) {

            alert(
                "Seu carrinho está vazio."
            );

            return;
        }


        // ==========================================
        // CRIAR PAGAMENTO DE TESTE
        // ==========================================

        const resposta =
            await fetch(
                "php/pagamento/criar_pagamento_teste.php",
                {
                    method: "POST",

                    headers: {
                        "Content-Type":
                            "application/json"
                    },

                    credentials:
                        "same-origin",

                    body:
                        JSON.stringify({
                            itens: carrinho
                        })
                }
            );


        const resultado =
            await resposta.json();


        if (!resultado.sucesso) {

            alert(
                resultado.mensagem
            );

            return;
        }


        // ==========================================
        // MOSTRAR PAGAMENTO CRIADO
        // ==========================================

        const confirmar =
            confirm(
                "PAGAMENTO DE TESTE\n\n" +

                "ID do pagamento: " +
                resultado.idPagamento +
                "\n\n" +

                "Valor: R$ " +
                Number(
                    resultado.valorTotal
                ).toFixed(2) +

                "\n\n" +

                "Deseja simular o pagamento aprovado?"
            );


        if (!confirmar) {

            alert(
                "Pagamento criado, mas continua pendente."
            );

            return;
        }


        // ==========================================
        // APROVAR PAGAMENTO DE TESTE
        // ==========================================

        const respostaAprovacao =
            await fetch(
                "php/pagamento/"+
                "aprovar_pagamento_teste.php",
                {
                    method: "POST",

                    headers: {
                        "Content-Type":
                            "application/json"
                    },

                    credentials:
                        "same-origin",

                    body:
                        JSON.stringify({

                            idPagamento:
                                resultado.idPagamento
                        })
                }
            );


        const resultadoAprovacao =
            await respostaAprovacao.json();


        if (
            !resultadoAprovacao.sucesso
        ) {

            alert(
                resultadoAprovacao.mensagem
            );

            return;
        }


        // ==========================================
        // LIMPAR CARRINHO
        // ==========================================

        localStorage.removeItem(
            "carrinho"
        );


        // ==========================================
        // MOSTRAR RESULTADO
        // ==========================================

        alert(

            "Pagamento aprovado!\n\n" +

            "Pedido: #" +
            resultadoAprovacao.idPedido +
            "\n\n" +

            "Pagamento: #" +
            resultadoAprovacao.idPagamento

        );


        // ==========================================
        // RECARREGAR CARRINHO
        // ==========================================

        window.location.reload();


    } catch (erro) {

        console.error(
            "Erro no pagamento de teste:",
            erro
        );


        alert(
            "Não foi possível realizar o pagamento de teste."
        );
    }
}

// ======================================================
// CARRINHO
// ======================================================


// ======================================================
// PEGAR CARRINHO
// ======================================================

function obterCarrinho() {

    try {

        const dados =
            localStorage.getItem(
                "carrinho"
            );


        if (!dados) {
            return [];
        }


        const carrinho =
            JSON.parse(dados);


        if (!Array.isArray(carrinho)) {
            return [];
        }


        return carrinho;


    } catch (erro) {

        console.error(
            "Erro ao ler carrinho:",
            erro
        );

        return [];
    }
}


// ======================================================
// SALVAR CARRINHO
// ======================================================

function salvarCarrinho(carrinho) {

    localStorage.setItem(
        "carrinho",
        JSON.stringify(carrinho)
    );
}


// ======================================================
// ADICIONAR AO CARRINHO
// ======================================================

function adicionarAoCarrinho(idProduto) {
    try {
        idProduto = Number(idProduto);

        if (!Number.isInteger(idProduto) || idProduto <= 0) {
            alert("Produto inválido.");
            return;
        }

        let carrinho = obterCarrinho();

        const produtoExistente = carrinho.find(
            item => Number(item.idProduto) === idProduto
        );

        if (produtoExistente) {
            produtoExistente.quantidade =
                Number(produtoExistente.quantidade || 0) + 1;
        } else {
            carrinho.push({
                idProduto: idProduto,
                quantidade: 1
            });
        }

        salvarCarrinho(carrinho);

        alert("Produto adicionado ao carrinho!");

        window.location.href = "Carrinho.html";

    } catch (erro) {
        console.error("Erro ao adicionar produto:", erro);
        alert("Não foi possível adicionar o produto ao carrinho.");
    }
}


// ======================================================
// BUSCAR PRODUTOS DO BANCO
// ======================================================

async function buscarProdutosCarrinho() {

    const carrinho =
        obterCarrinho();


    if (
        carrinho.length === 0
    ) {

        return [];
    }


    const ids =
        carrinho.map(
            item =>
                Number(item.idProduto)
        );


    const resposta =
        await fetch(
            "php/pagamento/listar_produtos_carrinho.php",
            {
                method: "POST",

                headers: {
                    "Content-Type":
                        "application/json"
                },

                body:
                    JSON.stringify({
                        ids: ids
                    })
            }
        );


    const resultado =
        await resposta.json();


    if (!resultado.sucesso) {

        throw new Error(
            resultado.mensagem ||
            "Erro ao buscar produtos."
        );
    }


    return resultado.produtos || [];
}


// ======================================================
// FORMATAR PREÇO
// ======================================================

function formatarPreco(valor) {

    return Number(valor).toLocaleString(
        "pt-BR",
        {
            style: "currency",
            currency: "BRL"
        }
    );
}


// ======================================================
// MOSTRAR CARRINHO
// ======================================================

async function carregarCarrinho() {

    const carrinhoVazio =
        document.getElementById(
            "carrinhoVazio"
        );

    const carrinhoConteudo =
        document.getElementById(
            "carrinhoConteudo"
        );

    const listaCarrinho =
        document.getElementById(
            "listaCarrinho"
        );


    // Se não estamos na página do carrinho
    if (
        !carrinhoVazio ||
        !carrinhoConteudo ||
        !listaCarrinho
    ) {

        return;
    }


    const carrinho =
        obterCarrinho();


    // ==========================================
    // CARRINHO VAZIO
    // ==========================================

    if (
        carrinho.length === 0
    ) {

        carrinhoVazio.style.display =
            "block";

        carrinhoConteudo.style.display =
            "none";

        return;
    }


    carrinhoVazio.style.display =
        "none";

    carrinhoConteudo.style.display =
        "block";


    try {

        const produtos =
            await buscarProdutosCarrinho();


        listaCarrinho.innerHTML =
            "";


        let subtotal =
            0;

        let quantidadeTotal =
            0;


        // ======================================
        // MOSTRAR CADA PRODUTO
        // ======================================

        carrinho.forEach(
            itemCarrinho => {

                const produto =
                    produtos.find(
                        item =>
                            Number(
                                item.idProduto
                            )
                            ===
                            Number(
                                itemCarrinho.idProduto
                            )
                    );


                // Produto não encontrado
                if (!produto) {
                    return;
                }


                let quantidade =
                    Number(
                        itemCarrinho.quantidade
                    );


                if (
                    !Number.isInteger(
                        quantidade
                    ) ||
                    quantidade < 1
                ) {

                    quantidade = 1;
                }


                const preco =
                    Number(
                        produto.preco
                    );


                const valorProduto =
                    preco * quantidade;


                subtotal +=
                    valorProduto;


                quantidadeTotal +=
                    quantidade;


                // ==================================
                // CRIAR ELEMENTO
                // ==================================

                const item =
                    document.createElement(
                        "div"
                    );


                item.className =
                    "item-carrinho";


                item.innerHTML = `

                    <div>

                        <h2>
                            ${produto.nomeProduto}
                        </h2>

                        <p>
                            ${produto.descriProduto || ""}
                        </p>

                        <p>
                            Preço:
                            ${formatarPreco(preco)}
                        </p>

                    </div>


                    <div>

                        <button
                            type="button"
                            onclick="alterarQuantidade(
                                ${produto.idProduto},
                                -1
                            )"
                        >
                            -
                        </button>


                        <input
                            type="number"
                            min="1"
                            value="${quantidade}"
                            onchange="definirQuantidade(
                                ${produto.idProduto},
                                this.value
                            )"
                        >


                        <button
                            type="button"
                            onclick="alterarQuantidade(
                                ${produto.idProduto},
                                1
                            )"
                        >
                            +
                        </button>

                    </div>


                    <div>

                        <p>
                            ${formatarPreco(
                                valorProduto
                            )}
                        </p>

                        <button
                            type="button"
                            onclick="removerDoCarrinho(
                                ${produto.idProduto}
                            )"
                        >
                            Tirar
                        </button>

                    </div>

                `;


                listaCarrinho.appendChild(
                    item
                );
            }
        );


        // ======================================
        // FRETE
        // ======================================

        const frete =
            subtotal > 0
                ? 0
                : 0;


        const total =
            subtotal + frete;


        // ======================================
        // ATUALIZAR RESUMO
        // ======================================

        const campoQuantidade =
            document.getElementById(
                "quanti_itens"
            );


        const campoSubtotal =
            document.getElementById(
                "subtotal"
            );


        const campoFrete =
            document.getElementById(
                "frete"
            );


        const campoTotal =
            document.getElementById(
                "total"
            );


        if (campoQuantidade) {

            campoQuantidade.textContent =
                quantidadeTotal +
                (
                    quantidadeTotal === 1
                        ? " item"
                        : " itens"
                );
        }


        if (campoSubtotal) {

            campoSubtotal.textContent =
                formatarPreco(
                    subtotal
                );
        }


        if (campoFrete) {

            campoFrete.textContent =
                frete === 0
                    ? "Grátis"
                    : formatarPreco(frete);
        }


        if (campoTotal) {

            campoTotal.textContent =
                formatarPreco(
                    total
                );
        }


    } catch (erro) {

        console.error(
            "Erro ao carregar carrinho:",
            erro
        );


        listaCarrinho.innerHTML = `

            <p>
                Não foi possível carregar
                os produtos do carrinho.
            </p>

        `;
    }
}


// ======================================================
// ALTERAR QUANTIDADE
// ======================================================

function alterarQuantidade(
    idProduto,
    alteracao
) {

    let carrinho =
        obterCarrinho();


    const produto =
        carrinho.find(
            item =>
                Number(item.idProduto)
                ===
                Number(idProduto)
        );


    if (!produto) {
        return;
    }


    produto.quantidade =
        Number(
            produto.quantidade
        ) + Number(alteracao);


    // Não permitir quantidade menor que 1
    if (
        produto.quantidade < 1
    ) {

        produto.quantidade =
            1;
    }


    salvarCarrinho(
        carrinho
    );


    carregarCarrinho();
}


// ======================================================
// DEFINIR QUANTIDADE
// ======================================================

function definirQuantidade(
    idProduto,
    quantidade
) {

    quantidade =
        Number(quantidade);


    if (
        !Number.isInteger(
            quantidade
        ) ||
        quantidade < 1
    ) {

        quantidade = 1;
    }


    const carrinho =
        obterCarrinho();


    const produto =
        carrinho.find(
            item =>
                Number(item.idProduto)
                ===
                Number(idProduto)
        );


    if (!produto) {
        return;
    }


    produto.quantidade =
        quantidade;


    salvarCarrinho(
        carrinho
    );


    carregarCarrinho();
}


// ======================================================
// REMOVER DO CARRINHO
// ======================================================

function removerDoCarrinho(
    idProduto
) {

    let carrinho =
        obterCarrinho();


    carrinho =
        carrinho.filter(
            item =>
                Number(item.idProduto)
                !==
                Number(idProduto)
        );


    salvarCarrinho(
        carrinho
    );


    carregarCarrinho();
}


// ======================================================
// PAGAMENTO DE TESTE
// ======================================================

async function realizarPagamento() {

    try {

        const carrinho =
            obterCarrinho();


        if (
            carrinho.length === 0
        ) {

            alert(
                "Seu carrinho está vazio."
            );

            return;
        }


        // ======================================
        // CRIAR PAGAMENTO
        // ======================================

        const resposta =
            await fetch(
                "php/pagamento/criar_pagamento_teste.php",
                {
                    method: "POST",

                    headers: {
                        "Content-Type":
                            "application/json"
                    },

                    credentials:
                        "same-origin",

                    body:
                        JSON.stringify({
                            itens: carrinho
                        })
                }
            );


        const resultado =
            await resposta.json();


        if (!resultado.sucesso) {

            alert(
                resultado.mensagem
            );

            return;
        }


        // ======================================
        // CONFIRMAR PAGAMENTO
        // ======================================

        const confirmar =
            confirm(

                "PAGAMENTO DE TESTE\n\n" +

                "Pagamento #" +
                resultado.idPagamento +
                "\n\n" +

                "Valor: " +
                formatarPreco(
                    resultado.valorTotal
                ) +

                "\n\n" +

                "Deseja simular o pagamento aprovado?"

            );


        if (!confirmar) {

            alert(
                "Pagamento criado, mas continua pendente."
            );

            return;
        }


        // ======================================
        // APROVAR
        // ======================================

        const respostaAprovacao =
            await fetch(
                "php/pagamento/aprovar_pagamento_teste.php",
                {
                    method: "POST",

                    headers: {
                        "Content-Type":
                            "application/json"
                    },

                    credentials:
                        "same-origin",

                    body:
                        JSON.stringify({

                            idPagamento:
                                resultado.idPagamento

                        })
                }
            );


        const resultadoAprovacao =
            await respostaAprovacao.json();


        if (
            !resultadoAprovacao.sucesso
        ) {

            alert(
                resultadoAprovacao.mensagem
            );

            return;
        }


        // ======================================
        // LIMPAR CARRINHO
        // ======================================

        localStorage.removeItem(
            "carrinho"
        );


        // ======================================
        // RESULTADO
        // ======================================

        alert(

            "Compra realizada com sucesso!\n\n" +

            "Pedido #" +
            resultadoAprovacao.idPedido +
            "\n\n" +

            "Pagamento #" +
            resultadoAprovacao.idPagamento

        );


        carregarCarrinho();


    } catch (erro) {

        console.error(
            "Erro no pagamento:",
            erro
        );


        alert(
            "Não foi possível realizar o pagamento."
        );
    }
}


// ======================================================
// INICIALIZAR CARRINHO
// ======================================================

document.addEventListener(
    "DOMContentLoaded",
    function () {

        carregarCarrinho();

    }
);