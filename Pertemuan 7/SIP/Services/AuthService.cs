using System.Text.RegularExpressions;
using SIP.Data;
using SIP.Models;
using SIP.Repositories;

namespace SIP.Services;

public class AuthService
{
    // Hash pembanding agar waktu proses login untuk username yang tidak ada mirip dengan yang ada.
    private static readonly string DummyHash = PasswordHasher.Hash(Guid.NewGuid().ToString());

    private readonly UserRepository _users = new();

    public async Task<User> LoginAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            throw new AppValidationException("Username dan password wajib diisi.");

        var user = await _users.GetByUsernameAsync(username.Trim());
        var valid = PasswordHasher.Verify(password, user?.PasswordHash ?? DummyHash);
        if (user is null || !valid)
            throw new AppValidationException("Username atau password salah.");
        if (!user.IsActive)
            throw new AppValidationException("Akun Anda sedang dinonaktifkan. Hubungi administrator.");

        Session.CurrentUser = user;
        return user;
    }

    /// <summary>Pendaftaran mandiri selalu membuat akun dengan peran Pengguna.</summary>
    public async Task<User> RegisterAsync(string namaLengkap, string username, string password, string konfirmasi)
    {
        var nama = ValidasiNama(namaLengkap);
        var uname = ValidasiUsername(username);
        ValidasiPasswordBaru(password, konfirmasi);
        if (await _users.UsernameExistsAsync(uname))
            throw new AppValidationException($"Username \"{uname}\" sudah digunakan.");

        var user = new User { Username = uname, NamaLengkap = nama, PasswordHash = PasswordHasher.Hash(password), Role = Roles.Pengguna };
        await Db.InTransactionAsync(async (c, tx) => { user.UserId = await _users.InsertAsync(c, tx, user); });
        return await LoginAsync(uname, password);
    }

    public async Task UbahPasswordAsync(string passwordLama, string passwordBaru, string konfirmasi)
    {
        var current = Session.RequireUser();
        var user = await _users.GetByIdAsync(current.UserId) ?? throw new UnauthorizedAccessException("Akun tidak ditemukan.");
        if (!PasswordHasher.Verify(passwordLama ?? string.Empty, user.PasswordHash))
            throw new AppValidationException("Password lama tidak sesuai.");
        ValidasiPasswordBaru(passwordBaru, konfirmasi);

        var hash = PasswordHasher.Hash(passwordBaru);
        await Db.InTransactionAsync((c, tx) => _users.UpdatePasswordAsync(c, tx, user.UserId, hash));
        current.PasswordHash = hash;
    }

    public async Task UbahNamaAsync(string namaLengkap)
    {
        var current = Session.RequireUser();
        var nama = ValidasiNama(namaLengkap);
        await Db.InTransactionAsync((c, tx) => _users.UpdateNamaAsync(c, tx, current.UserId, nama));
        current.NamaLengkap = nama;
    }

    public async Task SimpanTemaAsync(string tema)
    {
        var current = Session.RequireUser();
        await Db.InTransactionAsync((c, tx) => _users.UpdateTemaAsync(c, tx, current.UserId, tema));
        current.Tema = tema;
    }

    public void Logout() => Session.CurrentUser = null;

    internal static string ValidasiNama(string? nama)
    {
        nama = nama?.Trim() ?? string.Empty;
        if (nama.Length == 0) throw new AppValidationException("Nama lengkap wajib diisi.");
        if (nama.Length > 100) throw new AppValidationException("Nama lengkap maksimal 100 karakter.");
        return nama;
    }

    internal static string ValidasiUsername(string? username)
    {
        username = username?.Trim() ?? string.Empty;
        if (!Regex.IsMatch(username, "^[A-Za-z0-9._]{3,50}$"))
            throw new AppValidationException("Username 3–50 karakter dan hanya boleh berisi huruf, angka, titik, atau garis bawah.");
        return username;
    }

    internal static void ValidasiPasswordBaru(string? password, string? konfirmasi)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 6)
            throw new AppValidationException("Password minimal 6 karakter.");
        if (password.Length > 100)
            throw new AppValidationException("Password maksimal 100 karakter.");
        if (password != konfirmasi)
            throw new AppValidationException("Konfirmasi password tidak sama.");
    }
}
