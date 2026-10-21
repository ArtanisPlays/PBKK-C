namespace SIP.Models;

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string NamaLengkap { get; set; } = string.Empty;
    public string Role { get; set; } = Roles.Pengguna;
    public string Tema { get; set; } = Models.Tema.Terang;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public bool IsAdmin => Role == Roles.Administrator;
    public string StatusText => IsActive ? "Aktif" : "Nonaktif";
}
