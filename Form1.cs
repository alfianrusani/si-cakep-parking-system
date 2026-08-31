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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Aplikasi_Parkir
{
    public partial class FormLogin : Form
    {
        Connect Konn = new Connect();
        public FormLogin()
        {
            InitializeComponent();
            this.MdiParent = Application.OpenForms["MenuUtama"];
        }

        public void SetLoginCredentials(string username, string password)
        {
            txtUsername.Text = username;
            txtPassword.Text = password;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username dan Password harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();

                string query = "SELECT * FROM Tbl_user WHERE Username = @Username AND Password_user = @PassUser";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@PassUser", txtPassword.Text);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string levelUser = reader["Level_user"].ToString();
                    MessageBox.Show("Login berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Buka form menu utama
                    MenuUtama menu = (MenuUtama)this.MdiParent;
                    menu.UpdateMenuAccess(levelUser); // Atur menu berdasarkan level user
                    menu.Show();

                    this.Close(); // Sembunyikan form login
                }
                else
                {
                    MessageBox.Show("Username atau Password salah!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            cbxShow.CheckedChanged += cbxShow_CheckedChanged;
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            {
                string connectionString = @"Data Source=DESKTOP-PEMFA9Q\SQLEXPRESS;
                                    Initial Catalog=DB_Parkir;
                                    Integrated Security=True;"; 
                int userCount = 0;

                string query = "SELECT COUNT(*) FROM Tbl_user WHERE ID_user LIKE 'MN%'";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            userCount = (int)cmd.ExecuteScalar();
                        }
                    }

                    if (userCount > 1)
                    {
                        MessageBox.Show("Jumlah Admin Level Pengelola Sudah Memenuhi", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; 
                    }

                    this.Hide(); 
                    Form_SignUp frmSignUp = new Form_SignUp();
                    frmSignUp.MdiParent = this.MdiParent; 
                    frmSignUp.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cbxShow_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxShow.Checked)
            {
                txtPassword.UseSystemPasswordChar = false; // Menampilkan teks
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true; // Menyembunyikan teks (mode password)
            }
        }
    }
}
