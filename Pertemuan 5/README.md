# PBKK C — Pertemuan 5: Student Management System (WPF + SQL Server)

Aplikasi desktop WPF untuk mengelola data mahasiswa yang terhubung langsung ke SQL Server LocalDB (`StudentManagerDB`) menggunakan ADO.NET (`Microsoft.Data.SqlClient`).

![Pratinjau Student Management System](Pratinjau-Aplikasi.png)

## Fitur Utama

- **Input Mahasiswa:** NIM, Nama Lengkap, Jurusan, Gender, dan Email dengan validasi input (NIM numerik & unik, format email valid).
- **Kartu Statistik Real-time:** Menampilkan jumlah Total Mahasiswa, Teknik Informatika, Sistem Informasi, Laki-laki, dan Perempuan secara otomatis.
- **Pencarian Langsung:** Memfilter data mahasiswa berdasarkan NIM, Nama, Jurusan, atau Email.
- **DataGrid dengan Aksi Langsung:** Tombol **Edit** dan **Hapus** di setiap baris serta tombol **Reset** dan **Muat Ulang**.
- **Inisialisasi Database Otomatis:** Membuat database `StudentManagerDB`, tabel `dbo.Students`, dan data awal otomatis saat pertama dijalankan.

## Struktur Folder

- `PBKKC.Pertemuan5.sln` & `PBKKC.Pertemuan5.csproj` — Project WPF `.NET 10` (`net10.0-windows`).
- `Models/Student.cs` — Model entitas mahasiswa.
- `Data/StudentDatabase.cs` — Lapisan akses SQL Server via ADO.NET dengan parameterized query.
- `Database/StudentManagerDB.sql` — Skrip SQL referensi skema dan data awal.
- `MainWindow.xaml` & `MainWindow.xaml.cs` — Antarmuka utama dan penanganan event.
- `Penjelasan-Blogger.html` — Draf penjelasan untuk Blogger.

## Cara Menjalankan

```powershell
cd "Pertemuan 5"
dotnet run
```

Untuk build saja:

```powershell
dotnet build "Pertemuan 5/PBKKC.Pertemuan5.sln"
```
