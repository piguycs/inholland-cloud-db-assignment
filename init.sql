USE master;
GO
IF DB_ID(N'mortgages') IS NULL
    CREATE DATABASE mortgages;
GO
IF SUSER_ID(N'mortgage_backend') IS NULL
    CREATE LOGIN mortgage_backend WITH PASSWORD = 'Local-Mortgages-Only!123';
GO
USE mortgages;
GO
-- Required SET options for the filtered notification index.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- The schema and seed data are created once for each new database.
IF OBJECT_ID(N'dbo.houses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.houses (
        id BIGINT IDENTITY(1, 1) PRIMARY KEY,
        address NVARCHAR(MAX) NOT NULL,
        price DECIMAL(18, 2) NOT NULL,
        created_at_utc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );

    CREATE TABLE dbo.mortgage_applications (
        id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        email NVARCHAR(MAX) NOT NULL,
        first_name NVARCHAR(MAX) NOT NULL,
        last_name NVARCHAR(MAX) NOT NULL,
        monthly_income DECIMAL(18, 2) NOT NULL,
        house_id BIGINT NOT NULL,
        is_processed BIT NOT NULL DEFAULT 0,
        created_at_utc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT mortgage_applications_house_id_fkey
            FOREIGN KEY (house_id) REFERENCES dbo.houses(id)
    );

    -- Keep one eligibility result per application, including declined applications.
    CREATE TABLE dbo.mortgage_application_results (
        id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        mortgage_application_id UNIQUEIDENTIFIER NOT NULL UNIQUE
            REFERENCES dbo.mortgage_applications(id),
        is_eligible BIT NOT NULL,
        notification_pending BIT NOT NULL DEFAULT 0,
        -- Next Amsterdam midnight converted to UTC, accounting for daylight saving.
        expires_at_utc DATETIME2 NOT NULL DEFAULT (
            CONVERT(DATETIME2, (
                CONVERT(DATETIME2, DATEADD(day, 1, CONVERT(date,
                    SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'W. Europe Standard Time')))
                AT TIME ZONE 'W. Europe Standard Time'
            ) AT TIME ZONE 'UTC')
        ),
        created_at_utc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CHECK (expires_at_utc > created_at_utc)
    );

    CREATE INDEX mortgage_application_results_pending_notification_idx
        ON dbo.mortgage_application_results (created_at_utc, id)
        WHERE notification_pending = 1;

    -- Seed 5 fictional Dutch houses.
    INSERT INTO dbo.houses (address, price)
    VALUES
        (N'Tulpengracht 142, 1018 ZZ Amsterdam', 485000.00),
        (N'Molenbloemstraat 27, 2012 ZZ Haarlem', 300000.00),
        (N'Zilverberklaan 83, 1814 ZZ Alkmaar', 415000.00),
        (N'Klaverhof 16, 1623 ZZ Hoorn', 295000.00),
        (N'Wilgenpad 204, 1216 ZZ Hilversum', 375000.00);
END;
COMMIT TRANSACTION;
GO

IF DATABASE_PRINCIPAL_ID(N'mortgage_backend') IS NULL
    CREATE USER mortgage_backend FOR LOGIN mortgage_backend;
ALTER ROLE db_datareader ADD MEMBER mortgage_backend;
ALTER ROLE db_datawriter ADD MEMBER mortgage_backend;
GO
