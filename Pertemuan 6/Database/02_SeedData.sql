-- Part 1: Data Awal StudentRegistrationDB
USE StudentRegistrationDB;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Departments)
BEGIN
    INSERT INTO dbo.Departments (Code, DepartmentName, Faculty) VALUES
    (N'IF', N'Teknik Informatika',  N'FTEIC'),
    (N'SI', N'Sistem Informasi',    N'FTEIC'),
    (N'TI', N'Teknologi Informasi', N'FTEIC'),
    (N'TK', N'Teknik Komputer',     N'FTEIC');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    DECLARE @ifId INT = (SELECT DepartmentId FROM dbo.Departments WHERE Code = N'IF');
    DECLARE @siId INT = (SELECT DepartmentId FROM dbo.Departments WHERE Code = N'SI');
    DECLARE @tiId INT = (SELECT DepartmentId FROM dbo.Departments WHERE Code = N'TI');
    DECLARE @tkId INT = (SELECT DepartmentId FROM dbo.Departments WHERE Code = N'TK');

    INSERT INTO dbo.Students
        (NIM, FullName, DepartmentId, Gender, DateOfBirth, Email, Phone, Address, EnrollmentYear, GPA)
    VALUES
    (N'5025241002', N'Bagas Mahendra',   @ifId, N'Laki-laki', '2006-03-14', N'bagas.mahendra@its.ac.id',   N'081234500001', N'Jl. Keputih Tegal No. 12, Surabaya',     2024, 3.82),
    (N'5025241019', N'Citra Wulandari',  @ifId, N'Perempuan', '2006-07-22', N'citra.wulandari@its.ac.id',  N'081234500002', N'Jl. Gebang Lor No. 45, Surabaya',        2024, 3.91),
    (N'5026241005', N'Daffa Alfarizi',   @siId, N'Laki-laki', '2005-11-08', N'daffa.alfarizi@its.ac.id',   N'081234500003', N'Jl. Mulyosari Tengah No. 8, Surabaya',   2024, 3.64),
    (N'5026241028', N'Intan Permatasari',@siId, N'Perempuan', '2006-01-30', N'intan.permata@its.ac.id',    N'081234500004', N'Jl. Arief Rahman Hakim No. 21, Surabaya',2024, 3.77),
    (N'5027241009', N'Kevin Gunawan',    @tiId, N'Laki-laki', '2006-05-17', N'kevin.gunawan@its.ac.id',    N'081234500005', N'Jl. Kertajaya Indah No. 3, Surabaya',    2024, 3.55),
    (N'5027241031', N'Larasati Dewi',    @tiId, N'Perempuan', '2005-09-25', N'larasati.dewi@its.ac.id',    N'081234500006', N'Jl. Dharmahusada No. 19, Surabaya',      2023, 3.88),
    (N'5024241012', N'Rizky Ramadhan',   @tkId, N'Laki-laki', '2005-12-02', N'rizky.ramadhan@its.ac.id',   N'081234500007', N'Jl. Sukolilo Dian Regency, Surabaya',    2023, 3.42),
    (N'5025241044', N'Zahra Nabila',     @ifId, N'Perempuan', '2006-04-11', N'zahra.nabila@its.ac.id',     N'081234500008', N'Jl. Teknik Kimia No. 5, Surabaya',       2024, 3.73);
END
GO
