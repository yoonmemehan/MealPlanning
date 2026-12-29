-- Current combined EF schema. Run only in a new, empty database.
-- Generated from MealPlan.Domain; does not contain account or business data.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
GO
CREATE TABLE [TblFoods] (
    [FoodId] int NOT NULL IDENTITY,
    [Name] nvarchar(150) NOT NULL,
    [Category] nvarchar(20) NOT NULL,
    [ImageUrl] nvarchar(255) NULL,
    [Ingredients] nvarchar(max) NULL,
    [MeatType] nvarchar(20) NOT NULL DEFAULT N'NONE',
    [IsVegetarian] bit NOT NULL,
    [IsHalal] bit NOT NULL DEFAULT CAST(1 AS bit),
    [SpiceLevel] nvarchar(10) NOT NULL DEFAULT N'LOW',
    [OilLevel] nvarchar(10) NOT NULL DEFAULT N'MEDIUM',
    [SugarLevel] nvarchar(10) NOT NULL DEFAULT N'LOW',
    [SaltLevel] nvarchar(10) NOT NULL DEFAULT N'MEDIUM',
    [ExternalPrice] decimal(10,2) NOT NULL,
    [IsSubstituteDefault] bit NOT NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAt] datetime2 NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK__TblFoods__856DB3EB4D1B1EE6] PRIMARY KEY ([FoodId])
);
GO


CREATE TABLE [TblPreferences] (
    [PreferenceId] int NOT NULL IDENTITY,
    [Type] nvarchar(20) NOT NULL,
    [Code] nvarchar(50) NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [Priority] tinyint NOT NULL DEFAULT CAST(2 AS tinyint),
    CONSTRAINT [PK__TblPrefe__E228496F53418D0D] PRIMARY KEY ([PreferenceId])
);
GO


CREATE TABLE [TblUsers] (
    [UserId] int NOT NULL IDENTITY,
    [FullName] nvarchar(100) NOT NULL,
    [Email] nvarchar(100) NOT NULL,
    [PasswordHash] nvarchar(255) NOT NULL,
    [Phone] nvarchar(20) NULL,
    [Role] nvarchar(20) NOT NULL,
    [EmployeeId] nvarchar(50) NULL,
    [Department] nvarchar(100) NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAt] datetime2 NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK__TblUsers__1788CC4C63D71109] PRIMARY KEY ([UserId])
);
GO


CREATE TABLE [TblFoodAllergens] (
    [FoodAllergenId] int NOT NULL IDENTITY,
    [FoodId] int NOT NULL,
    [PreferenceId] int NOT NULL,
    CONSTRAINT [PK__TblFoodA__236A770152C463C3] PRIMARY KEY ([FoodAllergenId]),
    CONSTRAINT [FK_TblFoodAllergens_Foods] FOREIGN KEY ([FoodId]) REFERENCES [TblFoods] ([FoodId]),
    CONSTRAINT [FK_TblFoodAllergens_Preferences] FOREIGN KEY ([PreferenceId]) REFERENCES [TblPreferences] ([PreferenceId])
);
GO


CREATE TABLE [TblDailyMenus] (
    [MenuId] int NOT NULL IDENTITY,
    [MenuDate] date NOT NULL,
    [MealType] nvarchar(20) NOT NULL,
    [CutoffTime] datetime2 NOT NULL,
    [IsPublished] bit NOT NULL,
    [CreatedBy] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK__TblDaily__C99ED230DA33FB0C] PRIMARY KEY ([MenuId]),
    CONSTRAINT [FK_TblDailyMenus_Users] FOREIGN KEY ([CreatedBy]) REFERENCES [TblUsers] ([UserId])
);
GO


CREATE TABLE [TblUserPreferences] (
    [UserPreferenceId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [PreferenceId] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK__TblUserP__25771DD8FBE733E1] PRIMARY KEY ([UserPreferenceId]),
    CONSTRAINT [FK_TblUserPreferences_Preferences] FOREIGN KEY ([PreferenceId]) REFERENCES [TblPreferences] ([PreferenceId]),
    CONSTRAINT [FK_TblUserPreferences_Users] FOREIGN KEY ([UserId]) REFERENCES [TblUsers] ([UserId])
);
GO


CREATE TABLE [TblDailyMenuItems] (
    [MenuItemId] int NOT NULL IDENTITY,
    [MenuId] int NOT NULL,
    [FoodId] int NOT NULL,
    [DishRole] nvarchar(20) NOT NULL,
    CONSTRAINT [PK__TblDaily__8943F722F34154DA] PRIMARY KEY ([MenuItemId]),
    CONSTRAINT [FK_TblDailyMenuItems_Foods] FOREIGN KEY ([FoodId]) REFERENCES [TblFoods] ([FoodId]),
    CONSTRAINT [FK_TblDailyMenuItems_Menus] FOREIGN KEY ([MenuId]) REFERENCES [TblDailyMenus] ([MenuId])
);
GO


