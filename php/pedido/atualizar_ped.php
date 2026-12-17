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


    $idPedido =
        filter_var(
            $dados["idPedido"] ?? null,
            FILTER_VALIDATE_INT
        );


    $descriPedido =
        trim(
            $dados["descriPedido"] ?? ""
        );


    $dataPedido =
        trim(
            $dados["dataPedido"] ?? ""
        );


    $statusPedido =
        trim(
            $dados["statusPedido"] ?? ""
        );


    if (
        !$idPedido ||
        $descriPedido === "" ||
        $dataPedido === "" ||
        $statusPedido === ""
    ) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" => "Preencha todos os dados do pedido."
        ]);

        exit;
    }


    /*
     * O cliente vem exclusivamente
     * da sessão.
     */

    $idCliente =
        (int) $_SESSION["id"];


    $stmt = $pdo->prepare("
        EXEC atualizarPedido

            @idPedido = :idPedido,

            @idCliente = :idCliente,

            @descriPedido = :descriPedido,

            @dataPedido = :dataPedido,

            @statusPedido = :statusPedido
    ");


    $stmt->execute([

        ":idPedido" =>
            $idPedido,

        ":idCliente" =>
            $idCliente,

        ":descriPedido" =>
            $descriPedido,

        ":dataPedido" =>
            $dataPedido,

        ":statusPedido" =>
            $statusPedido
    ]);


    $resultado =
        $stmt->fetch(PDO::FETCH_ASSOC);


    $mensagem =
        $resultado["Status"]
        ?? "Pedido atualizado.";


    $sucesso =
        strpos(
            strtolower($mensagem),
            "sucesso"
        ) !== false;


    echo json_encode([

        "sucesso" =>
            $sucesso,

        "mensagem" =>
            $mensagem
    ]);


} catch (PDOException $e) {

    error_log(
        "Erro ao atualizar pedido: " .
        $e->getMessage()
    );


    echo json_encode([

        "sucesso" => false,

        "mensagem" =>
            "Erro ao atualizar pedido."
    ]);
}

?>