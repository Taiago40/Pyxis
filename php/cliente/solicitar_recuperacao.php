<?php

header(
    'Content-Type: application/json; charset=utf-8'
);

require_once('conexao.php');
require_once('email.php');


try {

    // ==========================================
    // RECEBER DADOS
    // ==========================================

    $dados = json_decode(
        file_get_contents("php://input"),
        true
    );


    if (!$dados) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" => "Dados inválidos."
        ]);

        exit;
    }


    $email = trim(
        $dados["email"] ?? ""
    );


    // ==========================================
    // VALIDAR E-MAIL
    // ==========================================

    if ($email === "") {

        echo json_encode([
            "sucesso" => false,
            "mensagem" => "Digite seu e-mail."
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
            "mensagem" => "Digite um e-mail válido."
        ]);

        exit;
    }


    // ==========================================
    // PROCURAR CLIENTE
    // ==========================================

    $stmt = $pdo->prepare("

        SELECT

            idCliente,
            nomeCli,
            emailCli

        FROM tblCliente

        WHERE emailCli = :email

    ");


    $stmt->execute([
        ":email" => $email
    ]);


    $cliente =
        $stmt->fetch(PDO::FETCH_ASSOC);


    if (!$cliente) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Não existe uma conta com esse e-mail."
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
    // EXCLUIR TOKENS ANTERIORES
    // ==========================================

    $stmtExcluir = $pdo->prepare("

        DELETE FROM tblRecuperacaoSenha

        WHERE idCliente = :idCliente

    ");


    $stmtExcluir->execute([
        ":idCliente" =>
            $cliente["idCliente"]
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
            $cliente["idCliente"],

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

            $cliente["emailCli"],

            $cliente["nomeCli"],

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
            "Link de recuperação enviado para seu e-mail."
    ]);


} catch (PDOException $e) {

    error_log(
        "Erro SQL recuperação: " .
        $e->getMessage()
    );


    echo json_encode([
        "sucesso" => false,
        "mensagem" =>
            "Erro ao processar recuperação da senha."
    ]);


} catch (Exception $e) {

    error_log(
        "Erro recuperação: " .
        $e->getMessage()
    );


    echo json_encode([
        "sucesso" => false,
        "mensagem" =>
            "Erro ao processar recuperação da senha."
    ]);
}