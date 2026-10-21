using SIP.Data;
using SIP.Helpers;
using SIP.Models;
using SIP.Repositories;

namespace SIP.Services;

public class ProgresService
{
    private readonly ProgresRepository _progres = new();
    private readonly MilestoneRepository _milestone = new();
    private readonly MilestoneService _milestoneService = new();
    private readonly AktivitasRepository _aktivitas = new();

    public Task<List<CatatanProgres>> GetByMilestoneAsync(int milestoneId)
        => _progres.GetByMilestoneAsync(Session.RequireUser().UserId, milestoneId);

    public Task<List<CatatanProgres>> GetTimelineAsync(DateTime? dari, DateTime? sampai, int? bidangId)
        => _progres.GetTimelineAsync(Session.RequireUser().UserId, dari, sampai, bidangId);

    /// <summary>
    /// Menyimpan catatan progres lalu memperbarui status milestone dalam satu transaksi:
    /// Direncanakan → Berjalan saat catatan pertama masuk, dan → Tercapai saat nilai target terlampaui.
    /// Mengembalikan true bila milestone baru saja tercapai.
    /// </summary>
    public async Task<bool> SimpanAsync(CatatanProgres p)
    {
        var userId = Session.RequireUser().UserId;
        var m = await _milestoneService.GetAsync(p.MilestoneId);

        p.Catatan = p.Catatan?.Trim() ?? string.Empty;
        if (p.Catatan.Length == 0) throw new AppValidationException("Catatan wajib diisi. Tuliskan apa yang dilakukan atau dipelajari.");
        if (p.Catatan.Length > 500) throw new AppValidationException("Catatan maksimal 500 karakter.");
        if (p.Tanggal.Date > DateTime.Today) throw new AppValidationException("Tanggal catatan tidak boleh di masa depan.");
        if (p.Tanggal.Date < m.TanggalMulai.Date)
            throw new AppValidationException($"Tanggal catatan tidak boleh sebelum tanggal mulai milestone ({m.TanggalMulai:dd MMM yyyy}).");
        if (p.Refleksi is < 1 or > 5) throw new AppValidationException("Skor refleksi harus 1 sampai 5.");
        if (m.IsNumerik && p.Nilai is null) throw new AppValidationException($"Isi nilai yang tercatat saat ini ({m.Satuan ?? "angka"}).");
        if (!m.IsNumerik) p.Nilai = null;

        if (p.ProgresId != 0 && await _progres.GetByIdAsync(userId, p.ProgresId) is null)
            throw new UnauthorizedAccessException("Catatan tidak ditemukan atau bukan milik Anda.");

        return await Db.InTransactionAsync(async (c, tx) =>
        {
            if (p.ProgresId == 0)
            {
                p.ProgresId = await _progres.InsertAsync(c, tx, p);
                await _aktivitas.AddAsync(c, tx, userId, "Tambah", "Catatan", p.ProgresId, $"Mencatat progres \"{m.Judul}\"");
            }
            else
            {
                await _progres.UpdateAsync(c, tx, p);
                await _aktivitas.AddAsync(c, tx, userId, "Ubah", "Catatan", p.ProgresId, $"Memperbarui catatan progres \"{m.Judul}\"");
            }

            if (!m.IsAktif) return false;

            var nilaiTerakhir = await _progres.GetNilaiTerakhirAsync(c, tx, m.MilestoneId);
            if (m.IsNumerik && ProgressCalculator.Hitung(m.Tipe, m.Status, m.NilaiAwal, m.NilaiTarget, nilaiTerakhir) >= 100)
            {
                await _milestone.UpdateStatusAsync(c, tx, m.MilestoneId, MilestoneStatus.Tercapai, p.Tanggal.Date);
                await _aktivitas.AddAsync(c, tx, userId, "Tercapai", "Milestone", m.MilestoneId, $"Milestone tercapai: \"{m.Judul}\"");
                return true;
            }

            if (m.Status == MilestoneStatus.Direncanakan)
                await _milestone.UpdateStatusAsync(c, tx, m.MilestoneId, MilestoneStatus.Berjalan, null);
            return false;
        });
    }

    public async Task HapusAsync(CatatanProgres p)
    {
        var userId = Session.RequireUser().UserId;
        if (await _progres.GetByIdAsync(userId, p.ProgresId) is not { } data)
            throw new UnauthorizedAccessException("Catatan tidak ditemukan atau bukan milik Anda.");

        await Db.InTransactionAsync(async (c, tx) =>
        {
            await _progres.DeleteAsync(c, tx, data.ProgresId, data.MilestoneId);
            await _aktivitas.AddAsync(c, tx, userId, "Hapus", "Catatan", data.ProgresId, $"Menghapus catatan progres \"{data.MilestoneJudul}\"");
        });
    }
}
