<?php

header('Content-Type: application/json; charset=utf-8');

require_once('../conexao.php');

session_start();

try {

    if (!isset($_SESSION["id"])) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" => "Usuário não está logado."
        ]);

        exit;
    }

    $dados = json_decode(
        file_get_contents("php://input"),
        true
    );

    $id = $_SESSION["id"];

    $usuario = trim($dados["usu"] ?? "");
    $nome = trim($dados["nome"] ?? "");
    $senha = trim($dados["senha"] ?? "");
    $telefone = trim($dados["telefone"] ?? "");
    $cep = trim($dados["cep"] ?? "");
    $endereco = trim($dados["endereco"] ?? "");
    $email = trim($dados["email"] ?? "");

    $stmt = $pdo->prepare("
        EXEC atualizarCliente
            @idCliente = :id,
            @usuarioCli = :usuario,
            @nomeCli = :nome,
            @senhaCli = :senha,
            @telefoneCli = :telefone,
            @cepCli = :cep,
            @enderecoCli = :endereco,
            @emailCli = :email
    ");

    $stmt->execute([

        ":id" => $id,
        ":usuario" => $usuario,
        ":nome" => $nome,
        ":senha" => $senha,
        ":telefone" => $telefone,
        ":cep" => $cep,
        ":endereco" => $endereco,
        ":email" => $email

    ]);

    $_SESSION["usuario"] = $usuario;
    $_SESSION["nome"] = $nome;
    $_SESSION["email"] = $email;

    echo json_encode([
        "sucesso" => true,
        "mensagem" => "Cliente atualizado com sucesso."
    ]);

} catch (PDOException $e) {

    echo json_encode([
        "sucesso" => false,
        "mensagem" => "Erro ao atualizar cliente.",
        "erro" => $e->getMessage()
    ]);
}

?>