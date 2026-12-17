<?php

use PHPMailer\PHPMailer\PHPMailer;
use PHPMailer\PHPMailer\Exception;


// ==========================================
// PHPMailer
// ==========================================

require_once __DIR__ . '/../../PHPMailer-7.1.1/src/Exception.php';
require_once __DIR__ . '/../../PHPMailer-7.1.1/src/PHPMailer.php';
require_once __DIR__ . '/../../PHPMailer-7.1.1/src/SMTP.php';


// ==========================================
// FUNÇÃO PARA ENVIAR E-MAIL
// ==========================================

function enviarEmailRecuperacao(
    $destinatario,
    $nome,
    $link
) {

    $mail = new PHPMailer(true);


    try {

        // ======================================
        // CONTA DE TESTE
        // ======================================

        $SMTP_EMAIL = 'meupiru446@gmail.com';

        $SMTP_SENHA = 'COLOQUE_A_SENHA_AQUI';


        // ======================================
        // CONFIGURAÇÃO SMTP
        // ======================================

        $mail->isSMTP();

        $mail->Host = 'smtp.gmail.com';

        $mail->SMTPAuth = true;

        $mail->Username = $SMTP_EMAIL;

        $mail->Password = $SMTP_SENHA;

        $mail->SMTPSecure =
            PHPMailer::ENCRYPTION_STARTTLS;

        $mail->Port = 587;

        $mail->CharSet = 'UTF-8';


        // ======================================
        // REMETENTE
        // ======================================

        $mail->setFrom(
            $SMTP_EMAIL,
            'Pyxis'
        );


        // ======================================
        // DESTINATÁRIO
        // ======================================

        $mail->addAddress(
            $destinatario,
            $nome
        );


        // ======================================
        // E-MAIL HTML
        // ======================================

        $mail->isHTML(true);

        $mail->Subject =
            'Recuperação de senha - Pyxis';


        $nomeSeguro = htmlspecialchars(
            $nome,
            ENT_QUOTES,
            'UTF-8'
        );


        $linkSeguro = htmlspecialchars(
            $link,
            ENT_QUOTES,
            'UTF-8'
        );


        $mail->Body = "

            <h2>Recuperação de senha</h2>

            <p>
                Olá,
                <strong>{$nomeSeguro}</strong>.
            </p>

            <p>
                Recebemos uma solicitação para
                alterar a senha da sua conta Pyxis.
            </p>

            <p>
                Clique no botão abaixo para
                criar uma nova senha:
            </p>

            <p>
                <a
                    href='{$linkSeguro}'
                    style='
                        display:inline-block;
                        padding:12px 20px;
                        background:#333;
                        color:white;
                        text-decoration:none;
                        border-radius:5px;
                    '
                >
                    Alterar minha senha
                </a>
            </p>

            <p>
                Este link ficará disponível por
                <strong>15 minutos</strong>.
            </p>

            <p>
                Se você não solicitou essa alteração,
                simplesmente ignore este e-mail.
            </p>

            <p>
                Atenciosamente,<br>
                <strong>Equipe Pyxis</strong>
            </p>

        ";


        // ======================================
        // VERSÃO TEXTO
        // ======================================

        $mail->AltBody =
            "Olá, {$nome}.\n\n" .
            "Recebemos uma solicitação para " .
            "alterar sua senha.\n\n" .
            "Acesse o link abaixo:\n" .
            "{$link}\n\n" .
            "O link ficará disponível por 15 minutos.";


        // ======================================
        // ENVIAR
        // ======================================

        $mail->send();

        return true;


    } catch (Exception $e) {

        error_log(
            'Erro PHPMailer: ' .
            $mail->ErrorInfo
        );

        return false;
    }
}