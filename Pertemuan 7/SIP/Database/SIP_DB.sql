/*
    SIP — Sistem Informasi Perkembangan
    Skema database SQL Server.

    Script ini idempoten: aman dijalankan berulang kali. Aplikasi menjalankannya otomatis
    saat pertama kali terhubung (lihat Data/DatabaseInitializer.cs). Untuk membuat database
    secara manual di SSMS, jalankan dulu "CREATE DATABASE SIP_DB;" dan "USE SIP_DB;",
    lalu jalankan seluruh isi file ini.
*/

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Username      NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
        PasswordHash  NVARCHAR(256) NOT NULL,
        NamaLengkap   NVARCHAR(100) NOT NULL,
        Role          NVARCHAR(20)  NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN (N'Administrator', N'Pengguna')),
        Tema          NVARCHAR(10)  NOT NULL CONSTRAINT DF_Users_Tema DEFAULT (N'Terang')
                                    CONSTRAINT CK_Users_Tema CHECK (Tema IN (N'Terang', N'Gelap')),
        IsActive      BIT           NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
        CreatedAt     DATETIME2(0)  NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSDATETIME())
    );
END
GO

IF OBJECT_ID(N'dbo.BidangPerkembangan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BidangPerkembangan
    (
        BidangId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BidangPerkembangan PRIMARY KEY,
        UserId     INT           NOT NULL CONSTRAINT FK_Bidang_Users REFERENCES dbo.Users (UserId) ON DELETE CASCADE,
        Nama       NVARCHAR(60)  NOT NULL,
        Deskripsi  NVARCHAR(300) NULL,
        Warna      CHAR(7)       NOT NULL CONSTRAINT DF_Bidang_Warna DEFAULT ('#3B82F6')
                                 CONSTRAINT CK_Bidang_Warna CHECK (Warna LIKE '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]'),
        IsActive   BIT           NOT NULL CONSTRAINT DF_Bidang_IsActive DEFAULT (1),
        CreatedAt  DATETIME2(0)  NOT NULL CONSTRAINT DF_Bidang_CreatedAt DEFAULT (SYSDATETIME()),
        CONSTRAINT UQ_Bidang_User_Nama UNIQUE (UserId, Nama)
    );
END
GO

IF OBJECT_ID(N'dbo.Milestone', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Milestone
    (
        MilestoneId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Milestone PRIMARY KEY,
        BidangId         INT            NOT NULL CONSTRAINT FK_Milestone_Bidang REFERENCES dbo.BidangPerkembangan (BidangId) ON DELETE CASCADE,
        Judul            NVARCHAR(120)  NOT NULL,
        Deskripsi        NVARCHAR(500)  NULL,
        Tipe             NVARCHAR(10)   NOT NULL CONSTRAINT CK_Milestone_Tipe CHECK (Tipe IN (N'Checklist', N'Numerik')),
        NilaiAwal        DECIMAL(14,2)  NULL,
        NilaiTarget      DECIMAL(14,2)  NULL,
        Satuan           NVARCHAR(20)   NULL,
        Prioritas        NVARCHAR(10)   NOT NULL CONSTRAINT DF_Milestone_Prioritas DEFAULT (N'Sedang')
                                        CONSTRAINT CK_Milestone_Prioritas CHECK (Prioritas IN (N'Rendah', N'Sedang', N'Tinggi')),
        Status           NVARCHAR(15)   NOT NULL CONSTRAINT DF_Milestone_Status DEFAULT (N'Direncanakan')
                                        CONSTRAINT CK_Milestone_Status CHECK (Status IN (N'Direncanakan', N'Berjalan', N'Tercapai', N'Dibatalkan')),
        TanggalMulai     DATE           NOT NULL,
        TenggatWaktu     DATE           NULL,
        TanggalTercapai  DATE           NULL,
        CreatedAt        DATETIME2(0)   NOT NULL CONSTRAINT DF_Milestone_CreatedAt DEFAULT (SYSDATETIME()),
        -- Milestone numerik wajib punya nilai awal dan target yang berbeda.
        CONSTRAINT CK_Milestone_Numerik CHECK (Tipe = N'Checklist' OR (NilaiAwal IS NOT NULL AND NilaiTarget IS NOT NULL AND NilaiAwal <> NilaiTarget)),
        CONSTRAINT CK_Milestone_Tenggat CHECK (TenggatWaktu IS NULL OR TenggatWaktu >= TanggalMulai)
    );
    CREATE INDEX IX_Milestone_BidangId ON dbo.Milestone (BidangId);
END
GO

IF OBJECT_ID(N'dbo.CatatanProgres', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CatatanProgres
    (
        ProgresId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CatatanProgres PRIMARY KEY,
        MilestoneId  INT            NOT NULL CONSTRAINT FK_Progres_Milestone REFERENCES dbo.Milestone (MilestoneId) ON DELETE CASCADE,
        Tanggal      DATE           NOT NULL,
        Nilai        DECIMAL(14,2)  NULL,
        Catatan      NVARCHAR(500)  NOT NULL,
        Refleksi     INT            NULL CONSTRAINT CK_Progres_Refleksi CHECK (Refleksi BETWEEN 1 AND 5),
        CreatedAt    DATETIME2(0)   NOT NULL CONSTRAINT DF_Progres_CreatedAt DEFAULT (SYSDATETIME())
    );
    CREATE INDEX IX_Progres_Milestone_Tanggal ON dbo.CatatanProgres (MilestoneId, Tanggal);
END
GO

IF OBJECT_ID(N'dbo.Aktivitas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Aktivitas
    (
        AktivitasId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Aktivitas PRIMARY KEY,
        UserId       INT            NOT NULL CONSTRAINT FK_Aktivitas_Users REFERENCES dbo.Users (UserId) ON DELETE CASCADE,
        JenisAksi    NVARCHAR(20)   NOT NULL,
        Entitas      NVARCHAR(30)   NOT NULL,
        EntitasId    INT            NULL,
        Keterangan   NVARCHAR(200)  NOT NULL,
        Waktu        DATETIME2(0)   NOT NULL CONSTRAINT DF_Aktivitas_Waktu DEFAULT (SYSDATETIME())
    );
    CREATE INDEX IX_Aktivitas_User_Waktu ON dbo.Aktivitas (UserId, Waktu DESC);
END
GO
