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
    public partial class User_Search : Form
    {
        private SqlCommand cmd;
        private DataSet ds;
        private SqlDataAdapter da;

        Connect Konn = new Connect();
        public User_Search(FormPengguna formInfoPengguna)
        {
            InitializeComponent();
            TampilInfoUser();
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
                dataUser.AutoGenerateColumns = true;
                dataUser.DataSource = ds.Tables["Tbl_user"];
                dataUser.Refresh();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menampilkan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                txtCariUser.Focus();
            }
        }

        private void btnSearchUser_Click(object sender, EventArgs e)
        {
            string searchValue = txtCariUser.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchValue))
            {
                MessageBox.Show("Masukkan ID User atau Nama untuk pencarian.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlConnection conn = Konn.GetConn(); 
                conn.Open();

                string query = "SELECT ID_User, Nama_user, Alamat, No_telepon, Username, Level_user " +
                               "FROM Tbl_user " +
                               "WHERE ID_User LIKE @SearchValue OR Nama_user LIKE @SearchValue";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchValue", "%" + searchValue + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataUser.DataSource = dt;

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

        private void btnKembali_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormPengguna frmInfoPengguna = new FormPengguna
            {
                MdiParent = this.MdiParent
            };
            frmInfoPengguna.Show();
        }

        private void txtCariUser_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCariUser.Text))
            {
                TampilInfoUser();
            }
        }

        private void txtCariUser_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearchUser_Click(sender, e);
            }
        }

        private void txtCariUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                txtCariUser.Text = "";
                txtCariUser.Focus();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnKembali_Click(sender, e);
            }
        }

        private void dataUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true; // Hentikan fungsi Enter bawaan
                btnSearchUser_Click(sender, e); // Pindahkan fokus ke txtCariUser
            }
        }
    }
}
