GO

USE master
GO

IF EXISTS (
    SELECT name
    FROM master.dbo.sysdatabases
    WHERE name = 'PyxisDB'
)
BEGIN
    DROP DATABASE PyxisDB
END
GO

CREATE DATABASE PyxisDB
GO

USE PyxisDB
GO



CREATE TABLE tblCliente
(
    idCliente INT IDENTITY(1,1),
    usuarioCli VARCHAR(20),
    nomeCli VARCHAR(50),
    senhaCli VARCHAR(255),
    telefoneCli VARCHAR(15),
    cepCli VARCHAR(10),
    enderecoCli VARCHAR(40),
    emailCli VARCHAR(35),

    PRIMARY KEY (idCliente)
)
GO


CREATE TABLE tblDispositivo
(
    idDispositivo INT IDENTITY(1,1),
    idCliente INT,
    nomeRastreador VARCHAR(20),
    descriRastreador VARCHAR(40),

    PRIMARY KEY (idDispositivo),

    FOREIGN KEY (idCliente)
        REFERENCES tblCliente(idCliente)
)
GO


CREATE TABLE tblCargo
(
    idCargo INT IDENTITY(1,1),
    nomeCargo VARCHAR(20),
    descriCargo VARCHAR(30),

    PRIMARY KEY (idCargo)
)
GO


CREATE TABLE tblFuncionario
(
    idFuncionario INT IDENTITY(1,1),
    idCargo INT,
    nomeFunc VARCHAR(40),
    usuarioFunc VARCHAR(20),
    senhaFunc VARCHAR(255),
    cepFunc VARCHAR(10),
    telefoneFunc VARCHAR(15),
    emailFunc VARCHAR(40),
    dataNasc DATE,

    PRIMARY KEY (idFuncionario),

    FOREIGN KEY (idCargo)
        REFERENCES tblCargo(idCargo)
)
GO


CREATE TABLE tblPedido
(
    idPedido INT IDENTITY(1,1),
    idCliente INT,
    idFuncionario INT,
    descriPedido VARCHAR(60),
    dataPedido DATE,
    statusPedido VARCHAR(15),

    PRIMARY KEY (idPedido),

    FOREIGN KEY (idCliente)
        REFERENCES tblCliente(idCliente),

    FOREIGN KEY (idFuncionario)
        REFERENCES tblFuncionario(idFuncionario)
)
GO


CREATE TABLE tblProduto
(
    idProduto INT IDENTITY(1,1),
    nomeProduto VARCHAR(20),
    preco DECIMAL(10,2),
    estoque INT,
    descriProduto VARCHAR(40),

    PRIMARY KEY (idProduto)
)
GO


CREATE TABLE tblDetalhesPedido
(
    idPedido INT,
    idProduto INT,
    quantidade INT,

    FOREIGN KEY (idPedido)
        REFERENCES tblPedido(idPedido),

    FOREIGN KEY (idProduto)
        REFERENCES tblProduto(idProduto)
)
GO


CREATE TABLE tblPagamento
(
    idPagamento INT IDENTITY(1,1) NOT NULL,

    idCliente INT NOT NULL,

    idPedido INT NULL,

    referencia VARCHAR(100) NOT NULL,

    idPreferenciaMP VARCHAR(100) NULL,

    idPagamentoMP VARCHAR(50) NULL,

    valorTotal DECIMAL(10,2) NOT NULL,

    statusPagamento VARCHAR(25) NOT NULL
        DEFAULT 'pending',

    criadoEm DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    atualizadoEm DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    PRIMARY KEY (idPagamento),

    CONSTRAINT FK_Pagamento_Cliente
        FOREIGN KEY (idCliente)
        REFERENCES tblCliente(idCliente),

    CONSTRAINT FK_Pagamento_Pedido
        FOREIGN KEY (idPedido)
        REFERENCES tblPedido(idPedido),

    CONSTRAINT UQ_Pagamento_Referencia
        UNIQUE (referencia)
)
GO

/*
    SQL Server permite vários pagamentos sem ID do provedor.
    A unicidade é aplicada somente quando idPagamentoMP não é NULL.
*/
CREATE UNIQUE INDEX UX_Pagamento_MP
ON dbo.tblPagamento(idPagamentoMP)
WHERE idPagamentoMP IS NOT NULL;
GO


CREATE TABLE tblPagamentoItem
(
    idPagamentoItem INT IDENTITY(1,1) NOT NULL,

    idPagamento INT NOT NULL,

    idProduto INT NOT NULL,

    quantidade INT NOT NULL,

    precoUnitario DECIMAL(10,2) NOT NULL,

    PRIMARY KEY (idPagamentoItem),

    CONSTRAINT FK_PagamentoItem_Pagamento
        FOREIGN KEY (idPagamento)
        REFERENCES tblPagamento(idPagamento),

    CONSTRAINT FK_PagamentoItem_Produto
        FOREIGN KEY (idProduto)
        REFERENCES tblProduto(idProduto),

    CONSTRAINT UQ_PagamentoItem_Produto
        UNIQUE (idPagamento, idProduto),

    CONSTRAINT CK_PagamentoItem_Quantidade
        CHECK (quantidade > 0),

    CONSTRAINT CK_PagamentoItem_Preco
        CHECK (precoUnitario >= 0)
)
GO


