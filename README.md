# Pyxis

Projeto de Trabalho de Conclusão de Curso (TCC) do Ensino Médio integrado ao Técnico em Desenvolvimento de Sistemas da ETESP.

A Pyxis nasceu da necessidade de criar uma solução acessível e eficiente para rastreamento de pertences, proporcionando tranquilidade através de tecnologia de rastreamento acessível, intuitiva e confiável.

## O que tem neste repositório

- `Site/` — site do projeto: páginas do produto, cadastro e login de clientes, perfil, carrinho e pedidos, pagamento integrado (Mercado Pago) e chat de suporte entre cliente e funcionário. A versão final isolada do site também está na branch [`Site`](https://github.com/Taiago40/Pyxis/tree/Site), com README próprio.
- `Desktop/` — versão desktop do projeto.
- `app/` — aplicativo do projeto.
- `Banco de dados/` — scripts e estrutura do banco de dados (SQL Server).

## Tecnologias

- HTML5 e CSS3
- JavaScript
- PHP (com PHPMailer para envio de e-mails)
- C#
- SQL Server

## Como executar o site

1. Crie o banco de dados executando `Site/banco/PyxisDB.sql` no SQL Server.
2. Ajuste a conexão em `Site/php/cliente/conexao.php`.
3. Para pagamentos, configure suas credenciais em `Site/php/pagamento/config.php`.
4. Sirva a pasta `Site/` com um servidor PHP (por exemplo, XAMPP ou o servidor embutido do PHP) e abra `index.html`.

## Autor

Tiago Moreira Guergolett — projeto acadêmico em equipe (TCC, ETESP, 2026).
