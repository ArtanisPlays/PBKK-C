using Microsoft.Data.SqlClient;
using SIP.Data;
using SIP.Models;

namespace SIP.Repositories;

public class AktivitasRepository
{
    public Task<List<Aktivitas>> GetTerbaruAsync(int userId, int jumlah)
        => Db.QueryAsync(@"
            SELECT TOP (@top) AktivitasId, UserId, JenisAksi, Entitas, EntitasId, Keterangan, Waktu
            FROM dbo.Aktivitas WHERE UserId = @u ORDER BY Waktu DESC, AktivitasId DESC",
            r => new Aktivitas
            {
                AktivitasId = r.Get<int>("AktivitasId"),
                UserId = r.Get<int>("UserId"),
                JenisAksi = r.Get<string>("JenisAksi")!,
                Entitas = r.Get<string>("Entitas")!,
                EntitasId = r.Get<int?>("EntitasId"),
                Keterangan = r.Get<string>("Keterangan")!,
                Waktu = r.Get<DateTime>("Waktu"),
            },
            ("@top", jumlah), ("@u", userId));

    public Task<int> AddAsync(SqlConnection c, SqlTransaction tx, int userId, string jenisAksi, string entitas, int? entitasId, string keterangan)
        => Db.ExecuteAsync(c, tx,
            "INSERT INTO dbo.Aktivitas (UserId, JenisAksi, Entitas, EntitasId, Keterangan, Waktu) VALUES (@u, @jenis, @entitas, @id, @ket, @waktu)",
            ("@u", userId), ("@jenis", jenisAksi), ("@entitas", entitas), ("@id", entitasId),
            ("@ket", keterangan.Length > 200 ? keterangan[..197] + "..." : keterangan), ("@waktu", DateTime.Now));
}
