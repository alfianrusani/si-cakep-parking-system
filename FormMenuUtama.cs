using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aplikasi_Parkir
{
    public partial class MenuUtama : Form
    {
        public static MenuUtama menu;

        public MenuUtama()
        {
            InitializeComponent();
            menu = this;
        }

        public void MenuTidakAktif()
        {
            menuLogin.Enabled = true;
            menuLogout.Enabled = false;
            menuTransaksi.Enabled = false;
            menuLaporan.Enabled = false;
            menuManager.Enabled = false;
            menu = this;
        }

        public void UpdateMenuAccess(string levelUser)
        {
            menuLogin.Enabled = true;
            menuLogout.Enabled = false;
            menuTransaksi.Enabled = false;
            menuLaporan.Enabled = false;
            menuManager.Enabled = false;

            // Sesuaikan akses berdasarkan level user
            if (levelUser == "Pengelola Pasar")
            {
                menuLogin.Enabled = false;  // Pengelola pasar tidak bisa login
                menuLogout.Enabled = true;  // Pengelola pasar bisa logout
                menuTransaksi.Enabled = false; // Pengelola pasar tidak bisa transaksi
                menuLaporan.Enabled = true;  // Pengelola pasar bisa melihat laporan
                menuManager.Enabled = true;  // Pengelola pasar bisa mengelola manajer
            }
            else if (levelUser == "Admin Parkir")
            {
                menuLogin.Enabled = false;  // Admin Parkir tidak bisa login
                menuLogout.Enabled = true;  // Admin Parkir bisa logout
                menuTransaksi.Enabled = true;  // Admin Parkir bisa transaksi
                menuLaporan.Enabled = false; // Admin Parkir tidak bisa melihat laporan
                menuManager.Enabled = false; // Admin Parkir tidak bisa mengelola manajer
            }
        }

        private void ShowFormLogin()
        {
            // Cek apakah form login sudah terbuka
            FormLogin frmLogin = null;

            // Cari form login di daftar form yang sudah dibuka
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is FormLogin)
                {
                    frmLogin = (FormLogin)openForm;
                    break;
                }
            }

            // Jika form login belum ada, buat yang baru
            if (frmLogin == null)
            {
                frmLogin = new FormLogin
                {
                    MdiParent = this // Set form utama sebagai parent
                };
                frmLogin.Show();
            }
            else
            {
                // Aktifkan form login yang sudah ada
                frmLogin.Activate();
                frmLogin.BringToFront();
            }
        }

        private void MenuUtama_Load(object sender, EventArgs e)
        {
            MenuTidakAktif(); 
        }

        private void menuLogin_Click(object sender, EventArgs e)
        {
            FormLogin frmLogin = new FormLogin();
            frmLogin.MdiParent = this;
            frmLogin.Show();
        }

        private void menuLogout_Click(object sender, EventArgs e)
        {
            // Tampilkan notifikasi logout
            MessageBox.Show("Anda telah logout.", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Tutup semua form child
            foreach (Form childForm in this.MdiChildren)
            {
                childForm.Close();
            }

            // Tampilkan kembali form login
            ShowFormLogin();

            // Nonaktifkan menu utama
            MenuTidakAktif();
        }


        private void menuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();  
        }

        private void menuInformasiPengguna_Click(object sender, EventArgs e)
        {
            FormPengguna frmInfoPengguna = new FormPengguna();
            frmInfoPengguna.MdiParent = this;
            frmInfoPengguna.Show();
        }

        private void menuGateIn_Click(object sender, EventArgs e)
        {
            FormGateIn gateInForm = new FormGateIn();
            gateInForm.MdiParent = this; // Atur sebagai child form jika menggunakan MDI
            gateInForm.Show();
        }

        private void menuGateOut_Click(object sender, EventArgs e)
        {
            FormGateOut gateOutForm = new FormGateOut();
            gateOutForm.MdiParent = this; // Atur sebagai child form jika menggunakan MDI
            gateOutForm.Show();
        }

        private void menuTarif_Click(object sender, EventArgs e)
        {
            FormTarif frmTarif = new FormTarif();
            frmTarif.MdiParent = this;
            frmTarif.Show();
        }

        private void menuAreaParkir_Click(object sender, EventArgs e)
        {
            FormGate frmGate = new FormGate();
            frmGate.MdiParent = this;
            frmGate.Show();
        }

        private void menuDenda_Click(object sender, EventArgs e)
        {
            FormDenda frmDenda = new FormDenda();
            frmDenda.MdiParent = this;
            frmDenda.Show();
        }

        private void menuLogParkir_Click(object sender, EventArgs e)
        {
            Form_LogParkir frmLogParkir = new Form_LogParkir();
            frmLogParkir.MdiParent = this;
            frmLogParkir.Show();
        }

        private void menuLpTransaksi_Click(object sender, EventArgs e)
        {
            Form_GateReport frmReport = new Form_GateReport();
            frmReport.MdiParent = this;
            frmReport.Show();
        }

        private void laporanDenda_Click(object sender, EventArgs e)
        {
            Form_KendaraanDenda frmKendDenda = new Form_KendaraanDenda();
            frmKendDenda.MdiParent = this;
            frmKendDenda.Show();
        }
    }
}
