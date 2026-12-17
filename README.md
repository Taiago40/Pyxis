# Pyxis

Site do projeto Pyxis, desenvolvido como Trabalho de Conclusão de Curso (TCC) do Ensino Médio integrado ao Técnico em Desenvolvimento de Sistemas da ETESP.

A Pyxis nasceu da necessidade de criar uma solução acessível e eficiente para rastreamento de pertences, proporcionando tranquilidade através de tecnologia de rastreamento acessível, intuitiva e confiável.

## Funcionalidades

- Página inicial, produto, recursos, sobre, FAQ e contato
- Cadastro e login de clientes, com recuperação de senha por e-mail
- Perfil do cliente
- Carrinho e pedidos
- Pagamento integrado (Mercado Pago)
- Chat de suporte entre cliente e funcionário
- Banco de dados SQL Server (`banco/PyxisDB.sql`)

## Tecnologias

- HTML5 e CSS3
- JavaScript
- PHP
- SQL Server
- PHPMailer (envio de e-mails)

## Estrutura

```
├── index.html          Página inicial
├── Produto.html        Página do produto
├── Recursos.html       Recursos
├── Sobre.html          Sobre o projeto
├── FAQ.html            Perguntas frequentes
├── Contato.html        Contato
├── Cadastro.html       Cadastro de cliente
├── Entrar.html         Login
├── perfil.html         Perfil do cliente
├── Carrinho.html       Carrinho de compras
├── css/                Estilos
├── js/                 Scripts (chat, conexões, menu)
├── php/
│   ├── cliente/        Cadastro, login, perfil, mensagens
│   ├── funcionario/    Conversas e atendimento
│   ├── pagamento/      Integração de pagamento
│   └── pedido/         Pedidos
├── banco/PyxisDB.sql   Script do banco de dados
└── imagens/            Imagens do site
```

## Como executar

1. Crie o banco de dados executando `banco/PyxisDB.sql` no SQL Server.
2. Ajuste a conexão em `php/cliente/conexao.php`.
3. Para pagamentos, configure suas credenciais em `php/pagamento/config.php`.
4. Sirva a pasta com um servidor PHP (por exemplo, XAMPP ou o servidor embutido do PHP) e abra `index.html`.

## Autor

Tiago Moreira Guergolett — projeto acadêmico em equipe (TCC, ETESP, 2026).
