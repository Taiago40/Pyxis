go
use master
go

IF EXISTS (SELECT name FROM master.dbo.sysdatabases WHERE name = 'PyxisDB')
	DROP DATABASE PyxisDB

CREATE DATABASE PyxisDB

go
USE PyxisDB

go
CREATE TABLE tblCliente(
	idCliente int identity(1,1),
	usuarioCli varchar(20),
	nomeCli varchar(50),
	senhaCli varchar(255),
	telefoneCli varchar(15),
	cepCli varchar(10),
	enderecoCli varchar(40),
	emailCli varchar(35),
	PRIMARY KEY(idCliente) 
)


go
CREATE TABLE tblDispositivo(
	idDispositivo int identity(1,1),
	idCliente int,
	nomeRastreador varchar(20),
	descriRastreador varchar(40),
	PRIMARY KEY (idDispositivo),
	FOREIGN KEY (idCliente) REFERENCES tblCliente(idCliente)
)

go
CREATE TABLE tblCargo(
	idCargo int identity(1,1),
	nomeCargo varchar(20),
	descriCargo varchar(30),
	PRIMARY KEY (idCargo)
)

go
CREATE TABLE tblFuncionario(
	idFuncionario int identity(1,1),
	idCargo int,
	nomeFunc varchar(40),
	usuarioFunc varchar(20),
	senhaFunc varchar(255),
	cepFunc varchar(10),
	telefoneFunc varchar(15),
	emailFunc varchar(40),
	dataNasc date,
	PRIMARY KEY (idFuncionario),
	FOREIGN KEY (IdCargo) REFERENCES tblCargo(idCargo)
)


go
CREATE TABLE tblPedido(
	idPedido int identity(1,1),
	idCliente int,
	idFuncionario int,	
	descriPedido varchar(60),
	dataPedido date,
	statusPedido varchar(15),
	PRIMARY KEY (idPedido),
	FOREIGN KEY (idCliente) REFERENCES tblCliente(idCliente),
	FOREIGN KEY (idFuncionario) REFERENCES tblFuncionario(idFuncionario)
)

go
CREATE TABLE tblProduto(
	idProduto int identity(1,1),
	nomeProduto varchar(20),
	preco decimal,
	estoque int,
	descriProduto varchar(40),
	PRIMARY KEY (idProduto)
)

go
CREATE TABLE tblDetalhesPedido(
	idPedido int,
	idProduto int,
	quantidade int,
	FOREIGN KEY (idPedido) REFERENCES tblPedido(idPedido),
	FOREIGN KEY (idProduto) REFERENCES tblProduto(idProduto)
)

go
CREATE TABLE tblConversa(
	idConversa int identity(1,1),
	idFuncionario int,
	idCliente int,
	statusConversa varchar(20),
	dataInicio date,
	dataFim date,
	PRIMARY KEY (idConversa),
	FOREIGN KEY (idCliente) REFERENCES tblCliente(idCliente),
	FOREIGN KEY (idFuncionario) REFERENCES tblFuncionario(idFuncionario)
)

go
CREATE TABLE tblMensagem(
	idMensagem int identity(1,1),
	idConversa int,
	conteudo varchar(80),
	dataEnvio date,
	PRIMARY KEY (idMensagem),
	FOREIGN KEY (idConversa) REFERENCES tblConversa(idConversa)
)

go
CREATE Table tblPermissao(
	idPermissao int identity(1,1),
	nomePermissao varchar(25),
	descPermissao varchar(40),
	PRIMARY KEY (idPermissao)
)

go
CREATE TABLE tblPermissao_Cargo(
	idPermissao int,
	idCargo int,
	FOREIGN KEY (idPermissao) REFERENCES tblPermissao(idPermissao),
	FOREIGN KEY (idCargo) REFERENCES tblCargo(idCargo)
)

go

-- Indíces

create index xCliente on tblCliente (idCliente)
create index xDispositivo on tblDispositivo (idDispositivo)
create index xCargo on tblCargo (idCargo)
create index xFuncionario on tblFuncionario (idFuncionario)
create index xPedido on tblPedido (idPedido)
create index xProdutp on tblProduto (idProduto)
create index xConversa on tblConversa (idConversa)
create index xMensagem on tblMensagem (idMensagem)
create index xPermissao on tblPermissao (idPermissao)

go

-- Inserts

