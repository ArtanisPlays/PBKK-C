namespace SIP.Models;

public static class Roles
{
    public const string Administrator = "Administrator";
    public const string Pengguna = "Pengguna";

    public static readonly string[] All = { Administrator, Pengguna };
}

public static class Tema
{
    public const string Terang = "Terang";
    public const string Gelap = "Gelap";
}

public static class MilestoneTipe
{
    /// <summary>Target selesai/belum selesai, misalnya "Ikut seminar nasional".</summary>
    public const string Checklist = "Checklist";

    /// <summary>Target terukur dengan nilai awal dan nilai target, misalnya "Lari 100 km".</summary>
    public const string Numerik = "Numerik";

    public static readonly string[] All = { Numerik, Checklist };
}

public static class MilestoneStatus
{
    public const string Direncanakan = "Direncanakan";
    public const string Berjalan = "Berjalan";
    public const string Tercapai = "Tercapai";
    public const string Dibatalkan = "Dibatalkan";

    public static readonly string[] All = { Direncanakan, Berjalan, Tercapai, Dibatalkan };

    public static bool IsAktif(string status) => status is Direncanakan or Berjalan;
}

public static class Prioritas
{
    public const string Rendah = "Rendah";
    public const string Sedang = "Sedang";
    public const string Tinggi = "Tinggi";

    public static readonly string[] All = { Tinggi, Sedang, Rendah };
}
