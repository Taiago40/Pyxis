<?php

header('Content-Type: application/json; charset=utf-8');

session_start();

if (!isset($_SESSION["id"])) {

    echo json_encode([
        "logado" => false,
        "mensagem" => "Usuário não está logado."
    ]);

    exit;
}

$usuario = [

    "id_usu" => $_SESSION["id"],
    "usuario" => $_SESSION["usuario"] ?? null,
    "nome_usu" => $_SESSION["nome"] ?? null,
    "email" => $_SESSION["email"] ?? null

];

echo json_encode([
    "logado" => true,
    "usuario" => $usuario
]);

?>