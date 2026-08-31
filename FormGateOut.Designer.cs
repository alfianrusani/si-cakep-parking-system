namespace Aplikasi_Parkir
{
    partial class FormGateOut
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
            this.txtIDGetOut = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtKarcisParkir = new System.Windows.Forms.TextBox();
            this.txtBiayaParkir = new System.Windows.Forms.TextBox();
            this.txtPlatNomor = new System.Windows.Forms.TextBox();
            this.txtBayar = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnHitungBiaya = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtLamaParkir = new System.Windows.Forms.TextBox();
            this.gbFreeParkir = new System.Windows.Forms.GroupBox();
            this.dataKendaraan = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblGate = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnBuka = new System.Windows.Forms.Button();
            this.txtKendaraan = new System.Windows.Forms.TextBox();
            this.txtKodeTarif = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnDenda = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnHitungPembayaran = new System.Windows.Forms.Button();
            this.txtKembalian = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbFreeParkir.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataKendaraan)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtIDGetOut
            // 
            this.txtIDGetOut.Enabled = false;
            this.txtIDGetOut.Location = new System.Drawing.Point(83, 19);
            this.txtIDGetOut.Name = "txtIDGetOut";
            this.txtIDGetOut.ReadOnly = true;
            this.txtIDGetOut.Size = new System.Drawing.Size(196, 20);
            this.txtIDGetOut.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Location = new System.Drawing.Point(301, 19);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 45);
            this.label5.TabIndex = 2;
            this.label5.Text = "Kode Karcis Kendaraan";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(17, 131);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(63, 13);
            this.label10.TabIndex = 55;
            this.label10.Text = "Biaya Parkir";
            // 
            // txtKarcisParkir
            // 
            this.txtKarcisParkir.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKarcisParkir.Location = new System.Drawing.Point(409, 19);
            this.txtKarcisParkir.MaxLength = 11;
            this.txtKarcisParkir.Name = "txtKarcisParkir";
            this.txtKarcisParkir.Size = new System.Drawing.Size(257, 47);
            this.txtKarcisParkir.TabIndex = 5;
            this.txtKarcisParkir.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtKarcisParkir.TextChanged += new System.EventHandler(this.txtKarcisParkir_TextChanged);
            this.txtKarcisParkir.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormGateOut_KeyDown);
            // 
            // txtBiayaParkir
            // 
            this.txtBiayaParkir.Enabled = false;
            this.txtBiayaParkir.Location = new System.Drawing.Point(120, 128);
            this.txtBiayaParkir.Name = "txtBiayaParkir";
            this.txtBiayaParkir.ReadOnly = true;
            this.txtBiayaParkir.Size = new System.Drawing.Size(196, 20);
            this.txtBiayaParkir.TabIndex = 56;
            // 
            // txtPlatNomor
            // 
            this.txtPlatNomor.Enabled = false;
            this.txtPlatNomor.Location = new System.Drawing.Point(83, 44);
            this.txtPlatNomor.Name = "txtPlatNomor";
            this.txtPlatNomor.ReadOnly = true;
            this.txtPlatNomor.Size = new System.Drawing.Size(196, 20);
            this.txtPlatNomor.TabIndex = 4;
            // 
            // txtBayar
            // 
            this.txtBayar.Location = new System.Drawing.Point(120, 165);
            this.txtBayar.Name = "txtBayar";
            this.txtBayar.Size = new System.Drawing.Size(196, 20);
            this.txtBayar.TabIndex = 58;
            this.txtBayar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormGateOut_KeyDown);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(17, 168);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(69, 13);
            this.label11.TabIndex = 57;
            this.label11.Text = "Jumlah Uang";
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
            // btnHitungBiaya
            // 
            this.btnHitungBiaya.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnHitungBiaya.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHitungBiaya.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnHitungBiaya.Location = new System.Drawing.Point(339, 191);
            this.btnHitungBiaya.Name = "btnHitungBiaya";
            this.btnHitungBiaya.Size = new System.Drawing.Size(158, 45);
            this.btnHitungBiaya.TabIndex = 60;
            this.btnHitungBiaya.Text = "F1/Hitung Biaya";
            this.btnHitungBiaya.UseVisualStyleBackColor = false;
            this.btnHitungBiaya.Click += new System.EventHandler(this.btnHitungBiaya_Click);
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
            // txtLamaParkir
            // 
            this.txtLamaParkir.Enabled = false;
            this.txtLamaParkir.Location = new System.Drawing.Point(120, 91);
            this.txtLamaParkir.Name = "txtLamaParkir";
            this.txtLamaParkir.ReadOnly = true;
            this.txtLamaParkir.Size = new System.Drawing.Size(196, 20);
            this.txtLamaParkir.TabIndex = 65;
            // 
            // gbFreeParkir
            // 
            this.gbFreeParkir.BackColor = System.Drawing.SystemColors.Control;
            this.gbFreeParkir.Controls.Add(this.dataKendaraan);
            this.gbFreeParkir.Location = new System.Drawing.Point(339, 17);
            this.gbFreeParkir.Name = "gbFreeParkir";
            this.gbFreeParkir.Size = new System.Drawing.Size(324, 171);
            this.gbFreeParkir.TabIndex = 62;
            this.gbFreeParkir.TabStop = false;
            this.gbFreeParkir.Text = "Data Kendaraan Gate In";
            // 
            // dataKendaraan
            // 
            this.dataKendaraan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataKendaraan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataKendaraan.Location = new System.Drawing.Point(3, 16);
            this.dataKendaraan.Name = "dataKendaraan";
            this.dataKendaraan.Size = new System.Drawing.Size(318, 152);
            this.dataKendaraan.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Maroon;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(820, 389);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(99, 41);
            this.btnClose.TabIndex = 62;
            this.btnClose.Text = "Esc/CLOSE";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblGate
            // 
            this.lblGate.BackColor = System.Drawing.SystemColors.Info;
            this.lblGate.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblGate.Font = new System.Drawing.Font("Tahoma", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGate.Location = new System.Drawing.Point(247, 393);
            this.lblGate.Name = "lblGate";
            this.lblGate.Size = new System.Drawing.Size(121, 37);
            this.lblGate.TabIndex = 61;
            this.lblGate.Text = "GATE A";
            this.lblGate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtKarcisParkir);
            this.groupBox1.Controls.Add(this.txtPlatNomor);
            this.groupBox1.Controls.Add(this.txtIDGetOut);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(248, 35);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(673, 79);
            this.groupBox1.TabIndex = 59;
            this.groupBox1.TabStop = false;
            // 
            // btnBuka
            // 
            this.btnBuka.BackColor = System.Drawing.Color.Indigo;
            this.btnBuka.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuka.ForeColor = System.Drawing.Color.White;
            this.btnBuka.Location = new System.Drawing.Point(533, 389);
            this.btnBuka.Name = "btnBuka";
            this.btnBuka.Size = new System.Drawing.Size(176, 41);
            this.btnBuka.TabIndex = 64;
            this.btnBuka.Text = "Enter/BUKA PORTAL";
            this.btnBuka.UseVisualStyleBackColor = false;
            this.btnBuka.Click += new System.EventHandler(this.btnBuka_Click);
            // 
            // txtKendaraan
            // 
            this.txtKendaraan.Enabled = false;
            this.txtKendaraan.Location = new System.Drawing.Point(120, 54);
            this.txtKendaraan.Name = "txtKendaraan";
            this.txtKendaraan.ReadOnly = true;
            this.txtKendaraan.Size = new System.Drawing.Size(196, 20);
            this.txtKendaraan.TabIndex = 7;
            // 
            // txtKodeTarif
            // 
            this.txtKodeTarif.Enabled = false;
            this.txtKodeTarif.Location = new System.Drawing.Point(120, 17);
            this.txtKodeTarif.Name = "txtKodeTarif";
            this.txtKodeTarif.ReadOnly = true;
            this.txtKodeTarif.Size = new System.Drawing.Size(196, 20);
            this.txtKodeTarif.TabIndex = 6;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(17, 94);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 13);
            this.label8.TabIndex = 2;
            this.label8.Text = "Lama Parkir";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(17, 57);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Jenis Kendaraan";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(17, 20);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "ID Tarif";
            // 
            // btnDenda
            // 
            this.btnDenda.BackColor = System.Drawing.Color.Maroon;
            this.btnDenda.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDenda.ForeColor = System.Drawing.Color.White;
            this.btnDenda.Location = new System.Drawing.Point(715, 389);
            this.btnDenda.Name = "btnDenda";
            this.btnDenda.Size = new System.Drawing.Size(99, 41);
            this.btnDenda.TabIndex = 63;
            this.btnDenda.Text = "F3/Denda";
            this.btnDenda.UseVisualStyleBackColor = false;
            this.btnDenda.Click += new System.EventHandler(this.btnDenda_Click);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.btnHitungPembayaran);
            this.panel2.Controls.Add(this.txtKembalian);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.txtLamaParkir);
            this.panel2.Controls.Add(this.gbFreeParkir);
            this.panel2.Controls.Add(this.btnHitungBiaya);
            this.panel2.Controls.Add(this.txtBayar);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.txtBiayaParkir);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.txtKendaraan);
            this.panel2.Controls.Add(this.txtKodeTarif);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Location = new System.Drawing.Point(247, 133);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(674, 243);
            this.panel2.TabIndex = 60;
            // 
            // btnHitungPembayaran
            // 
            this.btnHitungPembayaran.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnHitungPembayaran.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHitungPembayaran.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnHitungPembayaran.Location = new System.Drawing.Point(503, 191);
            this.btnHitungPembayaran.Name = "btnHitungPembayaran";
            this.btnHitungPembayaran.Size = new System.Drawing.Size(160, 45);
            this.btnHitungPembayaran.TabIndex = 68;
            this.btnHitungPembayaran.Text = "F2/Input Pembayaran";
            this.btnHitungPembayaran.UseVisualStyleBackColor = false;
            this.btnHitungPembayaran.Click += new System.EventHandler(this.btnHitungPembayaran_Click);
            // 
            // txtKembalian
            // 
            this.txtKembalian.Enabled = false;
            this.txtKembalian.Location = new System.Drawing.Point(120, 201);
            this.txtKembalian.Name = "txtKembalian";
            this.txtKembalian.ReadOnly = true;
            this.txtKembalian.Size = new System.Drawing.Size(196, 20);
            this.txtKembalian.TabIndex = 67;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(17, 204);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(56, 13);
            this.label9.TabIndex = 66;
            this.label9.Text = "Kembalian";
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
            this.panel1.TabIndex = 57;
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(531, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 24);
            this.label2.TabIndex = 58;
            this.label2.Text = "Form Gate Out";
            // 
            // FormGateOut
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(943, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblGate);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnBuka);
            this.Controls.Add(this.btnDenda);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormGateOut";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormGateOut";
            this.Load += new System.EventHandler(this.FormGateOut_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormGateOut_KeyDown);
            this.gbFreeParkir.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataKendaraan)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtIDGetOut;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtKarcisParkir;
        private System.Windows.Forms.TextBox txtBiayaParkir;
        private System.Windows.Forms.TextBox txtPlatNomor;
        private System.Windows.Forms.TextBox txtBayar;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnHitungBiaya;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtLamaParkir;
        private System.Windows.Forms.GroupBox gbFreeParkir;
        private System.Windows.Forms.DataGridView dataKendaraan;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblGate;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnBuka;
        private System.Windows.Forms.TextBox txtKendaraan;
        private System.Windows.Forms.TextBox txtKodeTarif;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnDenda;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtKembalian;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnHitungPembayaran;
    }
}