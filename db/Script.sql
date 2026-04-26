USE [master];
GO

IF DB_ID(N'MovimentosManuais') IS NULL
BEGIN
    CREATE DATABASE [MovimentosManuais];
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'candidato')
BEGIN
    CREATE LOGIN [candidato]
    WITH PASSWORD = N'candidato123',
         CHECK_POLICY = OFF,
         CHECK_EXPIRATION = OFF;
END;
GO

USE [MovimentosManuais];
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'candidato')
BEGIN
    CREATE USER [candidato] FOR LOGIN [candidato];
END;
GO

IF IS_ROLEMEMBER(N'db_datareader', N'candidato') <> 1
BEGIN
    ALTER ROLE [db_datareader] ADD MEMBER [candidato];
END;
GO

IF IS_ROLEMEMBER(N'db_datawriter', N'candidato') <> 1
BEGIN
    ALTER ROLE [db_datawriter] ADD MEMBER [candidato];
END;
GO

GRANT EXECUTE TO [candidato];
GO

IF OBJECT_ID(N'dbo.PRODUTO', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PRODUTO
    (
        COD_PRODUTO char(4) NOT NULL,
        DES_PRODUTO varchar(30) NULL,
        STA_STATUS char(1) NULL,
        CONSTRAINT PK_PRODUTO PRIMARY KEY (COD_PRODUTO),
        CONSTRAINT CK_PRODUTO_STA_STATUS
            CHECK (STA_STATUS IS NULL OR RTRIM(STA_STATUS) IN ('A', 'I'))
    );
END;
GO

IF OBJECT_ID(N'dbo.PRODUTO_COSIF', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PRODUTO_COSIF
    (
        COD_PRODUTO char(4) NOT NULL,
        COD_COSIF varchar(11) NOT NULL,
        COD_CLASSIFICACAO char(6) NULL,
        STA_STATUS char(1) NULL,
        CONSTRAINT PK_PRODUTO_COSIF PRIMARY KEY (COD_PRODUTO, COD_COSIF),
        CONSTRAINT FK_PRODUTO_COSIF_PRODUTO
            FOREIGN KEY (COD_PRODUTO) REFERENCES dbo.PRODUTO (COD_PRODUTO),
        CONSTRAINT CK_PRODUTO_COSIF_CLASSIFICACAO
            CHECK (COD_CLASSIFICACAO IS NULL OR RTRIM(COD_CLASSIFICACAO) IN ('Normal', 'MTM')),
        CONSTRAINT CK_PRODUTO_COSIF_STA_STATUS
            CHECK (STA_STATUS IS NULL OR RTRIM(STA_STATUS) IN ('A', 'I'))
    );
END;
GO

IF OBJECT_ID(N'dbo.MOVIMENTO_MANUAL', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MOVIMENTO_MANUAL
    (
        DAT_MES numeric(2, 0) NOT NULL,
        DAT_ANO numeric(4, 0) NOT NULL,
        NUM_LANCAMENTO numeric(18, 0) NOT NULL,
        COD_PRODUTO char(4) NOT NULL,
        COD_COSIF varchar(11) NOT NULL,
        DES_DESCRICAO varchar(50) NOT NULL,
        DAT_MOVIMENTO smalldatetime NOT NULL,
        COD_USUARIO varchar(15) NOT NULL,
        VAL_VALOR numeric(18, 2) NOT NULL,
        CONSTRAINT PK_MOVIMENTO_MANUAL
            PRIMARY KEY (DAT_MES, DAT_ANO, NUM_LANCAMENTO, COD_PRODUTO, COD_COSIF),
        CONSTRAINT FK_MOVIMENTO_MANUAL_PRODUTO_COSIF
            FOREIGN KEY (COD_PRODUTO, COD_COSIF)
            REFERENCES dbo.PRODUTO_COSIF (COD_PRODUTO, COD_COSIF),
        CONSTRAINT CK_MOVIMENTO_MANUAL_DAT_MES
            CHECK (DAT_MES BETWEEN 1 AND 12)
    );
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.PRODUTO')
      AND c.name = N'COD_PRODUTO')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Codigo do Produto',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'PRODUTO',
        @level2type = N'COLUMN', @level2name = N'COD_PRODUTO';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.PRODUTO')
      AND c.name = N'DES_PRODUTO')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Descricao do Produto',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'PRODUTO',
        @level2type = N'COLUMN', @level2name = N'DES_PRODUTO';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.PRODUTO')
      AND c.name = N'STA_STATUS')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Status do registro: (A) Ativo (I) Inativo',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'PRODUTO',
        @level2type = N'COLUMN', @level2name = N'STA_STATUS';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.PRODUTO_COSIF')
      AND c.name = N'COD_PRODUTO')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Codigo do Produto',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'PRODUTO_COSIF',
        @level2type = N'COLUMN', @level2name = N'COD_PRODUTO';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.PRODUTO_COSIF')
      AND c.name = N'COD_COSIF')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Codigo COSIF Analitico',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'PRODUTO_COSIF',
        @level2type = N'COLUMN', @level2name = N'COD_COSIF';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.PRODUTO_COSIF')
      AND c.name = N'COD_CLASSIFICACAO')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Classificacao da conta COSIF: Normal MTM',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'PRODUTO_COSIF',
        @level2type = N'COLUMN', @level2name = N'COD_CLASSIFICACAO';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.PRODUTO_COSIF')
      AND c.name = N'STA_STATUS')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Status do registro: (A) Ativo (I) Inativo',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'PRODUTO_COSIF',
        @level2type = N'COLUMN', @level2name = N'STA_STATUS';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.MOVIMENTO_MANUAL')
      AND c.name = N'DAT_MES')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Mes do movimento',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'MOVIMENTO_MANUAL',
        @level2type = N'COLUMN', @level2name = N'DAT_MES';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.MOVIMENTO_MANUAL')
      AND c.name = N'DAT_ANO')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Ano do movimento',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'MOVIMENTO_MANUAL',
        @level2type = N'COLUMN', @level2name = N'DAT_ANO';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.MOVIMENTO_MANUAL')
      AND c.name = N'NUM_LANCAMENTO')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Numero do Lancamento no mes e ano',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'MOVIMENTO_MANUAL',
        @level2type = N'COLUMN', @level2name = N'NUM_LANCAMENTO';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.MOVIMENTO_MANUAL')
      AND c.name = N'COD_PRODUTO')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Codigo do produto',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'MOVIMENTO_MANUAL',
        @level2type = N'COLUMN', @level2name = N'COD_PRODUTO';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.MOVIMENTO_MANUAL')
      AND c.name = N'COD_COSIF')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Codigo COSIF Analitico',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'MOVIMENTO_MANUAL',
        @level2type = N'COLUMN', @level2name = N'COD_COSIF';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.MOVIMENTO_MANUAL')
      AND c.name = N'DES_DESCRICAO')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Descricao do lancamento',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'MOVIMENTO_MANUAL',
        @level2type = N'COLUMN', @level2name = N'DES_DESCRICAO';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.MOVIMENTO_MANUAL')
      AND c.name = N'DAT_MOVIMENTO')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Data de atualizacao do registro',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'MOVIMENTO_MANUAL',
        @level2type = N'COLUMN', @level2name = N'DAT_MOVIMENTO';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.MOVIMENTO_MANUAL')
      AND c.name = N'COD_USUARIO')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Codigo do usuario que fez o movimento',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'MOVIMENTO_MANUAL',
        @level2type = N'COLUMN', @level2name = N'COD_USUARIO';
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.extended_properties ep
    INNER JOIN sys.columns c ON c.object_id = ep.major_id AND c.column_id = ep.minor_id
    WHERE ep.name = N'MS_Description'
      AND ep.major_id = OBJECT_ID(N'dbo.MOVIMENTO_MANUAL')
      AND c.name = N'VAL_VALOR')
