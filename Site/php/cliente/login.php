<?php

header('Content-Type: application/json; charset=utf-8');

require_once('conexao.php');

session_start();

try {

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

    $login = trim($dados["email"] ?? "");
    $senha = trim($dados["senha"] ?? "");

    if ($login === "" || $senha === "") {
        echo json_encode([
            "sucesso" => false,
            "mensagem" => "Preencha todos os campos."
        ]);
        exit;
    }

    $stmt = $pdo->prepare("
        EXEC loginUsuCliente
            @login = :login,
            @senhaCli = :senhaCli
    ");

    $stmt->execute([
        ":login" => $login,
        ":senhaCli" => $senha
    ]);

    $linha = $stmt->fetch(PDO::FETCH_ASSOC);

    if (!$linha || $linha["logger"] !== "Login válido") {

        echo json_encode([
            "sucesso" => false,
            "mensagem" => "Login ou senha incorretos."
        ]);

        exit;
    }

    $_SESSION["id"] = $linha["id"];
    $_SESSION["usuario"] = $linha["usuário"];
    $_SESSION["nome"] = $linha["nome"];

    echo json_encode([
        "sucesso" => true,
        "mensagem" => "Login realizado com sucesso.",
        "usuario" => [
            "id" => $linha["id"],
            "nome" => $linha["nome"],
            "usuario" => $linha["usuário"]
        ]
    ]);

} catch (PDOException $e) {

    echo json_encode([
        "sucesso" => false,
        "mensagem" => "Erro ao realizar login.",
        "erro" => $e->getMessage()
    ]);
}

?>