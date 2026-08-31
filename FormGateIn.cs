using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml.Linq;

namespace Aplikasi_Parkir
{
    public partial class FormGateIn : Form
    {
        private SqlCommand cmd;
        private SqlDataReader dr;
        private DataSet ds;
        private SqlDataAdapter da;
        private Timer timer;

        Connect Konn = new Connect();

        public FormGateIn()
        {
            InitializeComponent();
            auto_number(string.Empty);
            TampilDataKendaraan();

            timer = new Timer();
            timer.Interval = 1000;  
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void FormGateIn_Load(object sender, EventArgs e)
        {
            this.BeginInvoke((MethodInvoker)delegate
            {
                txtNomorPlat.Focus();
            });
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            txtJamMasuk.Text = DateTime.Now.ToString("hh:mm:ss tt");
            dtpTanggalMasuk.Value = DateTime.Now;
        }

        void Clear()
        {
            txtIDTransaksi.Text = "";
            txtKodeParkir.Text = "";
            txtNomorPlat.Text = "";
            txtIdTarif.Text = "";
            txtJenisKendaraan.Text = "";
            txtTarif.Text = "";
            txtTarifPerJam.Text = "";
        }

        void TampilDataKendaraan()
        {
            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();
                cmd = new SqlCommand("SELECT * FROM Tbl_parkingIn ORDER BY Tanggal_masuk DESC, Jam_masuk DESC", conn);
                ds = new DataSet();
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Tbl_parkingIn");
                dataKendaraan.AutoGenerateColumns = true;
                dataKendaraan.DataSource = ds.Tables["Tbl_parkingIn"];
                dataKendaraan.Refresh();
                conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menampilkan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMobil_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();

                    string query = "SELECT ID_Tarif, Jenis_Kendaraan, Tarif_Parkir, Tarif_Perjam FROM Tbl_tarif WHERE Jenis_Kendaraan = 'Mobil'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            dr.Read();
                            txtIdTarif.Text = dr["ID_Tarif"].ToString();
                            txtJenisKendaraan.Text = dr["Jenis_Kendaraan"].ToString();
                            txtTarif.Text = "Rp. " + dr["Tarif_Parkir"].ToString().Replace(".", "").Trim();
                            txtTarifPerJam.Text = "Rp. " + dr["Tarif_Perjam"].ToString().Replace(".", "").Trim();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
            finally
            {
                // Kembalikan fokus ke txtNomorPlat
                txtNomorPlat.Focus();
            }
        }

        private void btnMotor_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();

                    string query = "SELECT ID_Tarif, Jenis_Kendaraan, Tarif_Parkir, Tarif_Perjam FROM Tbl_tarif WHERE Jenis_Kendaraan = 'Motor'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            dr.Read();
                            txtIdTarif.Text = dr["ID_Tarif"].ToString();
                            txtJenisKendaraan.Text = dr["Jenis_Kendaraan"].ToString();
                            txtTarif.Text = "Rp. " + dr["Tarif_Parkir"].ToString();
                            txtTarifPerJam.Text = "Rp. " + dr["Tarif_Perjam"].ToString().Replace(".", "").Trim();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
            finally
            {
                txtNomorPlat.Focus();
            }
        }

        private void btnPickup_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();

                    string query = "SELECT ID_Tarif, Jenis_Kendaraan, Tarif_Parkir, Tarif_Perjam FROM Tbl_tarif WHERE Jenis_Kendaraan = 'Pickup'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            dr.Read();
                            txtIdTarif.Text = dr["ID_Tarif"].ToString();
                            txtJenisKendaraan.Text = dr["Jenis_Kendaraan"].ToString();
                            txtTarif.Text = "Rp. " + dr["Tarif_Parkir"].ToString();
                            txtTarifPerJam.Text = "Rp. " + dr["Tarif_Perjam"].ToString().Replace(".", "").Trim();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
            finally
            {
                // Kembalikan fokus ke txtNomorPlat
                txtNomorPlat.Focus();
            }
        }

        private void btnLocal_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();

