using System.Text.RegularExpressions;
using SIP.Data;
using SIP.Models;
using SIP.Repositories;

namespace SIP.Services;

public class BidangService
{
    public static readonly string[] PaletWarna =
    {
        "#3B82F6", "#22C55E", "#F59E0B", "#EF4444", "#A855F7", "#14B8A6", "#EC4899", "#6366F1", "#84CC16", "#64748B",
    };

    private readonly BidangRepository _bidang = new();
    private readonly MilestoneRepository _milestone = new();
    private readonly AktivitasRepository _aktivitas = new();

    /// <summary>Daftar bidang beserta rata-rata progres milestone yang tidak dibatalkan.</summary>
    public async Task<List<BidangPerkembangan>> GetAllAsync()
    {
        var userId = Session.RequireUser().UserId;
        var daftar = await _bidang.GetAllAsync(userId);
        var milestones = await _milestone.GetAllAsync(userId);
        foreach (var b in daftar)
        {
            var relevan = milestones.Where(m => m.BidangId == b.BidangId && m.Status != MilestoneStatus.Dibatalkan).ToList();
            b.RataRataProgres = relevan.Count == 0 ? 0 : relevan.Average(m => m.Progres);
        }
        return daftar;
    }

    public async Task SimpanAsync(BidangPerkembangan b)
    {
        var userId = Session.RequireUser().UserId;
        b.Nama = b.Nama?.Trim() ?? string.Empty;
        b.Deskripsi = string.IsNullOrWhiteSpace(b.Deskripsi) ? null : b.Deskripsi.Trim();

        if (b.Nama.Length == 0) throw new AppValidationException("Nama bidang wajib diisi.");
        if (b.Nama.Length > 60) throw new AppValidationException("Nama bidang maksimal 60 karakter.");
        if (b.Deskripsi?.Length > 300) throw new AppValidationException("Deskripsi maksimal 300 karakter.");
        if (!Regex.IsMatch(b.Warna ?? string.Empty, "^#[0-9A-Fa-f]{6}$")) throw new AppValidationException("Pilih warna bidang.");
        if (await _bidang.NamaExistsAsync(userId, b.Nama, b.BidangId))
            throw new AppValidationException($"Bidang \"{b.Nama}\" sudah ada.");

        await Db.InTransactionAsync(async (c, tx) =>
        {
            if (b.BidangId == 0)
            {
                b.BidangId = await _bidang.InsertAsync(c, tx, userId, b);
                await _aktivitas.AddAsync(c, tx, userId, "Tambah", "Bidang", b.BidangId, $"Menambahkan bidang \"{b.Nama}\"");
            }
            else
            {
                if (await _bidang.UpdateAsync(c, tx, userId, b) == 0)
                    throw new UnauthorizedAccessException("Bidang tidak ditemukan atau bukan milik Anda.");
                await _aktivitas.AddAsync(c, tx, userId, "Ubah", "Bidang", b.BidangId, $"Memperbarui bidang \"{b.Nama}\"");
            }
        });
    }

    public async Task HapusAsync(BidangPerkembangan b)
    {
        var userId = Session.RequireUser().UserId;
        await Db.InTransactionAsync(async (c, tx) =>
        {
            if (await _bidang.DeleteAsync(c, tx, userId, b.BidangId) == 0)
                throw new UnauthorizedAccessException("Bidang tidak ditemukan atau bukan milik Anda.");
            await _aktivitas.AddAsync(c, tx, userId, "Hapus", "Bidang", b.BidangId, $"Menghapus bidang \"{b.Nama}\"");
        });
    }
}
