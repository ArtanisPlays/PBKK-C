using SIP.Models;

namespace SIP.Helpers;

public static class ProgressCalculator
{
    /// <summary>
    /// Menghitung persentase progres milestone (0–100).
    /// Numerik: (nilai terakhir − nilai awal) / (nilai target − nilai awal), sehingga target yang turun
    /// (misalnya berat badan 75 → 68 kg) maupun naik (0 → 100 km) sama-sama didukung.
    /// Checklist: 0% sampai statusnya Tercapai.
    /// </summary>
    public static double Hitung(string tipe, string status, decimal? nilaiAwal, decimal? nilaiTarget, decimal? nilaiTerakhir)
    {
        if (status == MilestoneStatus.Tercapai) return 100;
        if (tipe != MilestoneTipe.Numerik) return 0;
        if (nilaiAwal is not { } awal || nilaiTarget is not { } target || target == awal) return 0;

        var sekarang = nilaiTerakhir ?? awal;
        var persen = (double)((sekarang - awal) / (target - awal)) * 100;
        return Math.Clamp(persen, 0, 100);
    }
}
