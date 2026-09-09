<?php

    require_once('conexao.php');

    session_start();

    $Usuario = json_decode(
        file_get_contents("php://input"),
        true
    );

    $email = trim($Usuario["email"]);
    $senha = trim($Usuario["senha"]);

    $stmt = $pdo->prepare("exec loginUsuCliente @email = :email, @senha = :senha");

    $stmt->execute([
        ':email' => $email,
        ':senha' => $senha
    ]);

    $linha = $stmt->fetch(PDO::FETCH_ASSOC);

    $id = $linha['id'];
    $nome = $linha['nome'];

    $_SESSION['id'] = $id;
    $_SESSION['email'] = $email;
    $_SESSION['nome'] = $nome;
?>