CREATE TABLE [TblOrders] (
    [OrderId] int NOT NULL IDENTITY,
    [OrderCode] nvarchar(20) NOT NULL,
    [QrToken] nvarchar(100) NOT NULL DEFAULT ((CONVERT([nvarchar](100),newid()))),
    [UserId] int NOT NULL,
    [MenuId] int NOT NULL,
    [FoodId] int NULL,
    [SelectionType] nvarchar(20) NOT NULL,
    [Quantity] int NOT NULL DEFAULT 1,
    [UnitPrice] decimal(10,2) NOT NULL,
    [TotalPrice] decimal(10,2) NOT NULL,
    [OrderStatus] nvarchar(20) NOT NULL DEFAULT N'CONFIRMED',
    [PaymentStatus] nvarchar(20) NOT NULL DEFAULT N'COMPANY_COVERED',
    [PaymentMethod] nvarchar(20) NOT NULL DEFAULT N'NONE',
    [OverrideWarning] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT ((getdate())),
    [UpdatedAt] datetime2 NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK__TblOrder__C3905BCF7781C62C] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_TblOrders_Foods] FOREIGN KEY ([FoodId]) REFERENCES [TblFoods] ([FoodId]),
    CONSTRAINT [FK_TblOrders_Menus] FOREIGN KEY ([MenuId]) REFERENCES [TblDailyMenus] ([MenuId]),
    CONSTRAINT [FK_TblOrders_Users] FOREIGN KEY ([UserId]) REFERENCES [TblUsers] ([UserId])
);
GO


CREATE TABLE [TblMealFeedbacks] (
    [FeedbackId] int NOT NULL IDENTITY,
    [OrderId] int NOT NULL,
    [UserId] int NOT NULL,
    [FoodId] int NOT NULL,
    [Rating] tinyint NOT NULL,
    [Comment] nvarchar(500) NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK__TblMealF__6A4BEDD61DEEAC8A] PRIMARY KEY ([FeedbackId]),
    CONSTRAINT [FK_TblMealFeedbacks_Foods] FOREIGN KEY ([FoodId]) REFERENCES [TblFoods] ([FoodId]),
    CONSTRAINT [FK_TblMealFeedbacks_Orders] FOREIGN KEY ([OrderId]) REFERENCES [TblOrders] ([OrderId]),
    CONSTRAINT [FK_TblMealFeedbacks_Users] FOREIGN KEY ([UserId]) REFERENCES [TblUsers] ([UserId])
);
GO


CREATE TABLE [TblQrCheckinLogs] (
    [CheckinId] int NOT NULL IDENTITY,
    [OrderId] int NULL,
    [ScannedBy] int NOT NULL,
    [ScanResult] nvarchar(30) NOT NULL,
    [ScannedAt] datetime2 NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK__TblQrChe__F3C85D71499AA550] PRIMARY KEY ([CheckinId]),
    CONSTRAINT [FK_TblQrCheckinLogs_Orders] FOREIGN KEY ([OrderId]) REFERENCES [TblOrders] ([OrderId]),
    CONSTRAINT [FK_TblQrCheckinLogs_Users] FOREIGN KEY ([ScannedBy]) REFERENCES [TblUsers] ([UserId])
);
GO


CREATE INDEX [IX_TblDailyMenuItems_FoodId] ON [TblDailyMenuItems] ([FoodId]);
GO


CREATE UNIQUE INDEX [UQ_TblDailyMenuItems] ON [TblDailyMenuItems] ([MenuId], [FoodId]);
GO


CREATE INDEX [IX_TblDailyMenus_CreatedBy] ON [TblDailyMenus] ([CreatedBy]);
GO


CREATE UNIQUE INDEX [UQ_TblDailyMenus] ON [TblDailyMenus] ([MenuDate], [MealType]);
GO


CREATE INDEX [IX_TblFoodAllergens_PreferenceId] ON [TblFoodAllergens] ([PreferenceId]);
GO


CREATE UNIQUE INDEX [UQ_TblFoodAllergens] ON [TblFoodAllergens] ([FoodId], [PreferenceId]);
GO


CREATE INDEX [IX_TblMealFeedbacks_FoodId] ON [TblMealFeedbacks] ([FoodId]);
GO


CREATE INDEX [IX_TblMealFeedbacks_UserId] ON [TblMealFeedbacks] ([UserId]);
GO


CREATE UNIQUE INDEX [UQ__TblMealF__C3905BCEB8C56AC3] ON [TblMealFeedbacks] ([OrderId]);
GO


CREATE INDEX [IX_TblOrders_FoodId] ON [TblOrders] ([FoodId]);
GO


CREATE INDEX [IX_TblOrders_MenuId] ON [TblOrders] ([MenuId]);
GO


CREATE INDEX [IX_TblOrders_UserId] ON [TblOrders] ([UserId]);
GO


CREATE UNIQUE INDEX [UQ__TblOrder__517D24C56595EAFC] ON [TblOrders] ([QrToken]);
GO


CREATE UNIQUE INDEX [UQ__TblOrder__999B5229CA180E4F] ON [TblOrders] ([OrderCode]);
GO


CREATE UNIQUE INDEX [UQ__TblPrefe__A25C5AA7F864E308] ON [TblPreferences] ([Code]);
GO


CREATE INDEX [IX_TblQrCheckinLogs_OrderId] ON [TblQrCheckinLogs] ([OrderId]);
GO


CREATE INDEX [IX_TblQrCheckinLogs_ScannedBy] ON [TblQrCheckinLogs] ([ScannedBy]);
GO


CREATE INDEX [IX_TblUserPreferences_PreferenceId] ON [TblUserPreferences] ([PreferenceId]);
GO


CREATE UNIQUE INDEX [UQ_TblUserPreferences] ON [TblUserPreferences] ([UserId], [PreferenceId]);
GO


CREATE UNIQUE INDEX [UQ__TblUsers__A9D105341D34A517] ON [TblUsers] ([Email]);
GO


CREATE UNIQUE INDEX [UX_TblUsers_EmployeeId] ON [TblUsers] ([EmployeeId]) WHERE ([EmployeeId] IS NOT NULL);
GO
