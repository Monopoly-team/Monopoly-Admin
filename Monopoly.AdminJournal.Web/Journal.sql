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
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217193930_InitialJournal'
)
BEGIN
    CREATE TABLE [Matches] (
        [Id] uniqueidentifier NOT NULL,
        [StartedAt] datetimeoffset NOT NULL,
        [Players] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Matches] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217193930_InitialJournal'
)
BEGIN
    CREATE TABLE [AdminActions] (
        [Id] uniqueidentifier NOT NULL,
        [MatchId] uniqueidentifier NOT NULL,
        [ExecutedAt] datetimeoffset NOT NULL,
        [PlayerId] int NOT NULL,
        [PlayerName] nvarchar(100) NOT NULL,
        [Action] nvarchar(20) NOT NULL,
        [Amount] int NULL,
        [Reason] nvarchar(1000) NULL,
        [Applied] bit NOT NULL,
        CONSTRAINT [PK_AdminActions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdminActions_Matches_MatchId] FOREIGN KEY ([MatchId]) REFERENCES [Matches] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217193930_InitialJournal'
)
BEGIN
    CREATE INDEX [IX_AdminActions_MatchId_ExecutedAt] ON [AdminActions] ([MatchId], [ExecutedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217193930_InitialJournal'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261217193930_InitialJournal', N'10.0.15');
END;

COMMIT;
GO

