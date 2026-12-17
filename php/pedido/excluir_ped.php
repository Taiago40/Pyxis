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


    $idPedido =
        filter_var(
            $dados["idPedido"] ?? null,
            FILTER_VALIDATE_INT
        );


    if (!$idPedido) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" => "Pedido inválido."
        ]);

        exit;
    }


    $idCliente =
        (int) $_SESSION["id"];


    $stmt = $pdo->prepare("
        EXEC excluirPedido

            @idPedido = :idPedido,

            @idCliente = :idCliente
    ");


    $stmt->execute([

        ":idPedido" =>
            $idPedido,

        ":idCliente" =>
            $idCliente
    ]);


    $resultado =
        $stmt->fetch(PDO::FETCH_ASSOC);


    $mensagem =
        $resultado["Status"]
        ?? "Pedido excluído.";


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
        "Erro ao excluir pedido: " .
        $e->getMessage()
    );


    echo json_encode([

        "sucesso" => false,

        "mensagem" =>
            "Erro ao excluir pedido."
    ]);
}

?>