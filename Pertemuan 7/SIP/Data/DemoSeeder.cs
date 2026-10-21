using Microsoft.Data.SqlClient;
using SIP.Models;
using SIP.Services;

namespace SIP.Data;

/// <summary>
/// Mengisi data awal saat database masih kosong: satu akun administrator dan satu akun demo
/// yang sudah memiliki riwayat perkembangan beberapa minggu agar dashboard dapat langsung dicoba.
/// Tanggal dibuat relatif terhadap hari ini.
/// </summary>
public static class DemoSeeder
{
    public const string AdminUsername = "admin";
    public const string AdminPassword = "admin123";
    public const string DemoUsername = "demo";
    public const string DemoPassword = "demo123";

    private record LogSeed(int Hari, decimal? Nilai, string Catatan, int? Refleksi);

    public static Task SeedAsync() => Db.InTransactionAsync(async (c, tx) =>
    {
        var today = DateTime.Today;
        await InsertUserAsync(c, tx, AdminUsername, AdminPassword, "Administrator SIP", Roles.Administrator, today.AddDays(-80));
        var demo = await InsertUserAsync(c, tx, DemoUsername, DemoPassword, "Rina Pratama", Roles.Pengguna, today.AddDays(-75));

        var kesehatan = await InsertBidangAsync(c, tx, demo, "Kesehatan Fisik", "Kebugaran, pola makan, dan olahraga rutin.", "#22C55E", today.AddDays(-72));
        var pemrograman = await InsertBidangAsync(c, tx, demo, "Pemrograman", "Menguasai C#, .NET, dan pengembangan aplikasi desktop.", "#3B82F6", today.AddDays(-72));
        var inggris = await InsertBidangAsync(c, tx, demo, "Bahasa Inggris", "Kemampuan membaca, berbicara, dan skor TOEFL.", "#F59E0B", today.AddDays(-71));
        var keuangan = await InsertBidangAsync(c, tx, demo, "Keuangan Pribadi", "Menabung dan mengelola pengeluaran bulanan.", "#A855F7", today.AddDays(-65));

        var m = new Milestone { BidangId = kesehatan, Judul = "Lari total 100 km", Deskripsi = "Akumulasi jarak lari sejak awal program.", Tipe = MilestoneTipe.Numerik, NilaiAwal = 0, NilaiTarget = 100, Satuan = "km", Prioritas = Prioritas.Tinggi, Status = MilestoneStatus.Berjalan, TanggalMulai = today.AddDays(-63), TenggatWaktu = today.AddDays(40) };
        await InsertMilestoneAsync(c, tx, demo, m,
            new LogSeed(-60, 8, "Lari pagi pertama setelah lama vakum, napas masih berat.", 3),
            new LogSeed(-53, 15, "Sudah bisa lari 5 km tanpa berhenti.", 4),
            new LogSeed(-46, 24, "Ikut fun run kampus.", 5),
            new LogSeed(-39, 31, "Minggu sibuk, hanya dua kali lari.", 3),
            new LogSeed(-32, 40, "Mencoba interval run.", 4),
            new LogSeed(-25, 47, "Kaki sedikit cedera, istirahat dulu.", 2),
            new LogSeed(-18, 55, "Kembali rutin tiga kali seminggu.", 4),
            new LogSeed(-10, 58, "Lari santai sore.", 3),
            new LogSeed(-1, 62, "Pace membaik ke 6:10/km.", 5));

        m = new Milestone { BidangId = kesehatan, Judul = "Berat badan 68 kg", Deskripsi = "Turun bertahap dengan pola makan teratur.", Tipe = MilestoneTipe.Numerik, NilaiAwal = 75, NilaiTarget = 68, Satuan = "kg", Prioritas = Prioritas.Sedang, Status = MilestoneStatus.Berjalan, TanggalMulai = today.AddDays(-63), TenggatWaktu = today.AddDays(60) };
        await InsertMilestoneAsync(c, tx, demo, m,
            new LogSeed(-63, 75, "Timbang awal.", 3),
            new LogSeed(-49, 74.2m, "Mulai mengurangi gorengan.", 4),
            new LogSeed(-35, 73.5m, "Minum air putih lebih banyak.", 3),
            new LogSeed(-21, 72.4m, "Konsisten makan malam lebih awal.", 4),
            new LogSeed(-7, 71.8m, "Turun lagi, tetap semangat.", 4),
            new LogSeed(-3, 71.5m, "Timbang pagi.", 4));

        m = new Milestone { BidangId = kesehatan, Judul = "Tidur sebelum 23.00 selama 2 minggu", Tipe = MilestoneTipe.Checklist, Prioritas = Prioritas.Sedang, Status = MilestoneStatus.Berjalan, TanggalMulai = today.AddDays(-20), TenggatWaktu = today.AddDays(-2) };
        await InsertMilestoneAsync(c, tx, demo, m,
            new LogSeed(-12, null, "Baru 5 hari berhasil, sering begadang karena tugas.", 2));

        m = new Milestone { BidangId = pemrograman, Judul = "Aplikasi WPF dengan pola MVVM", Deskripsi = "Membangun aplikasi desktop lengkap dengan View, ViewModel, dan Repository.", Tipe = MilestoneTipe.Checklist, Prioritas = Prioritas.Tinggi, Status = MilestoneStatus.Tercapai, TanggalMulai = today.AddDays(-56), TenggatWaktu = today.AddDays(-14), TanggalTercapai = today.AddDays(-16) };
        await InsertMilestoneAsync(c, tx, demo, m,
            new LogSeed(-50, null, "Belajar data binding dan INotifyPropertyChanged.", 4),
            new LogSeed(-35, null, "Membuat ViewModel pertama dan ICommand.", 4),
            new LogSeed(-16, null, "Aplikasi selesai dan dipresentasikan di kelas.", 5));

        m = new Milestone { BidangId = pemrograman, Judul = "Selesaikan 50 soal algoritma", Deskripsi = "Latihan soal di platform competitive programming.", Tipe = MilestoneTipe.Numerik, NilaiAwal = 0, NilaiTarget = 50, Satuan = "soal", Prioritas = Prioritas.Sedang, Status = MilestoneStatus.Berjalan, TanggalMulai = today.AddDays(-49), TenggatWaktu = today.AddDays(30) };
        await InsertMilestoneAsync(c, tx, demo, m,
            new LogSeed(-45, 5, "Pemanasan dengan soal array.", 3),
            new LogSeed(-38, 12, "Belajar two pointers.", 4),
            new LogSeed(-31, 18, "Soal rekursi masih sulit.", 2),
            new LogSeed(-24, 25, "Setengah jalan!", 4),
            new LogSeed(-17, 31, "Latihan binary search.", 3),
            new LogSeed(-9, 38, "Mulai paham dynamic programming.", 4),
            new LogSeed(-2, 41, "Tiga soal graf hari ini.", 4));

        m = new Milestone { BidangId = pemrograman, Judul = "Pelajari Entity Framework Core", Tipe = MilestoneTipe.Checklist, Prioritas = Prioritas.Rendah, Status = MilestoneStatus.Direncanakan, TanggalMulai = today, TenggatWaktu = today.AddDays(45) };
        await InsertMilestoneAsync(c, tx, demo, m);

        m = new Milestone { BidangId = inggris, Judul = "Skor TOEFL ITP 550", Tipe = MilestoneTipe.Numerik, NilaiAwal = 480, NilaiTarget = 550, Satuan = "poin", Prioritas = Prioritas.Tinggi, Status = MilestoneStatus.Berjalan, TanggalMulai = today.AddDays(-70), TenggatWaktu = today.AddDays(25) };
        await InsertMilestoneAsync(c, tx, demo, m,
            new LogSeed(-70, 480, "Tes diagnostik awal.", 2),
            new LogSeed(-42, 497, "Latihan structure setiap malam.", 3),
            new LogSeed(-14, 523, "Simulasi tes kedua, listening naik.", 4));

        m = new Milestone { BidangId = inggris, Judul = "Baca 6 buku berbahasa Inggris", Tipe = MilestoneTipe.Numerik, NilaiAwal = 0, NilaiTarget = 6, Satuan = "buku", Prioritas = Prioritas.Sedang, Status = MilestoneStatus.Berjalan, TanggalMulai = today.AddDays(-60), TenggatWaktu = today.AddDays(6) };
        await InsertMilestoneAsync(c, tx, demo, m,
            new LogSeed(-40, 1, "Selesai buku pertama, banyak kosakata baru.", 5),
            new LogSeed(-20, 2, "Buku kedua lebih sulit tapi seru.", 4),
            new LogSeed(0, 3, "Selesai buku ketiga, tinggal tiga lagi.", 4));

        m = new Milestone { BidangId = keuangan, Judul = "Dana darurat Rp5.000.000", Tipe = MilestoneTipe.Numerik, NilaiAwal = 0, NilaiTarget = 5_000_000, Satuan = "Rp", Prioritas = Prioritas.Tinggi, Status = MilestoneStatus.Berjalan, TanggalMulai = today.AddDays(-61), TenggatWaktu = today.AddDays(100) };
        await InsertMilestoneAsync(c, tx, demo, m,
            new LogSeed(-58, 750_000, "Menyisihkan 15% uang saku.", 4),
            new LogSeed(-30, 1_500_000, "Mengurangi belanja online.", 4),
            new LogSeed(-29, 2_100_000, "Honor asisten praktikum masuk.", 5),
            new LogSeed(-4, 3_000_000, "Konsisten menabung di awal bulan.", 4));

        m = new Milestone { BidangId = keuangan, Judul = "Catat pengeluaran 30 hari berturut-turut", Tipe = MilestoneTipe.Checklist, Prioritas = Prioritas.Sedang, Status = MilestoneStatus.Tercapai, TanggalMulai = today.AddDays(-45), TanggalTercapai = today.AddDays(-15) };
        await InsertMilestoneAsync(c, tx, demo, m,
            new LogSeed(-15, null, "Berhasil 30 hari! Ternyata jajan kopi paling boros.", 5));
    });

