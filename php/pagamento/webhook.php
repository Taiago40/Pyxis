<?php

header(
    'Content-Type: application/json; charset=utf-8'
);

require_once('../cliente/conexao.php');
require_once('../pedido/cadastrar_ped.php');
require_once('config.php');


/*
 * -----------------------------------------------------
 * FUNÇÃO PARA LER HEADER
 * -----------------------------------------------------
 */

function obterHeader($nome)
{
    $chave =
        'HTTP_' .
        strtoupper(
            str_replace(
                '-',
                '_',
                $nome
            )
        );


    return $_SERVER[$chave]
        ?? null;
}


/*
 * -----------------------------------------------------
 * VALIDAR ASSINATURA DO MERCADO PAGO
 * -----------------------------------------------------
 */

function validarWebhookMercadoPago()
{
    $xSignature =
        obterHeader(
            'x-signature'
        );


    $xRequestId =
        obterHeader(
            'x-request-id'
        );


    /*
     * O Mercado Pago envia data.id
     * na URL.
     */

    $dataId =
        $_GET['data.id']
        ?? '';


    if (
        !$xSignature ||
        !$xRequestId ||
        !$dataId
    ) {

        return false;
    }


    /*
     * Extrair ts e v1.
     */

    $partes =
        explode(
            ',',
            $xSignature
        );


    $ts = null;
    $hash = null;


    foreach ($partes as $parte) {

        $chaveValor =
            explode(
                '=',
                trim($parte),
                2
            );


        if (
            count($chaveValor) !== 2
        ) {
            continue;
        }


        $chave =
            trim(
                $chaveValor[0]
            );


        $valor =
            trim(
                $chaveValor[1]
            );


        if ($chave === 'ts') {

            $ts =
                $valor;

        } elseif ($chave === 'v1') {

            $hash =
                $valor;
        }
    }


    if (
        !$ts ||
        !$hash
    ) {

        return false;
    }


    /*
     * Evitar replay de uma notificação
     * muito antiga.
     *
     * O timestamp enviado pelo Mercado
     * Pago é em milissegundos.
     */

    $agora =
        (int)
        floor(
            microtime(true) * 1000
        );


    $timestamp =
        (int) $ts;


    $diferenca =
        abs(
            $agora -
            $timestamp
        );


    /*
     * 5 minutos.
     */

    if (
        $diferenca >
        300000
    ) {

        return false;
    }


    /*
     * Manifest oficial:
     *
     * id:<data.id>;
     * request-id:<x-request-id>;
     * ts:<ts>;
     */

    $manifest =
        'id:' .
        $dataId .
        ';request-id:' .
        $xRequestId .
        ';ts:' .
        $ts .
        ';';


    $assinaturaCalculada =
        hash_hmac(
            'sha256',
            $manifest,
            MERCADO_PAGO_WEBHOOK_SECRET
        );


    return hash_equals(
        $hash,
        $assinaturaCalculada
    );
}


/*
 * -----------------------------------------------------
 * INÍCIO
 * -----------------------------------------------------
 */

