<?php

header('Content-Type: application/json; charset=utf-8');

require_once('../conexao.php');

try {

    $dados = json_decode(
        file_get_contents("php://input"),
        true
    );

    $idPedido = $dados["idPedido"];

    $stmt = $pdo->prepare("
        EXEC excluirPedido
            @idPedido = :idPedido
    ");

    $stmt->execute([
        ":idPedido" => $idPedido
    ]);

    $resultado = $stmt->fetch(PDO::FETCH_ASSOC);

    echo json_encode([
        "sucesso" => true,
        "mensagem" => $resultado["Status"] ?? "Pedido excluído."
    ]);

} catch (PDOException $e) {

    echo json_encode([
        "sucesso" => false,
        "mensagem" => "Erro ao excluir pedido.",
        "erro" => $e->getMessage()
    ]);
}

?>