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
    public partial class FormDenda : Form
    {
        private SqlCommand cmd;
        private DataSet ds;
        private SqlDataAdapter da;
        private SqlDataReader dr;
        private Timer timer;

        Connect Konn = new Connect();

        public FormDenda()
        {
            InitializeComponent();
            TampilInfoDenda();

            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            lblTimeNow.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        public void TampilInfoDenda()
        {
            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();
                cmd = new SqlCommand("SELECT * FROM Tbl_denda ORDER BY ID_Denda ASC", conn);
                ds = new DataSet();
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Tbl_denda");
                dataDenda.AutoGenerateColumns = true;
                dataDenda.DataSource = ds.Tables["Tbl_denda"];
                conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menampilkan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void Clear()
        {
            txtID_Denda.Text = "";
            txtJenis_Denda.Text = "";
            txtBiaya_Denda.Text = "";
        }

        private void btnInput_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID_Denda.Text) ||
                string.IsNullOrWhiteSpace(txtJenis_Denda.Text) ||
                string.IsNullOrWhiteSpace(txtBiaya_Denda.Text))
            {
                MessageBox.Show("Harus mengisi semua field!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();

                string query = "INSERT INTO Tbl_denda (ID_Denda, Jenis_Denda, Biaya_Denda) " +
                               "VALUES (@IDDenda, @JenisDenda, @BiayaDenda)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@IDDenda", txtID_Denda.Text);
                cmd.Parameters.AddWithValue("@JenisDenda", txtJenis_Denda.Text);
                cmd.Parameters.AddWithValue("@BiayaDenda", txtBiaya_Denda.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Data berhasil disimpan", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TampilInfoDenda();
                dataDenda.Refresh();

                Clear();
                txtID_Denda.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (txtID_Denda.Text.Trim() == "" || txtJenis_Denda.Text.Trim() == "" || txtBiaya_Denda.Text.Trim() == "")
            {
                MessageBox.Show("Semua kolom harus diisi sebelum mengedit data.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection conn = Konn.GetConn();
            try
            {
                conn.Open();

                string query = "UPDATE Tbl_denda SET Jenis_Denda = @JenisDenda, Biaya_Denda = @BiayaDenda " +
                               "WHERE ID_Denda = @IDDenda";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@IDDenda", txtID_Denda.Text);
                cmd.Parameters.AddWithValue("@JenisDenda", txtJenis_Denda.Text);
                cmd.Parameters.AddWithValue("@BiayaDenda", txtBiaya_Denda.Text);

                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Data berhasil diedit.", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TampilInfoDenda();
                    dataDenda.Refresh();
                    Clear();
                    txtID_Denda.Focus();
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
            txtID_Denda.Text = string.Empty;
            txtJenis_Denda.Text = string.Empty;
            txtBiaya_Denda.Text = string.Empty;
            txtID_Denda.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtID_Denda.Text.Trim() == "")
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
                    string query = "DELETE FROM Tbl_denda WHERE ID_Denda = @IDDenda";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@IDDenda", txtID_Denda.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Data berhasil dihapus.", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        TampilInfoDenda();
                        Clear();
                        txtID_Denda.Focus();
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

        private void FormDenda_KeyDown(object sender, KeyEventArgs e)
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

        private void txtID_Denda_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SqlConnection Conn = Konn.GetConn();
                try
                {
                    Conn.Open();

                    string query = "SELECT * FROM Tbl_denda WHERE ID_Denda = @IDDenda";
                    cmd = new SqlCommand(query, Conn);
                    cmd.Parameters.AddWithValue("@IDDenda", txtID_Denda.Text);

                    dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtJenis_Denda.Text = dr["Jenis_Denda"].ToString();
                        txtBiaya_Denda.Text = dr["Biaya_Denda"].ToString();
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

        private void FormDenda_FormClosed(object sender, FormClosedEventArgs e)
        {
            SqlConnection conn = Konn.GetConn();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close(); // Pastikan koneksi ditutup
            }
        }
    }
}