INSERT INTO tblCliente (usuarioCli, nomeCli, senhaCli, telefoneCli, cepCli, enderecoCli, emailCli)
VALUES
('kalel01','Kalel Silva','12345','11999990001','08500-000','Rua das Flores, 10','kalel01@email.com'),
('ana22','Ana Souza','abc123','11999990002','08500-001','Av. Brasil, 200','ana22@email.com'),
('joao33','João Pereira','senha321','11999990003','08500-002','Rua Verde, 15','joao33@email.com'),
('maria44','Maria Oliveira','pass456','11999990004','08500-003','Rua Azul, 30','maria44@email.com'),
('carlos55','Carlos Santos','qwerty','11999990005','08500-004','Rua Amarela, 50','carlos55@email.com'),
('paula66','Paula Lima','senha789','11999990006','08500-005','Rua Roxa, 70','paula66@email.com'),
('lucas77','Lucas Almeida','lucas123','11999990007','08500-006','Rua Cinza, 90','lucas77@email.com'),
('bia88','Beatriz Costa','bia456','11999990008','08500-007','Rua Rosa, 110','bia88@email.com'),
('rafa99','Rafael Gomes','rafa789','11999990009','08500-008','Rua Preta, 130','rafa99@email.com'),
('sofia10','Sofia Martins','sofia000','11999990010','08500-009','Rua Branca, 150','sofia10@email.com');

INSERT INTO tblDispositivo (idCliente, nomeRastreador, descriRastreador)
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
(10,'Tracker J','Rastreador premium');

INSERT INTO tblCargo (nomeCargo, descriCargo)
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
('Diretor','Direção geral');

INSERT INTO tblFuncionario (idCargo, nomeFunc, usuarioFunc, senhaFunc, cepFunc, telefoneFunc, emailFunc, dataNasc)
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
(10,'Sandra','sandra10','dir','08500-019','11988880010','sandra@email.com','1975-02-28');

INSERT INTO tblPedido (idCliente, idFuncionario, descriPedido, dataPedido, statusPedido)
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
(10,10,'Pedido de rastreador J','2026-08-10','Pendente');

INSERT INTO tblProduto (nomeProduto, preco, estoque, descriProduto)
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
('Produto J',350.00,8,'Rastreador com bateria extra');

INSERT INTO tblDetalhesPedido (idPedido, idProduto, quantidade)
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
(10,10,5);

INSERT INTO tblConversa (idFuncionario, idCliente, statusConversa, dataInicio, dataFim)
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
(10,10,'Em andamento','2026-07-19','2026-07-20');

INSERT INTO tblMensagem (idConversa, conteudo, dataEnvio)
VALUES
(1,'Olá, seu pedido foi confirmado','2026-07-01'),
(2,'Estamos analisando seu pedido','2026-07-03'),
(3,'Pedido enviado com sucesso','2026-05-09');

INSERT INTO tblPermissao (nomePermissao, descPermissao)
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
('Administrar Sistema','Permite acesso total ao sistema');

INSERT INTO tblPermissao_Cargo (idPermissao, idCargo)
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
(10,10); 

go



--Procedures:

--Login e cadastro de usuário

CREATE PROCEDURE loginUsuCliente
	@login varchar(30),
	@senhaCli varchar(20)
AS
BEGIN
	IF EXISTS (
        SELECT 1
        FROM tblCliente
        WHERE (CAST(idCliente AS VARCHAR) = @login OR usuarioCli = @login)
          AND senhaCli = @senhaCli
    )
    SELECT
            idCliente AS id,
            usuarioCli AS usuário,
            nomeCli AS nome,
            'Login válido' AS logger
        FROM tblCliente
        WHERE (CAST(idCliente AS VARCHAR(30)) = @login OR usuarioCli = @login)
          AND senhaCli = @senhaCli;
    ELSE
        SELECT 'Login inválido' AS logger;
END
GO


CREATE PROCEDURE cadastroUsuCliente
	@usuarioCli varchar(20),
    @nomeCli varchar(50),
    @senhaCli varchar(20),
	@emailCli varchar(30)
AS
BEGIN
	INSERT INTO tblCliente (usuarioCli, nomeCli, senhaCli, emailCli)
    VALUES (@usuarioCli, @nomeCli, @senhaCli, @emailCli);

    SELECT idCliente AS id, usuarioCli AS usuário, nomeCli AS nome, SCOPE_IDENTITY() AS NovoID from tblCliente
	WHERE usuarioCli = @usuarioCli
END
GO


--Tabela cliente

CREATE PROCEDURE atualizarCliente
    @idCliente int,
    @usuarioCli varchar(20),
    @nomeCli varchar(50),
    @senhaCli varchar(20),
    @telefoneCli varchar(15),
    @cepCli varchar(10),
    @enderecoCli varchar(40),
    @emailCli varchar(30)
