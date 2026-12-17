<?php

header('Content-Type: application/json; charset=utf-8');

require_once "../cliente/conexao.php";

try {
    $sql = "
        SELECT
            c.idConversa,
            c.idCliente,
            cl.nomeCli AS nomeCliente,
            c.statusConversa,
            m.ultimaMensagem
        FROM tblConversa AS c

        INNER JOIN tblCliente AS cl
            ON cl.idCliente = c.idCliente

        OUTER APPLY (
            SELECT TOP 1
                msg.conteudo AS ultimaMensagem
            FROM tblMensagem AS msg
            WHERE msg.idConversa = c.idConversa
            ORDER BY msg.idMensagem DESC
        ) AS m

        ORDER BY c.idConversa DESC
    ";

    $stmt = $pdo->query($sql);

    $conversas = $stmt->fetchAll(PDO::FETCH_ASSOC);

    echo json_encode(
        $conversas,
        JSON_UNESCAPED_UNICODE
    );

} catch (PDOException $e) {
    http_response_code(500);

    echo json_encode([
        'sucesso' => false,
        'mensagem' => 'Erro ao carregar as conversas.'
    ], JSON_UNESCAPED_UNICODE);
}