BEGIN
    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'Valor do movimento',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE', @level1name = N'MOVIMENTO_MANUAL',
        @level2type = N'COLUMN', @level2name = N'VAL_VALOR';
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ConsultarMovimentosManuais
    @DAT_MES numeric(2, 0) = NULL,
    @DAT_ANO numeric(4, 0) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST(mm.DAT_MES AS int) AS Mes,
        CAST(mm.DAT_ANO AS int) AS Ano,
        RTRIM(mm.COD_PRODUTO) AS CodigoProduto,
        ISNULL(p.DES_PRODUTO, '') AS DescricaoProduto,
        CAST(mm.NUM_LANCAMENTO AS bigint) AS NumeroLancamento,
        mm.DES_DESCRICAO AS Descricao,
        CAST(mm.VAL_VALOR AS numeric(18, 2)) AS Valor
    FROM dbo.MOVIMENTO_MANUAL mm
    INNER JOIN dbo.PRODUTO p
        ON p.COD_PRODUTO = mm.COD_PRODUTO
    WHERE (@DAT_MES IS NULL OR mm.DAT_MES = @DAT_MES)
      AND (@DAT_ANO IS NULL OR mm.DAT_ANO = @DAT_ANO)
    ORDER BY mm.DAT_MES, mm.DAT_ANO, mm.NUM_LANCAMENTO;
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO WHERE COD_PRODUTO = 'P001')
BEGIN
    INSERT INTO dbo.PRODUTO (COD_PRODUTO, DES_PRODUTO, STA_STATUS)
    VALUES ('P001', 'Conta Corrente', 'A');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO WHERE COD_PRODUTO = 'P002')
