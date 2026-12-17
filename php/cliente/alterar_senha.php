<?php

header(
    'Content-Type: application/json; charset=utf-8'
);

require_once('conexao.php');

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


    $token = trim(
        $dados["token"] ?? ""
    );

    $senha = $dados["senha"] ?? "";


    if (
        $token === "" ||
        $senha === ""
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


    /*
     * Hash do token.
     */

    $tokenHash = hash(
        'sha256',
        $token
    );


    /*
     * Procurar token.
     */

    $stmt = $pdo->prepare("
        SELECT

            idRecuperacao,

            idCliente,

            expiraEm,

            usado

        FROM tblRecuperacaoSenha

        WHERE tokenHash = :tokenHash
    ");


    $stmt->execute([
        ":tokenHash" =>
            $tokenHash
    ]);


    $recuperacao =
        $stmt->fetch(PDO::FETCH_ASSOC);


    if (!$recuperacao) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Link de recuperação inválido."
        ]);

        exit;
    }


    /*
     * Verificar se já foi usado.
     */

    if (
        (int)$recuperacao["usado"] === 1
    ) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Este link já foi utilizado."
        ]);

        exit;
    }


    /*
     * Verificar validade.
     */

    $agora =
        new DateTime();

    $expiraEm =
        new DateTime(
            $recuperacao["expiraEm"]
        );


    if ($agora > $expiraEm) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Este link expirou."
        ]);

        exit;
    }


    /*
     * GERAR HASH DA NOVA SENHA.
     */

    $senhaHash = password_hash(
        $senha,
        PASSWORD_DEFAULT
    );


    /*
     * Salvar o HASH.
     */

    $stmtSenha = $pdo->prepare("
        UPDATE tblCliente

        SET senhaCli = :senha

        WHERE idCliente = :idCliente
    ");


    $stmtSenha->execute([

        ":senha" =>
            $senhaHash,

        ":idCliente" =>
            $recuperacao["idCliente"]
    ]);


    /*
     * Marcar token como usado.
     */

    $stmtUsado = $pdo->prepare("
        UPDATE tblRecuperacaoSenha

        SET usado = 1

        WHERE idRecuperacao = :id
    ");


    $stmtUsado->execute([
        ":id" =>
            $recuperacao["idRecuperacao"]
    ]);


    echo json_encode([

        "sucesso" => true,

        "mensagem" =>
            "Senha alterada com sucesso!"
    ]);


} catch (PDOException $e) {

    error_log(
        "Erro SQL alterar senha: " .
        $e->getMessage()
    );

    echo json_encode([

        "sucesso" => false,

        "mensagem" =>
            "Erro ao alterar a senha."
    ]);
}
?>