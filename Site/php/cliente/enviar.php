<?php 

require_once "conexao.php";

$mensagem = $_POST["mensagem"]; 
$idConversa = 1;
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