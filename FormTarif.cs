using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aplikasi_Parkir
{
    public partial class FormTarif : Form
    {
        private SqlCommand cmd;
        private DataSet ds;
        private SqlDataAdapter da;
        private SqlDataReader dr;
        private Timer timer;


        Connect Konn = new Connect();

        public FormTarif()
        {
            InitializeComponent();
            TampilInfoTarif();

            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            lblTimeNow.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        public void TampilInfoTarif()
        {
            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();
                cmd = new SqlCommand("SELECT * FROM Tbl_tarif ORDER BY ID_Tarif ASC", conn);
                ds = new DataSet();
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Tbl_tarif");
                dataTarif_Parkir.AutoGenerateColumns = true;
                dataTarif_Parkir.DataSource = ds.Tables["Tbl_tarif"];
                conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menampilkan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void Clear()
        {
            txtID_Tarif.Text = "";
            txtJenis_Kendaraan.Text = "";
            txtTarifParkir.Text = "";
            txtTarifPerjam.Text = "";
        }

        private void btnInput_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID_Tarif.Text) ||
                string.IsNullOrWhiteSpace(txtJenis_Kendaraan.Text) ||
                string.IsNullOrWhiteSpace(txtTarifParkir.Text) ||
                string.IsNullOrWhiteSpace(txtTarifPerjam.Text))
            {
                MessageBox.Show("Harus mengisi semua field!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();

                string query = "INSERT INTO Tbl_tarif (ID_Tarif, Jenis_Kendaraan, Tarif_Parkir, Tarif_Perjam) " +
                               "VALUES (@IDTarif, @JenisKendaraan, @TarifParkir, @TarifPerjam)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@IDTarif", txtID_Tarif.Text);
                cmd.Parameters.AddWithValue("@JenisKendaraan", txtJenis_Kendaraan.Text);
                cmd.Parameters.AddWithValue("@TarifParkir", txtTarifParkir.Text);
                cmd.Parameters.AddWithValue("@TarifPerjam", txtTarifPerjam.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Data berhasil disimpan", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TampilInfoTarif();
                dataTarif_Parkir.Refresh();

                Clear();
                txtID_Tarif.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (txtID_Tarif.Text.Trim() == "" || txtJenis_Kendaraan.Text.Trim() == "" || txtTarifParkir.Text.Trim() == "" || txtTarifPerjam.Text.Trim() == "")
            {
                MessageBox.Show("Semua kolom harus diisi sebelum mengedit data.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection conn = Konn.GetConn();
            try
            {
                conn.Open();

                string query = "UPDATE Tbl_tarif SET Jenis_Kendaraan = @JenisKendaraan, Tarif_Parkir = @TarifParkir, Tarif_Perjam = @TarifPerjam " +
                               "WHERE ID_Tarif = @IDTarif";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@IDTarif", txtID_Tarif.Text);
                cmd.Parameters.AddWithValue("@JenisKendaraan", txtJenis_Kendaraan.Text);
                cmd.Parameters.AddWithValue("@TarifParkir", txtTarifParkir.Text);
                cmd.Parameters.AddWithValue("@TarifPerjam", txtTarifPerjam.Text);

                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Data berhasil diedit.", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TampilInfoTarif();
                    dataTarif_Parkir.Refresh();
                    Clear();
                    txtID_Tarif.Focus();
                }
                else
                {
                    MessageBox.Show("ID User tidak ditemukan. Data tidak dapat diperbarui.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Terjadi kesalahan: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void btnClearUser_Click(object sender, EventArgs e)
        {
            txtID_Tarif.Text = string.Empty;
            txtJenis_Kendaraan.Text = string.Empty;
            txtTarifParkir.Text = string.Empty;
            txtTarifPerjam.Text = string.Empty;
            txtID_Tarif.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtID_Tarif.Text.Trim() == "")
            {
                MessageBox.Show("Masukkan ID User yang ingin dihapus.", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection conn = Konn.GetConn();
            try
            {
                conn.Open();

                DialogResult result = MessageBox.Show(
                    "Apakah Anda yakin ingin menghapus data ini?",
                    "Konfirmasi Hapus",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string query = "DELETE FROM Tbl_tarif WHERE ID_Tarif = @IDTarif";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@IDTarif", txtID_Tarif.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Data berhasil dihapus.", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        TampilInfoTarif();
                        Clear();
                        txtID_Tarif.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Data tidak ditemukan. Tidak ada data yang dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Terjadi kesalahan: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormTarif_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1) // F1 untuk Mobil
            {
                btnInput_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F2) // F2 untuk Motor
            {
                btnEdit_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F3) // F3 untuk Pickup
            {
                btnClearUser_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Delete) // F12 untuk Local
            {
                btnDelete_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape) // F12 untuk Local
            {
                btnClose_Click(sender, e);
            }
        }

        private void txtID_Tarif_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SqlConnection Conn = Konn.GetConn();
                try
                {
                    Conn.Open();

                    string query = "SELECT * FROM Tbl_tarif WHERE ID_Tarif = @IDTarif";
                    cmd = new SqlCommand(query, Conn);
                    cmd.Parameters.AddWithValue("@IDTarif", txtID_Tarif.Text);

                    dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtJenis_Kendaraan.Text = dr["Jenis_Kendaraan"].ToString();
                        txtTarifParkir.Text = dr["Tarif_Parkir"].ToString();
                        txtTarifPerjam.Text = dr["Tarif_Perjam"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Data tidak ditemukan untuk ID Pengguna yang dimasukkan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Terjadi kesalahan: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (Conn.State == ConnectionState.Open)
                    {
                        Conn.Close();
                    }
                }
            }
        }

        private void FormTarif_FormClosed(object sender, FormClosedEventArgs e)
        {
            SqlConnection conn = Konn.GetConn();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close(); // Pastikan koneksi ditutup
            }
        }
    }
}
