<?php

require_once "conexao.php";

$idConversa = $_GET["idConversa"];

$sql = "SELECT conteudo, tipoRemetente, dataEnvio
        FROM tblMensagem
        WHERE idConversa = ?
        ORDER BY dataEnvio ASC";

$stmt = $pdo->prepare($sql);
$stmt->execute([$idConversa]);

$mensagens = $stmt->fetchAll(PDO::FETCH_ASSOC);

header('Content-Type: application/json; charset=utf-8');

echo json_encode($mensagens);

?>