# PBKK C — Pertemuan 7: SIP (Sistem Informasi Perkembangan)

SIP adalah aplikasi desktop untuk melacak perkembangan diri dari waktu ke waktu. Pengguna mendefinisikan sendiri **bidang perkembangan** (misalnya Kesehatan Fisik, Pemrograman, Bahasa Inggris), menetapkan **milestone** di setiap bidang, lalu mencatat **progres** secara berkala beserta refleksi diri. Aplikasi dibuat dengan stack yang sama seperti contoh PRD SISMA: **WPF, C#, XAML, .NET 10 LTS, SQL Server, ADO.NET (Microsoft.Data.SqlClient), dan MVVM**.

![Pratinjau dashboard SIP](Pratinjau-Aplikasi.png)

Dokumen kebutuhan produk tersedia di [PRD_SIP_Sistem_Informasi_Perkembangan.pdf](PRD_SIP_Sistem_Informasi_Perkembangan.pdf). Sumber HTML-nya, [PRD_SIP_Sistem_Informasi_Perkembangan.html](PRD_SIP_Sistem_Informasi_Perkembangan.html), dapat diedit lalu dicetak ulang ke PDF dari browser. Struktur PRD mengikuti PRD SISMA: bagian 1–18 dan Lampiran A.

## Fitur

- **Login dan daftar akun.** Akun hasil pendaftaran mandiri selalu berperan *Pengguna*. Password disimpan sebagai hash PBKDF2-SHA256.
- **Bidang perkembangan.** Pengguna mengatur nama, deskripsi, warna penanda, dan status aktif bidang. Menghapus bidang ikut menghapus milestone dan catatannya.
- **Milestone.** Tersedia dua tipe:
  - **Numerik:** nilai awal → target dengan satuan, misalnya 0 → 100 km. Target menurun juga didukung, misalnya berat badan 72 → 68 kg.
  - **Checklist:** selesai atau belum.

  Milestone juga memiliki prioritas, status (Direncanakan/Berjalan/Tercapai/Dibatalkan), tanggal mulai, dan tenggat.
- **Catatan progres.** Setiap catatan berisi tanggal, nilai, catatan, dan skor refleksi 1–5. Status berubah otomatis:
  - Catatan pertama mengubah status menjadi *Berjalan*.
  - Nilai yang mencapai target mengubah status menjadi *Tercapai*.
- **Dashboard.** Menampilkan kartu statistik, rata-rata progres per bidang, grafik catatan per minggu, streak hari mencatat, tenggat terdekat, dan aktivitas terbaru.
- **Daftar milestone.** Mendukung pencarian, filter bidang/status, 6 pilihan urutan, dan pagination. Halaman detail menampilkan grafik garis nilai terhadap target.
- **Linimasa.** Catatan progres dikelompokkan per tanggal dan dapat difilter per periode dan bidang.
- **Laporan.** Menampilkan ringkasan periode dan tabel per bidang, dan dapat diekspor ke CSV yang terbaca di Excel.
- **Pengguna (khusus Administrator).** Administrator dapat menambah akun, mengubah peran, menonaktifkan akun, dan mereset password. Administrator tidak dapat melihat data perkembangan pengguna lain.
- **Pengaturan.** Pengguna dapat mengubah nama, password, dan tema gelap/terang. Pilihan tema disimpan per akun.

## Menjalankan aplikasi

Kebutuhan:

- Windows 10/11.
- .NET SDK 10. Alternatifnya, Visual Studio 2026 dengan workload **.NET desktop development**.
- SQL Server. Pilihan paling mudah adalah **SQL Server Express LocalDB**, yang ikut terpasang bersama workload Visual Studio "Data storage and processing" atau dapat dipasang dari installer SQL Server Express.

Langkah:

1. Buka `SIP/SIP.csproj` di Visual Studio lalu tekan **F5**, atau jalankan:

   ```powershell
   cd "Pertemuan 7/SIP"
   dotnet run
   ```

2. Saat pertama kali terhubung, aplikasi akan:
   - membuat database `SIP_DB` bila belum ada,
   - menjalankan skrip skema `Database/SIP_DB.sql`,
   - mengisi data demo bila tabel `Users` masih kosong.

   Tidak perlu menjalankan skrip SQL secara manual.
