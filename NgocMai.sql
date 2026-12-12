USE [master];
GO
IF DB_ID(N'DaoDuyDungMiniSupermarketDb') IS NULL
    EXEC(N'CREATE DATABASE [DaoDuyDungMiniSupermarketDb]');
GO
USE [DaoDuyDungMiniSupermarketDb];
GO
SET XACT_ABORT ON;
GO
IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212011111_InitialCreateDatabase'
)
BEGIN
    CREATE TABLE [Categories] (
        [CategoryId] int NOT NULL IDENTITY,
        [CategoryName] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212011111_InitialCreateDatabase'
)
BEGIN
    CREATE TABLE [Products] (
        [ProductId] int NOT NULL IDENTITY,
        [Barcode] nvarchar(50) NOT NULL,
        [ProductName] nvarchar(150) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [StockQuantity] int NOT NULL,
        [CategoryId] int NOT NULL,
        CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId]),
        CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([CategoryId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212011111_InitialCreateDatabase'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] ON;
    EXEC(N'INSERT INTO [Categories] ([CategoryId], [CategoryName], [Description])
    VALUES (1, N''Bánh kẹo & đồ ăn vặt'', N''Bánh quy, bánh phủ sô-cô-la, snack''),
    (2, N''Nước giải khát'', N''Nước ngọt, nước tăng lực, nước suối''),
    (3, N''Sữa các loại'', N''Sữa tươi và thức uống lúa mạch''),
    (4, N''Thực phẩm ăn liền'', N''Mì gói, cháo ăn liền''),
    (5, N''Gia vị & dầu ăn'', N''Nước mắm, hạt nêm, dầu thực vật'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212011111_InitialCreateDatabase'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'Barcode', N'CategoryId', N'Price', N'ProductName', N'StockQuantity') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] ON;
    EXEC(N'INSERT INTO [Products] ([ProductId], [Barcode], [CategoryId], [Price], [ProductName], [StockQuantity])
    VALUES (1, N''NM0001'', 1, 16000.0, N''Oreo 119 g'', 16),
    (2, N''NM0002'', 1, 35000.0, N''ChocoPie 6 cái'', 7),
    (3, N''NM0003'', 1, 6000.0, N''Snack O’Star 32 g'', 31),
    (4, N''NM0004'', 2, 11000.0, N''Coca-Cola 320 ml'', 45),
    (5, N''NM0005'', 2, 11000.0, N''Sting dâu 330 ml'', 30),
    (6, N''NM0006'', 2, 5000.0, N''Aquafina 500 ml'', 60),
    (7, N''NM0007'', 3, 8000.0, N''Vinamilk có đường 180 ml'', 26),
    (8, N''NM0008'', 3, 9000.0, N''TH true MILK 180 ml'', 23),
    (9, N''NM0009'', 3, 8500.0, N''Milo 180 ml'', 8),
    (10, N''NM0010'', 4, 4500.0, N''Hảo Hảo tôm chua cay 75 g'', 95),
    (11, N''NM0011'', 4, 9500.0, N''Omachi bò hầm 80 g'', 40),
    (12, N''NM0012'', 4, 5000.0, N''Cháo Gấu Đỏ thịt bằm 50 g'', 29),
    (13, N''NM0013'', 5, 38000.0, N''Nước mắm Nam Ngư 500 ml'', 14),
    (14, N''NM0014'', 5, 55000.0, N''Dầu Tường An 1 lít'', 6),
    (15, N''NM0015'', 5, 18000.0, N''Hạt nêm Knorr 170 g'', 22)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'Barcode', N'CategoryId', N'Price', N'ProductName', N'StockQuantity') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212011111_InitialCreateDatabase'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Products_Barcode] ON [Products] ([Barcode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212011111_InitialCreateDatabase'
)
BEGIN
    CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212011111_InitialCreateDatabase'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212011111_InitialCreateDatabase', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212011116_AddCustomersTable'
)
BEGIN
    CREATE TABLE [Customers] (
        [CustomerId] int NOT NULL IDENTITY,
        [CustomerName] nvarchar(100) NOT NULL,
        [PhoneNumber] varchar(15) NOT NULL,
        [Address] nvarchar(200) NULL,
        [RewardPoints] int NOT NULL DEFAULT 0,
        [MembershipRank] nvarchar(50) NOT NULL DEFAULT N'Chuẩn',
        CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212011116_AddCustomersTable'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] ON;
    EXEC(N'INSERT INTO [Customers] ([CustomerId], [Address], [CustomerName], [MembershipRank], [PhoneNumber], [RewardPoints])
    VALUES (1, N''Quận 1, TP. HCM'', N''Nguyễn Văn A'', N''Vàng'', ''0901122334'', 150),
    (2, N''Quận 3, TP. HCM'', N''Trần Thị B'', N''Bạc'', ''0918877665'', 50),
    (3, N''Quận Gò Vấp, TP. HCM'', N''Lê Văn C'', N''Chuẩn'', ''0983344556'', 10)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212011116_AddCustomersTable'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Customers_PhoneNumber] ON [Customers] ([PhoneNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212011116_AddCustomersTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212011116_AddCustomersTable', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212015312_AlignCategoryDescription'
)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[Categories] WHERE DATALENGTH([Description]) > 510)
        THROW 51001, N'Mô tả nhóm hàng vượt 255 ký tự. Hãy kiểm tra dữ liệu trước khi cập nhật.', 1;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212015312_AlignCategoryDescription'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Categories]') AND [c].[name] = N'Description');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [Categories] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [Categories] ALTER COLUMN [Description] nvarchar(255) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212015312_AlignCategoryDescription'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212015312_AlignCategoryDescription', N'8.0.22');
END;
GO

COMMIT;
GO

