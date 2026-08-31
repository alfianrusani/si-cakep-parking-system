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
    public partial class Form_LogParkir : Form
    {
        private SqlCommand cmd;
        private DataSet ds;
        private SqlDataAdapter da;
        private Timer timer;

        Connect Konn = new Connect();

        public Form_LogParkir()
        {
            InitializeComponent();
            TampilInfoLog();

            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            lblTimeNow.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        public void TampilInfoLog()
        {
            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();
                cmd = new SqlCommand("SELECT * FROM Tbl_LogParkir ORDER BY ID_log DESC", conn);
                ds = new DataSet();
                da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Tbl_LogParkir");
                dataParking_Log.AutoGenerateColumns = true;
                dataParking_Log.DataSource = ds.Tables["Tbl_LogParkir"];
                conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menampilkan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void Clear()
        {
            txtLogParkir.Text = "";
            txtPlat_Nomor.Text = "";
            txtWaktuLog.Text = "";
            rtxDeskripsi.Text = "";
        }

        private void btnInput_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogParkir.Text) ||
                string.IsNullOrWhiteSpace(txtPlat_Nomor.Text) ||
                string.IsNullOrWhiteSpace(rtxDeskripsi.Text))
            {
                MessageBox.Show("Harus mengisi semua field!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlConnection conn = Konn.GetConn();
                conn.Open();

                string query = "INSERT INTO Tbl_LogParkir (ID_log, Waktu_input, Nomor_plat, Deskripsi) " +
                               "VALUES (@IDLog, @Waktu, @PlatNomor, @DesLog)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@IDLog", txtLogParkir.Text);
                cmd.Parameters.AddWithValue("@Waktu", lblTimeNow.Text);
                cmd.Parameters.AddWithValue("@PlatNomor", txtPlat_Nomor.Text);
                cmd.Parameters.AddWithValue("@DesLog", rtxDeskripsi.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Data berhasil disimpan", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TampilInfoLog();
                dataParking_Log.Refresh();

                Clear();
                txtLogParkir.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtLogParkir.Text = string.Empty;
            txtPlat_Nomor.Text = string.Empty;
            txtWaktuLog.Text = string.Empty;
            rtxDeskripsi.Text = string.Empty;
            txtLogParkir.Focus();
        }

        private void btnKembali_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form_LogParkir_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1) 
            {
                btnInput_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F3)
            {
                btnClear_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape) 
            {
                btnKembali_Click(sender, e);
            }
        }
    }
}
