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

namespace Aplikasi_Parkir
{
    public partial class FormPengguna : Form
    {
        private SqlCommand cmd;
        private DataSet ds;
        private SqlDataAdapter da;
        private SqlDataReader dr;
        private Timer timer;


        Connect Konn = new Connect();

        void Clear()
        {
            txtID_user.Text = "";
            txtIDKaryawan.Text = "";
            txtNama_user.Text = "";
            txtAlamat.Text = "";
            txtNoWA.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtLevel.Text = "";
        }

        public void TampilInfoUser()
        {
            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();
                cmd = new SqlCommand("SELECT * FROM Tbl_user ORDER BY ID_user ASC", conn);
                ds = new DataSet();
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Tbl_user");
                dataPengguna.AutoGenerateColumns = true;
                dataPengguna.DataSource = ds.Tables["Tbl_user"];
                conn.Close();
            }
            
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menampilkan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public FormPengguna()
        {
            InitializeComponent();
            TampilInfoUser();

            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            lblTimeNow.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void FormPengguna_Load(object sender, EventArgs e)
        {
            txtID_user.TextChanged += txtID_user_TextChanged;
        }

        private void btnInput_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID_user.Text) ||
                string.IsNullOrWhiteSpace(txtIDKaryawan.Text) ||
                string.IsNullOrWhiteSpace(txtNama_user.Text) ||
                string.IsNullOrWhiteSpace(txtAlamat.Text) ||
                string.IsNullOrWhiteSpace(txtNoWA.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtLevel.Text))
            {
                MessageBox.Show("Harus mengisi semua field!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Harap isi Username dan Password dengan benar!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            // Validasi panjang teks untuk Username
            if (txtUsername.Text.Length > 10)
            {
                MessageBox.Show("Username tidak boleh lebih dari 10 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi panjang teks untuk Password
            if (txtPassword.Text.Length > 10)
            {
                MessageBox.Show("Password tidak boleh lebih dari 10 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi nomor telepon
            if (!txtNoWA.Text.All(char.IsDigit))
            {
                MessageBox.Show("Nomor telepon harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();

                string query = "INSERT INTO Tbl_user (ID_User, ID_karyawan, Nama_user, Alamat, No_telepon, Username, Password_user, Level_user) " +
                               "VALUES (@IDUser, @IDKaryawan, @NamaUser, @Alamat, @NoTelepon, @Username, @PassUser, @LevUser)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@IDUser", txtID_user.Text);
                cmd.Parameters.AddWithValue("@IDKaryawan", txtIDKaryawan.Text);
                cmd.Parameters.AddWithValue("@NamaUser", txtNama_user.Text);
                cmd.Parameters.AddWithValue("@Alamat", txtAlamat.Text);
                cmd.Parameters.AddWithValue("@NoTelepon", txtNoWA.Text);
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@PassUser", txtPassword.Text);
                cmd.Parameters.AddWithValue("@LevUser", txtLevel.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Data berhasil disimpan", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TampilInfoUser();
                dataPengguna.Refresh();

                Clear();
                txtID_user.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (txtID_user.Text.Trim() == "" || txtIDKaryawan.Text.Trim() == "" ||  txtNama_user.Text.Trim() == "" || txtAlamat.Text.Trim() == "" || txtNoWA.Text.Trim() == "" || txtUsername.Text.Trim() == "" || txtPassword.Text.Trim() == "" || txtLevel.Text.Trim() == "")
            {
                MessageBox.Show("Semua kolom harus diisi sebelum mengedit data.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Harap isi Username dan Password dengan benar!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Hentikan proses input jika validasi gagal
            }

            // Validasi panjang teks untuk Username
            if (txtUsername.Text.Length > 50)
            {
                MessageBox.Show("Username tidak boleh lebih dari 50 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi panjang teks untuk Password
            if (txtPassword.Text.Length > 50)
            {
                MessageBox.Show("Password tidak boleh lebih dari 50 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi nomor telepon
            if (!txtNoWA.Text.All(char.IsDigit))
            {
                MessageBox.Show("Nomor telepon harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection conn = Konn.GetConn();
            try
            {
                conn.Open();

                string query = "UPDATE Tbl_user SET Nama_user = @NamaUser, Alamat = @Alamat, No_telepon = @NoTelepon, Username = @Username, Password_user = @PassUser " +
                               "WHERE ID_User = @IDUser";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@IDUser", txtID_user.Text);
                cmd.Parameters.AddWithValue("@NamaUser", txtNama_user.Text);
                cmd.Parameters.AddWithValue("@Alamat", txtAlamat.Text);
                cmd.Parameters.AddWithValue("@NoTelepon", txtNoWA.Text);
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@PassUser", txtPassword.Text);

                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Data berhasil diedit.", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TampilInfoUser();
                    dataPengguna.Refresh();
                    Clear();
                    txtID_user.Focus();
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtID_user.Text.Trim() == "")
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
                    string query = "DELETE FROM Tbl_user WHERE ID_User = @IDUser";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@IDUser", txtID_user.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Data berhasil dihapus.", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        TampilInfoUser();
                        Clear();
                        txtID_user.Focus();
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

        private void txtID_user_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SqlConnection Conn = Konn.GetConn();
                try
                {
                    Conn.Open();

                    string query = "SELECT * FROM Tbl_user WHERE ID_User = @IDUser";
                    cmd = new SqlCommand(query, Conn);
                    cmd.Parameters.AddWithValue("@IDUser", txtID_user.Text);

                    dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtIDKaryawan.Text = dr["ID_karyawan"].ToString();
                        txtNama_user.Text = dr["Nama_user"].ToString();
                        txtAlamat.Text = dr["Alamat"].ToString();
                        txtNoWA.Text = dr["No_telepon"].ToString();
                        txtUsername.Text = dr["Username"].ToString();
                        txtPassword.Text = dr["Password_user"].ToString();
                        txtLevel.Text = dr["Level_user"].ToString();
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

        private void btnCari_Click(object sender, EventArgs e)
        {
            this.Hide();

            User_Search frmSearchUser = new User_Search(this);
            frmSearchUser.MdiParent = this.MdiParent;
            frmSearchUser.FormClosed += User_Search_FormClosed;
            frmSearchUser.Show();
        }

        private void User_Search_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }

        private void ClearAllFields()
        {
            txtID_user.Clear();
            txtIDKaryawan.Clear();
            txtNama_user.Clear();
            txtAlamat.Clear();
            txtNoWA.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtLevel.Clear();
        }

        private void txtID_user_TextChanged(object sender, EventArgs e)
        {
            string idUser = txtID_user.Text;

            if (string.IsNullOrWhiteSpace(idUser))
            {
                ClearAllFields();
                txtIDKaryawan.Enabled = true; // Aktifkan untuk input manual
                return;
            }

            if (idUser.StartsWith("MN"))
            {
                txtLevel.Text = "Pengelola Pasar"; // Jika ID diawali "MN"
            }
            else if (idUser.StartsWith("AD"))
            {
                txtLevel.Text = "Admin Parkir"; // Jika ID diawali "AD"
            }
            else
            {
                txtLevel.Text = "Otomatis terisi";
                txtIDKaryawan.ReadOnly = false;
                txtIDKaryawan.Enabled = true;// Kosongkan jika tidak sesuai
            }

            // Validasi ID User di database
            using (SqlConnection conn = Konn.GetConn())
            {
                try
                {
                    conn.Open();

                    string query = "SELECT ID_karyawan FROM Tbl_user WHERE ID_User = @IDUser";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@IDUser", idUser);

                    object result = cmd.ExecuteScalar(); // Ambil satu nilai

                    if (result != null)
                    {
                        txtIDKaryawan.Text = result.ToString();
                        txtIDKaryawan.Enabled = false; // Kunci TextBox ID Karyawan
                    }
                    else
                    {
                        txtIDKaryawan.Clear();
                        txtIDKaryawan.Enabled = true; // Buka TextBox ID Karyawan
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Terjadi kesalahan saat memeriksa ID User: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClearUser_Click(object sender, EventArgs e)
        {
            txtID_user.Text = string.Empty;
            txtIDKaryawan.Text = string.Empty;
            txtNama_user.Text = string.Empty;
            txtAlamat.Text = string.Empty;
            txtNoWA.Text = string.Empty;
            txtUsername.Text = string.Empty;
            txtPassword.Text = string.Empty;
            txtLevel.Text = string.Empty;
            txtID_user.Focus();
        }

        private void FormPengguna_KeyDown(object sender, KeyEventArgs e)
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

        private void FormPengguna_FormClosed(object sender, FormClosedEventArgs e)
        {
            SqlConnection conn = Konn.GetConn();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close(); // Pastikan koneksi ditutup
            }
        }
    }
}
