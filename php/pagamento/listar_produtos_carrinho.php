<?php

header('Content-Type: application/json; charset=utf-8');

require_once('../cliente/conexao.php');

try {

    $dados = json_decode(
        file_get_contents("php://input"),
        true
    );

    if (
        !isset($dados["ids"]) ||
        !is_array($dados["ids"]) ||
        count($dados["ids"]) === 0
    ) {

        echo json_encode([
            "sucesso" => true,
            "produtos" => []
        ]);

        exit;
    }


    // ==========================================
    // LIMPAR E VALIDAR IDS
    // ==========================================

    $ids = [];

    foreach ($dados["ids"] as $id) {

        $id = filter_var(
            $id,
            FILTER_VALIDATE_INT
        );

        if ($id && $id > 0) {
            $ids[] = $id;
        }
    }


    $ids = array_values(
        array_unique($ids)
    );


    if (count($ids) === 0) {

        echo json_encode([
            "sucesso" => true,
            "produtos" => []
        ]);

        exit;
    }


    // ==========================================
    // CRIAR PLACEHOLDERS
    // ==========================================

    $placeholders = [];

    $parametros = [];

    foreach ($ids as $indice => $id) {

        $nomeParametro =
            ":id" . $indice;

        $placeholders[] =
            $nomeParametro;

        $parametros[$nomeParametro] =
            $id;
    }


    // ==========================================
    // BUSCAR PRODUTOS
    // ==========================================

    $sql = "
        SELECT
            idProduto,
            nomeProduto,
            preco,
            estoque,
            descriProduto
        FROM tblProduto
        WHERE idProduto IN (
            " .
            implode(
                ", ",
                $placeholders
            )
            . "
        )
        ORDER BY idProduto
    ";


    $stmt =
        $pdo->prepare($sql);


    $stmt->execute(
        $parametros
    );


    $produtos =
        $stmt->fetchAll(
            PDO::FETCH_ASSOC
        );


    // ==========================================
    // RETORNO
    // ==========================================

    echo json_encode([

        "sucesso" =>
            true,

        "produtos" =>
            $produtos
    ]);


} catch (Throwable $e) {

    http_response_code(500);

    echo json_encode([

        "sucesso" =>
            false,

        "mensagem" =>
            $e->getMessage()
    ]);
}

?>