3. Login dengan akun demo:

   | Username | Password | Peran | Isi |
   |---|---|---|---|
   | `demo` | `demo123` | Pengguna | 4 bidang, 10 milestone, dan riwayat catatan progres |
   | `admin` | `admin123` | Administrator | Akun kosong dengan akses halaman Pengguna |

   Akun demo hanya untuk percobaan. Ganti password di halaman Pengaturan atau nonaktifkan akun tersebut sebelum aplikasi dipakai sungguhan.

### Mengulang data demo

Tanggal pada data demo dihitung dari hari database dibuat. Agar dashboard terlihat "hidup" (streak, tenggat terdekat, aktivitas terbaru) saat demo, hapus database lalu jalankan aplikasi lagi; database akan dibuat dan diisi ulang otomatis. Tutup SIP terlebih dahulu, lalu jalankan di PowerShell:

```powershell
$c = New-Object System.Data.SqlClient.SqlConnection 'Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True'
$c.Open()
$cmd = $c.CreateCommand()
$cmd.CommandText = "IF DB_ID('SIP_DB') IS NOT NULL BEGIN ALTER DATABASE SIP_DB SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE SIP_DB; END"
$cmd.ExecuteNonQuery() | Out-Null
$c.Close()
```

Perintah ini menghapus **seluruh** data di `SIP_DB`, termasuk data yang ditambahkan sendiri.

### Connection string

Connection string dibaca dari `SIP/appsettings.json`:

```json
"ConnectionStrings": {
  "SipDb": "Server=(localdb)\\MSSQLLocalDB;Database=SIP_DB;Trusted_Connection=True;TrustServerCertificate=True"
}
```

- **LocalDB (default):** tidak perlu diubah.
- **SQL Server Express/Developer:** ganti `Server`, misalnya `Server=.\\SQLEXPRESS` atau `Server=localhost`.
- **Login SQL:** ganti `Trusted_Connection=True` dengan `User Id=...;Password=...`.
- Variabel lingkungan `SIP_CONNECTION` dapat menggantikan nilai di file tanpa mengedit `appsettings.json`.

Jika server tidak dapat dihubungi, halaman login menampilkan pesan kesalahan dan tombol **Coba hubungkan lagi**. Error teknis dicatat ke `%LOCALAPPDATA%\SIP\logs`.

## Membuat file .exe

`dotnet build` atau F5 sudah menghasilkan `SIP.exe` di `SIP/bin/Debug/net10.0-windows/`. File itu hanya peluncur kecil: agar bisa berjalan, ia membutuhkan `SIP.dll` dan DLL lain di folder yang sama, serta .NET 10 Desktop Runtime yang terpasang di komputer.

Untuk membuat satu file `.exe` yang bisa disalin dan dijalankan di komputer Windows lain, gunakan profil publish **Rilis** (`SIP/Properties/PublishProfiles/Rilis.pubxml`):

- **Visual Studio:** klik kanan project **SIP** > **Publish** > pilih profil **Rilis** > **Publish**.
- **Terminal:**

  ```powershell
  cd "Pertemuan 7/SIP"
  dotnet publish -p:PublishProfile=Rilis
  ```

Hasilnya ada di `SIP/bin/Rilis/`:

| File | Keterangan |
|---|---|
| `SIP.exe` (±60 MB) | Aplikasi lengkap: kode SIP, .NET Runtime, WPF, dan SqlClient dibungkus menjadi satu file (*self-contained single-file*, Windows x64). Tidak perlu memasang .NET. |
| `appsettings.json` | Connection string. Sengaja dibiarkan di luar exe agar bisa diedit tanpa build ulang. Simpan di folder yang sama dengan `SIP.exe`. |

Hal yang perlu diperhatikan:

- Exe tidak berisi SQL Server. Komputer tujuan tetap membutuhkan LocalDB atau SQL Server yang dapat dihubungi sesuai `appsettings.json`. Database `SIP_DB` dibuat otomatis saat pertama dijalankan.
- Folder `bin/` diabaikan oleh Git, sehingga exe tidak ikut di-commit karena ukurannya besar. Jalankan perintah publish untuk membuatnya, lalu bagikan isi `bin/Rilis/` (misalnya dalam satu file zip).
- Saat pertama dibuka, Windows SmartScreen dapat memberi peringatan karena exe tidak ditandatangani. Pilih **More info** > **Run anyway**.

## Struktur project

