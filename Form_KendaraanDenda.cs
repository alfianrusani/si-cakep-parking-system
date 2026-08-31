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
    public partial class Form_KendaraanDenda : Form
    {
        public Form_KendaraanDenda()
        {
            InitializeComponent();
            TampilInfoTransaksi();
        }

        private SqlCommand cmd;
        private DataSet ds;
        private SqlDataAdapter da;

        Connect Konn = new Connect();

        public void TampilInfoTransaksi()
        {
            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();
                cmd = new SqlCommand("SELECT * FROM Tbl_transDenda ORDER BY Tanggal DESC", conn);
                ds = new DataSet();
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Tbl_transDenda");
                dataKendDenda.AutoGenerateColumns = true;
                dataKendDenda.DataSource = ds.Tables["Tbl_transDenda"];
                dataKendDenda.Refresh();
                conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menampilkan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                txtIDTransDenda.Focus();
            }
        }

        private void btnSearchFine_Click(object sender, EventArgs e)
        {
            string searchValue = txtIDTransDenda.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchValue))
            {
                MessageBox.Show("Masukkan ID Transaksi untuk pencarian.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();

                string query = "SELECT ID_TransDenda, ID_Denda, No_KTP, Nomor_plat, Tanggal, Biaya_Denda " +
                               "FROM Tbl_transDenda " +
                               "WHERE ID_TransDenda LIKE @SearchValue";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchValue", "%" + searchValue + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataKendDenda.DataSource = dt;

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

                string query = "SELECT * FROM Tbl_transDenda WHERE CAST(Tanggal AS DATE) = @Tanggal";
                SqlCommand cmd = new SqlCommand(query, Conn);

                // Pastikan parameter bertipe DateTime
                cmd.Parameters.AddWithValue("@Tanggal", selectedDate.Date);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataKendDenda.DataSource = dt;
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

        private void Form_KendaraanDenda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearchFine_Click(sender, e);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnKembali_Click(sender, e);
            }

        }

        private void txtIDTransaksi_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIDTransDenda.Text))
            {
                TampilInfoTransaksi();
            }
        }

        private void txtIDTransDenda_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