    private static async Task<int> InsertUserAsync(SqlConnection c, SqlTransaction tx, string username, string password, string nama, string role, DateTime createdAt)
        => await Db.InsertAsync(c, tx,
            "INSERT INTO dbo.Users (Username, PasswordHash, NamaLengkap, Role, CreatedAt) OUTPUT INSERTED.UserId VALUES (@username, @hash, @nama, @role, @createdAt)",
            ("@username", username), ("@hash", PasswordHasher.Hash(password)), ("@nama", nama), ("@role", role), ("@createdAt", createdAt));

    private static async Task<int> InsertBidangAsync(SqlConnection c, SqlTransaction tx, int userId, string nama, string deskripsi, string warna, DateTime createdAt)
    {
        var id = await Db.InsertAsync(c, tx,
            "INSERT INTO dbo.BidangPerkembangan (UserId, Nama, Deskripsi, Warna, CreatedAt) OUTPUT INSERTED.BidangId VALUES (@u, @nama, @deskripsi, @warna, @createdAt)",
            ("@u", userId), ("@nama", nama), ("@deskripsi", deskripsi), ("@warna", warna), ("@createdAt", createdAt));
        await AddAktivitasAsync(c, tx, userId, "Tambah", "Bidang", id, $"Menambahkan bidang \"{nama}\"", createdAt.AddHours(9));
        return id;
    }

