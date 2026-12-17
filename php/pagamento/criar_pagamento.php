<?php

header(
    'Content-Type: application/json; charset=utf-8'
);

require_once('../cliente/conexao.php');
require_once('config.php');

session_start();


try {

    /*
     * ---------------------------------------------
     * LOGIN
     * ---------------------------------------------
     */

    if (
        !isset($_SESSION["id"])
    ) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Faça login para continuar."
        ]);

        exit;
    }


    $idCliente =
        (int)
        $_SESSION["id"];


    /*
     * ---------------------------------------------
     * RECEBER CARRINHO
     * ---------------------------------------------
     */

    $dados =
        json_decode(
            file_get_contents(
                "php://input"
            ),
            true
        );


    if (
        !isset($dados["itens"]) ||
        !is_array($dados["itens"]) ||
        count($dados["itens"]) === 0
    ) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Carrinho vazio."
        ]);

        exit;
    }


    /*
     * ---------------------------------------------
     * VALIDAR PRODUTOS PELO BANCO
     * ---------------------------------------------
     *
     * Nunca confiar no preço enviado
     * pelo JavaScript.
     */

    $itens =
        [];

    $valorTotal =
        0;


    foreach (
        $dados["itens"]
        as $item
    ) {

        $idProduto =
            filter_var(
                $item["idProduto"]
                ?? null,
                FILTER_VALIDATE_INT
            );


        $quantidade =
            filter_var(
                $item["quantidade"]
                ?? null,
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


        /*
         * Buscar preço real.
         */

        $stmt =
            $pdo->prepare("
                SELECT
                    idProduto,
                    nomeProduto,
                    preco,
                    estoque

                FROM tblProduto

                WHERE
                    idProduto =
                        :idProduto
            ");


        $stmt->execute([
            ":idProduto" =>
                $idProduto
        ]);


        $produto =
            $stmt->fetch(
                PDO::FETCH_ASSOC
            );


        if (
            !$produto
        ) {

            throw new Exception(
                "Produto não encontrado."
            );
        }


        if (
            (int)
            $produto["estoque"]
            <
            $quantidade
        ) {

            throw new Exception(
                "Estoque insuficiente para " .
                $produto["nomeProduto"] .
                "."
            );
        }


        $preco =
            (float)
            $produto["preco"];


        $subtotal =
            $preco *
            $quantidade;


        $valorTotal +=
            $subtotal;


        $itens[] = [

            "idProduto" =>
                (int)
                $produto[
                    "idProduto"
                ],

            "quantidade" =>
                $quantidade,

            "precoUnitario" =>
                $preco
        ];
    }


    /*
     * ---------------------------------------------
     * REFERÊNCIA ÚNICA
     * ---------------------------------------------
     */

    $referencia =
        "PYX-" .
        $idCliente .
        "-" .
        strtoupper(
            bin2hex(
                random_bytes(8)
            )
        );


    /*
     * ---------------------------------------------
     * CADASTRAR PAGAMENTO NO PYXIS
     * ---------------------------------------------
     */

    $pdo->beginTransaction();


    try {

        $stmt =
            $pdo->prepare("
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
            !isset(
                $resultado["idPagamento"]
            )
        ) {

            throw new Exception(
                "Não foi possível criar o pagamento."
            );
        }


        $idPagamento =
            (int)
            $resultado[
                "idPagamento"
            ];


        /*
         * Salvar produtos do pagamento.
         */

        foreach (
            $itens
            as $item
        ) {

            $stmt =
                $pdo->prepare("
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
                    $item[
                        "idProduto"
                    ],

                ":quantidade" =>
                    $item[
                        "quantidade"
                    ],

                ":precoUnitario" =>
                    $item[
                        "precoUnitario"
                    ]
            ]);
        }


        $pdo->commit();


    } catch (
        Throwable $e
    ) {

        if (
            $pdo->inTransaction()
        ) {

            $pdo->rollBack();
        }


        throw $e;
    }


    /*
     * ---------------------------------------------
     * CRIAR PREFERÊNCIA NO MERCADO PAGO
     * ---------------------------------------------
     */

    $itensMercadoPago =
        [];


    foreach (
        $itens
        as $item
    ) {

        /*
         * Buscar novamente o nome.
         */

        $stmt =
            $pdo->prepare("
                SELECT
                    nomeProduto

                FROM tblProduto

                WHERE
                    idProduto =
                        :idProduto
            ");


        $stmt->execute([
            ":idProduto" =>
                $item[
                    "idProduto"
                ]
        ]);


        $produto =
            $stmt->fetch(
                PDO::FETCH_ASSOC
            );


        $itensMercadoPago[] = [

            "id" =>
                (string)
                $item[
                    "idProduto"
                ],

            "title" =>
                $produto[
                    "nomeProduto"
                ],

            "quantity" =>
                $item[
                    "quantidade"
                ],

            "currency_id" =>
                "BRL",

            "unit_price" =>
                $item[
                    "precoUnitario"
                ]
        ];
    }


    /*
     * URL do webhook.
     *
     * PRECISA ser pública e HTTPS
     * quando usada pelo Mercado Pago.
     */

    $notificationUrl =
        URL_SITE .
        "/php/pagamento/webhook.php";


    $preferencia = [

        "items" =>
            $itensMercadoPago,

        "external_reference" =>
            $referencia,

        "notification_url" =>
            $notificationUrl,

        "back_urls" => [

            "success" =>
                URL_SITE .
                "/pagamento_sucesso.html",

            "failure" =>
                URL_SITE .
                "/pagamento_falhou.html",

            "pending" =>
                URL_SITE .
                "/pagamento_pendente.html"
        ],

        "auto_return" =>
            "approved"
    ];


    $ch =
        curl_init(
            "https://api.mercadopago.com/checkout/preferences"
        );


    curl_setopt_array(
        $ch,
        [

            CURLOPT_RETURNTRANSFER =>
                true,

            CURLOPT_POST =>
                true,

            CURLOPT_HTTPHEADER => [

                "Content-Type: application/json",

                "Authorization: Bearer " .
                MERCADO_PAGO_ACCESS_TOKEN
            ],

            CURLOPT_POSTFIELDS =>
                json_encode(
                    $preferencia
                ),

            CURLOPT_TIMEOUT =>
                20
        ]
    );


    $resposta =
        curl_exec($ch);


    $httpCode =
        curl_getinfo(
            $ch,
            CURLINFO_HTTP_CODE
        );


    $erroCurl =
        curl_error($ch);


    curl_close($ch);


    if (
        $resposta === false
    ) {

        throw new Exception(
            "Erro ao conectar ao Mercado Pago: " .
            $erroCurl
        );
    }


    $resultadoMP =
        json_decode(
            $resposta,
            true
        );


    if (
        $httpCode < 200 ||
        $httpCode >= 300 ||
        !isset(
            $resultadoMP["init_point"]
        )
    ) {

        error_log(
            "Mercado Pago: " .
            $resposta
        );


        throw new Exception(
            "Não foi possível criar o pagamento."
        );
    }


    /*
     * ---------------------------------------------
     * SALVAR ID DA PREFERÊNCIA
     * ---------------------------------------------
     */

    $stmt =
        $pdo->prepare("
            UPDATE tblPagamento

            SET
                idPreferenciaMP =
                    :idPreferenciaMP,

                atualizadoEm =
                    SYSDATETIME()

            WHERE
                idPagamento =
                    :idPagamento
        ");


    $stmt->execute([

        ":idPreferenciaMP" =>
            (string)
            $resultadoMP[
                "id"
            ],

        ":idPagamento" =>
            $idPagamento
    ]);


    /*
     * ---------------------------------------------
     * RETORNAR URL
     * ---------------------------------------------
     */

    echo json_encode([

        "sucesso" =>
            true,

        "url" =>
            $resultadoMP[
                "init_point"
            ],

        "idPagamento" =>
            $idPagamento,

        "referencia" =>
            $referencia
    ]);


} catch (
    Throwable $e
) {

    error_log(
        "CRIAR PAGAMENTO: " .
        $e->getMessage()
    );


    echo json_encode([

        "sucesso" =>
            false,

        "mensagem" =>
            $e->getMessage()
    ]);
}

?>