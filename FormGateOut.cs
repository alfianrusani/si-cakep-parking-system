using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aplikasi_Parkir
{
    public partial class FormGateOut : Form
    {
        private SqlCommand cmd;
        private SqlDataReader dr;
        private DataSet ds;
        private SqlDataAdapter da;

        Connect Konn = new Connect();

        public FormGateOut()
        {
            InitializeComponent();
            auto_number();
        }

        private void FormGateOut_Load(object sender, EventArgs e)
        {
            TampilDataKendaraan();
        }

        void Clear()
        {
            txtKarcisParkir.Text = "";
            txtPlatNomor.Text = "";
            txtKodeTarif.Text = "";
            txtKendaraan.Text = "";
            txtLamaParkir.Text = "";
            txtBiayaParkir.Text = "";
            txtBayar.Text = "";
            txtKembalian.Text = "";
        }

        void TampilDataKendaraan()
        {
            try
            {
                SqlConnection Conn = Konn.GetConn();
                Conn.Open();
                cmd = new SqlCommand("SELECT * FROM Tbl_parkingIn ORDER BY Tanggal_masuk DESC, ID_Transaksi DESC", Conn);
                ds = new DataSet();
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Tbl_parkingIn");
                dataKendaraan.AutoGenerateColumns = true;
                dataKendaraan.DataSource = ds.Tables["Tbl_parkingIn"];
                dataKendaraan.Refresh();
                Conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menampilkan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void auto_number()
        {
            long Hitung;
            string urut;
            using (SqlConnection Conn = Konn.GetConn())
            {
                Conn.Open();
                string today = DateTime.Now.ToString("ddMMyy");
                // Query menggunakan filter berdasarkan tanggal di akhir ID_GateOut
                string query = "SELECT MAX(ID_GateOut) FROM Tbl_transaksi WHERE ID_GateOut LIKE '%/" + today + "'";
                object result = new SqlCommand(query, Conn).ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    string lastID = result.ToString(); // Misal: "GoA--001/040225"
                    // Pastikan formatnya sesuai dengan asumsi, yaitu "GoA--xxx/ddMMyy"
                    string numericPart = lastID.Split('/')[0].Substring(5); // Mengambil bagian "001"
                    Hitung = Convert.ToInt64(numericPart) + 1;
                    urut = "GoA--" + Hitung.ToString("D3") + "/" + today;
                }
                else
                {
                    urut = "GoA--001/" + today;
                }

                txtIDGetOut.Text = urut;
            }
        }

        private void txtKarcisParkir_TextChanged(object sender, EventArgs e)
        {
            // Ambil input dari textbox
            string kodeParkir = txtKarcisParkir.Text;

            // Kosongkan field jika input kosong
            if (string.IsNullOrWhiteSpace(kodeParkir))
            {
                txtKendaraan.Clear();
                txtPlatNomor.Clear();
                txtKodeTarif.Clear();
                txtBiayaParkir.Clear();
                txtLamaParkir.Clear();
                return;
            }

            try
            {
                using (SqlConnection Conn = Konn.GetConn())
                {
                    Conn.Open();

                    // Query untuk memeriksa input parsial
                    string queryPartialCheck = @"
                    SELECT COUNT(*) 
                    FROM Tbl_parkingIn 
                    WHERE Kode_Parkir COLLATE SQL_Latin1_General_CP1_CI_AS LIKE @KodeParkir + '%'";

                    using (SqlCommand cmdPartialCheck = new SqlCommand(queryPartialCheck, Conn))
                    {
                        cmdPartialCheck.Parameters.AddWithValue("@KodeParkir", kodeParkir);

                        // Periksa apakah input parsial valid
                        int countPartial = (int)cmdPartialCheck.ExecuteScalar();
                        if (countPartial == 0)
                        {
                            // Jika input parsial tidak valid, tampilkan pesan error
                            txtKendaraan.Clear();
                            txtPlatNomor.Clear();
                            txtKodeTarif.Clear();
                            txtBiayaParkir.Clear();
                            txtLamaParkir.Clear();
                            MessageBox.Show("Kode parkir tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string queryFullCheck = @"
                    SELECT 
                        Tbl_parkingIn.ID_Tarif, 
                        Tbl_parkingIn.Nomor_Plat, 
                        Tbl_tarif.Jenis_Kendaraan, 
                        Tbl_tarif.Tarif_Parkir, 
                        Tbl_tarif.Tarif_Perjam,
                        Tbl_parkingIn.Jam_Masuk
                    FROM Tbl_parkingIn
                    INNER JOIN Tbl_tarif 
                        ON Tbl_parkingIn.ID_Tarif = Tbl_tarif.ID_Tarif
                    WHERE Tbl_parkingIn.Kode_Parkir COLLATE SQL_Latin1_General_CP1_CI_AS = @KodeParkir";

                    using (SqlCommand cmdFullCheck = new SqlCommand(queryFullCheck, Conn))
                    {
                        cmdFullCheck.Parameters.AddWithValue("@KodeParkir", kodeParkir);

                        using (SqlDataReader dr = cmdFullCheck.ExecuteReader())
                        {
                            if (dr.Read()) // Jika data ditemukan
                            {
                                txtKendaraan.Text = dr["Jenis_Kendaraan"].ToString();
                                txtPlatNomor.Text = dr["Nomor_Plat"].ToString();
                                txtKodeTarif.Text = dr["ID_Tarif"].ToString();

                                // Hitung lama parkir jika Jam_Masuk tersedia
                                if (dr["Jam_Masuk"] != DBNull.Value)
                                {
                                    string jamMasukStr = dr["Jam_Masuk"].ToString().Trim(); // Ambil data dari database

                                    DateTime jamMasuk;

                                    // Coba parse dengan format "hh:mm tt" (12 jam dengan AM/PM)
                                    if (!DateTime.TryParseExact(jamMasukStr, new[] { "hh:mm:ss tt" },
                                                                System.Globalization.CultureInfo.InvariantCulture,
                                                                System.Globalization.DateTimeStyles.None,
                                                                out jamMasuk))
                                    {
                                        MessageBox.Show("Format waktu tidak valid: " + jamMasukStr, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }

                                    // Ambil waktu sekarang tanpa tanggal (hanya jam, menit, detik)
                                    DateTime sekarang = DateTime.Now;
                                    DateTime jamKeluar = new DateTime(sekarang.Year, sekarang.Month, sekarang.Day, sekarang.Hour, sekarang.Minute, sekarang.Second);

                                    // Gabungkan hanya jam, menit, dan detik dari jamMasuk
                                    DateTime waktuMasuk = new DateTime(sekarang.Year, sekarang.Month, sekarang.Day, jamMasuk.Hour, jamMasuk.Minute, jamMasuk.Second);

                                    // Koreksi jika kendaraan keluar setelah tengah malam
                                    if (jamKeluar < waktuMasuk)
                                    {
                                        jamKeluar = jamKeluar.AddDays(1);
                                    }

                                    TimeSpan lamaParkir = jamKeluar - waktuMasuk;
                                    txtLamaParkir.Text = $"{(int)lamaParkir.TotalHours} jam {lamaParkir.Minutes} menit";
                                }
                                else
                                {
                                    txtLamaParkir.Clear();
                                }
                            }
                            else
                            {
                                // Kosongkan jika data lengkap tidak ditemukan
                                txtKendaraan.Clear();
                                txtPlatNomor.Clear();
                                txtKodeTarif.Clear();
                                txtBiayaParkir.Clear();
                                txtLamaParkir.Clear();
                            }
                        }
                    }                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnHitungBiaya_Click(object sender, EventArgs e)
        {
            try
            {
                string idTarif = txtKodeTarif.Text.Trim();
                string inputLamaParkir = txtLamaParkir.Text.Trim();

                if (string.IsNullOrEmpty(idTarif))
                {
                    MessageBox.Show("Harap isi ID Tarif dan Lama Parkir!");
                    return;
                }

                // Ambil tarif dari database
                var tarif = GetTarifFromDatabase(idTarif);
                if (tarif == null)
                {
                    MessageBox.Show("ID Tarif tidak ditemukan!");
                    return;
                }

                int totalMenit = KonversiKeMenit(inputLamaParkir);
                if (totalMenit < 0)
                {
                    MessageBox.Show("Format lama parkir salah! Gunakan format 'X jam Y menit'.");
                    return;
                }

                // Hitung biaya parkir
                int biayaParkir = HitungBiayaParkir(totalMenit, tarif.Item1, tarif.Item2);
                txtBiayaParkir.Text = $"Rp. {biayaParkir}000";
                txtBayar.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
        }

        private Tuple<int, int> GetTarifFromDatabase(string idTarif)
        {
            try
            {
                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();
                    string query = "SELECT Tarif_Parkir, Tarif_PerJam FROM Tbl_tarif WHERE ID_Tarif = @IDTarif";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IDTarif", idTarif);
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            int tarifMasuk = Convert.ToInt32(reader["Tarif_Parkir"]);  
                            int tarifPerJam = Convert.ToInt32(reader["Tarif_PerJam"]);
                            return Tuple.Create(tarifMasuk, tarifPerJam);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kesalahan saat mengambil data tarif: " + ex.Message);
            }
            return null;
        }

        private int KonversiKeMenit(string lamaParkir)
        {
            try
            {
                string[] parts = lamaParkir.Split(new string[] { "jam", "menit" }, StringSplitOptions.RemoveEmptyEntries);
                int jam = 0, menit = 0;

                if (parts.Length > 0 && !string.IsNullOrWhiteSpace(parts[0]))
                {
                    jam = int.Parse(parts[0].Trim());
                }
                if (parts.Length > 1 && !string.IsNullOrWhiteSpace(parts[1]))
                {
                    menit = int.Parse(parts[1].Trim());
                }

                // Jika menit lebih dari 5, tambahkan 1 jam
                if (menit > 5)
                {
                    jam += 1;
                }

                return jam * 60; // Konversi ke total menit
            }
            catch
            {
                return -1; // Error handling
            }
        }

        private int HitungBiayaParkir(int totalMenit, int tarifMasuk, int tarifPerJam)
        {
            if (totalMenit <= 0) return 0;

            int biayaTotal = tarifMasuk; // Biaya awal saat masuk
            if (totalMenit > 60) // Jika lebih dari 1 jam
            {
                int tambahanJam = (totalMenit - 60 + 5) / 60; // Tambahan per jam setelah 5 menit
                biayaTotal += tambahanJam * tarifPerJam;
            }

            return biayaTotal;
        }

        private void btnHitungPembayaran_Click(object sender, EventArgs e)
        {
            int biayaParkir, jumlahUang, kembalian;

            // Membersihkan teks dari "Rp. " dan titik pemisah
            string biayaParkirText = txtBiayaParkir.Text.Replace("Rp. ", "").Replace(".", "").Trim();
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

        private void btnDenda_Click(object sender, EventArgs e)
        {
            this.Hide();

            Kendaraan_Denda frmDenda = new Kendaraan_Denda(this);
            frmDenda.MdiParent = this.MdiParent;
            frmDenda.FormClosed += Kendaraan_Denda_FormClosed;
            frmDenda.Show();
        }

        private void Kendaraan_Denda_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }

        private void btnBuka_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKarcisParkir.Text) ||
                string.IsNullOrWhiteSpace(txtBiayaParkir.Text) ||
                string.IsNullOrWhiteSpace(txtKembalian.Text))

            {
                MessageBox.Show("Harus mengisi semua field!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Pastikan ID GateOut sudah terisi
                if (string.IsNullOrWhiteSpace(txtIDGetOut.Text))
                {
                    MessageBox.Show("ID Transaksi tidak valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();

                    // Ambil tanggal_masuk dari database berdasarkan Kode_parkir (kode karcis)
                    DateTime tanggalMasuk;
                    string querySelect = "SELECT tanggal_masuk FROM tbl_parkingIn WHERE Kode_parkir = @KodeParkir";
                    using (SqlCommand cmdSelect = new SqlCommand(querySelect, conn))
                    {
                        cmdSelect.Parameters.AddWithValue("@KodeParkir", txtKarcisParkir.Text);
                        object result = cmdSelect.ExecuteScalar();

                        if (result != null)
                        {
                            tanggalMasuk = Convert.ToDateTime(result);
                        }
                        else
                        {
                            MessageBox.Show("Data kendaraan tidak ditemukan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Perbarui nomor transaksi (GateOut) sebelum melakukan INSERT ke Tbl_transaksi
                    auto_number();

                    // Query INSERT untuk memasukkan data transaksi ke tabel Tbl_transaksi
                    string queryInsert = "INSERT INTO Tbl_transaksi (ID_GateOut, ID_Tarif, Jenis_Kendaraan, Nomor_plat, Tanggal_masuk, Lama_Parkir, Biaya_Parkir) " +
                                         "VALUES (@IDGateOut, @IDTarif, @JenisKendaraan, @NomorPlat, @TanggalMasuk, @LamaParkir, @BiayaParkir)";
                    using (SqlCommand cmdInsert = new SqlCommand(queryInsert, conn))
                    {
                        cmdInsert.Parameters.AddWithValue("@IDGateOut", txtIDGetOut.Text);
                        cmdInsert.Parameters.AddWithValue("@IDTarif", txtKodeTarif.Text);
                        cmdInsert.Parameters.AddWithValue("@JenisKendaraan", txtKendaraan.Text);
                        cmdInsert.Parameters.AddWithValue("@NomorPlat", txtPlatNomor.Text);
                        // Format tanggal_masuk sesuai kebutuhan (misalnya: "dd MMMMM yyyy")
                        cmdInsert.Parameters.AddWithValue("@TanggalMasuk", tanggalMasuk.ToString("dd MMMMM yyyy"));
                        cmdInsert.Parameters.AddWithValue("@LamaParkir", txtLamaParkir.Text);
                        cmdInsert.Parameters.AddWithValue("@BiayaParkir", txtBiayaParkir.Text);

                        cmdInsert.ExecuteNonQuery();
                    }

                    // Menyusun rincian tiket transaksi
                    string jumlahBayar = "Rp. " + Convert.ToDecimal(txtBayar.Text).ToString("0");
                    string ticketDetails = $"Transaksi Parkir Pasar Niaga Daya, Kota Makassar\n" +
                                           $"----------------------------------------------------------------------------\n" +
                                           $"ID Transaksi : {txtIDGetOut.Text}\n" +
                                           $"ID Tarif     : {txtKodeTarif.Text}\n" +
                                           $"Biaya Parkir : {txtBiayaParkir.Text}\n" +
                                           $"Jumlah Bayar : {jumlahBayar}\n" +
                                           $"Kembalian    : {txtKembalian.Text}\n" +
                                           $"----------------------------------------------------------------------------\n" +
                                           $"Terima kasih telah mempercayakan kendaraan Anda kepada kami.\n" +
                                           $"Credit To Andi Alfian Rusani @2025";

                    MessageBox.Show(ticketDetails, "Transaksi Parkir", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Menghapus data kendaraan dari tabel tbl_parkingIn
                    string queryDelete = "DELETE FROM tbl_parkingIn WHERE Kode_parkir = @KodeParkir";
                    using (SqlCommand cmdDelete = new SqlCommand(queryDelete, conn))
                    {
                        cmdDelete.Parameters.AddWithValue("@KodeParkir", txtKarcisParkir.Text);
                        cmdDelete.ExecuteNonQuery();
                    }
                }

                // Refresh tampilan data kendaraan dan reset form
                TampilDataKendaraan();
                dataKendaraan.Refresh();
                Clear();
                txtKarcisParkir.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void FormGateOut_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnBuka_Click(sender, e);
                e.Handled = true; 
            }
            else if (e.KeyCode == Keys.F1)
            {
                btnHitungBiaya_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F2)
            {
                btnHitungPembayaran_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F3)
            {
                btnDenda_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnClose_Click(sender, e);
            }
        }
    }
}