AS
BEGIN
    UPDATE tblCliente
    SET usuarioCli = @usuarioCli,
        nomeCli = @nomeCli,
        senhaCli = @senhaCli,
        telefoneCli = @telefoneCli,
        cepCli = @cepCli,
        enderecoCli = @enderecoCli,
        emailCli = @emailCli
    WHERE idCliente = @idCliente;

    SELECT 'Cliente atualizado com sucesso' AS Status;
END;
GO

CREATE PROCEDURE cadastrarCliente
    @usuarioCli varchar(20),
    @nomeCli varchar(50),
    @senhaCli varchar(20),
    @telefoneCli varchar(15),
    @cepCli varchar(10),
    @enderecoCli varchar(40),
    @emailCli varchar(30)
AS
BEGIN
    INSERT INTO tblCliente (usuarioCli, nomeCli, senhaCli, telefoneCli, cepCli, enderecoCli, emailCli)
    VALUES (@usuarioCli, @nomeCli, @senhaCli, @telefoneCli, @cepCli, @enderecoCli, @emailCli);

    SELECT SCOPE_IDENTITY() AS NovoID;
END;
GO


CREATE PROCEDURE excluirCliente
    @idCliente INT
AS
BEGIN
    IF EXISTS (
        SELECT 1
        FROM tblCliente
        WHERE idCliente = @idCliente
    )
    BEGIN
        DELETE FROM tblCliente
        WHERE idCliente = @idCliente;

        SELECT 'Cliente excluído com sucesso' AS Status;
    END
    ELSE
    BEGIN
        SELECT 'Cliente não encontrado' AS Status;
    END
END;
GO

CREATE PROCEDURE listarClientes
AS
BEGIN
    SELECT idCliente, usuarioCli, nomeCli, senhaCli, telefoneCli, cepCli,
	enderecoCli, emailCli
    FROM tblCliente;
END;
GO


--Tabela dispositivo

CREATE PROCEDURE atualizarDispositivo
    @idDispositivo int,
    @nomeRast varchar(20),
    @descriRast varchar(40)
AS
BEGIN
    UPDATE tblDispositivo
    SET nomeRastreador = @nomeRast,
        descriRastreador = @descriRast
    WHERE idDispositivo = @idDispositivo;

    SELECT 'Rastreador atualizado com sucesso' AS Status;
END;
GO

CREATE PROCEDURE cadastrarDispositivo
	@idCliente int,
    @nomeRast varchar(20),
    @descriRast varchar(40)
AS
BEGIN
    INSERT INTO tblDispositivo (idCliente, nomeRastreador, descriRastreador)
    VALUES (@idCliente, @nomeRast, @descriRast);

    SELECT SCOPE_IDENTITY() AS NovoID;
END

GO

CREATE PROCEDURE excluirDispositivo
    @idDispositivo INT
AS
BEGIN
    DELETE FROM tblDispositivo
    WHERE idDispositivo = @idDispositivo;

    SELECT 'Dispositivo excluído com sucesso' AS Status;
END;

GO

CREATE PROCEDURE listarDispositivos
AS
BEGIN
    SELECT idDispositivo, nomeRastreador, descriRastreador
    FROM tblDispositivo;
END;
GO

--Tabela cargo

CREATE PROCEDURE atualizarCargo
    @idCargo int,
    @nomeCargo varchar(20),
    @descriCargo varchar(30)
AS
BEGIN
    UPDATE tblCargo
    SET nomeCargo = @nomeCargo,
        descriCargo = @descriCargo
    WHERE idCargo = @idCargo;

    SELECT 'Cargo atualizado com sucesso' AS Status;
END
GO

CREATE PROCEDURE cadastrarCargo
    @nomeCargo varchar(20),
    @descriCargo varchar(30)
AS
BEGIN
    INSERT INTO tblCargo (nomeCargo, descriCargo)
    VALUES (@nomeCargo, @descriCargo);

    SELECT SCOPE_IDENTITY() AS NovoID; -- retorna o id gerado
END;
GO

CREATE PROCEDURE excluirCargo
    @idCargo INT
AS
BEGIN
    DELETE FROM tblCargo
    WHERE idCargo = @idCargo;

    SELECT 'Cargo excluído com sucesso' AS Status;
END

GO

CREATE PROCEDURE listarCargos
AS
BEGIN
    SELECT idCargo, nomeCargo, descriCargo
    FROM tblCargo;
END
GO

--Tabela funcionário

