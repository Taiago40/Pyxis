<?php

header('Content-Type: application/json; charset=utf-8');

require_once('../cliente/conexao.php');

try {

    $dados = json_decode(
        file_get_contents("php://input"),
        true
    );

    $idPagamento = (int)($dados['idPagamento'] ?? 0);

    if ($idPagamento <= 0) {
        throw new Exception("ID do pagamento inválido.");
    }

    // 1. Simula aprovação
    $stmt = $pdo->prepare("
        EXEC aprovarPagamentoTeste
            @idPagamento = :idPagamento
    ");

    $stmt->execute([
        ':idPagamento' => $idPagamento
    ]);

    // 2. Finaliza o pedido
    $stmt = $pdo->prepare("
        EXEC finalizarPedidoPago
            @idPagamento = :idPagamento
    ");

    $stmt->execute([
        ':idPagamento' => $idPagamento
    ]);

    $resultado = $stmt->fetch(PDO::FETCH_ASSOC);

    if (!$resultado) {
        throw new Exception(
            "Não foi possível obter o pedido."
        );
    }

    echo json_encode([
        'sucesso' => true,
        'idPedido' => (int)$resultado['idPedido'],
        'mensagem' => 'Pagamento aprovado e pedido criado.'
    ]);

} catch (Throwable $e) {

    http_response_code(400);

    echo json_encode([
        'sucesso' => false,
        'mensagem' => $e->getMessage()
    ]);
}