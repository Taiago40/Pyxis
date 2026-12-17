<?php

$servidor = "LAB02T-10\\SQLEXPRESS";
$banco = "PyxisDB";
$usuario = "sa";
$senha = "etesp";

try {

    $pdo = new PDO(
        "sqlsrv:Server=$servidor;Database=$banco",
        $usuario,
        $senha
    );

    $pdo->setAttribute(
        PDO::ATTR_ERRMODE,
        PDO::ERRMODE_EXCEPTION
    );

} catch (PDOException $e) {

    header('Content-Type: application/json; charset=utf-8');

    echo json_encode([
        "sucesso" => false,
        "mensagem" => "Erro ao conectar ao banco de dados.",
        "erro" => $e->getMessage()
    ]);

    exit;
}
?>