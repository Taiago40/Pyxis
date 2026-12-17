<?php

header('Content-Type: application/json; charset=utf-8');

require_once('../cliente/conexao.php');

session_start();

try {

    // ==========================================
    // VERIFICAR LOGIN
    // ==========================================

    if (!isset($_SESSION["id"])) {

        throw new Exception(
            "Faça login para continuar."
        );
    }

    $idCliente =
        (int)$_SESSION["id"];


    // ==========================================
    // RECEBER ID DO PAGAMENTO
    // ==========================================

    $dados = json_decode(
        file_get_contents("php://input"),
        true
    );


    $idPagamento = filter_var(
        $dados["idPagamento"] ?? null,
        FILTER_VALIDATE_INT
    );


    if (!$idPagamento) {

        throw new Exception(
            "ID do pagamento inválido."
        );
    }


    // ==========================================
    // VERIFICAR SE O PAGAMENTO PERTENCE AO CLIENTE
    // ==========================================

    $stmt = $pdo->prepare("
        SELECT
            idPagamento,
            idCliente,
            statusPagamento
        FROM tblPagamento
        WHERE idPagamento = :idPagamento
    ");


    $stmt->execute([
        ":idPagamento" =>
            $idPagamento
    ]);


    $pagamento =
        $stmt->fetch(
            PDO::FETCH_ASSOC
        );


    if (!$pagamento) {

        throw new Exception(
            "Pagamento não encontrado."
        );
    }


    if (
        (int)$pagamento["idCliente"]
        !==
        $idCliente
    ) {

        throw new Exception(
            "Este pagamento não pertence ao usuário."
        );
    }


    // ==========================================
    // APROVAR PAGAMENTO
    // ==========================================

    $stmt = $pdo->prepare("
        EXEC dbo.aprovarPagamentoTeste
            @idPagamento = :idPagamento
    ");


    $stmt->execute([
        ":idPagamento" =>
            $idPagamento
    ]);


    // ==========================================
    // FINALIZAR PEDIDO
    // ==========================================

    $stmt = $pdo->prepare("
        EXEC finalizarPedidoPago
            @idPagamento = :idPagamento
    ");


    $stmt->execute([
        ":idPagamento" =>
            $idPagamento
    ]);


    $resultado =
        $stmt->fetch(
            PDO::FETCH_ASSOC
        );


    if (
        !$resultado ||
        !isset($resultado["idPedido"])
    ) {

        throw new Exception(
            "Não foi possível criar o pedido."
        );
    }


    $idPedido =
        (int)$resultado["idPedido"];


    // ==========================================
    // SUCESSO
    // ==========================================

    echo json_encode([

        "sucesso" =>
            true,

        "idPagamento" =>
            $idPagamento,

        "idPedido" =>
            $idPedido,

        "statusPagamento" =>
            "approved",

        "mensagem" =>
            "Pagamento aprovado e pedido criado com sucesso."
    ]);


} catch (Throwable $e) {

    http_response_code(400);

    echo json_encode([

        "sucesso" =>
            false,

        "mensagem" =>
            $e->getMessage()
    ]);
}
?>