CREATE TABLE tblConversa
(
    idConversa INT IDENTITY(1,1),
    idFuncionario INT,
    idCliente INT,
    statusConversa VARCHAR(20),
    dataInicio DATE,
    dataFim DATE,

    PRIMARY KEY (idConversa),

    FOREIGN KEY (idCliente)
        REFERENCES tblCliente(idCliente),

    FOREIGN KEY (idFuncionario)
        REFERENCES tblFuncionario(idFuncionario)
)
GO


CREATE TABLE tblMensagem
(
    idMensagem INT IDENTITY(1,1),
    idConversa INT,
    conteudo VARCHAR(80),
    dataEnvio DATE,

    PRIMARY KEY (idMensagem),

    FOREIGN KEY (idConversa)
        REFERENCES tblConversa(idConversa)
)
GO


CREATE TABLE tblPermissao
(
    idPermissao INT IDENTITY(1,1),
    nomePermissao VARCHAR(25),
    descPermissao VARCHAR(40),

    PRIMARY KEY (idPermissao)
)
GO


CREATE TABLE tblPermissao_Cargo
(
    idPermissao INT,
    idCargo INT,

    FOREIGN KEY (idPermissao)
        REFERENCES tblPermissao(idPermissao),

    FOREIGN KEY (idCargo)
        REFERENCES tblCargo(idCargo)
)
GO


CREATE TABLE tblRecuperacaoSenha
(
    idRecuperacao INT IDENTITY(1,1) PRIMARY KEY,

    idCliente INT NOT NULL,

    tokenHash CHAR(64) NOT NULL,

    expiraEm DATETIME2 NOT NULL,

    usado BIT NOT NULL DEFAULT 0,

    criadoEm DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Recuperacao_Cliente
        FOREIGN KEY (idCliente)
        REFERENCES tblCliente(idCliente)
)
GO


CREATE INDEX xCliente
ON tblCliente(idCliente)

CREATE INDEX xDispositivo
ON tblDispositivo(idDispositivo)

CREATE INDEX xCargo
ON tblCargo(idCargo)

CREATE INDEX xFuncionario
ON tblFuncionario(idFuncionario)

CREATE INDEX xPedido
ON tblPedido(idPedido)

CREATE INDEX xProdutp
ON tblProduto(idProduto)

CREATE INDEX xConversa
ON tblConversa(idConversa)

CREATE INDEX xMensagem
ON tblMensagem(idMensagem)

CREATE INDEX xPermissao
ON tblPermissao(idPermissao)

CREATE INDEX IX_Recuperacao_TokenHash
ON tblRecuperacaoSenha(tokenHash)

CREATE INDEX IX_Pagamento_Cliente
ON tblPagamento(idCliente)

CREATE INDEX IX_Pagamento_Status
ON tblPagamento(statusPagamento)

CREATE INDEX IX_PagamentoItem_Pagamento
ON tblPagamentoItem(idPagamento)

GO


INSERT INTO tblCliente
(
    usuarioCli,
    nomeCli,
    senhaCli,
    telefoneCli,
    cepCli,
    enderecoCli,
    emailCli
)
VALUES
(
    'kalel01',
    'Kalel Silva',
    '12345',
    '11999990001',
    '08500-000',
    'Rua das Flores, 10',
    'kalel01@email.com'
),
(
    'ana22',
    'Ana Souza',
    'abc123',
    '11999990002',
    '08500-001',
    'Av. Brasil, 200',
    'ana22@email.com'
),
(
    'joao33',
    'João Pereira',
    'senha321',
    '11999990003',
    '08500-002',
    'Rua Verde, 15',
    'joao33@email.com'
),
(
    'maria44',
    'Maria Oliveira',
    'pass456',
    '11999990004',
    '08500-003',
    'Rua Azul, 30',
    'maria44@email.com'
),
(
    'carlos55',
    'Carlos Santos',
    'qwerty',
    '11999990005',
    '08500-004',
    'Rua Amarela, 50',
    'carlos55@email.com'
),
(
    'paula66',
    'Paula Lima',
    'senha789',
    '11999990006',
    '08500-005',
    'Rua Roxa, 70',
    'paula66@email.com'
),
(
    'lucas77',
    'Lucas Almeida',
    'lucas123',
    '11999990007',
    '08500-006',
    'Rua Cinza, 90',
    'lucas77@email.com'
),
(
    'bia88',
    'Beatriz Costa',
    'bia456',
    '11999990008',
    '08500-007',
    'Rua Rosa, 110',
    'bia88@email.com'
),
(
    'rafa99',
    'Rafael Gomes',
    'rafa789',
    '11999990009',
    '08500-008',
    'Rua Preta, 130',
    'rafa99@email.com'
),
(
    'sofia10',
    'Sofia Martins',
    'sofia000',
    '11999990010',
    '08500-009',
    'Rua Branca, 150',
    'sofia10@email.com'
)
GO


