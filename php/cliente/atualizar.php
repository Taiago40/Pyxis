<?php

header(
    "Content-Type: application/json; charset=utf-8"
);

require_once("conexao.php");

session_start();


try {

    if (!isset($_SESSION["id"])) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Usuário não está logado."
        ]);

        exit;
    }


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


    $idCliente =
        $_SESSION["id"];


    $usuario =
        trim($dados["usu"] ?? "");

    $nome =
        trim($dados["nome"] ?? "");

    $telefone =
        trim($dados["telefone"] ?? "");

    $cep =
        trim($dados["cep"] ?? "");

    $endereco =
        trim($dados["endereco"] ?? "");

    $email =
        trim($dados["email"] ?? "");


    if (
        $usuario === "" ||
        $nome === "" ||
        $telefone === "" ||
        $cep === "" ||
        $endereco === "" ||
        $email === ""
    ) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Preencha todos os campos."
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
     * Verificar se outro cliente
     * já utiliza o usuário/e-mail.
     */

    $stmtDuplicado =
        $pdo->prepare("
            SELECT idCliente
            FROM tblCliente
            WHERE
                (usuarioCli = :usuario
                OR emailCli = :email)
                AND idCliente <> :id
        ");


    $stmtDuplicado->execute([

        ":usuario" =>
            $usuario,

        ":email" =>
            $email,

        ":id" =>
            $idCliente

    ]);


    if (
        $stmtDuplicado->fetch(
            PDO::FETCH_ASSOC
        )
    ) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Usuário ou e-mail já utilizado por outra conta."
        ]);

        exit;
    }


    /*
     * Buscar senha atual.
     */

    $stmtSenha =
        $pdo->prepare("
            SELECT senhaCli
            FROM tblCliente
            WHERE idCliente = :id
        ");


    $stmtSenha->execute([

        ":id" =>
            $idCliente

    ]);


    $cliente =
        $stmtSenha->fetch(
            PDO::FETCH_ASSOC
        );


    if (!$cliente) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Cliente não encontrado."
        ]);

        exit;
    }


    /*
     * A senha não será alterada
     * nesta operação.
     */

    $senhaHash =
        $cliente["senhaCli"];


    /*
     * Atualizar cliente.
     */

    $stmt =
        $pdo->prepare("
            EXEC atualizarCliente

                @idCliente = :idCliente,

                @usuarioCli = :usuarioCli,

                @nomeCli = :nomeCli,

                @senhaCli = :senhaCli,

                @telefoneCli = :telefoneCli,

                @cepCli = :cepCli,

                @enderecoCli = :enderecoCli,

                @emailCli = :emailCli
        ");


    $stmt->execute([

        ":idCliente" =>
            $idCliente,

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
     * Atualizar dados da sessão.
     */

    $_SESSION["usuario"] =
        $usuario;

    $_SESSION["nome"] =
        $nome;

    $_SESSION["email"] =
        $email;


    echo json_encode([

        "sucesso" => true,

        "mensagem" =>
            "Perfil atualizado com sucesso!"

    ]);


} catch (PDOException $e) {

    error_log(
        "Erro SQL atualizar perfil: " .
        $e->getMessage()
    );


    echo json_encode([

        "sucesso" => false,

        "mensagem" =>
            "Erro ao atualizar o perfil."

    ]);
}

?>