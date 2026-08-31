using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aplikasi_Parkir
{
    public partial class Kendaraan_Denda : Form
    {
        private SqlCommand cmd;
        private SqlDataReader dr;
        private DataSet ds;
        private SqlDataAdapter da;

        Connect Konn = new Connect();

        public Kendaraan_Denda(FormGateOut frmGateOut)
        {
            InitializeComponent();
            auto_number(string.Empty);
        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormGateOut frmGateOut = new FormGateOut
            {
                MdiParent = this.MdiParent
            };
            frmGateOut.Show();
        }

        private void Kendaraan_Denda_Load(object sender, EventArgs e)
        {
            TampilDataKendaraanDenda();
            txtNo_KTP.Select();
        }

        void Clear()
        {
            txtNo_KTP.Text = "";
            txtPlatNomor.Text = "";
            txtKodeTarif.Text = "";
            txtBiayaDenda.Text = "";
            txtBayar.Text = "";
            txtKembalian.Text = "";
        }

        void TampilDataKendaraanDenda()
        {
            try
            {
                SqlConnection Conn = Konn.GetConn();
                Conn.Open();
                cmd = new SqlCommand("SELECT * FROM Tbl_transDenda ORDER BY Tanggal DESC, ID_TransDenda DESC", Conn);
                ds = new DataSet();
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Tbl_transDenda");
                dataKendaraanDenda.AutoGenerateColumns = true;
                dataKendaraanDenda.DataSource = ds.Tables["Tbl_transDenda"];
                dataKendaraanDenda.Refresh();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menampilkan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void auto_number(string nomorPlat)
        {
            long Hitung;
            string urut;
            SqlConnection Conn = Konn.GetConn();
            Conn.Open();

            string today = DateTime.Now.ToString("ddMMyy");

            cmd = new SqlCommand("SELECT MAX(ID_TransDenda) FROM Tbl_transDenda WHERE ID_TransDenda LIKE '%/" + today + "'", Conn);
            dr = cmd.ExecuteReader();
            dr.Read();

            if (dr.HasRows && dr[0] != DBNull.Value)
            {
                string lastID = dr[0].ToString();
                string numericPart = lastID.Split('/')[0].Substring(5);
                Hitung = Convert.ToInt64(numericPart) + 1;
                urut = "DnD--" + Hitung.ToString("D3") + "/" + today;
            }
            else
            {
                urut = "DnD--001/" + today;
            }

            dr.Close();
            txtIDTrans_Denda.Text = urut;

            if (!string.IsNullOrWhiteSpace(nomorPlat))
            {
                urut += $"-{nomorPlat}";
            }

            txtIDTrans_Denda.Text = urut;
        }

        private void btnHitungPembayaran_Click(object sender, EventArgs e)
        {
            int biayaParkir, jumlahUang, kembalian;

            // Membersihkan teks dari "Rp. " dan titik pemisah
            string biayaParkirText = txtBiayaDenda.Text.Replace("Rp. ", "").Replace(".", "").Trim();
            string jumlahUangText = txtBayar.Text.Replace("Rp. ", "").Replace(".", "").Trim();

            // Cek apakah input kosong sebelum parsing
            if (string.IsNullOrEmpty(biayaParkirText) || string.IsNullOrEmpty(jumlahUangText))
            {
                MessageBox.Show("Harap masukkan angka!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Gunakan TryParse setelah membersihkan teks
            if (int.TryParse(biayaParkirText, out biayaParkir) && int.TryParse(jumlahUangText, out jumlahUang))
            {
                kembalian = jumlahUang - biayaParkir;
                txtKembalian.Text = "Rp. " + kembalian.ToString("0", CultureInfo.InvariantCulture); // Menampilkan hasil dengan format Rp.
            }
            else
            {
                MessageBox.Show("Masukkan angka yang valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuka_Click(object sender, EventArgs e)
        {
            SqlConnection conn = Konn.GetConn();

            if (string.IsNullOrWhiteSpace(txtNo_KTP.Text) ||
                string.IsNullOrWhiteSpace(txtKodeTarif.Text) ||
                string.IsNullOrWhiteSpace(txtKembalian.Text))

            {
                MessageBox.Show("Harus mengisi semua field!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();
                string queryInsert = "INSERT INTO Tbl_transDenda (ID_TransDenda, ID_Denda, No_KTP, Nomor_plat, Tanggal, Biaya_Denda) " +
                                        "VALUES (@IDTransDenda, @IDDenda, @NoKTP, @NomorPlat, @Tanggal, @BiayaDenda)";

                using (SqlCommand cmd = new SqlCommand(queryInsert, conn))
                {
                    cmd.Parameters.AddWithValue("@IDTransDenda", txtIDTrans_Denda.Text);
                    cmd.Parameters.AddWithValue("@IDDenda", txtKodeTarif.Text);
                    cmd.Parameters.AddWithValue("@NoKTP", txtNo_KTP.Text);
                    cmd.Parameters.AddWithValue("@NomorPlat", txtPlatNomor.Text);
                    cmd.Parameters.AddWithValue("@Tanggal", dtpTanggalMasuk.Text);
                    cmd.Parameters.AddWithValue("@BiayaDenda", txtBiayaDenda.Text);

                    cmd.ExecuteNonQuery();

                    TampilDataKendaraanDenda();
                    dataKendaraanDenda.Refresh();
                    Clear();
                    txtNo_KTP.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close(); 
            }
        }

        private void Kendaraan_Denda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnBuka_Click(sender, e);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F1)
            {
                btnHitungPembayaran_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Delete)
            {
                btnDelete_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnClose_Click(sender, e);
            }

        }

        private void txtKodeTarif_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKodeTarif.Text))
            {
                txtBiayaDenda.Text = string.Empty;
            }
            else
            {
                // Cek apakah KodeParkir ada di Tbl_denda
                string query = "SELECT Biaya_Denda FROM Tbl_denda WHERE ID_Denda = @IDDenda";
                using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-PEMFA9Q\\SQLEXPRESS;Initial Catalog=DB_Parkir;Integrated Security=True;"))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@IDDenda", txtKodeTarif.Text);
                    conn.Open();
                    object result = cmd.ExecuteScalar(); // Ambil nilai Biaya_Denda jika ada

                    if (result != null) // Jika ID_Denda ditemukan
                    {
                        string biayaDendaString = result.ToString().Replace(".", "");

                        if (decimal.TryParse(biayaDendaString, out decimal biayaDenda))
                        {
                            // Format agar tampil sebagai Rp. 50000 tanpa pemisah
                            txtBiayaDenda.Text = "Rp. " + biayaDenda.ToString("0");
                        }
                        else
                        {
                            txtBiayaDenda.Text = "Rp. 0"; // Jika tidak bisa dikonversi, tampilkan Rp. 0
                        }
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            txtNo_KTP.Text = String.Empty;
            txtPlatNomor.Text = String.Empty;
            txtKodeTarif.Text = String.Empty;
            txtBiayaDenda.Text = String.Empty;
            txtBayar.Text = String.Empty;
            txtKembalian.Text = String.Empty;
            txtNo_KTP.Focus();

        }
    }
}