INSERT INTO tblDispositivo
(
    idCliente,
    nomeRastreador,
    descriRastreador
)
VALUES
(1,'Tracker A','Rastreador veicular básico'),
(2,'Tracker B','Rastreador pessoal portátil'),
(3,'Tracker C','Rastreador para moto'),
(4,'Tracker D','Rastreador avançado com GPS'),
(5,'Tracker E','Rastreador marítimo'),
(6,'Tracker F','Rastreador para caminhão'),
(7,'Tracker G','Rastreador com bateria extra'),
(8,'Tracker H','Rastreador discreto'),
(9,'Tracker I','Rastreador para animais'),
(10,'Tracker J','Rastreador premium')
GO


INSERT INTO tblCargo
(
    nomeCargo,
    descriCargo
)
VALUES
('Gerente','Responsável pela gestão'),
('Analista','Analisa processos'),
('Atendente','Atendimento ao cliente'),
('Supervisor','Supervisiona equipe'),
('Técnico','Suporte técnico'),
('Estagiário','Auxílio em tarefas'),
('Coordenador','Coordena projetos'),
('Vendedor','Realiza vendas'),
('Auxiliar','Auxilia setores'),
('Diretor','Direção geral')
GO


INSERT INTO tblFuncionario
(
    idCargo,
    nomeFunc,
    usuarioFunc,
    senhaFunc,
    cepFunc,
    telefoneFunc,
    emailFunc,
    dataNasc
)
VALUES
(1,'Pedro','pedro01','123','08500-010','11988880001','pedro@email.com','1980-05-10'),
(2,'Carla','carla02','abc','08500-011','11988880002','carla@email.com','1990-06-15'),
(3,'José','jose03','senha','08500-012','11988880003','jose@email.com','1995-07-20'),
(4,'Marina','marina04','pass','08500-013','11988880004','marina@email.com','1988-08-25'),
(5,'Tiago','tiago05','qwe','08500-014','11988880005','tiago@email.com','1992-09-30'),
(6,'Luana','luana06','asd','08500-015','11988880006','luana@email.com','2000-10-05'),
(7,'Felipe','felipe07','zxc','08500-016','11988880007','felipe@email.com','1985-11-12'),
(8,'Renata','renata08','venda','08500-017','11988880008','renata@email.com','1993-12-18'),
(9,'Bruno','bruno09','aux','08500-018','11988880009','bruno@email.com','1998-01-22'),
(10,'Sandra','sandra10','dir','08500-019','11988880010','sandra@email.com','1975-02-28')
GO


INSERT INTO tblPedido
(
    idCliente,
    idFuncionario,
    descriPedido,
    dataPedido,
    statusPedido
)
VALUES
(1,1,'Pedido de rastreador A','2026-08-01','Concluído'),
(2,2,'Pedido de rastreador B','2026-08-02','Pendente'),
(3,3,'Pedido de rastreador C','2026-08-03','Em andamento'),
(4,4,'Pedido de rastreador D','2026-08-04','Concluído'),
(5,5,'Pedido de rastreador E','2026-08-05','Cancelado'),
(6,6,'Pedido de rastreador F','2026-08-06','Pendente'),
(7,7,'Pedido de rastreador G','2026-08-07','Concluído'),
(8,8,'Pedido de rastreador H','2026-08-08','Em andamento'),
(9,9,'Pedido de rastreador I','2026-08-09','Concluído'),
(10,10,'Pedido de rastreador J','2026-08-10','Pendente')
GO


INSERT INTO tblProduto
(
    nomeProduto,
    preco,
    estoque,
    descriProduto
)
VALUES
('Produto A',100.00,50,'Rastreador básico'),
('Produto B',150.00,40,'Rastreador avançado'),
('Produto C',200.00,30,'Rastreador premium'),
('Produto D',250.00,20,'Rastreador marítimo'),
('Produto E',300.00,10,'Rastreador discreto'),
('Produto F',120.00,60,'Rastreador portátil'),
('Produto G',180.00,25,'Rastreador para moto'),
('Produto H',220.00,15,'Rastreador para caminhão'),
('Produto I',270.00,12,'Rastreador para animais'),
('Produto J',350.00,8,'Rastreador com bateria extra')
GO


INSERT INTO tblDetalhesPedido
(
    idPedido,
    idProduto,
    quantidade
)
VALUES
(1,1,2),
(2,2,1),
(3,3,3),
(4,4,1),
(5,5,2),
(6,6,1),
(7,7,4),
(8,8,2),
(9,9,1),
(10,10,5)
GO


