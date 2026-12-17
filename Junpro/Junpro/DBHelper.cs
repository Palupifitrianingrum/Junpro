using System.Data;
using Npgsql;

namespace Junpro;

public static class DbHelper
{

    private const string ConnStr =
        "Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=informatika;
    public static DataTable GetProyek()
        => Query("SELECT id_proyek, nama_proyek FROM proyek ORDER BY id_proyek");

    public static DataTable GetDaftarDeveloper()
        => Query("SELECT * FROM fn_daftar_developer()");

    public static DataTable GetDeveloperLain(int idProyek, int excludeId)
        => Query("SELECT * FROM fn_developer_per_proyek(@p, @x)",
            new NpgsqlParameter("p", idProyek),
            new NpgsqlParameter("x", excludeId));


    public static decimal GetBudget(int idProyek)
    {
        DataTable dt = Query("SELECT fn_budget_proyek(@p) AS budget",
            new NpgsqlParameter("p", idProyek));
        if (dt.Rows.Count == 0 || dt.Rows[0]["budget"] == DBNull.Value) return 0;
        return Convert.ToDecimal(dt.Rows[0]["budget"]);
    }

    public static void Insert(Developer d)
    {
        Exec(@"INSERT INTO developer (id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug)
               VALUES (@p, @n, @s, @f, @b)",
            new NpgsqlParameter("p", d.IdProyek),
            new NpgsqlParameter("n", d.NamaDev),
            new NpgsqlParameter("s", d.StatusKontrak),
            new NpgsqlParameter("f", d.FiturSelesai),
            new NpgsqlParameter("b", d.JumlahBug));
    }
    public static void Update(Developer d)
    {
        Exec(@"UPDATE developer
               SET id_proyek=@p, nama_dev=@n, status_kontrak=@s, fitur_selesai=@f, jumlah_bug=@b
               WHERE id_dev=@id",
            new NpgsqlParameter("p", d.IdProyek),
            new NpgsqlParameter("n", d.NamaDev),
            new NpgsqlParameter("s", d.StatusKontrak),
            new NpgsqlParameter("f", d.FiturSelesai),
            new NpgsqlParameter("b", d.JumlahBug),
            new NpgsqlParameter("id", d.IdDev));
    }

    public static void Delete(int idDev)
        => Exec("DELETE FROM developer WHERE id_dev=@id", new NpgsqlParameter("id", idDev));

    private static DataTable Query(string sql, params NpgsqlParameter[] ps)
    {
        using var conn = new NpgsqlConnection(ConnStr);
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddRange(ps);
        using var da = new NpgsqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    private static void Exec(string sql, params NpgsqlParameter[] ps)
    {
        using var conn = new NpgsqlConnection(ConnStr);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddRange(ps);
        cmd.ExecuteNonQuery();
    }
}
