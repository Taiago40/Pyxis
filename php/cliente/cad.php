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
            "mensagem" => "Dados inválidos."
        ]);

        exit;
    }


    $usuario =
        trim($dados["usu"] ?? "");

    $nome =
        trim($dados["nome"] ?? "");

    $email =
        trim($dados["email"] ?? "");

    $senha =
        $dados["senha"] ?? "";

    $telefone =
        trim($dados["telefone"] ?? "");

    $cep =
        trim($dados["cep"] ?? "");

    $endereco =
        trim($dados["endereco"] ?? "");


    if (
        $usuario === "" ||
        $nome === "" ||
        $email === "" ||
        $senha === "" ||
        $telefone === "" ||
        $cep === "" ||
        $endereco === ""
    ) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Preencha todos os campos."
        ]);

        exit;
    }


    if (strlen($senha) < 6) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "A senha deve possuir pelo menos 6 caracteres."
        ]);

        exit;
    }


    if (
        !filter_var(
            $email,
            FILTER_VALIDATE_EMAIL
        )
    ) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Digite um e-mail válido."
        ]);

        exit;
    }


    /*
     * Verificar usuário/e-mail duplicados.
     */

    $stmtVerificar =
        $pdo->prepare("
            SELECT idCliente
            FROM tblCliente
            WHERE
                usuarioCli = :usuario
                OR emailCli = :email
        ");


    $stmtVerificar->execute([

        ":usuario" =>
            $usuario,

        ":email" =>
            $email

    ]);


    if (
        $stmtVerificar->fetch(
            PDO::FETCH_ASSOC
        )
    ) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Usuário ou e-mail já cadastrado."
        ]);

        exit;
    }


    /*
     * Criar HASH da senha.
     */

    $senhaHash =
        password_hash(
            $senha,
            PASSWORD_DEFAULT
        );


    /*
     * Cadastrar no banco.
     */

    $stmt =
        $pdo->prepare("
            EXEC cadastrarCliente

                @usuarioCli = :usuarioCli,

                @nomeCli = :nomeCli,

                @senhaCli = :senhaCli,

                @telefoneCli = :telefoneCli,

                @cepCli = :cepCli,

                @enderecoCli = :enderecoCli,

                @emailCli = :emailCli
        ");


    $stmt->execute([

        ":usuarioCli" =>
            $usuario,

        ":nomeCli" =>
            $nome,

        ":senhaCli" =>
            $senhaHash,

        ":telefoneCli" =>
            $telefone,

        ":cepCli" =>
            $cep,

        ":enderecoCli" =>
            $endereco,

        ":emailCli" =>
            $email

    ]);


    /*
     * Buscar o cliente recém-criado.
     */

    $stmtCliente =
        $pdo->prepare("
            SELECT
                idCliente,
                usuarioCli,
                nomeCli,
                emailCli
            FROM tblCliente
            WHERE emailCli = :email
        ");


    $stmtCliente->execute([

        ":email" =>
            $email

    ]);


    $cliente =
        $stmtCliente->fetch(
            PDO::FETCH_ASSOC
        );


    /*
     * Criar sessão automaticamente
     * após o cadastro.
     */

    if ($cliente) {

        $_SESSION["id"] =
            $cliente["idCliente"];

        $_SESSION["usuario"] =
            $cliente["usuarioCli"];

        $_SESSION["nome"] =
            $cliente["nomeCli"];

        $_SESSION["email"] =
            $cliente["emailCli"];
    }


    echo json_encode([

        "sucesso" => true,

        "logado" => true,

        "mensagem" =>
            "Cadastro realizado com sucesso!"

    ]);


} catch (PDOException $e) {

    error_log(
        "Erro SQL cadastro: " .
        $e->getMessage()
    );


    echo json_encode([

        "sucesso" => false,

        "mensagem" =>
            "Erro ao realizar cadastro."

    ]);
}

?>