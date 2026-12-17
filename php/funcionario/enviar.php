<?php

require_once "../cliente/conexao.php";

$idConversa = $_POST["idConversa"];
$mensagem = $_POST["mensagem"];

$tipoRemetente = "Funcionario";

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