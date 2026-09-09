<?php

    $servidor = "LAB21T-02\\SQLEXPRESS";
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

    die(
        "Erro ao conectar ao SQL Server: " .
        $e->getMessage()
    );
}

?>