INSERT INTO tblConversa
(
    idFuncionario,
    idCliente,
    statusConversa,
    dataInicio,
    dataFim
)
VALUES
(1,1,'Concluída','2026-07-01','2026-07-02'),
(2,2,'Em andamento','2026-07-03','2026-07-04'),
(3,3,'Concluída','2026-07-05','2026-07-06'),
(4,4,'Cancelada','2026-07-07','2026-07-08'),
(5,5,'Concluída','2026-07-09','2026-07-10'),
(6,6,'Em andamento','2026-07-11','2026-07-12'),
(7,7,'Concluída','2026-07-13','2026-07-14'),
(8,8,'Cancelada','2026-07-15','2026-07-16'),
(9,9,'Concluída','2026-07-17','2026-07-18'),
(10,10,'Em andamento','2026-07-19','2026-07-20')
GO


INSERT INTO tblMensagem
(
    idConversa,
    conteudo,
    dataEnvio
)
VALUES
(1,'Olá, seu pedido foi confirmado','2026-07-01'),
(2,'Estamos analisando seu pedido','2026-07-03'),
(3,'Pedido enviado com sucesso','2026-05-09')
GO


INSERT INTO tblPermissao
(
    nomePermissao,
    descPermissao
)
VALUES
('Visualizar Clientes','Permite visualizar dados de clientes'),
('Editar Clientes','Permite editar dados de clientes'),
('Excluir Clientes','Permite excluir dados de clientes'),
('Visualizar Pedidos','Permite visualizar pedidos'),
('Gerenciar Pedidos','Permite criar e atualizar pedidos'),
('Visualizar Produtos','Permite visualizar catálogo de produtos'),
('Gerenciar Produtos','Permite adicionar e editar produtos'),
('Visualizar Funcionários','Permite visualizar dados de funcionários'),
('Gerenciar Funcionários','Permite cadastrar e editar funcionários'),
('Administrar Sistema','Permite acesso total ao sistema')
GO


INSERT INTO tblPermissao_Cargo
(
    idPermissao,
    idCargo
)
VALUES
(1,3),
(2,1),
(3,1),
(4,8),
(5,4),
(6,9),
(7,5),
(8,2),
(9,7),
(10,10)
GO


CREATE OR ALTER PROCEDURE loginUsuCliente
    @login VARCHAR(35)
AS
BEGIN

    SET NOCOUNT ON;

    SELECT
        idCliente AS id,
        usuarioCli AS usuario,
        nomeCli AS nome,
        emailCli AS email,
        senhaCli
    FROM tblCliente
    WHERE
        CAST(idCliente AS VARCHAR(20)) = @login
        OR usuarioCli = @login
        OR emailCli = @login;

END
GO


CREATE OR ALTER PROCEDURE cadastroUsuCliente
    @usuarioCli VARCHAR(20),
    @nomeCli VARCHAR(50),
    @senhaCli VARCHAR(255),
    @emailCli VARCHAR(35)
AS
BEGIN

    SET NOCOUNT ON;

    INSERT INTO tblCliente
    (
        usuarioCli,
        nomeCli,
        senhaCli,
        emailCli
    )
    VALUES
    (
        @usuarioCli,
        @nomeCli,
        @senhaCli,
        @emailCli
    );

    SELECT
        SCOPE_IDENTITY() AS NovoID;

END
GO


CREATE OR ALTER PROCEDURE atualizarCliente

    @idCliente INT,
    @usuarioCli VARCHAR(20),
    @nomeCli VARCHAR(50),
    @senhaCli VARCHAR(255),
    @telefoneCli VARCHAR(15),
    @cepCli VARCHAR(10),
    @enderecoCli VARCHAR(40),
    @emailCli VARCHAR(35)

AS
BEGIN

    SET NOCOUNT ON;

    UPDATE tblCliente

    SET
        usuarioCli = @usuarioCli,
        nomeCli = @nomeCli,
        senhaCli = @senhaCli,
        telefoneCli = @telefoneCli,
        cepCli = @cepCli,
        enderecoCli = @enderecoCli,
        emailCli = @emailCli

    WHERE
        idCliente = @idCliente;

    SELECT
        'Cliente atualizado com sucesso' AS Status;

END
GO


CREATE OR ALTER PROCEDURE cadastrarCliente

    @usuarioCli VARCHAR(20),
    @nomeCli VARCHAR(50),
    @senhaCli VARCHAR(255),
    @telefoneCli VARCHAR(15),
    @cepCli VARCHAR(10),
    @enderecoCli VARCHAR(40),
    @emailCli VARCHAR(35)

AS
BEGIN

    SET NOCOUNT ON;

    INSERT INTO tblCliente
    (
        usuarioCli,
        nomeCli,
        senhaCli,
        telefoneCli,
        cepCli,
        enderecoCli,
        emailCli
    )
    VALUES
    (
        @usuarioCli,
        @nomeCli,
        @senhaCli,
        @telefoneCli,
        @cepCli,
        @enderecoCli,
        @emailCli
    );

    SELECT
        SCOPE_IDENTITY() AS NovoID;

END
GO


CREATE OR ALTER PROCEDURE excluirCliente
    @idCliente INT
