
<?php

header('Content-Type: application/json; charset=utf-8');

try {
    require_once __DIR__ . '/conexao.php';

    $idConversa = filter_input(
        INPUT_GET,
        'idConversa',
        FILTER_VALIDATE_INT
    );

    if (!$idConversa || $idConversa <= 0) {
        http_response_code(400);

        echo json_encode([
            "sucesso" => false,
            "mensagem" => "ID da conversa inválido."
        ]);

        exit;
    }

    $sql = "
        SELECT conteudo, tipoRemetente, dataEnvio
        FROM tblMensagem
        WHERE idConversa = ?
        ORDER BY dataEnvio ASC
    ";

    $stmt = $pdo->prepare($sql);
    $stmt->execute([$idConversa]);

    echo json_encode(
        $stmt->fetchAll(PDO::FETCH_ASSOC),
        JSON_UNESCAPED_UNICODE
    );

} catch (Throwable $erro) {
    error_log("Erro ao carregar mensagens: " . $erro->getMessage());

    http_response_code(500);

    echo json_encode([
        "sucesso" => false,
        "mensagem" => "Não foi possível carregar as mensagens."
    ]);
}
?>
