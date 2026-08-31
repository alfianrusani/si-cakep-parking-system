namespace Aplikasi_Parkir
{
    partial class MenuUtama
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStripParkir = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLogin = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuManager = new System.Windows.Forms.ToolStripMenuItem();
            this.menuInformasiPengguna = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAreaParkir = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTarif = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDenda = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTransaksi = new System.Windows.Forms.ToolStripMenuItem();
            this.menuGateIn = new System.Windows.Forms.ToolStripMenuItem();
            this.menuGateOut = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLogParkir = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLaporan = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLpTransaksi = new System.Windows.Forms.ToolStripMenuItem();
            this.laporanDenda = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripParkir.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStripParkir
            // 
            this.menuStripParkir.BackgroundImage = global::Aplikasi_Parkir.Properties.Resources.Garmbar_Parkir;
            this.menuStripParkir.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuManager,
            this.menuTransaksi,
            this.menuLaporan});
            this.menuStripParkir.Location = new System.Drawing.Point(0, 0);
            this.menuStripParkir.Name = "menuStripParkir";
            this.menuStripParkir.Size = new System.Drawing.Size(613, 24);
            this.menuStripParkir.TabIndex = 0;
            this.menuStripParkir.Text = "menuStrip1";
            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuLogin,
            this.menuLogout,
            this.menuExit});
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(37, 20);
            this.menuFile.Text = "File";
            // 
            // menuLogin
            // 
            this.menuLogin.Name = "menuLogin";
            this.menuLogin.Size = new System.Drawing.Size(112, 22);
            this.menuLogin.Text = "Login";
            this.menuLogin.Click += new System.EventHandler(this.menuLogin_Click);
            // 
            // menuLogout
            // 
            this.menuLogout.Name = "menuLogout";
            this.menuLogout.Size = new System.Drawing.Size(112, 22);
            this.menuLogout.Text = "Logout";
            this.menuLogout.Click += new System.EventHandler(this.menuLogout_Click);
            // 
            // menuExit
            // 
            this.menuExit.Name = "menuExit";
            this.menuExit.Size = new System.Drawing.Size(112, 22);
            this.menuExit.Text = "Exit";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            // 
            // menuManager
            // 
            this.menuManager.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuInformasiPengguna,
            this.menuAreaParkir,
            this.menuTarif,
            this.menuDenda});
            this.menuManager.Name = "menuManager";
            this.menuManager.Size = new System.Drawing.Size(66, 20);
            this.menuManager.Text = "Manager";
            // 
            // menuInformasiPengguna
            // 
            this.menuInformasiPengguna.Name = "menuInformasiPengguna";
            this.menuInformasiPengguna.Size = new System.Drawing.Size(171, 22);
            this.menuInformasiPengguna.Text = "Setting Pengguna";
            this.menuInformasiPengguna.Click += new System.EventHandler(this.menuInformasiPengguna_Click);
            // 
            // menuAreaParkir
            // 
            this.menuAreaParkir.Name = "menuAreaParkir";
            this.menuAreaParkir.Size = new System.Drawing.Size(171, 22);
            this.menuAreaParkir.Text = "Setting Area Parkir";
            this.menuAreaParkir.Click += new System.EventHandler(this.menuAreaParkir_Click);
            // 
            // menuTarif
            // 
            this.menuTarif.Name = "menuTarif";
            this.menuTarif.Size = new System.Drawing.Size(171, 22);
            this.menuTarif.Text = "Setting Tarif";
            this.menuTarif.Click += new System.EventHandler(this.menuTarif_Click);
            // 
            // menuDenda
            // 
            this.menuDenda.Name = "menuDenda";
            this.menuDenda.Size = new System.Drawing.Size(171, 22);
            this.menuDenda.Text = "Setting Denda";
            this.menuDenda.Click += new System.EventHandler(this.menuDenda_Click);
            // 
            // menuTransaksi
            // 
            this.menuTransaksi.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuGateIn,
            this.menuGateOut,
            this.menuLogParkir});
            this.menuTransaksi.Name = "menuTransaksi";
            this.menuTransaksi.Size = new System.Drawing.Size(66, 20);
            this.menuTransaksi.Text = "Transaksi";
            // 
            // menuGateIn
            // 
            this.menuGateIn.Name = "menuGateIn";
            this.menuGateIn.Size = new System.Drawing.Size(127, 22);
            this.menuGateIn.Text = "Gate In";
            this.menuGateIn.Click += new System.EventHandler(this.menuGateIn_Click);
            // 
            // menuGateOut
            // 
            this.menuGateOut.Name = "menuGateOut";
            this.menuGateOut.Size = new System.Drawing.Size(127, 22);
            this.menuGateOut.Text = "Gate Out";
            this.menuGateOut.Click += new System.EventHandler(this.menuGateOut_Click);
            // 
            // menuLogParkir
            // 
            this.menuLogParkir.Name = "menuLogParkir";
            this.menuLogParkir.Size = new System.Drawing.Size(127, 22);
            this.menuLogParkir.Text = "Log Parkir";
            this.menuLogParkir.Click += new System.EventHandler(this.menuLogParkir_Click);
            // 
            // menuLaporan
            // 
            this.menuLaporan.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuLpTransaksi,
            this.laporanDenda});
            this.menuLaporan.Name = "menuLaporan";
            this.menuLaporan.Size = new System.Drawing.Size(62, 20);
            this.menuLaporan.Text = "Laporan";
            // 
            // menuLpTransaksi
            // 
            this.menuLpTransaksi.Name = "menuLpTransaksi";
            this.menuLpTransaksi.Size = new System.Drawing.Size(167, 22);
            this.menuLpTransaksi.Text = "Laporan Transaksi";
            this.menuLpTransaksi.Click += new System.EventHandler(this.menuLpTransaksi_Click);
            // 
            // laporanDenda
            // 
            this.laporanDenda.Name = "laporanDenda";
            this.laporanDenda.Size = new System.Drawing.Size(167, 22);
            this.laporanDenda.Text = "Laporan Denda";
            this.laporanDenda.Click += new System.EventHandler(this.laporanDenda_Click);
            // 
            // MenuUtama
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(613, 331);
            this.Controls.Add(this.menuStripParkir);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStripParkir;
            this.Name = "MenuUtama";
            this.Text = "Menu Utama";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MenuUtama_Load);
            this.menuStripParkir.ResumeLayout(false);
            this.menuStripParkir.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripParkir;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuGateIn;
        private System.Windows.Forms.ToolStripMenuItem menuGateOut;
        private System.Windows.Forms.ToolStripMenuItem menuLpTransaksi;
        public System.Windows.Forms.ToolStripMenuItem menuLogin;
        public System.Windows.Forms.ToolStripMenuItem menuLogout;
        public System.Windows.Forms.ToolStripMenuItem menuExit;
        public System.Windows.Forms.ToolStripMenuItem menuInformasiPengguna;
        public System.Windows.Forms.ToolStripMenuItem menuAreaParkir;
        public System.Windows.Forms.ToolStripMenuItem menuTarif;
        public System.Windows.Forms.ToolStripMenuItem menuManager;
        public System.Windows.Forms.ToolStripMenuItem menuTransaksi;
        public System.Windows.Forms.ToolStripMenuItem menuLaporan;
        private System.Windows.Forms.ToolStripMenuItem menuDenda;
        private System.Windows.Forms.ToolStripMenuItem menuLogParkir;
        private System.Windows.Forms.ToolStripMenuItem laporanDenda;
    }
}