AS
BEGIN

    SET NOCOUNT ON;

    BEGIN TRY

        BEGIN TRANSACTION;


        /* Excluir itens de pagamento */

        DELETE FROM tblPagamentoItem
        WHERE idPagamento IN
        (
            SELECT idPagamento
            FROM tblPagamento
            WHERE idCliente = @idCliente
        );


        /* Excluir pagamentos */

        DELETE FROM tblPagamento
        WHERE idCliente = @idCliente;


        /* Excluir detalhes dos pedidos */

        DELETE FROM tblDetalhesPedido
        WHERE idPedido IN
        (
            SELECT idPedido
            FROM tblPedido
            WHERE idCliente = @idCliente
        );


        /* Excluir pedidos */

        DELETE FROM tblPedido
        WHERE idCliente = @idCliente;


        /* Excluir mensagens */

        DELETE FROM tblMensagem
        WHERE idConversa IN
        (
            SELECT idConversa
            FROM tblConversa
            WHERE idCliente = @idCliente
        );


        /* Excluir conversas */

        DELETE FROM tblConversa
        WHERE idCliente = @idCliente;


        /* Excluir dispositivos */

        DELETE FROM tblDispositivo
        WHERE idCliente = @idCliente;


        /* Excluir recuperação de senha */

        DELETE FROM tblRecuperacaoSenha
        WHERE idCliente = @idCliente;


        /* Excluir cliente */

        DELETE FROM tblCliente
        WHERE idCliente = @idCliente;


        IF @@ROWCOUNT = 0
        BEGIN

            ROLLBACK TRANSACTION;

            SELECT
                'Cliente não encontrado.' AS Status;

            RETURN;

        END;


        COMMIT TRANSACTION;

        SELECT
            'Cliente excluído com sucesso.' AS Status;


    END TRY

    BEGIN CATCH

        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;

    END CATCH

END
GO


CREATE PROCEDURE listarClientes
AS
BEGIN

    SET NOCOUNT ON;

    SELECT
        idCliente,
        usuarioCli,
        nomeCli,
        senhaCli,
        telefoneCli,
        cepCli,
        enderecoCli,
        emailCli

    FROM tblCliente;

END
GO


CREATE PROCEDURE atualizarDispositivo
    @idDispositivo INT,
    @nomeRast VARCHAR(20),
    @descriRast VARCHAR(40)
AS
BEGIN

    SET NOCOUNT ON;

    UPDATE tblDispositivo

    SET
        nomeRastreador = @nomeRast,
        descriRastreador = @descriRast

    WHERE
        idDispositivo = @idDispositivo;

    SELECT
        'Rastreador atualizado com sucesso' AS Status;

END
GO


CREATE PROCEDURE cadastrarDispositivo
    @idCliente INT,
    @nomeRast VARCHAR(20),
    @descriRast VARCHAR(40)
AS
BEGIN

    SET NOCOUNT ON;

    INSERT INTO tblDispositivo
    (
        idCliente,
        nomeRastreador,
        descriRastreador
    )
    VALUES
    (
        @idCliente,
        @nomeRast,
        @descriRast
    );

    SELECT
        SCOPE_IDENTITY() AS NovoID;

END
GO


CREATE PROCEDURE excluirDispositivo
    @idDispositivo INT
AS
BEGIN

    SET NOCOUNT ON;

    DELETE FROM tblDispositivo

    WHERE
        idDispositivo = @idDispositivo;

    SELECT
        'Dispositivo excluído com sucesso' AS Status;

END
GO


CREATE PROCEDURE listarDispositivos
AS
BEGIN

    SET NOCOUNT ON;

    SELECT
        idDispositivo,
        nomeRastreador,
        descriRastreador

    FROM tblDispositivo;

END
GO


CREATE PROCEDURE atualizarCargo
    @idCargo INT,
    @nomeCargo VARCHAR(20),
    @descriCargo VARCHAR(30)
AS
BEGIN

    SET NOCOUNT ON;

    UPDATE tblCargo

    SET
        nomeCargo = @nomeCargo,
        descriCargo = @descriCargo

    WHERE
        idCargo = @idCargo;

    SELECT
        'Cargo atualizado com sucesso' AS Status;

END
GO


CREATE PROCEDURE cadastrarCargo
    @nomeCargo VARCHAR(20),
    @descriCargo VARCHAR(30)
AS
BEGIN

    SET NOCOUNT ON;

    INSERT INTO tblCargo
    (
        nomeCargo,
        descriCargo
    )
    VALUES
    (
        @nomeCargo,
        @descriCargo
    );

    SELECT
        SCOPE_IDENTITY() AS NovoID;

END
GO


CREATE PROCEDURE excluirCargo
    @idCargo INT
AS
BEGIN

    SET NOCOUNT ON;

    DELETE FROM tblCargo

    WHERE
        idCargo = @idCargo;

    SELECT
        'Cargo excluído com sucesso' AS Status;

END
GO


