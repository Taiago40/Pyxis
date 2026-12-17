<?php

header(
    "Content-Type: application/json; charset=utf-8"
);

require_once("conexao.php");

session_start();

try {

    $dados = json_decode(
        file_get_contents("php://input"),
        true
    );


    if (!is_array($dados)) {

        echo json_encode([
            "sucesso" => false,
            "logado" => false,
            "mensagem" => "Dados inválidos."
        ]);

        exit;
    }


    $login = trim(
        $dados["email"] ?? ""
    );

    $senha =
        $dados["senha"] ?? "";


    if (
        $login === "" ||
        $senha === ""
    ) {

        echo json_encode([
            "sucesso" => false,
            "logado" => false,
            "mensagem" =>
                "Preencha todos os campos."
        ]);

        exit;
    }


    /*
     * Buscar pelo ID, usuário ou e-mail.
     *
     * Cada parâmetro possui um nome diferente
     * para evitar problemas com PDO + SQL Server.
     */

    $stmt = $pdo->prepare("
        SELECT
            idCliente,
            usuarioCli,
            nomeCli,
            emailCli,
            senhaCli
        FROM tblCliente
        WHERE
            CAST(idCliente AS VARCHAR(20)) = :loginId
            OR usuarioCli = :loginUsuario
            OR emailCli = :loginEmail
    ");


    $stmt->execute([

        ":loginId" =>
            $login,

        ":loginUsuario" =>
            $login,

        ":loginEmail" =>
            $login

    ]);


    $cliente =
        $stmt->fetch(
            PDO::FETCH_ASSOC
        );


    if (!$cliente) {

        echo json_encode([
            "sucesso" => false,
            "logado" => false,
            "mensagem" =>
                "E-mail, usuário ou ID não encontrado."
        ]);

        exit;
    }


    /*
     * A senha armazenada deve ser um HASH.
     */

    if (
        !password_verify(
            $senha,
            $cliente["senhaCli"]
        )
    ) {

        echo json_encode([
            "sucesso" => false,
            "logado" => false,
            "mensagem" =>
                "Senha incorreta."
        ]);

        exit;
    }


    /*
     * Criar sessão.
     */

    session_regenerate_id(true);


    $_SESSION["id"] =
        $cliente["idCliente"];

    $_SESSION["usuario"] =
        $cliente["usuarioCli"];

    $_SESSION["nome"] =
        $cliente["nomeCli"];

    $_SESSION["email"] =
        $cliente["emailCli"];


    echo json_encode([

        "sucesso" => true,

        "logado" => true,

        "mensagem" =>
            "Login realizado com sucesso!",

        "id" =>
            $cliente["idCliente"],

        "usuario" =>
            $cliente["usuarioCli"],

        "nome" =>
            $cliente["nomeCli"],

        "email" =>
            $cliente["emailCli"]

    ]);


} catch (PDOException $e) {

    error_log(
        "Erro SQL login: " .
        $e->getMessage()
    );


    echo json_encode([

        "sucesso" => false,

        "logado" => false,

        "mensagem" =>
            "Erro ao realizar login."

    ]);
}

?>