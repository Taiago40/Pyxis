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

    $id = $_SESSION["id"];

    $stmt = $pdo->prepare("
        EXEC excluirCliente
            @idCliente = :id
    ");

    $stmt->execute([
        ":id" => $id
    ]);

    $resultado = $stmt->fetch(PDO::FETCH_ASSOC);

    session_unset();
    session_destroy();

    echo json_encode([
        "sucesso" => true,
        "mensagem" => $resultado["Status"] ?? "Cliente excluído."
    ]);

} catch (PDOException $e) {

    echo json_encode([
        "sucesso" => false,
        "mensagem" => "Erro ao excluir cliente.",
        "erro" => $e->getMessage()
    ]);
}

?>