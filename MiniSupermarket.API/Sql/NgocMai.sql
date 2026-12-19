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

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE TABLE [Orders] (
        [OrderId] int NOT NULL IDENTITY,
        [OrderCode] nvarchar(50) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [CustomerId] int NOT NULL,
        [CashierUsername] nvarchar(50) NOT NULL,
        [TotalItems] int NOT NULL,
        [FinalAmount] decimal(18,2) NOT NULL,
        [RewardPoints] int NOT NULL,
        CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
        CONSTRAINT [FK_Orders_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([CustomerId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE TABLE [Users] (
        [UserId] int NOT NULL IDENTITY,
        [Username] nvarchar(50) NOT NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        [FullName] nvarchar(100) NOT NULL,
        [Role] nvarchar(50) NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([UserId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE TABLE [OrderDetails] (
        [OrderDetailId] int NOT NULL IDENTITY,
        [OrderId] int NOT NULL,
        [ProductId] int NOT NULL,
        [Quantity] int NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [LineTotal] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_OrderDetails] PRIMARY KEY ([OrderDetailId]),
        CONSTRAINT [FK_OrderDetails_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([OrderId]) ON DELETE CASCADE,
        CONSTRAINT [FK_OrderDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Categories] SET [Description] = N''Bánh quy, bánh phủ sô-cô-la, snack khoai tây''
    WHERE [CategoryId] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Categories] SET [Description] = N''Nước ngọt lon, nước tăng lực, nước suối đóng chai''
    WHERE [CategoryId] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Categories] SET [Description] = N''Sữa tươi tiệt trùng, sữa chua và thức uống lúa mạch''
    WHERE [CategoryId] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Categories] SET [Description] = N''Mì gói, phở gói, cháo ăn liền tiện lợi''
    WHERE [CategoryId] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Categories] SET [Description] = N''Nước mắm, hạt nêm, đường, muối, dầu thực vật''
    WHERE [CategoryId] = 5;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] ON;
    EXEC(N'INSERT INTO [Categories] ([CategoryId], [CategoryName], [Description])
    VALUES (6, N''Đồ hộp & chế biến sẵn'', N''Cá nục sốt cà, thịt hộp, pate gan, xúc xích tiệt trùng''),
    (7, N''Hóa phẩm tẩy rửa'', N''Nước rửa chén, nước giặt xả, nước lau sàn nhà''),
    (8, N''Chăm sóc cá nhân'', N''Dầu gội đầu, sữa tắm, kem đánh răng, xà phòng cục''),
    (9, N''Đồ gia dụng tiện ích'', N''Khăn giấy rút, túi rác tự hủy, màng bọc thực phẩm, pin tiểu''),
    (10, N''Gạo, đậu & nông sản khô'', N''Gạo ST25 đóng túi, đậu xanh, đậu phộng, nấm mèo khô''),
    (11, N''Trà, cà phê & ngũ cốc'', N''Cà phê hòa tan G7, trà túi lọc, bột ngũ cốc dinh dưỡng''),
    (12, N''Thực phẩm đông lạnh'', N''Cá viên, bò viên, xúc xích tươi, bánh bao hấp''),
    (13, N''Văn phòng phẩm tạp hóa'', N''Bút bi Thiên Long, vở học sinh, băng keo, kéo cắt giấy''),
    (14, N''Đồ dùng mẹ & bé'', N''Khăn ướt trẻ em, tã dán gói nhỏ, sữa bột pha sẵn''),
    (15, N''Vật tư đóng gói quầy thu ngân'', N''Túi xốp sinh học, giấy in hóa đơn nhiệt K80, tem giá'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Customers] SET [Address] = N''12 Nguyễn Trãi, Quận 1, TP. HCM'', [CustomerName] = N''Nguyễn Văn An''
    WHERE [CustomerId] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Customers] SET [Address] = N''45 Võ Văn Tần, Quận 3, TP. HCM'', [CustomerName] = N''Trần Thị Bích''
    WHERE [CustomerId] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Customers] SET [Address] = N''88 Quang Trung, Quận Gò Vấp, TP. HCM'', [CustomerName] = N''Lê Văn Cường''
    WHERE [CustomerId] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] ON;
    EXEC(N'INSERT INTO [Customers] ([CustomerId], [Address], [CustomerName], [MembershipRank], [PhoneNumber], [RewardPoints])
    VALUES (4, N''102 Phan Văn Trị, Quận Gò Vấp, TP. HCM'', N''Phạm Hồng Nhung'', N''Bạch Kim'', ''0988456789'', 520),
    (5, N''15 Phan Xích Long, Quận Phú Nhuận, TP. HCM'', N''Võ Thành Nam'', N''Chuẩn'', ''0909567890'', 80),
    (6, N''234 Hoàng Văn Thụ, Quận Tân Bình, TP. HCM'', N''Đỗ Thị Mỹ Duyên'', N''Bạc'', ''0933678901'', 210),
    (7, N''312 Ba Tháng Hai, Quận 10, TP. HCM'', N''Hoàng Quốc Bảo'', N''Chuẩn'', ''0944789012'', 15),
    (8, N''56 Nguyễn Thị Thập, Quận 7, TP. HCM'', N''Bùi Lan Hương'', N''Vàng'', ''0966890123'', 410),
    (9, N''79 Kinh Dương Vương, Quận Bình Tân, TP. HCM'', N''Đặng Tuấn Kiệt'', N''Chuẩn'', ''0922901234'', 95),
    (10, N''18 Hoàng Diệu, Quận 4, TP. HCM'', N''Ngô Thanh Vân'', N''Bạch Kim'', ''0971012345'', 650),
    (11, N''405 Lê Văn Khương, Quận 12, TP. HCM'', N''Trương Đình Trọng'', N''Chuẩn'', ''0982123456'', 30),
    (12, N''123 Võ Văn Ngân, TP. Thủ Đức, TP. HCM'', N''Lý Mỹ Lệ'', N''Bạc'', ''0904234567'', 180),
    (13, N''67 Lũy Bán Bích, Quận Tân Phú, TP. HCM'', N''Vũ Đức Thịnh'', N''Bạc'', ''0915345678'', 290),
    (14, N''142 Phạm Thế Hiển, Quận 8, TP. HCM'', N''Phan Bích Thủy'', N''Vàng'', ''0936456789'', 480)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] ON;
    EXEC(N'INSERT INTO [Customers] ([CustomerId], [Address], [CustomerName], [MembershipRank], [PhoneNumber])
    VALUES (15, N''89 An Dương Vương, Quận 5, TP. HCM'', N''Dương Gia Huy'', N''Chuẩn'', ''0977567890'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderId', N'CashierUsername', N'CreatedDate', N'CustomerId', N'FinalAmount', N'OrderCode', N'RewardPoints', N'TotalItems') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] ON;
    EXEC(N'INSERT INTO [Orders] ([OrderId], [CashierUsername], [CreatedDate], [CustomerId], [FinalAmount], [OrderCode], [RewardPoints], [TotalItems])
    VALUES (1, N''cashier'', ''2026-10-01T08:30:00.0000000'', 1, 35000.0, N''NM20261001-001'', 3, 3),
    (2, N''cashier'', ''2026-10-01T09:15:00.0000000'', 2, 46000.0, N''NM20261001-002'', 4, 2),
    (3, N''cashier02'', ''2026-10-01T10:00:00.0000000'', 3, 45000.0, N''NM20261001-003'', 4, 10)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderId', N'CashierUsername', N'CreatedDate', N'CustomerId', N'FinalAmount', N'OrderCode', N'RewardPoints', N'TotalItems') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Bánh quy Oreo Vani 119g''
    WHERE [ProductId] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Bánh ChocoPie Orion hộp 6 cái''
    WHERE [ProductId] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Snack khoai tây O’Star 32g''
    WHERE [ProductId] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Nước ngọt Coca-Cola lon 320ml''
    WHERE [ProductId] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Nước tăng lực Sting dâu 330ml''
    WHERE [ProductId] = 5;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Nước suối Aquafina chai 500ml''
    WHERE [ProductId] = 6;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Sữa tươi Vinamilk có đường 180ml''
    WHERE [ProductId] = 7;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Sữa tươi TH true MILK 180ml''
    WHERE [ProductId] = 8;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Thức uống lúa mạch Milo 180ml''
    WHERE [ProductId] = 9;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Mì Hảo Hảo tôm chua cay 75g''
    WHERE [ProductId] = 10;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Mì Omachi xốt bò hầm 80g''
    WHERE [ProductId] = 11;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Cháo Gấu Đỏ thịt bằm 50g''
    WHERE [ProductId] = 12;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Nước mắm Nam Ngư chai 500ml''
    WHERE [ProductId] = 13;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Dầu ăn Tường An chai 1 lít''
    WHERE [ProductId] = 14;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Hạt nêm Knorr thịt thăn 170g''
    WHERE [ProductId] = 15;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'FullName', N'IsActive', N'PasswordHash', N'Role', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] ON;
    EXEC(N'INSERT INTO [Users] ([UserId], [FullName], [IsActive], [PasswordHash], [Role], [Username])
    VALUES (1, N''Đào Duy Dũng (Chủ tiệm Ngọc Mai)'', CAST(1 AS bit), N''123456'', N''Admin'', N''admin''),
    (2, N''Nguyễn Ngọc Mai (Thu ngân ca sáng)'', CAST(1 AS bit), N''123456'', N''Cashier'', N''cashier''),
    (3, N''Trần Minh Quân (Quản lý cửa hàng)'', CAST(1 AS bit), N''123456'', N''Admin'', N''manager01''),
    (4, N''Lê Thị Thu Hà (Thu ngân ca chiều)'', CAST(1 AS bit), N''123456'', N''Cashier'', N''cashier02''),
    (5, N''Phạm Gia Bảo (Thu ngân ca tối)'', CAST(1 AS bit), N''123456'', N''Cashier'', N''cashier03''),
    (6, N''Hoàng Yến Nhi (Thu ngân cuối tuần)'', CAST(1 AS bit), N''123456'', N''Cashier'', N''cashier04''),
    (7, N''Vũ Quốc Huy (Thu ngân quầy 2)'', CAST(1 AS bit), N''123456'', N''Cashier'', N''cashier05''),
    (8, N''Đỗ Thảo Vy (Thu ngân quầy 2)'', CAST(1 AS bit), N''123456'', N''Cashier'', N''cashier06''),
    (9, N''Ngô Đức Anh (Thu ngân bán thời gian)'', CAST(1 AS bit), N''123456'', N''Cashier'', N''cashier07''),
    (10, N''Bùi Thanh Trúc (Thu ngân bán thời gian)'', CAST(1 AS bit), N''123456'', N''Cashier'', N''cashier08''),
    (11, N''Mai Phương Thảo (Hỗ trợ quầy POS)'', CAST(1 AS bit), N''123456'', N''Cashier'', N''cashier09''),
    (12, N''Đặng Văn Hùng (Thủ kho Ngọc Mai)'', CAST(1 AS bit), N''123456'', N''Warehouse'', N''warehouse01''),
    (13, N''Trương Minh Khôi (Nhân viên nhập kho)'', CAST(1 AS bit), N''123456'', N''Warehouse'', N''warehouse02''),
    (14, N''Lý Hải Đăng (Nhân viên kiểm kê kho)'', CAST(1 AS bit), N''123456'', N''Warehouse'', N''warehouse03''),
    (15, N''Hồ Minh Tâm (Nhân viên đã nghỉ việc)'', CAST(0 AS bit), N''lock@123'', N''Cashier'', N''staff_lock'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'FullName', N'IsActive', N'PasswordHash', N'Role', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
        SET IDENTITY_INSERT [OrderDetails] ON;
    EXEC(N'INSERT INTO [OrderDetails] ([OrderDetailId], [LineTotal], [OrderId], [ProductId], [Quantity], [UnitPrice])
    VALUES (1, 16000.0, 1, 1, 1, 16000.0),
    (2, 11000.0, 1, 4, 1, 11000.0),
    (3, 8000.0, 1, 7, 1, 8000.0),
    (4, 35000.0, 2, 2, 1, 35000.0),
    (5, 11000.0, 2, 5, 1, 11000.0),
    (6, 45000.0, 3, 10, 10, 4500.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
        SET IDENTITY_INSERT [OrderDetails] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderId', N'CashierUsername', N'CreatedDate', N'CustomerId', N'FinalAmount', N'OrderCode', N'RewardPoints', N'TotalItems') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] ON;
    EXEC(N'INSERT INTO [Orders] ([OrderId], [CashierUsername], [CreatedDate], [CustomerId], [FinalAmount], [OrderCode], [RewardPoints], [TotalItems])
    VALUES (4, N''cashier02'', ''2026-10-02T08:45:00.0000000'', 4, 36000.0, N''NM20261002-001'', 3, 4),
    (5, N''cashier03'', ''2026-10-02T11:20:00.0000000'', 5, 93000.0, N''NM20261002-002'', 9, 2),
    (6, N''cashier03'', ''2026-10-03T14:10:00.0000000'', 6, 70000.0, N''NM20261003-001'', 7, 2),
    (7, N''cashier04'', ''2026-10-03T16:40:00.0000000'', 7, 25000.0, N''NM20261003-002'', 2, 5),
    (8, N''cashier04'', ''2026-10-04T09:05:00.0000000'', 8, 73000.0, N''NM20261004-001'', 7, 2),
    (9, N''cashier05'', ''2026-10-04T13:30:00.0000000'', 9, 23000.0, N''NM20261004-002'', 2, 3),
    (10, N''cashier05'', ''2026-10-05T10:50:00.0000000'', 10, 82000.0, N''NM20261005-001'', 8, 3),
    (11, N''cashier06'', ''2026-10-05T17:15:00.0000000'', 11, 38000.0, N''NM20261005-002'', 3, 4),
    (12, N''cashier06'', ''2026-10-06T08:20:00.0000000'', 12, 61000.0, N''NM20261006-001'', 6, 2),
    (13, N''cashier07'', ''2026-10-06T15:00:00.0000000'', 13, 48000.0, N''NM20261006-002'', 4, 2),
    (14, N''cashier07'', ''2026-10-07T12:10:00.0000000'', 14, 58000.0, N''NM20261007-001'', 5, 1),
    (15, N''cashier'', ''2026-10-07T18:45:00.0000000'', 15, 17000.0, N''NM20261007-002'', 1, 2)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderId', N'CashierUsername', N'CreatedDate', N'CustomerId', N'FinalAmount', N'OrderCode', N'RewardPoints', N'TotalItems') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'Barcode', N'CategoryId', N'Price', N'ProductName', N'StockQuantity') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] ON;
    EXEC(N'INSERT INTO [Products] ([ProductId], [Barcode], [CategoryId], [Price], [ProductName], [StockQuantity])
    VALUES (16, N''NM0016'', 6, 19000.0, N''Cá nục sốt cà Ba Cô Gái 155g'', 35),
    (17, N''NM0017'', 7, 29000.0, N''Nước rửa chén Sunlight chanh 750g'', 18),
    (18, N''NM0018'', 8, 32000.0, N''Kem đánh răng P/S Bảo vệ 123 180g'', 25),
    (19, N''NM0019'', 9, 24000.0, N''Khăn giấy rút Pulppy gói 250 tờ'', 9),
    (20, N''NM0020'', 11, 58000.0, N''Cà phê hòa tan G7 3in1 hộp 18 gói'', 15)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'Barcode', N'CategoryId', N'Price', N'ProductName', N'StockQuantity') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
        SET IDENTITY_INSERT [OrderDetails] ON;
    EXEC(N'INSERT INTO [OrderDetails] ([OrderDetailId], [LineTotal], [OrderId], [ProductId], [Quantity], [UnitPrice])
    VALUES (7, 36000.0, 4, 8, 4, 9000.0),
    (8, 55000.0, 5, 14, 1, 55000.0),
    (9, 38000.0, 5, 13, 1, 38000.0),
    (10, 70000.0, 6, 2, 2, 35000.0),
    (11, 25000.0, 7, 6, 5, 5000.0),
    (12, 55000.0, 8, 14, 1, 55000.0),
    (13, 18000.0, 8, 15, 1, 18000.0),
    (14, 12000.0, 9, 3, 2, 6000.0),
    (15, 11000.0, 9, 4, 1, 11000.0),
    (16, 58000.0, 10, 20, 1, 58000.0),
    (17, 24000.0, 10, 19, 1, 24000.0),
    (18, 58000.0, 14, 20, 1, 58000.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
        SET IDENTITY_INSERT [OrderDetails] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Categories_CategoryName] ON [Categories] ([CategoryName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE INDEX [IX_OrderDetails_OrderId] ON [OrderDetails] ([OrderId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE INDEX [IX_OrderDetails_ProductId] ON [OrderDetails] ([ProductId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE INDEX [IX_Orders_CustomerId] ON [Orders] ([CustomerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Orders_OrderCode] ON [Orders] ([OrderCode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Username] ON [Users] ([Username]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040529_InitFullDatabaseWithSeedData'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212040529_InitFullDatabaseWithSeedData', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
        SET IDENTITY_INSERT [OrderDetails] ON;
    EXEC(N'INSERT INTO [OrderDetails] ([OrderDetailId], [LineTotal], [OrderId], [ProductId], [Quantity], [UnitPrice])
    VALUES (-23, 17000.0, 15, 9, 2, 8500.0),
    (-22, 48000.0, 13, 19, 2, 24000.0),
    (-21, 6000.0, 12, 3, 1, 6000.0),
    (-20, 55000.0, 12, 14, 1, 55000.0),
    (-19, 38000.0, 11, 11, 4, 9500.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
        SET IDENTITY_INSERT [OrderDetails] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Orders] SET [TotalItems] = 2
    WHERE [OrderId] = 10;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAEJD1LEvEc7Lr8b1LLY214GK+qi5BAVrH/zhYAYXqmbw0Nb1Z2o0543CkHOI5gRJNGA==''
    WHERE [UserId] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAEBMlEHt1w65Qx9CwiVSCYuBQBYv7ZFDOKaD5iWPFcyjvfA5GMaD8Z+L1i+1PXnQ1lg==''
    WHERE [UserId] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAEGmE38zuceOEnR298ROjVFzLCmzgTdp/GAgVrtSYM+GGbbBiKsV8D2jW4Lkc6PUFmw==''
    WHERE [UserId] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAEHuJX6CuTrUbg+OFRPkgPgvlZ/cA4bYGZ1HnzNEwkt4KinCiMSTFY9gJsHla4Qd4wQ==''
    WHERE [UserId] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAENgpVZUqE8Ep9grhW2g0qYKquOmXwl4vcBTC9BoeDbHPBAYXlBaK9NQIoKVudjhJog==''
    WHERE [UserId] = 5;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAEKH7c7741L85srB5VF+/+t3KFD94oY6bFEyi1B7l/8Bh9gTzjXfVevFCgEhKyK3RgA==''
    WHERE [UserId] = 6;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAEAlhp/UDtxkanzYOTA0opca56f9dLvDyCfuSKp1dzSzllI3rVwCU3Is3F7TVtHI0Yw==''
    WHERE [UserId] = 7;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAEBqgMMTbBOEmiyJ0KAE/aHcvwN2/JQWg0dM0tsbJflSbCrX6dLEjV2q5IS87QsfISQ==''
    WHERE [UserId] = 8;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAEBkLksPcKB1VM7tGxifUs7L+YvWwry88Y4p93Yj4CsRhvSzy+A8PELL0FsdgU8YRBA==''
    WHERE [UserId] = 9;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAEPcB6RSjHVBZ+qu521dgtyDAK+79cNPyJnsxVgmk26CQjl1QC328IsozQQqJvlAUdw==''
    WHERE [UserId] = 10;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAEMcSFWjVHHKsZJkDt5aQ/fD9GZLYreD4ujfvPeC8DANaTQRDQA02OK5bKj6jnFldow==''
    WHERE [UserId] = 11;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAEFkIoFbw0Xs6Ck5cd3jzQlfG4JvQTuX0xsY02sHmyvJqtpFjWKnpiL+kOC3el2Y9Yg==''
    WHERE [UserId] = 12;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAEJRHpJxXSaYFAN0PmvvHy1g02IlVfV4iIxGJCRkXP5lvimPQQVJC3OQQEnmR1pY3eg==''
    WHERE [UserId] = 13;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAEBU0XHQj30JNWdf1lutSGiUQJ5VGyqVthBS6Q/bJLT49Wy+3F6A3bn+dCJ9b4QEklg==''
    WHERE [UserId] = 14;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''AQAAAAIAAYagAAAAELXH/YfPOcCKhVSIWYXfLO3ZFZeFjbnoPAAajZbYIKiqTjTs6a3z0iTHeYNIozbN1g==''
    WHERE [UserId] = 15;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218160623_CompleteNgocMaiSeedData'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261218160623_CompleteNgocMaiSeedData', N'8.0.22');
END;
GO

COMMIT;
GO

