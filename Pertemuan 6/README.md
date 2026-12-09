# PBKK C — Pertemuan 6: Hands-On Lab Student Registration App (Part 1 & Part 2)

Implementasi Hands-On Lab integrasi **SQL Server** dan **WPF + C# (ADO.NET)** untuk sistem registrasi mahasiswa.

![Pratinjau Student Registration App ADO.NET](Pratinjau-Aplikasi.png)

## Cakupan Hands-On Lab

### Part 1 — Database SQL Server (`Database/`)
- `01_CreateDatabase.sql` — Membuat database `StudentRegistrationDB`, tabel `dbo.Departments`, tabel `dbo.Students` (dengan Foreign Key & constraint `CHECK` IPK 0–4), view `dbo.vw_StudentDirectory`, dan stored procedure `dbo.sp_RegisterStudent`.
- `02_SeedData.sql` — Mengisi 4 departemen dan 8 data awal mahasiswa.
- `03_Challenges.sql` — Penyelesaian **Challenge 1–4** (filter & sorting IPK, agregasi `GROUP BY` per departemen, simulasi transaksi `UPDATE`/`ROLLBACK`, serta `JOIN` lintas tabel).

### Part 2 — Aplikasi Desktop WPF + C# + ADO.NET
- Terhubung ke `StudentRegistrationDB` menggunakan `Microsoft.Data.SqlClient`.
- Operasi **Create** melalui Stored Procedure `dbo.sp_RegisterStudent`, **Read** melalui view `dbo.vw_StudentDirectory`, serta **Update** & **Delete** dengan parameterized query.
- Filter per departemen, pencarian langsung, serta tab interaktif **Part 1: SQL Server Challenges (1–4)** yang mengeksekusi langsung query SQL challenge di dalam aplikasi.

## Cara Menjalankan

```powershell
cd "Pertemuan 6"
dotnet run
```

Aplikasi otomatis menyiapkan database, view, stored procedure, dan data awal pada `(localdb)\MSSQLLocalDB`.
