<?php

header(
    'Content-Type: application/json; charset=utf-8'
);

require_once('conexao.php');

session_start();


try {

    /*
     * Verificar se o usuário está logado.
     */

    if (!isset($_SESSION["id"])) {

        echo json_encode([
            "sucesso" => false,
            "mensagem" =>
                "Usuário não está logado."
        ]);

        exit;
    }


    $idCliente =
        $_SESSION["id"];


    /*
     * Executar a procedure.
     */

    $stmt = $pdo->prepare("
        EXEC excluirCliente
            @idCliente = :idCliente
    ");


    $stmt->execute([
        ":idCliente" =>
            $idCliente
    ]);


    /*
     * Pegar a mensagem retornada
     * pela procedure.
     */

    $resultado =
        $stmt->fetch(
            PDO::FETCH_ASSOC
        );


    $mensagem =
        $resultado["Status"]
        ?? "Cliente excluído com sucesso.";


    /*
     * Encerrar a sessão.
     */

    $_SESSION = [];


    if (ini_get("session.use_cookies")) {

        $params =
            session_get_cookie_params();

        setcookie(
            session_name(),
            '',
            time() - 42000,
            $params["path"],
            $params["domain"],
            $params["secure"],
            $params["httponly"]
        );
    }


    session_destroy();


    echo json_encode([

        "sucesso" => true,

        "mensagem" =>
            $mensagem

    ]);


} catch (PDOException $e) {

    error_log(
        "Erro SQL ao excluir cliente: " .
        $e->getMessage()
    );


    echo json_encode([

        "sucesso" => false,

        "mensagem" =>
            "Não foi possível excluir a conta.",

        "erro" =>
            $e->getMessage()

    ]);
}

?>