try {

    /*
     * Só aceitar POST.
     */

    if (
        $_SERVER['REQUEST_METHOD']
        !== 'POST'
    ) {

        http_response_code(405);

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Método não permitido."
        ]);

        exit;
    }


    /*
     * Validar assinatura.
     */

    if (
        !validarWebhookMercadoPago()
    ) {

        http_response_code(401);

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Webhook não autorizado."
        ]);

        exit;
    }


    /*
     * Ler corpo.
     */

    $corpo =
        file_get_contents(
            "php://input"
        );


    $dados =
        json_decode(
            $corpo,
            true
        );


    /*
     * Aceitar somente notificações
     * de pagamento.
     */

    $tipo =
        $dados["type"]
        ?? $_GET["type"]
        ?? null;


    if (
        $tipo !== "payment"
    ) {

        /*
         * Não é erro.
         * Apenas não é uma notificação
         * que precisamos processar.
         */

        http_response_code(200);

        echo json_encode([
            "sucesso" => true
        ]);

        exit;
    }


    /*
     * Pegar ID do pagamento.
     */

    $idPagamentoMP =
        $_GET["data.id"]
        ?? $dados["data"]["id"]
        ?? null;


    if (
        !$idPagamentoMP
    ) {

        http_response_code(400);

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "ID do pagamento ausente."
        ]);

        exit;
    }


    /*
     * -------------------------------------------------
     * CONSULTAR PAGAMENTO DIRETAMENTE NO MERCADO PAGO
     * -------------------------------------------------
     *
     * Não confiamos no status enviado
     * pelo navegador.
     */

    $url =
        "https://api.mercadopago.com/v1/payments/" .
        rawurlencode(
            $idPagamentoMP
        );


    $ch =
        curl_init($url);


    curl_setopt_array(
        $ch,
        [

            CURLOPT_RETURNTRANSFER =>
                true,

            CURLOPT_HTTPHEADER => [

                "Authorization: Bearer " .
                MERCADO_PAGO_ACCESS_TOKEN,

                "Content-Type: application/json"
            ],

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
            "Erro ao consultar Mercado Pago: " .
            $erroCurl
        );
    }


    if (
        $httpCode !== 200
    ) {

        throw new Exception(
            "Mercado Pago retornou HTTP " .
            $httpCode
        );
    }


    $pagamento =
        json_decode(
            $resposta,
            true
        );


    if (
        !is_array($pagamento)
    ) {

        throw new Exception(
            "Resposta inválida do Mercado Pago."
        );
    }


    /*
     * -------------------------------------------------
     * DADOS DO PAGAMENTO
     * -------------------------------------------------
     */

    $status =
        $pagamento["status"]
        ?? null;


    $referencia =
        $pagamento["external_reference"]
        ?? null;


    $valorPago =
        isset(
            $pagamento["transaction_amount"]
        )
        ? (float)
            $pagamento[
                "transaction_amount"
            ]

        : null;


    $idPreferencia =
        $pagamento[
            "order"
        ][
            "id"
        ]
        ?? null;


    if (
        !$referencia ||
        $valorPago === null
    ) {

        throw new Exception(
            "Pagamento sem referência ou valor."
        );
    }


    /*
     * -------------------------------------------------
     * LOCALIZAR PAGAMENTO NO PYXIS
     * -------------------------------------------------
     */

    $stmt =
        $pdo->prepare("
            SELECT
                idPagamento,
                idCliente,
                valorTotal,
                statusPagamento,
                idPedido

            FROM tblPagamento

            WHERE referencia =
                :referencia
        ");


    $stmt->execute([
        ":referencia" =>
            $referencia
    ]);


    $pagamentoPyxis =
        $stmt->fetch(
            PDO::FETCH_ASSOC
        );


    if (
        !$pagamentoPyxis
    ) {

        throw new Exception(
            "Referência de pagamento não pertence ao Pyxis."
        );
    }


    /*
     * -------------------------------------------------
     * CONFERIR VALOR
     * -------------------------------------------------
     */

    $valorEsperado =
        (float)
        $pagamentoPyxis[
            "valorTotal"
        ];


    if (
        abs(
            $valorPago -
            $valorEsperado
        ) > 0.01
    ) {

        throw new Exception(
            "Valor do pagamento não confere."
        );
    }


    /*
     * -------------------------------------------------
     * ATUALIZAR PAGAMENTO
     * -------------------------------------------------
     */

    $stmt =
        $pdo->prepare("
            EXEC atualizarPagamento

                @referencia =
                    :referencia,

                @idPagamentoMP =
                    :idPagamentoMP,

                @idPreferenciaMP =
                    :idPreferenciaMP,

                @statusPagamento =
                    :statusPagamento
        ");


    $stmt->execute([

        ":referencia" =>
            $referencia,

        ":idPagamentoMP" =>
            (string)
            $idPagamentoMP,

        ":idPreferenciaMP" =>
            $idPreferencia
            ? (string)
                $idPreferencia
            : null,

        ":statusPagamento" =>
            $status
    ]);


    /*
     * -------------------------------------------------
     * SOMENTE APROVADO CRIA PEDIDO
     * -------------------------------------------------
     */

    if (
        $status !== "approved"
    ) {

        http_response_code(200);

        echo json_encode([

            "sucesso" =>
                true,

            "mensagem" =>
                "Pagamento recebido com status: " .
                $status
        ]);

        exit;
    }


    /*
     * -------------------------------------------------
     * FINALIZAR PEDIDO
     * -------------------------------------------------
     */

    $idPedido =
        cadastrarPedidoPago(
            $pdo,
            (int)
            $pagamentoPyxis[
                "idPagamento"
            ]
        );


    /*
     * Mercado Pago recebeu o webhook.
     */

    http_response_code(200);


    echo json_encode([

        "sucesso" =>
            true,

        "mensagem" =>
            "Pagamento confirmado e pedido criado.",

        "idPedido" =>
            $idPedido
    ]);


} catch (Throwable $e) {

    error_log(
        "WEBHOOK MERCADO PAGO: " .
        $e->getMessage()
    );


    /*
     * 500 faz o Mercado Pago tentar
     * novamente a notificação.
     */

    http_response_code(500);


    echo json_encode([

        "sucesso" =>
            false,

        "mensagem" =>
            "Erro ao processar webhook."
    ]);
}

?>