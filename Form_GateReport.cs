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
    public partial class Form_GateReport : Form
    {
        private SqlCommand cmd;
        private DataSet ds;
        private SqlDataAdapter da;

        Connect Konn = new Connect();

        public Form_GateReport()
        {
            InitializeComponent();
            TampilInfoTransaksi();
        }

        public void TampilInfoTransaksi()
        {
            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();
                cmd = new SqlCommand("SELECT * FROM Tbl_transaksi ORDER BY Tanggal_masuk DESC", conn);
                ds = new DataSet();
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Tbl_transaksi");
                dataPendapatan.AutoGenerateColumns = true;
                dataPendapatan.DataSource = ds.Tables["Tbl_transaksi"];
                dataPendapatan.Refresh();
                conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menampilkan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                txtIDTransaksi.Focus();
            }
        }

        private void btnSearchReport_Click(object sender, EventArgs e)
        {
            string searchValue = txtIDTransaksi.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchValue))
            {
                MessageBox.Show("Masukkan ID Transaksi untuk pencarian.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();

                string query = "SELECT ID_GateOut, ID_Tarif, Jenis_Kendaraan, Nomor_plat, Tanggal_masuk, Lama_Parkir, Biaya_Parkir " +
                               "FROM Tbl_transaksi " +
                               "WHERE ID_GateOut LIKE @SearchValue";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchValue", "%" + searchValue + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataPendapatan.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Data tidak ditemukan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterByDate()
        {
            SqlConnection Conn = Konn.GetConn();
            try
            {
                Conn.Open();

                // Gunakan langsung DateTime tanpa mengonversi ke string
                DateTime selectedDate = dtpTanggalMasuk.Value;

                string query = "SELECT * FROM Tbl_transaksi WHERE CAST(Tanggal_masuk AS DATE) = @TanggalMasuk";
                SqlCommand cmd = new SqlCommand(query, Conn);

                // Pastikan parameter bertipe DateTime
                cmd.Parameters.AddWithValue("@TanggalMasuk", selectedDate.Date);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataPendapatan.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                Conn.Close();
            }
        }

        private void dtpTanggalMasuk_ValueChanged(object sender, EventArgs e)
        {
            FilterByDate();
        }

        private void btnKembali_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form_GateReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearchReport_Click(sender, e);
                e.Handled = true; 
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnKembali_Click(sender, e);
            }

        }

        private void txtIDTransaksi_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIDTransaksi.Text) || string.Equals(txtIDTransaksi.Text, "semua", StringComparison.OrdinalIgnoreCase))
            {
                TampilInfoTransaksi();
            }
        }
    }
}
