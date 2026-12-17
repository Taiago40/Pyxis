<?php

header('Content-Type: application/json; charset=utf-8');

require_once('../cliente/conexao.php');

session_start();

try {

    // ==========================================
    // VERIFICAR LOGIN
    // ==========================================

    if (!isset($_SESSION["id"])) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" => "Faça login para continuar."
        ]);

        exit;
    }

    $idCliente = (int) $_SESSION["id"];


    // ==========================================
    // RECEBER CARRINHO
    // ==========================================

    $dados = json_decode(
        file_get_contents("php://input"),
        true
    );

    if (
        !isset($dados["itens"]) ||
        !is_array($dados["itens"]) ||
        count($dados["itens"]) === 0
    ) {

        throw new Exception(
            "Carrinho vazio."
        );
    }


    // ==========================================
    // VALIDAR PRODUTOS
    // ==========================================

    $itens = [];
    $valorTotal = 0;


    foreach ($dados["itens"] as $item) {

        $idProduto = filter_var(
            $item["idProduto"] ?? null,
            FILTER_VALIDATE_INT
        );

        $quantidade = filter_var(
            $item["quantidade"] ?? null,
            FILTER_VALIDATE_INT
        );


        if (
            !$idProduto ||
            !$quantidade ||
            $quantidade < 1
        ) {

            throw new Exception(
                "Produto ou quantidade inválida."
            );
        }


        // Buscar produto diretamente do banco
        $stmt = $pdo->prepare("
            SELECT
                idProduto,
                nomeProduto,
                preco,
                estoque
            FROM tblProduto
            WHERE idProduto = :idProduto
        ");

        $stmt->execute([
            ":idProduto" => $idProduto
        ]);

        $produto = $stmt->fetch(
            PDO::FETCH_ASSOC
        );


        if (!$produto) {

            throw new Exception(
                "Produto não encontrado."
            );
        }


        // Verificar estoque
        if (
            (int)$produto["estoque"]
            <
            $quantidade
        ) {

            throw new Exception(
                "Estoque insuficiente para o produto " .
                $produto["nomeProduto"] . "."
            );
        }


        // Preço REAL do banco
        $preco = (float)$produto["preco"];

        $subtotal =
            $preco * $quantidade;

        $valorTotal += $subtotal;


        $itens[] = [

            "idProduto" =>
                (int)$produto["idProduto"],

            "quantidade" =>
                $quantidade,

            "precoUnitario" =>
                $preco
        ];
    }


    // ==========================================
    // REFERÊNCIA DO PAGAMENTO
    // ==========================================

    $referencia =
        "TESTE-PYX-" .
        $idCliente .
        "-" .
        strtoupper(
            bin2hex(
                random_bytes(6)
            )
        );


    // ==========================================
    // CRIAR PAGAMENTO
    // ==========================================

    $pdo->beginTransaction();


    try {

        $stmt = $pdo->prepare("
            EXEC cadastrarPagamento

                @idCliente =
                    :idCliente,

                @referencia =
                    :referencia,

                @valorTotal =
                    :valorTotal
        ");


        $stmt->execute([

            ":idCliente" =>
                $idCliente,

            ":referencia" =>
                $referencia,

            ":valorTotal" =>
                $valorTotal
        ]);


        $resultado =
            $stmt->fetch(
                PDO::FETCH_ASSOC
            );


        if (
            !$resultado ||
            !isset($resultado["idPagamento"])
        ) {

            throw new Exception(
                "Não foi possível criar o pagamento."
            );
        }


        $idPagamento =
            (int)$resultado["idPagamento"];


        // ======================================
        // CADASTRAR ITENS DO PAGAMENTO
        // ======================================

        foreach ($itens as $item) {

            $stmt = $pdo->prepare("
                EXEC cadastrarItemPagamento

                    @idPagamento =
                        :idPagamento,

                    @idProduto =
                        :idProduto,

                    @quantidade =
                        :quantidade,

                    @precoUnitario =
                        :precoUnitario
            ");


            $stmt->execute([

                ":idPagamento" =>
                    $idPagamento,

                ":idProduto" =>
                    $item["idProduto"],

                ":quantidade" =>
                    $item["quantidade"],

                ":precoUnitario" =>
                    $item["precoUnitario"]
            ]);
        }


        $pdo->commit();


        // ======================================
        // RETORNAR PAGAMENTO PENDENTE
        // ======================================

        echo json_encode([

            "sucesso" =>
                true,

            "idPagamento" =>
                $idPagamento,

            "referencia" =>
                $referencia,

            "valorTotal" =>
                $valorTotal,

            "statusPagamento" =>
                "pending",

            "mensagem" =>
                "Pagamento de teste criado."
        ]);


    } catch (Throwable $e) {

        if ($pdo->inTransaction()) {
            $pdo->rollBack();
        }

        throw $e;
    }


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