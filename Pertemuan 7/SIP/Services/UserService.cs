using SIP.Data;
using SIP.Models;
using SIP.Repositories;

namespace SIP.Services;

/// <summary>Manajemen akun. Setiap method memeriksa peran Administrator, bukan hanya menyembunyikan menu di UI.</summary>
public class UserService
{
    private readonly UserRepository _users = new();
    private readonly AktivitasRepository _aktivitas = new();

    public Task<List<User>> GetAllAsync()
    {
        Session.RequireAdmin();
        return _users.GetAllAsync();
    }

    public async Task SimpanAsync(User user, string? password, string? konfirmasi)
    {
        var admin = Session.RequireAdmin();
        user.NamaLengkap = AuthService.ValidasiNama(user.NamaLengkap);
        if (!Roles.All.Contains(user.Role)) throw new AppValidationException("Peran tidak valid.");

        if (user.UserId == 0)
        {
            user.Username = AuthService.ValidasiUsername(user.Username);
            AuthService.ValidasiPasswordBaru(password, konfirmasi);
            if (await _users.UsernameExistsAsync(user.Username))
                throw new AppValidationException($"Username \"{user.Username}\" sudah digunakan.");
            user.PasswordHash = PasswordHasher.Hash(password!);

            await Db.InTransactionAsync(async (c, tx) =>
            {
                user.UserId = await _users.InsertAsync(c, tx, user);
                await _aktivitas.AddAsync(c, tx, admin.UserId, "Tambah", "Pengguna", user.UserId, $"Menambahkan akun \"{user.Username}\"");
            });
            return;
        }

        if (user.UserId == admin.UserId && (!user.IsActive || user.Role != Roles.Administrator))
            throw new AppValidationException("Anda tidak dapat menonaktifkan atau menurunkan peran akun sendiri.");

        await Db.InTransactionAsync(async (c, tx) =>
        {
            if (await _users.UpdateAsync(c, tx, user) == 0) throw new AppValidationException("Akun tidak ditemukan.");
            await _aktivitas.AddAsync(c, tx, admin.UserId, "Ubah", "Pengguna", user.UserId, $"Memperbarui akun \"{user.Username}\"");
        });
    }

    public async Task ResetPasswordAsync(User user, string? password, string? konfirmasi)
    {
        var admin = Session.RequireAdmin();
        AuthService.ValidasiPasswordBaru(password, konfirmasi);
        var hash = PasswordHasher.Hash(password!);

        await Db.InTransactionAsync(async (c, tx) =>
        {
            if (await _users.UpdatePasswordAsync(c, tx, user.UserId, hash) == 0) throw new AppValidationException("Akun tidak ditemukan.");
            await _aktivitas.AddAsync(c, tx, admin.UserId, "Ubah", "Pengguna", user.UserId, $"Mengatur ulang password \"{user.Username}\"");
        });
    }
}
