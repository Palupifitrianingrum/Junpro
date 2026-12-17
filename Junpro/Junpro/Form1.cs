using Npgsql;
using Npgsql.PostgresTypes;
using System;
using System.Linq;
using System.Data;
using System.Windows.Forms;

namespace Junpro
{
    public partial class Form1 : Form
    {
        string connstring = "Host = localhost; Port = 5432; username = postgres; Password = informatika; Database = Databases(17)";
        NpgsqlConnection conn = new NpgsqlConnection(connString);
        public Form1()
        {
            InitializeComponent();
        }

        private void lblProyek_Click(object sender, EventArgs e)
        {

        }

        private void lblBug_Click(object sender, EventArgs e)
        {

        }

        private void labelTitle_Click(object sender, EventArgs e)
        {

        }

        private void cbProyek_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbDev_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                //using NpgsqlConnection(NpgsqlConnection conn = new Npgsql){
                conn.Open();
                string sql = "INSERT INTO developer (nama_dev, id_proyek, status_kontrak, fitur_selesai, jumlah_bug)" + "VALUES (@nama, @id, @status, @fitur, @bug)";
                using (NpgsqlCommand cmd = new NgsqlCommand(sql, coon))
                {
                    cmd.Parameters.AddWithValue("@nama", tbDev.Text);
                    cmd.Parameters.AddWithValue("@id", cbProyek_SelectedIndexChanged);
                    cmd.Parameters.AddWithValue("@status", cbStatus_SelectedIndexChanged);
                    cmd.Parameters.AddWithValue("@fitur", tbFitur.Text);
                    cmd.Parameters.AddWithValue("@bug", tbFitur.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Data Berhasil Ditambahkan!");
            }
            catch (FormatException)
            {
                MessageBox.Show("Gagal Ditambahkan!" + Exception.Message);
            }
            finally
            {
                LoadData;
            }
        }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                //using NpgsqlConnection(NpgsqlConnection conn = new Npgsql){
                conn.Open();
                string sql = "UPDATE developer SET nama_dev = @nama, id_proyek =  @id, status_kontrak = @status, fitur_selesai = @fitur, jumlah_bug = @bug;";
                using (NpgsqlCommand cmd = new NgsqlCommand(sql, coon))
                {
                    cmd.Parameters.AddWithValue("@nama", tbDev.Text);
                    cmd.Parameters.AddWithValue("@id", cbProyek_SelectedIndexChanged);
                    cmd.Parameters.AddWithValue("@status", cbStatus_SelectedIndexChanged);
                    cmd.Parameters.AddWithValue("@fitur", tbFitur.Text);
                    cmd.Parameters.AddWithValue("@bug", tbFitur.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Data Berhasil Diupdate!");
            }
            catch (FormatException)
            {
                MessageBox.Show("Gagal Diupdate!" + Exception.Message);
            }
            finally
            {
                LoadData;
            }
        }
        private void CekBudget(Developer d, int excludeId)
        {
            decimal total = d.HitungTotalGaji();

            DataTable lain = DbHelper.GetDeveloperLain(d.IdProyek, excludeId);
            foreach (DataRow r in lain.Rows)
            {
                Developer x = Developer.Create(r["status_kontrak"].ToString());
                x.FiturSelesai = Convert.ToInt32(r["fitur_selesai"]);
                x.JumlahBug = Convert.ToInt32(r["jumlah_bug"]);
                total += x.HitungTotalGaji();
            }

            decimal budget = DbHelper.GetBudget(d.IdProyek);
            if (total > budget)
                throw new InvalidOperationException(
                    $"Budget proyek tidak cukup (underbudget).\n" +
                    $"Total gaji: Rp {total:N0}\nBudget: Rp {budget:N0}");
        }
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                //using NpgsqlConnection(NpgsqlConnection conn = new Npgsql){
                conn.Open();
                string sql = "DELETE FROM developer WHERE nama_dev = @nama, id_proyek =  @id, status_kontrak = @status, fitur_selesai = @fitur, jumlah_bug = @bug;";
                using (NpgsqlCommand cmd = new NgsqlCommand(sql, coon))
                {
                    cmd.Parameters.AddWithValue("@nama", tbDev.Text);
                    cmd.Parameters.AddWithValue("@id", cbProyek_SelectedIndexChanged);
                    cmd.Parameters.AddWithValue("@status", cbStatus_SelectedIndexChanged);
                    cmd.Parameters.AddWithValue("@fitur", tbFitur.Text);
                    cmd.Parameters.AddWithValue("@bug", tbFitur.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Data Berhasil Dihapus!");
            }
            catch (FormatException)
            {
                MessageBox.Show("Gagal Dihapus!" + Exception.Message);
            }
            finally
            {
                LoadData;
            }
        }
    }
}