```text
Pertemuan 7/
  PRD_SIP_Sistem_Informasi_Perkembangan.pdf   PRD (hasil cetak)
  PRD_SIP_Sistem_Informasi_Perkembangan.html  sumber PRD
  Pratinjau-Aplikasi.png
  SIP/
    SIP.csproj               WPF, net10.0-windows, Microsoft.Data.SqlClient
    Properties/PublishProfiles/Rilis.pubxml   profil publish untuk SIP.exe mandiri
    appsettings.json         connection string
    App.xaml(.cs)            budaya id-ID, tema, penanganan error global
    Database/SIP_DB.sql      skema tabel, constraint, indeks (embedded resource)
    Models/                  entitas: User, BidangPerkembangan, Milestone, CatatanProgres, Aktivitas
    Data/                    Db (helper ADO.NET), DatabaseInitializer, DemoSeeder, AppConfig
    Repositories/            query SQL berparameter per tabel
    Services/                validasi, otorisasi, transaksi, dashboard, laporan, tema, dialog
    ViewModels/              state halaman dan ICommand (MVVM)
    Views/                   jendela, halaman, dan Dialogs/ untuk form
    Themes/                  Light.xaml, Dark.xaml (token warna), Styles.xaml (gaya bersama)
    Helpers/                 converter, rumus progres, format angka, binding PasswordBox
```

## Arsitektur

Aplikasi memakai pola **MVVM** dan lapisan data berlapis, sesuai rekomendasi arsitektur pada PRD SISMA:

```text
View (XAML) ──binding──▶ ViewModel ──▶ Service ──▶ Repository ──▶ SQL Server
                          ICommand      validasi     ADO.NET
                          Observable    otorisasi    query berparameter
                          Collection    transaksi
```

- **View** hanya berisi XAML dan binding. Code-behind dipakai untuk hal visual seperti membuka jendela setelah login.
- **ViewModel** turunan `ObservableObject` (`INotifyPropertyChanged`) dan berisi `RelayCommand`/`AsyncRelayCommand`. Halaman dipetakan ke View melalui `DataTemplate`, sehingga navigasi cukup dilakukan dengan mengganti `CurrentPage`.
- **Service** memvalidasi input, memeriksa peran (`Session.RequireAdmin()`), dan menjalankan perubahan dalam transaksi. Setiap perubahan disimpan bersama log `Aktivitas` dalam transaksi yang sama.
- **Repository** menulis SQL langsung dengan ADO.NET:
  - Semua nilai dikirim sebagai `SqlParameter`; tidak ada penggabungan string input.
  - Setiap query difilter dengan `UserId` pemilik data.
- **Grafik** digambar dengan elemen WPF biasa: bar memakai `Grid` dengan kolom proporsional, dan grafik garis memakai `Polyline`. Karena itu tidak ada dependensi library chart.

Rumus progres milestone numerik ada di `Helpers/ProgressCalculator.cs`:

```text
progres = (nilai terakhir − nilai awal) / (target − nilai awal) × 100%, dibatasi 0–100%
```

Karena pembilang dan penyebut ikut bertanda negatif, rumus yang sama berlaku untuk target menurun.

## Hasil verifikasi

- `dotnet build` berhasil dengan **0 error dan 0 warning** (.NET SDK 10.0.401).
- Aplikasi diuji end-to-end terhadap SQL Server 2022 (container Docker) menggunakan UI Automation:
  - **Database dan login:** database dibuat dan diisi otomatis pada run pertama. Login dengan password salah ditolak dengan pesan *"Username atau password salah."*
  - **Halaman:** seluruh halaman menampilkan data dari database. Untuk akun admin yang belum punya data, dashboard menampilkan empty state.
  - **Form dan aturan status:**
    - Form Catat Progres menolak catatan kosong.
    - Mencatat nilai yang mencapai target mengubah status milestone menjadi *Tercapai* secara otomatis.
    - Menambah bidang melalui dialog menampilkan notifikasi.
  - **Tema:** mode gelap berlaku pada halaman dan dialog, dan tetap tersimpan setelah login ulang.
  - **Database:** pemeriksaan langsung menunjukkan password tersimpan sebagai hash `PBKDF2$100000$…` dan setiap aksi tercatat di tabel `Aktivitas`.
- Hasil `dotnet publish -p:PublishProfile=Rilis` disalin ke folder lain lalu dijalankan. Exe berhasil membaca `appsettings.json` di sebelahnya, login, dan menampilkan dashboard serta daftar milestone dari database.
- Setelah SQL Server 2022 LocalDB dipasang, `SIP.exe` hasil publish dijalankan dengan `appsettings.json` bawaan tanpa perubahan. Aplikasi membuat `SIP_DB` di `(localdb)\MSSQLLocalDB`, mengisi data demo, login, dan menampilkan dashboard.
