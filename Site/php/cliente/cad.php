<?php

header('Content-Type: application/json; charset=utf-8');

require_once('conexao.php');

session_start();

try {

    $dados = json_decode(
        file_get_contents("php://input"),
        true
    );

    if (!$dados) {
        echo json_encode([
            "sucesso" => false,
            "mensagem" => "Dados inválidos."
        ]);
        exit;
    }

    $usu = trim($dados["usu"] ?? "");
    $nome = trim($dados["nome"] ?? "");
    $email = trim($dados["email"] ?? "");
    $senha = trim($dados["senha"] ?? "");
    $telefone = trim($dados["telefone"] ?? "");
    $cep = trim($dados["cep"] ?? "");
    $endereco = trim($dados["endereco"] ?? "");

    if (
        $usu === "" ||
        $nome === "" ||
        $email === "" ||
        $senha === "" ||
        $telefone === "" ||
        $cep === "" ||
        $endereco === ""
    ) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" => "Preencha todos os campos."
        ]);

        exit;
    }

    $stmt = $pdo->prepare("
        EXEC cadastrarCliente
            @usuarioCli = :usu,
            @nomeCli = :nome,
            @senhaCli = :senha,
            @telefoneCli = :telefone,
            @cepCli = :cep,
            @enderecoCli = :endereco,
            @emailCli = :email
    ");

    $stmt->execute([
        ":usu" => $usu,
        ":nome" => $nome,
        ":senha" => $senha,
        ":telefone" => $telefone,
        ":cep" => $cep,
        ":endereco" => $endereco,
        ":email" => $email
    ]);

    $linha = $stmt->fetch(PDO::FETCH_ASSOC);

    $id = $linha["NovoID"];

    $_SESSION["id"] = $id;
    $_SESSION["usuario"] = $usu;
    $_SESSION["nome"] = $nome;
    $_SESSION["email"] = $email;

    echo json_encode([
        "sucesso" => true,
        "mensagem" => "Cadastro realizado com sucesso.",
        "id" => $id
    ]);

} catch (PDOException $e) {

    echo json_encode([
        "sucesso" => false,
        "mensagem" => "Erro ao realizar cadastro.",
        "erro" => $e->getMessage()
    ]);
}

?>