<?php

header(
    'Content-Type: application/json; charset=utf-8'
);

require_once('conexao.php');
require_once('email.php');

session_start();


try {

    // ==========================================
    // VERIFICAR LOGIN
    // ==========================================

    if (!isset($_SESSION["id"])) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Usuário não está logado."
        ]);

        exit;
    }


    $idCliente =
        $_SESSION["id"];


    // ==========================================
    // BUSCAR CLIENTE
    // ==========================================

    $stmt = $pdo->prepare("

        SELECT

            nomeCli,
            emailCli

        FROM tblCliente

        WHERE idCliente = :id

    ");


    $stmt->execute([
        ":id" => $idCliente
    ]);


    $cliente =
        $stmt->fetch(PDO::FETCH_ASSOC);


    if (!$cliente) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Cliente não encontrado."
        ]);

        exit;
    }


    $email =
        trim($cliente["emailCli"]);


    $nome =
        $cliente["nomeCli"];


    if ($email === "") {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Sua conta não possui um e-mail."
        ]);

        exit;
    }


    // ==========================================
    // GERAR TOKEN
    // ==========================================

    $token =
        bin2hex(
            random_bytes(32)
        );


    $tokenHash =
        hash(
            'sha256',
            $token
        );


    // ==========================================
    // APAGAR TOKENS ANTIGOS
    // ==========================================

    $stmtExcluir = $pdo->prepare("

        DELETE FROM tblRecuperacaoSenha

        WHERE idCliente = :id

    ");


    $stmtExcluir->execute([
        ":id" => $idCliente
    ]);


    // ==========================================
    // EXPIRAÇÃO
    // ==========================================

    $expiraEm = date(
        'Y-m-d H:i:s',
        time() + (15 * 60)
    );


    // ==========================================
    // SALVAR TOKEN
    // ==========================================

    $stmtToken = $pdo->prepare("

        INSERT INTO tblRecuperacaoSenha
        (
            idCliente,
            tokenHash,
            expiraEm,
            usado
        )

        VALUES
        (
            :idCliente,
            :tokenHash,
            :expiraEm,
            0
        )

    ");


    $stmtToken->execute([

        ":idCliente" =>
            $idCliente,

        ":tokenHash" =>
            $tokenHash,

        ":expiraEm" =>
            $expiraEm

    ]);


    // ==========================================
    // LINK
    // ==========================================

    $link =
        'http://localhost/Pyxis-Site/' .
        'redefinir_senha.html?token=' .
        urlencode($token);


    // ==========================================
    // ENVIAR E-MAIL
    // ==========================================

    $enviado =
        enviarEmailRecuperacao(
            $email,
            $nome,
            $link
        );


    if (!$enviado) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Não foi possível enviar o e-mail."
        ]);

        exit;
    }


    echo json_encode([
        "sucesso" => true,
        "mensagem" =>
            "Um link para alteração da senha foi enviado para seu e-mail."
    ]);


} catch (PDOException $e) {

    error_log(
        "Erro SQL solicitar_senha: " .
        $e->getMessage()
    );


    echo json_encode([
        "sucesso" => false,
        "mensagem" =>
            "Erro ao solicitar alteração da senha."
    ]);
}