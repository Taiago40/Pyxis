<?php

require_once "conexao.php";

$idConversa = $_POST["idConversa"];
$mensagem = $_POST["mensagem"];

$tipoRemetente = "Cliente";

$sql = "INSERT INTO tblMensagem
        (idConversa, conteudo, tipoRemetente, dataEnvio)
        VALUES (?, ?, ?, GETDATE())";

$stmt = $pdo->prepare($sql);

$stmt->execute([
    $idConversa,
    $mensagem,
    $tipoRemetente
]);

echo "Mensagem enviada!";

?>