CREATE PROCEDURE listarCargos
AS
BEGIN

    SET NOCOUNT ON;

    SELECT
        idCargo,
        nomeCargo,
        descriCargo

    FROM tblCargo;

END
GO


CREATE PROCEDURE loginUsuFunc
    @loginFunc VARCHAR(30),
    @senhaFunc VARCHAR(20)
AS
BEGIN

    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM tblFuncionario

        WHERE
            (
                CAST(idFuncionario AS VARCHAR(20)) = @loginFunc
                OR usuarioFunc = @loginFunc
            )

            AND senhaFunc = @senhaFunc
    )

        SELECT
            'Login válido' AS logger;

    ELSE

        SELECT
            'Login inválido' AS logger;

END
GO


CREATE PROCEDURE atualizarFuncionario
    @idFuncionario INT,
    @idCargo INT,
    @nomeFunc VARCHAR(40),
    @usuarioFunc VARCHAR(20),
    @senhaFunc VARCHAR(20),
    @cepFunc VARCHAR(10),
    @telefoneFunc VARCHAR(15),
    @emailFunc VARCHAR(40)
AS
BEGIN

    SET NOCOUNT ON;

    UPDATE tblFuncionario

    SET
        idCargo = @idCargo,
        nomeFunc = @nomeFunc,
        usuarioFunc = @usuarioFunc,
        senhaFunc = @senhaFunc,
        cepFunc = @cepFunc,
        telefoneFunc = @telefoneFunc,
        emailFunc = @emailFunc

    WHERE
        idFuncionario = @idFuncionario;

    SELECT
        'Funcionário atualizado com sucesso' AS Status;

END
GO


CREATE PROCEDURE cadastrarFuncionario
    @idCargo INT,
    @nomeFunc VARCHAR(40),
    @usuarioFunc VARCHAR(20),
    @senhaFunc VARCHAR(20),
    @cepFunc VARCHAR(10),
    @telefoneFunc VARCHAR(15),
    @emailFunc VARCHAR(40)
AS
BEGIN

    SET NOCOUNT ON;

    INSERT INTO tblFuncionario
    (
        idCargo,
        nomeFunc,
        usuarioFunc,
        senhaFunc,
        cepFunc,
        telefoneFunc,
        emailFunc
    )
    VALUES
    (
        @idCargo,
        @nomeFunc,
        @usuarioFunc,
        @senhaFunc,
        @cepFunc,
        @telefoneFunc,
        @emailFunc
    );

    SELECT
        SCOPE_IDENTITY() AS NovoID;

END
GO


CREATE PROCEDURE excluirFuncionario
    @idFuncionario INT
AS
BEGIN

    SET NOCOUNT ON;

    DELETE FROM tblFuncionario

    WHERE
        idFuncionario = @idFuncionario;

    SELECT
        'Funcionário excluído com sucesso' AS Status;

END
GO


CREATE PROCEDURE listarFuncionarios
AS
BEGIN

    SET NOCOUNT ON;

    SELECT
        idFuncionario AS ID,
        nomeFunc AS Nome,
        usuarioFunc AS Usuário,
        cepFunc AS CEP,
        telefoneFunc AS Telefone,
        emailFunc AS 'E-mail'

    FROM tblFuncionario;

END
GO


CREATE PROCEDURE listarFuncionario
    @idFuncionario INT
AS
BEGIN

    SET NOCOUNT ON;

    SELECT
        idFuncionario AS ID,
        nomeFunc,
        usuarioFunc,
        dataNasc,
        cepFunc,
        telefoneFunc,
        emailFunc

    FROM tblFuncionario

    WHERE
        idFuncionario = @idFuncionario;

END
GO


CREATE OR ALTER PROCEDURE atualizarPedido
    @idPedido INT,
    @idCliente INT,
    @descriPedido VARCHAR(60),
    @dataPedido DATE,
    @statusPedido VARCHAR(15)
AS
BEGIN

    SET NOCOUNT ON;

    UPDATE tblPedido

    SET
        descriPedido = @descriPedido,
        dataPedido = @dataPedido,
        statusPedido = @statusPedido

    WHERE
        idPedido = @idPedido
        AND idCliente = @idCliente;


    IF @@ROWCOUNT = 0
    BEGIN

        SELECT
            'Pedido não encontrado ou não pertence ao cliente.' AS Status;

        RETURN;

    END;


    SELECT
        'Pedido atualizado com sucesso.' AS Status;

END
GO


CREATE OR ALTER PROCEDURE cadastrarPedido
    @idCliente INT,
    @descriPedido VARCHAR(60),
    @dataPedido DATE,
    @statusPedido VARCHAR(15)
AS
BEGIN

    SET NOCOUNT ON;

    INSERT INTO tblPedido
    (
        idCliente,
        idFuncionario,
        descriPedido,
        dataPedido,
        statusPedido
    )
    VALUES
    (
        @idCliente,
        NULL,
        @descriPedido,
        @dataPedido,
        @statusPedido
    );

    SELECT
        SCOPE_IDENTITY() AS NovoID;

