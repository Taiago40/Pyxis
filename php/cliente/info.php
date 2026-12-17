<?php

header(
    "Content-Type: application/json; charset=utf-8"
);

require_once("conexao.php");

session_start();


if (!isset($_SESSION["id"])) {

    echo json_encode([

        "sucesso" => false,

        "logado" => false,

        "mensagem" =>
            "Usuário não está logado."

    ]);

    exit;
}


try {

    $stmt = $pdo->prepare("
        SELECT
            idCliente,
            usuarioCli,
            nomeCli,
            telefoneCli,
            cepCli,
            enderecoCli,
            emailCli
        FROM tblCliente
        WHERE idCliente = :id
    ");


    $stmt->execute([

        ":id" =>
            $_SESSION["id"]

    ]);


    $cliente =
        $stmt->fetch(
            PDO::FETCH_ASSOC
        );


    if (!$cliente) {

        session_unset();
        session_destroy();


        echo json_encode([

            "sucesso" => false,

            "logado" => false,

            "mensagem" =>
                "Cliente não encontrado."

        ]);

        exit;
    }


    echo json_encode([

        "sucesso" => true,

        "logado" => true,

        "cliente" => [

            "id" =>
                $cliente["idCliente"],

            "usuario" =>
                $cliente["usuarioCli"],

            "nome" =>
                $cliente["nomeCli"],

            "telefone" =>
                $cliente["telefoneCli"],

            "cep" =>
                $cliente["cepCli"],

            "endereco" =>
                $cliente["enderecoCli"],

            "email" =>
                $cliente["emailCli"]

        ]

    ]);


} catch (PDOException $e) {

    error_log(
        "Erro SQL info.php: " .
        $e->getMessage()
    );


    echo json_encode([

        "sucesso" => false,

        "logado" => false,

        "mensagem" =>
            "Erro ao buscar dados do cliente."

    ]);
}

?>