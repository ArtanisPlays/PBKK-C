-- Part 1: Hands-On Lab SQL Challenges (1 - 4)
USE StudentRegistrationDB;
GO

-- Challenge 1: Menampilkan mahasiswa berprestasi (GPA >= 3.70) diurutkan dari IPK tertinggi
SELECT NIM, FullName, DepartmentName, EnrollmentYear, GPA
FROM dbo.vw_StudentDirectory
WHERE GPA >= 3.70
ORDER BY GPA DESC, FullName ASC;
GO

-- Challenge 2: Statistik jumlah mahasiswa, rata-rata IPK, serta distribusi gender per departemen
SELECT
    d.Code,
    d.DepartmentName,
    COUNT(s.StudentId) AS TotalMahasiswa,
    CAST(AVG(s.GPA) AS DECIMAL(3,2)) AS RataRataIPK,
    SUM(CASE WHEN s.Gender = N'Laki-laki' THEN 1 ELSE 0 END) AS LakiLaki,
    SUM(CASE WHEN s.Gender = N'Perempuan' THEN 1 ELSE 0 END) AS Perempuan
FROM dbo.Departments d
LEFT JOIN dbo.Students s ON s.DepartmentId = d.DepartmentId
GROUP BY d.Code, d.DepartmentName
ORDER BY TotalMahasiswa DESC;
GO

-- Challenge 3: Simulasi transaksi UPDATE & verifikasi tanpa merusak data produksi
BEGIN TRANSACTION;
    UPDATE dbo.Students
    SET GPA = CASE WHEN GPA + 0.05 <= 4.00 THEN GPA + 0.05 ELSE 4.00 END
    WHERE EnrollmentYear = 2024;

    SELECT NIM, FullName, EnrollmentYear, GPA AS SimulasiGPA
    FROM dbo.Students
    WHERE EnrollmentYear = 2024
    ORDER BY GPA DESC;
ROLLBACK TRANSACTION;
GO

-- Challenge 4: Pencarian lintas tabel (JOIN) mahasiswa Teknik Informatika angkatan 2024
SELECT
    s.NIM,
    s.FullName,
    d.DepartmentName,
    d.Faculty,
    s.Email,
    s.GPA
FROM dbo.Students s
INNER JOIN dbo.Departments d ON d.DepartmentId = s.DepartmentId
WHERE d.Code = N'IF' AND s.EnrollmentYear = 2024
ORDER BY s.NIM ASC;
GO