END
GO


CREATE OR ALTER PROCEDURE excluirPedido
    @idPedido INT,
    @idCliente INT
AS
BEGIN

    SET NOCOUNT ON;

    /* Antes de excluir o pedido,
       excluir seus detalhes. */

    DELETE FROM tblDetalhesPedido

    WHERE
        idPedido = @idPedido
        AND idPedido IN
        (
            SELECT idPedido
            FROM tblPedido
            WHERE idCliente = @idCliente
        );


    DELETE FROM tblPedido

    WHERE
        idPedido = @idPedido
        AND idCliente = @idCliente;


    IF @@ROWCOUNT = 0
    BEGIN

        SELECT
            'Pedido não encontrado ou não pertence ao cliente.' AS Status;

        RETURN;

    END;


    SELECT
        'Pedido excluído com sucesso.' AS Status;

END
GO


CREATE OR ALTER PROCEDURE listarPedido
    @idCliente INT
AS
BEGIN

    SET NOCOUNT ON;

    SELECT
        idPedido,
        idCliente,
        idFuncionario,
        descriPedido,
        dataPedido,
        statusPedido

    FROM tblPedido

    WHERE
        idCliente = @idCliente

    ORDER BY
        idPedido DESC;

END
GO


CREATE OR ALTER PROCEDURE cadastrarPagamento
    @idCliente INT,
    @referencia VARCHAR(100),
    @valorTotal DECIMAL(10,2)
AS
BEGIN

    SET NOCOUNT ON;

    INSERT INTO tblPagamento
    (
        idCliente,
        referencia,
        valorTotal,
        statusPagamento
    )
    VALUES
    (
        @idCliente,
        @referencia,
        @valorTotal,
        'pending'
    );

    SELECT
        SCOPE_IDENTITY() AS idPagamento;

END
GO


CREATE OR ALTER PROCEDURE cadastrarItemPagamento
    @idPagamento INT,
    @idProduto INT,
    @quantidade INT,
    @precoUnitario DECIMAL(10,2)
AS
BEGIN

    SET NOCOUNT ON;

    INSERT INTO tblPagamentoItem
    (
        idPagamento,
        idProduto,
        quantidade,
        precoUnitario
    )
    VALUES
    (
        @idPagamento,
        @idProduto,
        @quantidade,
        @precoUnitario
    );

END
GO


CREATE OR ALTER PROCEDURE atualizarPagamento
    @referencia VARCHAR(100),
    @idPagamentoMP VARCHAR(50),
    @idPreferenciaMP VARCHAR(100) = NULL,
    @statusPagamento VARCHAR(25)
AS
BEGIN

    SET NOCOUNT ON;

    UPDATE tblPagamento

    SET
        idPagamentoMP = @idPagamentoMP,

        idPreferenciaMP =
            COALESCE(
                @idPreferenciaMP,
                idPreferenciaMP
            ),

        statusPagamento = @statusPagamento,

        atualizadoEm = SYSDATETIME()

    WHERE
        referencia = @referencia;


    IF @@ROWCOUNT = 0
    BEGIN

        SELECT
            'Pagamento não encontrado.' AS Status;

        RETURN;

    END;


    SELECT
        'Pagamento atualizado com sucesso.' AS Status;

END
GO


CREATE OR ALTER PROCEDURE buscarPagamento
    @idPagamento INT
AS
BEGIN

    SET NOCOUNT ON;

    SELECT
        p.idPagamento,
        p.idCliente,
        p.idPedido,
        p.referencia,
        p.idPreferenciaMP,
        p.idPagamentoMP,
        p.valorTotal,
        p.statusPagamento,
        p.criadoEm,
        p.atualizadoEm,

        i.idProduto,
        i.quantidade,
        i.precoUnitario

    FROM tblPagamento p

    LEFT JOIN tblPagamentoItem i
        ON i.idPagamento = p.idPagamento

    WHERE
        p.idPagamento = @idPagamento;

END
GO


CREATE OR ALTER PROCEDURE finalizarPedidoPago
    @idPagamento INT
