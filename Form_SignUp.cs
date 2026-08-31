using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Aplikasi_Parkir
{  
    public partial class Form_SignUp : Form
    {
        private Dictionary<TextBox, string> placeholders = new Dictionary<TextBox, string>();

        public FormLogin frmLogin;

        Connect Konn = new Connect();

        public Form_SignUp()
        {
            InitializeComponent();
        }

        private void Form_SignUp_Load(object sender, EventArgs e)
        {
            // Atur placeholder
            ApplyPlaceHolder(txtUsername, "Username Tidak Lebih Dari 10 Karakter");
            ApplyPlaceHolder(txtPassword, "Password Tidak Lebih Dari 10 Karakter");
            ApplyPlaceHolder(txtLevel, "Otomatis Terisi");

            // Atur mode awal untuk password
            txtPassword.UseSystemPasswordChar = false;

            // Sambungkan event handler untuk TextChanged pada ID User
            txtID_user.TextChanged += txtID_user_TextChanged;
        }

        private void ApplyPlaceHolder(TextBox textBox, string placeHolderText)
        {
            placeholders[textBox] = placeHolderText;

            textBox.Text = placeHolderText;
            textBox.ForeColor = Color.Gray;

            textBox.Enter += (s, e) =>
            {
                if (textBox.Text == placeHolderText)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeHolderText;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

        private void txtID_user_TextChanged(object sender, EventArgs e)
        {
            string idUser = txtID_user.Text;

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
                txtLevel.Text = "Otomatis terisi"; // Kosongkan jika tidak sesuai
            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            // Validasi input awal
            if (!ValidateInput()) return;

            // Validasi ID User dan Level
            if (string.IsNullOrWhiteSpace(txtLevel.Text))
            {
                MessageBox.Show("ID User tidak valid", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = Konn.GetConn())
                {
                    conn.Open();

                    if (IsDuplicateEntry(conn, txtID_user.Text, txtUsername.Text))
                    {
                        MessageBox.Show("ID User atau Username sudah terdaftar!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Query untuk menyimpan data ke tabel
                    string query = "INSERT INTO Tbl_user (ID_User, ID_karyawan, Nama_user, Alamat, No_telepon, Username, Password_user, Level_user) " +
                                   "VALUES (@IDUser, @IDKaryawan, @NamaUser, @Alamat, @No_telepon, @Username, @PassUser, @LevUser)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Parameter untuk query
                    cmd.Parameters.AddWithValue("@IDUser", txtID_user.Text);
                    cmd.Parameters.AddWithValue("@IDKaryawan", txtIDKaryawan.Text);
                    cmd.Parameters.AddWithValue("@NamaUser", txtNama_user.Text);
                    cmd.Parameters.AddWithValue("@Alamat", txtAlamat.Text);
                    cmd.Parameters.AddWithValue("@No_telepon", txtNoWA.Text);
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@PassUser", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@LevUser", txtLevel.Text);

                    // Eksekusi query
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data berhasil disimpan", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Buka form login dengan username dan password yang diisi sebelumnya
                    this.Hide();
                    FormLogin frmLogin = new FormLogin
                    {
                        MdiParent = this.MdiParent
                    };
                    frmLogin.SetLoginCredentials(txtUsername.Text, txtPassword.Text);
                    frmLogin.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            // Validasi field kosong
            if (string.IsNullOrWhiteSpace(txtID_user.Text) ||
                string.IsNullOrWhiteSpace(txtIDKaryawan.Text) ||
                string.IsNullOrWhiteSpace(txtNama_user.Text) ||
                string.IsNullOrWhiteSpace(txtAlamat.Text) ||
                string.IsNullOrWhiteSpace(txtNoWA.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Harus mengisi semua field!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            foreach (var textBox in placeholders.Keys)
            {
                if (string.IsNullOrWhiteSpace(textBox.Text) || textBox.Text == placeholders[textBox])
                {
                    MessageBox.Show($"Harap isi Username dan Password dengan benar!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            // Validasi panjang teks
            if (txtUsername.Text.Length > 10)
            {
                MessageBox.Show("Username tidak boleh lebih dari 10 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtPassword.Text.Length > 10)
            {
                MessageBox.Show("Password tidak boleh lebih dari 10 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validasi nomor telepon
            if (!txtNoWA.Text.All(char.IsDigit))
            {
                MessageBox.Show("Nomor telepon harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool IsDuplicateEntry(SqlConnection conn, string idUser, string username)
        {
            string query = "SELECT COUNT(*) FROM Tbl_user WHERE ID_User = @IDUser OR Username = @Username";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@IDUser", idUser);
            cmd.Parameters.AddWithValue("@Username", username);

            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }

        private void cbxShow_CheckedChanged(object sender, EventArgs e)
        {
            if (txtPassword.Text != "Password Tidak Lebih Dari 10 Karakter")
            {
                txtPassword.UseSystemPasswordChar = !cbxShow.Checked;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide(); // Menutup FormSignUp
                          // Menampilkan kembali FormLogin
            FormLogin frmLogin = Application.OpenForms["FormLogin"] as FormLogin;
            if (frmLogin == null)
            {
                frmLogin = new FormLogin();
                frmLogin.MdiParent = this.MdiParent;
                frmLogin.Show();
            }
            else
            {
                frmLogin.Activate(); // Jika sudah terbuka, aktifkan FormLogin yang sudah ada
            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Password Tidak Lebih Dari 10 Karakter")
            {
                txtPassword.Text = string.Empty; // Kosongkan placeholder
                txtPassword.UseSystemPasswordChar = true; // Aktifkan masking
                txtPassword.ForeColor = Color.Black; // Ubah warna teks menjadi hitam
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.UseSystemPasswordChar = false; // Nonaktifkan masking
                txtPassword.Text = "Password Tidak Lebih Dari 10 Karakter"; // Tampilkan placeholder
                txtPassword.ForeColor = Color.Gray; // Ubah warna teks menjadi abu-abu
            }
        }
    }
}