    private static async Task InsertMilestoneAsync(SqlConnection c, SqlTransaction tx, int userId, Milestone m, params LogSeed[] logs)
    {
        var today = DateTime.Today;
        var id = await Db.InsertAsync(c, tx,
            @"INSERT INTO dbo.Milestone (BidangId, Judul, Deskripsi, Tipe, NilaiAwal, NilaiTarget, Satuan, Prioritas, Status, TanggalMulai, TenggatWaktu, TanggalTercapai, CreatedAt)
              OUTPUT INSERTED.MilestoneId
              VALUES (@bidang, @judul, @deskripsi, @tipe, @awal, @target, @satuan, @prioritas, @status, @mulai, @tenggat, @tercapai, @createdAt)",
            ("@bidang", m.BidangId), ("@judul", m.Judul), ("@deskripsi", m.Deskripsi), ("@tipe", m.Tipe),
            ("@awal", m.NilaiAwal), ("@target", m.NilaiTarget), ("@satuan", m.Satuan), ("@prioritas", m.Prioritas),
            ("@status", m.Status), ("@mulai", m.TanggalMulai), ("@tenggat", m.TenggatWaktu), ("@tercapai", m.TanggalTercapai),
            ("@createdAt", m.TanggalMulai.AddHours(8)));
        await AddAktivitasAsync(c, tx, userId, "Tambah", "Milestone", id, $"Menambahkan milestone \"{m.Judul}\"", m.TanggalMulai.AddHours(8));

        foreach (var log in logs)
        {
            var tanggal = today.AddDays(log.Hari);
            var waktu = log.Hari == 0 ? DateTime.Now.AddMinutes(-45) : tanggal.AddHours(19);
            var progresId = await Db.InsertAsync(c, tx,
                "INSERT INTO dbo.CatatanProgres (MilestoneId, Tanggal, Nilai, Catatan, Refleksi, CreatedAt) OUTPUT INSERTED.ProgresId VALUES (@m, @tanggal, @nilai, @catatan, @refleksi, @createdAt)",
                ("@m", id), ("@tanggal", tanggal), ("@nilai", log.Nilai), ("@catatan", log.Catatan), ("@refleksi", log.Refleksi), ("@createdAt", waktu));
            await AddAktivitasAsync(c, tx, userId, "Tambah", "Catatan", progresId, $"Mencatat progres \"{m.Judul}\"", waktu);
        }

        if (m.TanggalTercapai is { } tercapai)
            await AddAktivitasAsync(c, tx, userId, "Tercapai", "Milestone", id, $"Milestone tercapai: \"{m.Judul}\"", tercapai.AddHours(20));
    }

    private static Task<int> AddAktivitasAsync(SqlConnection c, SqlTransaction tx, int userId, string jenis, string entitas, int entitasId, string keterangan, DateTime waktu)
        => Db.ExecuteAsync(c, tx,
            "INSERT INTO dbo.Aktivitas (UserId, JenisAksi, Entitas, EntitasId, Keterangan, Waktu) VALUES (@u, @jenis, @entitas, @id, @ket, @waktu)",
            ("@u", userId), ("@jenis", jenis), ("@entitas", entitas), ("@id", entitasId), ("@ket", keterangan),
            ("@waktu", waktu > DateTime.Now ? DateTime.Now.AddMinutes(-90) : waktu));
}
