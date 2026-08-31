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
    public partial class FormGate : Form
    {
        private SqlCommand cmd;
        private DataSet ds;
        private SqlDataAdapter da;
        private SqlDataReader dr;
        private Timer timer;

        Connect Konn = new Connect();

        public FormGate()
        {
            InitializeComponent();
            TampilInfoGate();

            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();

        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            lblTimeNow.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        public void TampilInfoGate()
        {
            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();
                cmd = new SqlCommand("SELECT * FROM Tbl_areaParkir ORDER BY ID_gate ASC", conn);
                ds = new DataSet();
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Tbl_areaParkir");
                dataGate.AutoGenerateColumns = true;
                dataGate.DataSource = ds.Tables["Tbl_areaParkir"];
                conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menampilkan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void Clear()
        {
            txtID_Area.Text = "";
            txtNamaArea.Text = "";
            rdbMasuk.Checked = false;
            rdbKeluar.Checked = false;
            txtKapasitas.Text = "";
        }

        private void btnInput_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID_Area.Text) ||
                string.IsNullOrWhiteSpace(txtNamaArea.Text) ||
                string.IsNullOrWhiteSpace(txtKapasitas.Text) ||
                (!rdbMasuk.Checked && !rdbKeluar.Checked))
            {
                MessageBox.Show("Harus mengisi semua field!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();

                string query = "INSERT INTO Tbl_areaParkir (ID_gate, Nama_gate, Fungsi, Kapasitas_kendaraan) " +
                               "VALUES (@IDGate, @NamaGate, @FungsiGate, @Kapasitas)";
                SqlCommand cmd = new SqlCommand(query, conn);

                string gateFunction = rdbMasuk.Checked ? "Gate Masuk" : (rdbKeluar.Checked ? "Gate Keluar" : "");

                cmd.Parameters.AddWithValue("@IDGate", txtID_Area.Text);
                cmd.Parameters.AddWithValue("@NamaGate", txtNamaArea.Text);
                cmd.Parameters.AddWithValue("@FungsiGate", gateFunction);
                cmd.Parameters.AddWithValue("@Kapasitas", txtKapasitas.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Data berhasil disimpan", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TampilInfoGate();
                dataGate.Refresh();

                Clear();
                txtID_Area.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (txtID_Area.Text.Trim() == "" || txtNamaArea.Text.Trim() == "" || (!rdbMasuk.Checked && !rdbKeluar.Checked) || txtKapasitas.Text.Trim() == "")
            {
                MessageBox.Show("Semua kolom harus diisi sebelum mengedit data.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection conn = Konn.GetConn();
            try
            {
                conn.Open();

                string query = "UPDATE Tbl_areaParkir SET Nama_gate = @NamaGate, Fungsi = @FungsiGate, Kapasitas_kendaraan = @Kapasitas " +
                               "WHERE ID_gate = @IDGate";

                SqlCommand cmd = new SqlCommand(query, conn);

                string gateFunction = rdbMasuk.Checked ? "Gate Masuk" : (rdbKeluar.Checked ? "Gate Keluar" : "");

                cmd.Parameters.AddWithValue("@IDGate", txtID_Area.Text);
                cmd.Parameters.AddWithValue("@NamaGate", txtNamaArea.Text);
                cmd.Parameters.AddWithValue("@FungsiGate", gateFunction);
                cmd.Parameters.AddWithValue("@Kapasitas", txtKapasitas.Text);

                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Data berhasil diedit.", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TampilInfoGate();
                    dataGate.Refresh();
                    Clear();
                    txtID_Area.Focus();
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
            txtID_Area.Text = string.Empty;
            txtNamaArea.Text = string.Empty;
            rdbMasuk.Checked = false;
            rdbKeluar.Checked = false;
            txtKapasitas.Text = string.Empty;
            txtID_Area.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtID_Area.Text.Trim() == "")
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
                    string query = "DELETE FROM Tbl_areaParkir WHERE ID_gate = @IDGate";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@IDGate", txtID_Area.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Data berhasil dihapus.", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        TampilInfoGate();
                        Clear();
                        txtID_Area.Focus();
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

        private void FormGate_KeyDown(object sender, KeyEventArgs e)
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

        private void txtID_Area_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SqlConnection Conn = Konn.GetConn();
                try
                {
                    Conn.Open();

                    string query = "SELECT * FROM Tbl_areaParkir WHERE ID_gate = @IDGate";
                    cmd = new SqlCommand(query, Conn);
                    cmd.Parameters.AddWithValue("@IDGate", txtID_Area.Text);

                    dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtNamaArea.Text = dr["Nama_gate"].ToString();
                        txtKapasitas.Text = dr["Kapasitas_kendaraan"].ToString();

                        string gateFunction = dr["Fungsi"].ToString();

                        // Set radio button berdasarkan nilai gateFunction
                        if (gateFunction == "Gate Masuk")
                        {
                            rdbMasuk.Checked = true;
                            rdbKeluar.Checked = false;
                        }
                        else if (gateFunction == "Gate Keluar")
                        {
                            rdbMasuk.Checked = false;
                            rdbKeluar.Checked = true;
                        }
                        else
                        {
                            rdbMasuk.Checked = false;
                            rdbKeluar.Checked = false;
                        }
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

        private void FormGate_FormClosed(object sender, FormClosedEventArgs e)
        {
            SqlConnection conn = Konn.GetConn();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close(); // Pastikan koneksi ditutup
            }
        }
    }
}