<?php

header(
    'Content-Type: application/json; charset=utf-8'
);

require_once('../cliente/conexao.php');

session_start();

try {

    if (!isset($_SESSION["id"])) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" => "Usuário não está logado."
        ]);

        exit;
    }


    $idCliente = (int) $_SESSION["id"];


    $stmt = $pdo->prepare("
        EXEC listarPedido
            @idCliente = :idCliente
    ");


    $stmt->execute([
        ":idCliente" => $idCliente
    ]);


    $pedidos = [];


    while ($linha = $stmt->fetch(PDO::FETCH_ASSOC)) {

        $pedidos[] = $linha;
    }


    echo json_encode([
        "sucesso" => true,
        "pedidos" => $pedidos
    ]);


} catch (PDOException $e) {

    error_log(
        "Erro ao listar pedidos: " .
        $e->getMessage()
    );


    echo json_encode([
        "sucesso" => false,
        "mensagem" => "Erro ao listar pedidos."
    ]);
}

?>