                    string query = "SELECT ID_Tarif, Jenis_Kendaraan, Tarif_Parkir, Tarif_Perjam FROM Tbl_tarif WHERE Jenis_Kendaraan = 'Lokal'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            dr.Read();
                            txtIdTarif.Text = dr["ID_Tarif"].ToString();
                            txtJenisKendaraan.Text = dr["Jenis_Kendaraan"].ToString();
                            txtTarif.Text = "Rp0";
                            txtTarifPerJam.Text = "Rp0";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
            finally
            {
                // Kembalikan fokus ke txtNomorPlat
                txtNomorPlat.Focus();
            }
        }

        private void FormGateIn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnBuka_Click(sender, e);
                e.Handled = true; // Tandai bahwa tombol Enter telah diproses
            }
            else if (e.KeyCode == Keys.F1)
            {
                btnMobil_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F2)
            {
                btnMotor_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F3)
            {
                btnPickup_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F12)
            {
                btnLocal_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Delete)
            {
                btnClear_Click(sender, e);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnClose_Click(sender, e);
            }
        }

        private string GenerateKodeParkir()
        {
            Random random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            char[] kodeParkir = new char[10]; 

            for (int i = 0; i < kodeParkir.Length; i++)
            {
                kodeParkir[i] = chars[random.Next(chars.Length)];
            }

            return new string(kodeParkir);
        }

        void auto_number(string nomorPlat)
        {
            long Hitung;
            string urut;
            SqlConnection conn = Konn.GetConn();
            conn.Open();

            string today = DateTime.Now.ToString("ddMMyy");

            cmd = new SqlCommand("SELECT MAX(ID_Transaksi) FROM Tbl_parkingIn WHERE ID_Transaksi LIKE '%/" + today + "'", conn);
            dr = cmd.ExecuteReader();
            dr.Read();

            if (dr.HasRows && dr[0] != DBNull.Value)
            {
                string lastID = dr[0].ToString();
                string numericPart = lastID.Split('/')[0].Substring(5);
                Hitung = Convert.ToInt64(numericPart) + 1;
                urut = "GiA--" + Hitung.ToString("D3") + "/" + today;
            }
            else
            {
                urut = "GiA--001/" + today;
            }

            dr.Close();
            txtIDTransaksi.Text = urut;
            conn.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNomorPlat_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtNomorPlat.Text))
            {
                txtKodeParkir.Text = GenerateKodeParkir();
            }
            else
            {
                txtKodeParkir.Text = string.Empty;
                auto_number(string.Empty);
            }
        }

        private void btnBuka_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomorPlat.Text) ||
                string.IsNullOrWhiteSpace(txtKodeParkir.Text) ||
                string.IsNullOrWhiteSpace(txtTarif.Text))
            {
                MessageBox.Show("Harus mengisi semua field!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();

                // Mulai transaksi untuk memastikan atomicitas
                SqlTransaction transaction = conn.BeginTransaction();

                // Menyusun tanggal masuk
                string tanggalMasuk = dtpTanggalMasuk.Value.ToString("yyyy-MM-dd");

                // Query untuk INSERT data kendaraan
                string queryInsert = "INSERT INTO Tbl_parkingIn (ID_Transaksi, ID_Tarif, Kode_parkir, Nomor_plat, Tanggal_masuk, Jam_masuk, Nama_Gate) " +
                                     "VALUES (@IDTransaksi, @IDTarif, @KodeParkir, @NomorPlat, @TanggalMasuk, @JamMasuk, @NamaGate);";

                SqlCommand cmdInsert = new SqlCommand(queryInsert, conn, transaction);

                // Menambahkan parameter ke query INSERT
                cmdInsert.Parameters.AddWithValue("@IDTransaksi", txtIDTransaksi.Text);
                cmdInsert.Parameters.AddWithValue("@IDTarif", txtIdTarif.Text);
                cmdInsert.Parameters.AddWithValue("@KodeParkir", txtKodeParkir.Text);
                cmdInsert.Parameters.AddWithValue("@NomorPlat", txtNomorPlat.Text);
                cmdInsert.Parameters.AddWithValue("@TanggalMasuk", tanggalMasuk);
                cmdInsert.Parameters.AddWithValue("@JamMasuk", txtJamMasuk.Text);
                cmdInsert.Parameters.AddWithValue("@NamaGate", lblGate.Text);

                // Eksekusi perintah INSERT dan ambil ID transaksi yang baru
                cmdInsert.ExecuteNonQuery();

                // Query untuk mendapatkan ID transaksi terakhir berdasarkan ID terbesar (misalnya, ID yang tertinggi)
                string queryLastID = "SELECT TOP 1 ID_transaksi FROM Tbl_parkingIn ORDER BY ID_Transaksi DESC";

                SqlCommand cmdLastID = new SqlCommand(queryLastID, conn, transaction);
                object idTransaksiObj = cmdLastID.ExecuteScalar();

                if (idTransaksiObj == null)
                {
                    throw new Exception("ID transaksi terakhir tidak ditemukan.");
                }

                // Simpan ID transaksi terakhir
                string idTransaksi = idTransaksiObj.ToString();

                // Commit transaksi untuk menyimpan perubahan
                transaction.Commit();

                // Mencetak tiket dengan ID transaksi yang baru dimasukkan
                string ticketDetails = $"Tiket Parkir Pasar Niaga Daya, Kota Makassar\n" +
                                       $"----------------------------------------------------------\n" +
                                       $"ID Transaksi: {idTransaksi}\n" +  // Menggunakan ID transaksi yang baru
                                       $"Kode Parkir: {txtKodeParkir.Text}\n" +
                                       $"Tanggal: {dtpTanggalMasuk.Value.ToString("dd MMMM yyyy")}\n" +
                                       $"Jam Masuk: {txtJamMasuk.Text}\n" +
                                       $"----------------------------------------------------------\n" +
                                       $"Selamat berbelanja!!.\n" +
                                       $"Credit To Andi Alfian Rusani @2025";

                MessageBox.Show(ticketDetails, "Karcis Parkir", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Menampilkan data kendaraan terbaru
                TampilDataKendaraan();
                dataKendaraan.Refresh();

                // Mengosongkan form dan memfokuskan kembali ke input Nomor Plat
                Clear();
                txtNomorPlat.Focus();
            }
            catch (Exception ex)
            {
                // Menangani jika terjadi error
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtKodeParkir.Text = String.Empty;
            txtNomorPlat.Text = String.Empty;
            txtIdTarif.Text = String.Empty;
            txtJenisKendaraan.Text = String.Empty;
            txtTarif.Text = String.Empty;
            txtTarifPerJam.Text = String.Empty;
            txtNomorPlat.Focus();
        }
    }
}
