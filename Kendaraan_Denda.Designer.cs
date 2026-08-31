namespace Aplikasi_Parkir
{
    partial class Kendaraan_Denda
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
            this.lblGate = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtKembalian = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpTanggalMasuk = new System.Windows.Forms.DateTimePicker();
            this.btnHitungPembayaran = new System.Windows.Forms.Button();
            this.gbFreeParkir = new System.Windows.Forms.GroupBox();
            this.dataKendaraanDenda = new System.Windows.Forms.DataGridView();
            this.txtBayar = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtBiayaDenda = new System.Windows.Forms.TextBox();
            this.txtKodeTarif = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtNo_KTP = new System.Windows.Forms.TextBox();
            this.txtPlatNomor = new System.Windows.Forms.TextBox();
            this.txtIDTrans_Denda = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnBuka = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.gbFreeParkir.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataKendaraanDenda)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblGate
            // 
            this.lblGate.BackColor = System.Drawing.SystemColors.Info;
            this.lblGate.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblGate.Font = new System.Drawing.Font("Tahoma", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGate.Location = new System.Drawing.Point(236, 400);
            this.lblGate.Name = "lblGate";
            this.lblGate.Size = new System.Drawing.Size(121, 37);
            this.lblGate.TabIndex = 69;
            this.lblGate.Text = "GATE A";
            this.lblGate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Indigo;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(231, 450);
            this.panel1.TabIndex = 65;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Aplikasi_Parkir.Properties.Resources.Parkir_masuk;
            this.pictureBox1.Location = new System.Drawing.Point(11, 103);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(205, 219);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(3, 423);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(212, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "@Copyright Andi Alfian Rusani 2025";
            // 
            // txtKembalian
            // 
            this.txtKembalian.Enabled = false;
            this.txtKembalian.Location = new System.Drawing.Point(120, 153);
            this.txtKembalian.Name = "txtKembalian";
            this.txtKembalian.ReadOnly = true;
            this.txtKembalian.Size = new System.Drawing.Size(196, 20);
            this.txtKembalian.TabIndex = 67;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(17, 156);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(56, 13);
            this.label9.TabIndex = 66;
            this.label9.Text = "Kembalian";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.dtpTanggalMasuk);
            this.panel2.Controls.Add(this.btnHitungPembayaran);
            this.panel2.Controls.Add(this.txtKembalian);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.gbFreeParkir);
            this.panel2.Controls.Add(this.txtBayar);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.txtBiayaDenda);
            this.panel2.Controls.Add(this.txtKodeTarif);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Location = new System.Drawing.Point(236, 140);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(674, 243);
            this.panel2.TabIndex = 68;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(76, 11);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(81, 13);
            this.label8.TabIndex = 75;
            this.label8.Text = "Tanggal Masuk";
            // 
            // dtpTanggalMasuk
            // 
            this.dtpTanggalMasuk.CustomFormat = "dd MMMM yyyy";
            this.dtpTanggalMasuk.Enabled = false;
            this.dtpTanggalMasuk.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTanggalMasuk.Location = new System.Drawing.Point(182, 7);
            this.dtpTanggalMasuk.Name = "dtpTanggalMasuk";
            this.dtpTanggalMasuk.Size = new System.Drawing.Size(134, 20);
            this.dtpTanggalMasuk.TabIndex = 73;
            // 
            // btnHitungPembayaran
            // 
            this.btnHitungPembayaran.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnHitungPembayaran.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHitungPembayaran.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnHitungPembayaran.Location = new System.Drawing.Point(19, 191);
            this.btnHitungPembayaran.Name = "btnHitungPembayaran";
            this.btnHitungPembayaran.Size = new System.Drawing.Size(297, 45);
            this.btnHitungPembayaran.TabIndex = 74;
            this.btnHitungPembayaran.Text = "F1/Input Pembayaran";
            this.btnHitungPembayaran.UseVisualStyleBackColor = false;
            this.btnHitungPembayaran.Click += new System.EventHandler(this.btnHitungPembayaran_Click);
            // 
            // gbFreeParkir
            // 
            this.gbFreeParkir.BackColor = System.Drawing.SystemColors.Control;
            this.gbFreeParkir.Controls.Add(this.dataKendaraanDenda);
            this.gbFreeParkir.Location = new System.Drawing.Point(339, 17);
            this.gbFreeParkir.Name = "gbFreeParkir";
            this.gbFreeParkir.Size = new System.Drawing.Size(324, 219);
            this.gbFreeParkir.TabIndex = 62;
            this.gbFreeParkir.TabStop = false;
            this.gbFreeParkir.Text = "Data Kendaraan Denda";
            // 
            // dataKendaraanDenda
            // 
            this.dataKendaraanDenda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataKendaraanDenda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataKendaraanDenda.Location = new System.Drawing.Point(3, 16);
            this.dataKendaraanDenda.Name = "dataKendaraanDenda";
            this.dataKendaraanDenda.Size = new System.Drawing.Size(318, 200);
            this.dataKendaraanDenda.TabIndex = 0;
            // 
            // txtBayar
            // 
            this.txtBayar.Location = new System.Drawing.Point(120, 114);
            this.txtBayar.Name = "txtBayar";
            this.txtBayar.Size = new System.Drawing.Size(196, 20);
            this.txtBayar.TabIndex = 58;
            this.txtBayar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Kendaraan_Denda_KeyDown);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(17, 117);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(69, 13);
            this.label11.TabIndex = 57;
            this.label11.Text = "Jumlah Uang";
            // 
            // txtBiayaDenda
            // 
            this.txtBiayaDenda.Enabled = false;
            this.txtBiayaDenda.Location = new System.Drawing.Point(120, 73);
            this.txtBiayaDenda.Name = "txtBiayaDenda";
            this.txtBiayaDenda.ReadOnly = true;
            this.txtBiayaDenda.Size = new System.Drawing.Size(196, 20);
            this.txtBiayaDenda.TabIndex = 7;
            // 
            // txtKodeTarif
            // 
            this.txtKodeTarif.Location = new System.Drawing.Point(120, 33);
            this.txtKodeTarif.Name = "txtKodeTarif";
            this.txtKodeTarif.Size = new System.Drawing.Size(196, 20);
            this.txtKodeTarif.TabIndex = 6;
            this.txtKodeTarif.TextChanged += new System.EventHandler(this.txtKodeTarif_TextChanged);
            this.txtKodeTarif.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Kendaraan_Denda_KeyDown);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(17, 76);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Biaya Denda";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(17, 36);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "ID Denda";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Maroon;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(809, 396);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(99, 41);
            this.btnClose.TabIndex = 70;
            this.btnClose.Text = "Esc/CLOSE";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtNo_KTP);
            this.groupBox1.Controls.Add(this.txtPlatNomor);
            this.groupBox1.Controls.Add(this.txtIDTrans_Denda);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(237, 42);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(673, 79);
            this.groupBox1.TabIndex = 67;
            this.groupBox1.TabStop = false;
            // 
            // txtNo_KTP
            // 
            this.txtNo_KTP.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNo_KTP.Location = new System.Drawing.Point(409, 24);
            this.txtNo_KTP.MaxLength = 16;
            this.txtNo_KTP.Name = "txtNo_KTP";
            this.txtNo_KTP.Size = new System.Drawing.Size(257, 37);
            this.txtNo_KTP.TabIndex = 5;
            this.txtNo_KTP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNo_KTP.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Kendaraan_Denda_KeyDown);
            // 
            // txtPlatNomor
            // 
            this.txtPlatNomor.Location = new System.Drawing.Point(83, 44);
            this.txtPlatNomor.Name = "txtPlatNomor";
            this.txtPlatNomor.Size = new System.Drawing.Size(196, 20);
            this.txtPlatNomor.TabIndex = 4;
            this.txtPlatNomor.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Kendaraan_Denda_KeyDown);
            // 
            // txtIDTrans_Denda
            // 
            this.txtIDTrans_Denda.Enabled = false;
            this.txtIDTrans_Denda.Location = new System.Drawing.Point(83, 19);
            this.txtIDTrans_Denda.Name = "txtIDTrans_Denda";
            this.txtIDTrans_Denda.ReadOnly = true;
            this.txtIDTrans_Denda.Size = new System.Drawing.Size(196, 20);
            this.txtIDTrans_Denda.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Location = new System.Drawing.Point(301, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 37);
            this.label5.TabIndex = 2;
            this.label5.Text = "Nomor KTP";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(5, 47);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Nomor Plat";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "ID Transaksi";
            // 
            // btnBuka
            // 
            this.btnBuka.BackColor = System.Drawing.Color.Indigo;
            this.btnBuka.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuka.ForeColor = System.Drawing.Color.White;
            this.btnBuka.Location = new System.Drawing.Point(524, 396);
            this.btnBuka.Name = "btnBuka";
            this.btnBuka.Size = new System.Drawing.Size(176, 41);
            this.btnBuka.TabIndex = 72;
            this.btnBuka.Text = "Enter/BUKA PORTAL";
            this.btnBuka.UseVisualStyleBackColor = false;
            this.btnBuka.Click += new System.EventHandler(this.btnBuka_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(520, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 24);
            this.label2.TabIndex = 66;
            this.label2.Text = "Form Denda";
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Maroon;
            this.btnDelete.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(706, 396);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(99, 41);
            this.btnDelete.TabIndex = 73;
            this.btnDelete.Text = "Del/CLEAR";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // Kendaraan_Denda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(918, 450);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblGate);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnBuka);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Kendaraan_Denda";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kendaraan_Denda";
            this.Load += new System.EventHandler(this.Kendaraan_Denda_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Kendaraan_Denda_KeyDown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.gbFreeParkir.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataKendaraanDenda)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblGate;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtKembalian;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox gbFreeParkir;
        private System.Windows.Forms.DataGridView dataKendaraanDenda;
        private System.Windows.Forms.TextBox txtBayar;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtBiayaDenda;
        private System.Windows.Forms.TextBox txtKodeTarif;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtNo_KTP;
        private System.Windows.Forms.TextBox txtPlatNomor;
        private System.Windows.Forms.TextBox txtIDTrans_Denda;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnBuka;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnHitungPembayaran;
        private System.Windows.Forms.DateTimePicker dtpTanggalMasuk;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnDelete;
    }
}