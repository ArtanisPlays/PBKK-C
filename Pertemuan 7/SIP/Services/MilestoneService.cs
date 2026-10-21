using SIP.Data;
using SIP.Models;
using SIP.Repositories;

namespace SIP.Services;

public class MilestoneService
{
    private readonly MilestoneRepository _milestone = new();
    private readonly BidangRepository _bidang = new();
    private readonly AktivitasRepository _aktivitas = new();

    public Task<List<Milestone>> GetAllAsync(string? keyword = null, int? bidangId = null, string? status = null)
        => _milestone.GetAllAsync(Session.RequireUser().UserId, keyword, bidangId, status);

    public async Task<Milestone> GetAsync(int milestoneId)
        => await _milestone.GetByIdAsync(Session.RequireUser().UserId, milestoneId)
           ?? throw new UnauthorizedAccessException("Milestone tidak ditemukan atau bukan milik Anda.");

    public async Task SimpanAsync(Milestone m)
    {
        var userId = Session.RequireUser().UserId;
        await ValidasiAsync(userId, m);

        await Db.InTransactionAsync(async (c, tx) =>
        {
            if (m.MilestoneId == 0)
            {
                m.MilestoneId = await _milestone.InsertAsync(c, tx, m);
                await _aktivitas.AddAsync(c, tx, userId, "Tambah", "Milestone", m.MilestoneId, $"Menambahkan milestone \"{m.Judul}\"");
            }
            else
            {
                if (await _milestone.UpdateAsync(c, tx, userId, m) == 0)
                    throw new UnauthorizedAccessException("Milestone tidak ditemukan atau bukan milik Anda.");
                await _aktivitas.AddAsync(c, tx, userId, "Ubah", "Milestone", m.MilestoneId, $"Memperbarui milestone \"{m.Judul}\"");
            }
        });
    }

    public async Task TandaiTercapaiAsync(Milestone m)
    {
        var userId = Session.RequireUser().UserId;
        var data = await GetAsync(m.MilestoneId);
        if (data.Status == MilestoneStatus.Tercapai) throw new AppValidationException("Milestone ini sudah tercapai.");

        await Db.InTransactionAsync(async (c, tx) =>
        {
            await _milestone.UpdateStatusAsync(c, tx, data.MilestoneId, MilestoneStatus.Tercapai, DateTime.Today);
            await _aktivitas.AddAsync(c, tx, userId, "Tercapai", "Milestone", data.MilestoneId, $"Milestone tercapai: \"{data.Judul}\"");
        });
    }

    public async Task HapusAsync(Milestone m)
    {
        var userId = Session.RequireUser().UserId;
        await Db.InTransactionAsync(async (c, tx) =>
        {
            if (await _milestone.DeleteAsync(c, tx, userId, m.MilestoneId) == 0)
                throw new UnauthorizedAccessException("Milestone tidak ditemukan atau bukan milik Anda.");
            await _aktivitas.AddAsync(c, tx, userId, "Hapus", "Milestone", m.MilestoneId, $"Menghapus milestone \"{m.Judul}\"");
        });
    }

    private async Task ValidasiAsync(int userId, Milestone m)
    {
        m.Judul = m.Judul?.Trim() ?? string.Empty;
        m.Deskripsi = string.IsNullOrWhiteSpace(m.Deskripsi) ? null : m.Deskripsi.Trim();
        m.Satuan = string.IsNullOrWhiteSpace(m.Satuan) ? null : m.Satuan.Trim();

        if (m.Judul.Length == 0) throw new AppValidationException("Judul milestone wajib diisi.");
        if (m.Judul.Length > 120) throw new AppValidationException("Judul maksimal 120 karakter.");
        if (m.Deskripsi?.Length > 500) throw new AppValidationException("Deskripsi maksimal 500 karakter.");
        if (await _bidang.GetByIdAsync(userId, m.BidangId) is null) throw new AppValidationException("Pilih bidang perkembangan.");
        if (!MilestoneTipe.All.Contains(m.Tipe)) throw new AppValidationException("Tipe milestone tidak valid.");
        if (!Prioritas.All.Contains(m.Prioritas)) throw new AppValidationException("Prioritas tidak valid.");
        if (!MilestoneStatus.All.Contains(m.Status)) throw new AppValidationException("Status tidak valid.");

        if (m.Tipe == MilestoneTipe.Numerik)
        {
            if (m.NilaiAwal is null || m.NilaiTarget is null)
                throw new AppValidationException("Milestone numerik wajib memiliki nilai awal dan nilai target.");
            if (m.NilaiAwal == m.NilaiTarget)
                throw new AppValidationException("Nilai target harus berbeda dari nilai awal.");
            if (m.Satuan?.Length > 20) throw new AppValidationException("Satuan maksimal 20 karakter.");
        }
        else
        {
            m.NilaiAwal = null;
            m.NilaiTarget = null;
            m.Satuan = null;
        }

        if (m.TenggatWaktu is { } tenggat && tenggat.Date < m.TanggalMulai.Date)
            throw new AppValidationException("Tenggat waktu tidak boleh sebelum tanggal mulai.");

        if (m.Status == MilestoneStatus.Tercapai)
            m.TanggalTercapai ??= DateTime.Today;
        else
            m.TanggalTercapai = null;
    }
}