BEGIN
    INSERT INTO dbo.PRODUTO (COD_PRODUTO, DES_PRODUTO, STA_STATUS)
    VALUES ('P002', 'Capital de Giro', 'A');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO WHERE COD_PRODUTO = 'P003')
BEGIN
    INSERT INTO dbo.PRODUTO (COD_PRODUTO, DES_PRODUTO, STA_STATUS)
    VALUES ('P003', 'Tesouraria', 'A');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO WHERE COD_PRODUTO = 'P004')
BEGIN
    INSERT INTO dbo.PRODUTO (COD_PRODUTO, DES_PRODUTO, STA_STATUS)
    VALUES ('P004', 'Cambio', 'A');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO WHERE COD_PRODUTO = 'P005')
BEGIN
    INSERT INTO dbo.PRODUTO (COD_PRODUTO, DES_PRODUTO, STA_STATUS)
    VALUES ('P005', 'Investimentos', 'A');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO WHERE COD_PRODUTO = 'P006')
BEGIN
    INSERT INTO dbo.PRODUTO (COD_PRODUTO, DES_PRODUTO, STA_STATUS)
    VALUES ('P006', 'Cobertura de Caixa', 'A');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO WHERE COD_PRODUTO = 'P007')
BEGIN
    INSERT INTO dbo.PRODUTO (COD_PRODUTO, DES_PRODUTO, STA_STATUS)
    VALUES ('P007', 'Derivativos', 'A');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO_COSIF WHERE COD_PRODUTO = 'P001' AND COD_COSIF = '1.1.1.01.01')
BEGIN
    INSERT INTO dbo.PRODUTO_COSIF (COD_PRODUTO, COD_COSIF, COD_CLASSIFICACAO, STA_STATUS)
    VALUES ('P001', '1.1.1.01.01', 'Normal', 'A');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO_COSIF WHERE COD_PRODUTO = 'P002' AND COD_COSIF = '1.2.3.04.10')
BEGIN
    INSERT INTO dbo.PRODUTO_COSIF (COD_PRODUTO, COD_COSIF, COD_CLASSIFICACAO, STA_STATUS)
    VALUES ('P002', '1.2.3.04.10', 'MTM', 'A');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO_COSIF WHERE COD_PRODUTO = 'P003' AND COD_COSIF = '2.1.5.07.02')
BEGIN
    INSERT INTO dbo.PRODUTO_COSIF (COD_PRODUTO, COD_COSIF, COD_CLASSIFICACAO, STA_STATUS)
    VALUES ('P003', '2.1.5.07.02', 'Normal', 'A');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO_COSIF WHERE COD_PRODUTO = 'P004' AND COD_COSIF = '2.2.1.03.08')
BEGIN
    INSERT INTO dbo.PRODUTO_COSIF (COD_PRODUTO, COD_COSIF, COD_CLASSIFICACAO, STA_STATUS)
    VALUES ('P004', '2.2.1.03.08', 'MTM', 'A');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO_COSIF WHERE COD_PRODUTO = 'P005' AND COD_COSIF = '3.1.4.09.12')
BEGIN
    INSERT INTO dbo.PRODUTO_COSIF (COD_PRODUTO, COD_COSIF, COD_CLASSIFICACAO, STA_STATUS)
    VALUES ('P005', '3.1.4.09.12', 'Normal', 'A');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO_COSIF WHERE COD_PRODUTO = 'P006' AND COD_COSIF = '4.1.2.08.05')
BEGIN
    INSERT INTO dbo.PRODUTO_COSIF (COD_PRODUTO, COD_COSIF, COD_CLASSIFICACAO, STA_STATUS)
    VALUES ('P006', '4.1.2.08.05', 'MTM', 'A');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PRODUTO_COSIF WHERE COD_PRODUTO = 'P007' AND COD_COSIF = '5.3.6.02.11')
BEGIN
    INSERT INTO dbo.PRODUTO_COSIF (COD_PRODUTO, COD_COSIF, COD_CLASSIFICACAO, STA_STATUS)
    VALUES ('P007', '5.3.6.02.11', 'Normal', 'A');
END;
GO