AS
BEGIN

    SET NOCOUNT ON;

    SET XACT_ABORT ON;


    BEGIN TRY

        BEGIN TRANSACTION;


        DECLARE
            @idCliente INT,
            @idPedido INT,
            @statusPagamento VARCHAR(25);


        /* Bloquear pagamento */

        SELECT
            @idCliente = idCliente,
            @idPedido = idPedido,
            @statusPagamento = statusPagamento

        FROM tblPagamento WITH (UPDLOCK, HOLDLOCK)

        WHERE
            idPagamento = @idPagamento;


        /* Pagamento não encontrado */

        IF @idCliente IS NULL
        BEGIN

            THROW 50001,
                'Pagamento não encontrado.',
                1;

        END;


        /* Pedido já criado */

        IF @idPedido IS NOT NULL
        BEGIN

            COMMIT TRANSACTION;

            SELECT
                @idPedido AS idPedido;

            RETURN;

        END;


        /* Somente pagamento aprovado */

        IF @statusPagamento <> 'approved'
        BEGIN

            THROW 50002,
                'Pagamento ainda não foi aprovado.',
                1;

        END;


        /* Verificar produtos */

        IF NOT EXISTS
        (
            SELECT 1

            FROM tblPagamentoItem

            WHERE
                idPagamento = @idPagamento
        )
        BEGIN

            THROW 50003,
                'Pagamento não possui produtos.',
                1;

        END;


        /* Verificar estoque */

        IF EXISTS
        (
            SELECT 1

            FROM tblPagamentoItem i

            INNER JOIN tblProduto p
                ON p.idProduto = i.idProduto

            WHERE
                i.idPagamento = @idPagamento

                AND p.estoque < i.quantidade
        )
        BEGIN

            THROW 50004,
                'Estoque insuficiente para finalizar o pedido.',
                1;

        END;


        /* Criar pedido */

        INSERT INTO tblPedido
        (
            idCliente,
            idFuncionario,
            descriPedido,
            dataPedido,
            statusPedido
        )
        VALUES
        (
            @idCliente,
            NULL,
            'Pedido realizado pelo site',
            CAST(GETDATE() AS DATE),
            'Pago'
        );


        SET @idPedido = SCOPE_IDENTITY();


        /* Criar detalhes */

        INSERT INTO tblDetalhesPedido
        (
            idPedido,
            idProduto,
            quantidade
        )
        SELECT
            @idPedido,
            idProduto,
            quantidade

        FROM tblPagamentoItem

        WHERE
            idPagamento = @idPagamento;


        /* Baixar estoque */

        UPDATE p

        SET
            p.estoque =
                p.estoque - i.quantidade

        FROM tblProduto p

        INNER JOIN tblPagamentoItem i
            ON i.idProduto = p.idProduto

        WHERE
            i.idPagamento = @idPagamento;


        /* Vincular pedido ao pagamento */

        UPDATE tblPagamento

        SET
            idPedido = @idPedido,
            atualizadoEm = SYSDATETIME()

        WHERE
            idPagamento = @idPagamento;


        COMMIT TRANSACTION;


        SELECT
            @idPedido AS idPedido;


    END TRY

    BEGIN CATCH

        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;

    END CATCH

END
GO


SELECT * FROM tblCliente

GO

SELECT * FROM tblPagamento;
GO

SELECT * FROM tblPagamentoItem;
GO

SELECT * FROM tblPedido;
GO

SELECT * FROM tblDetalhesPedido;
GO

SELECT 
    idProduto,
    nomeProduto,
    preco,
    estoque
FROM tblProduto;

/*teste*/

CREATE OR ALTER PROCEDURE aprovarPagamentoTeste
    @idPagamento INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE tblPagamento
    SET
        statusPagamento = 'approved',
        atualizadoEm = SYSDATETIME()
    WHERE idPagamento = @idPagamento;

    IF @@ROWCOUNT = 0
    BEGIN
        THROW 50010, 'Pagamento não encontrado.', 1;
    END;

    SELECT
        idPagamento,
        idCliente,
        referencia,
        valorTotal,
        statusPagamento
    FROM tblPagamento
    WHERE idPagamento = @idPagamento;
END;
GO

DECLARE @idPagamento INT;

SELECT *
FROM tblPagamento
WHERE referencia = 'TESTE-PY-001';

SELECT
    idProduto,
    nomeProduto,
    preco,
    estoque
FROM tblProduto;


SELECT
    idPagamento,
    referencia,
    statusPagamento
FROM tblPagamento
WHERE idPagamento = 1;


SELECT *
FROM tblPedido
WHERE idPedido = 11;

SELECT *
FROM tblDetalhesPedido
WHERE idPedido = 11;

SELECT
    idProduto,
    nomeProduto,
    estoque
FROM tblProduto
WHERE idProduto = 1;

SELECT
    p.idPagamento,
    p.referencia,
    p.statusPagamento,
    p.idPedido,
    pe.idCliente,
    pe.statusPedido
FROM tblPagamento p
LEFT JOIN tblPedido pe
    ON pe.idPedido = p.idPedido;

GO

CREATE OR ALTER PROCEDURE aprovarPagamentoTeste
    @idPagamento INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.tblPagamento
    SET
        statusPagamento = 'approved',
        atualizadoEm = SYSDATETIME()
    WHERE idPagamento = @idPagamento;

    IF @@ROWCOUNT = 0
    BEGIN
        THROW 50010, 'Pagamento não encontrado.', 1;
    END;

    SELECT
        idPagamento,
        idCliente,
        referencia,
        valorTotal,
        statusPagamento
    FROM dbo.tblPagamento
    WHERE idPagamento = @idPagamento;
END;
GO

SELECT
    DB_NAME() AS BancoAtual,
    OBJECT_ID(
        'dbo.aprovarPagamentoTeste',
        'P'
    ) AS ProcedureEncontrada;
GO
