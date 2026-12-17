<?php

/*
 * Este arquivo é INTERNO.
 *
 * Ele não deve ser chamado diretamente
 * pelo navegador.
 *
 * O webhook chama a função abaixo
 * depois de validar o pagamento.
 */


function cadastrarPedidoPago(
    PDO $pdo,
    int $idPagamento
) {

    /*
     * A procedure faz toda a operação
     * dentro de uma transação.
     */

    $stmt = $pdo->prepare("
        EXEC finalizarPedidoPago
            @idPagamento = :idPagamento
    ");


    $stmt->execute([
        ":idPagamento" =>
            $idPagamento
    ]);


    /*
     * A procedure retorna o ID
     * do pedido criado.
     */

    $resultado =
        $stmt->fetch(
            PDO::FETCH_ASSOC
        );


    if (!$resultado) {

        throw new Exception(
            "Não foi possível obter o pedido criado."
        );
    }


    return (int)
        $resultado["idPedido"];
}

?>