CREATE PROCEDURE loginUsuFunc
	@loginFunc varchar(30),
	@senhaFunc varchar(20)
AS
BEGIN
	IF EXISTS (
        SELECT 1
        FROM tblFuncionario
        WHERE (CAST(idFuncionario AS VARCHAR) = @loginFunc OR usuarioFunc = @loginFunc)
          AND senhaFunc = @senhaFunc
    )
        SELECT 'Login válido' AS logger;
    ELSE
        SELECT 'Login inválido' AS logger;
END
GO

CREATE PROCEDURE atualizarFuncionario
    @idFuncionario int,
	@idCargo int,
    @nomeFunc varchar(40),
	@usuarioFunc varchar(20),
	@senhaFunc varchar(20),
	@cepFunc varchar(10),
	@telefoneFunc varchar(15),
    @emailFunc varchar(40)
AS
BEGIN
    UPDATE tblFuncionario
    SET idCargo = @idCargo,
		nomeFunc = @nomeFunc,
        usuarioFunc = @usuarioFunc,
		senhaFunc = @senhaFunc,
		cepFunc = @cepFunc,
		telefoneFunc = @telefoneFunc,
		emailFunc = @emailFunc
    WHERE idFuncionario = @idFuncionario;

    SELECT 'Funcionário atualizado com sucesso' AS Status;
END
GO

CREATE PROCEDURE cadastrarFuncionario
	@idCargo int,
    @nomeFunc varchar(40),
	@usuarioFunc varchar(20),
	@senhaFunc varchar(20),
	@cepFunc varchar(10),
	@telefoneFunc varchar(15),
    @emailFunc varchar(40)
AS
BEGIN
    INSERT INTO tblFuncionario (idCargo, nomeFunc, usuarioFunc, senhaFunc, cepFunc, telefoneFunc, emailFunc)
    VALUES (@idCargo, @nomeFunc, @usuarioFunc, @senhaFunc, @cepFunc, @telefoneFunc, @emailFunc);

    SELECT SCOPE_IDENTITY() AS NovoID; -- retorna o id gerado
END;
GO

CREATE PROCEDURE excluirFuncionario
    @idFuncionario INT
AS
BEGIN
    DELETE FROM tblFuncionario
    WHERE idFuncionario = @idFuncionario;

    SELECT 'Funcionário excluído com sucesso' AS Status;
END

GO

CREATE PROCEDURE listarFuncionarios 
AS
BEGIN
	SELECT idFuncionario AS ID, nomeFunc AS Nome, usuarioFunc AS Usuário, cepFunc AS CEP, 
	telefoneFunc AS Telefone, emailFunc AS 'E-mail' FROM tblFuncionario
END


go

CREATE PROCEDURE listarFuncionario
	@idFuncionario INT 
AS
BEGIN
	SELECT idFuncionario as ID, nomeFunc, usuarioFunc, dataNasc, cepFunc, telefoneFunc, emailFunc
	FROM tblFuncionario WHERE idFuncionario = @idFuncionario;

END

GO

--Tabela pedido

CREATE PROCEDURE atualizarPedido
    @idPedido int,
	@idCliente int,
	@idFuncionario int,
    @descriPedido varchar(60),
	@dataPedido date,
	@statusPedido varchar(15)
AS
BEGIN
    UPDATE tblPedido
    SET idCliente = @idCliente,
		idFuncionario = @idFuncionario,
        descriPedido = @descriPedido,
		dataPedido = @dataPedido,
		statusPedido = @statusPedido
    WHERE idPedido = @idPedido;

    SELECT 'Pedido atualizado com sucesso' AS Status;
END
GO

CREATE PROCEDURE cadastrarPedido
	@idCliente int,
	@idFuncionario int,
    @descriPedido varchar(60),
	@dataPedido date,
	@statusPedido varchar(15)
AS
BEGIN
    INSERT INTO tblPedido (idCliente, idFuncionario, descriPedido, dataPedido, statusPedido)
    VALUES (@idCliente, @idFuncionario, @descriPedido, @dataPedido, @statusPedido);

    SELECT SCOPE_IDENTITY() AS NovoID;
END
GO

CREATE PROCEDURE excluirPedido
    @idPedido INT
AS
BEGIN
    DELETE FROM tblPedido
    WHERE idPedido = @idPedido;

    SELECT 'Pedido excluído com sucesso' AS Status;
END

GO

CREATE PROCEDURE listarPedido
AS
BEGIN
    SELECT idPedido, idCliente, idFuncionario, descriPedido, dataPedido, statusPedido
    FROM tblPedido;
END
GO

