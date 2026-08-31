namespace Aplikasi_Parkir
{
    partial class FormGateIn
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
            this.label2 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtJamMasuk = new System.Windows.Forms.TextBox();
            this.dtpTanggalMasuk = new System.Windows.Forms.DateTimePicker();
            this.gbFreeParkir = new System.Windows.Forms.GroupBox();
            this.dataKendaraan = new System.Windows.Forms.DataGridView();
            this.btnLocal = new System.Windows.Forms.Button();
            this.btnPickup = new System.Windows.Forms.Button();
            this.btnMotor = new System.Windows.Forms.Button();
            this.txtTarifPerJam = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtTarif = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.btnMobil = new System.Windows.Forms.Button();
            this.txtJenisKendaraan = new System.Windows.Forms.TextBox();
            this.txtIdTarif = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtIDTransaksi = new System.Windows.Forms.TextBox();
            this.txtKodeParkir = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtNomorPlat = new System.Windows.Forms.TextBox();
            this.lblGate = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnBuka = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.gbFreeParkir.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataKendaraan)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(533, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 24);
            this.label2.TabIndex = 44;
            this.label2.Text = "Form Gate In";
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
            this.panel1.TabIndex = 43;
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
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.txtJamMasuk);
            this.panel2.Controls.Add(this.dtpTanggalMasuk);
            this.panel2.Controls.Add(this.gbFreeParkir);
            this.panel2.Controls.Add(this.btnLocal);
            this.panel2.Controls.Add(this.btnPickup);
            this.panel2.Controls.Add(this.btnMotor);
            this.panel2.Controls.Add(this.txtTarifPerJam);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.txtTarif);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.btnMobil);
            this.panel2.Controls.Add(this.txtJenisKendaraan);
            this.panel2.Controls.Add(this.txtIdTarif);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Location = new System.Drawing.Point(249, 134);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(674, 243);
            this.panel2.TabIndex = 51;
            // 
            // txtJamMasuk
            // 
            this.txtJamMasuk.Enabled = false;
            this.txtJamMasuk.Location = new System.Drawing.Point(120, 91);
            this.txtJamMasuk.Name = "txtJamMasuk";
            this.txtJamMasuk.ReadOnly = true;
            this.txtJamMasuk.Size = new System.Drawing.Size(196, 20);
            this.txtJamMasuk.TabIndex = 65;
            // 
            // dtpTanggalMasuk
            // 
            this.dtpTanggalMasuk.CustomFormat = "dd MMMM yyyy";
            this.dtpTanggalMasuk.Enabled = false;
            this.dtpTanggalMasuk.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTanggalMasuk.Location = new System.Drawing.Point(120, 128);
            this.dtpTanggalMasuk.Name = "dtpTanggalMasuk";
            this.dtpTanggalMasuk.Size = new System.Drawing.Size(196, 20);
            this.dtpTanggalMasuk.TabIndex = 63;
            // 
            // gbFreeParkir
            // 
            this.gbFreeParkir.BackColor = System.Drawing.SystemColors.Control;
            this.gbFreeParkir.Controls.Add(this.dataKendaraan);
            this.gbFreeParkir.Location = new System.Drawing.Point(338, 17);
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
            // btnLocal
            // 
            this.btnLocal.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnLocal.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLocal.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnLocal.Location = new System.Drawing.Point(584, 198);
            this.btnLocal.Name = "btnLocal";
            this.btnLocal.Size = new System.Drawing.Size(78, 25);
            this.btnLocal.TabIndex = 61;
            this.btnLocal.Text = "F12/Local";
            this.btnLocal.UseVisualStyleBackColor = false;
            this.btnLocal.Click += new System.EventHandler(this.btnLocal_Click);
            // 
            // btnPickup
            // 
            this.btnPickup.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnPickup.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPickup.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnPickup.Location = new System.Drawing.Point(500, 198);
            this.btnPickup.Name = "btnPickup";
            this.btnPickup.Size = new System.Drawing.Size(78, 25);
            this.btnPickup.TabIndex = 60;
            this.btnPickup.Text = "F3/Pickup";
            this.btnPickup.UseVisualStyleBackColor = false;
            this.btnPickup.Click += new System.EventHandler(this.btnPickup_Click);
            // 
            // btnMotor
            // 
            this.btnMotor.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnMotor.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMotor.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnMotor.Location = new System.Drawing.Point(419, 198);
            this.btnMotor.Name = "btnMotor";
            this.btnMotor.Size = new System.Drawing.Size(75, 25);
            this.btnMotor.TabIndex = 59;
            this.btnMotor.Text = "F2/Motor";
            this.btnMotor.UseVisualStyleBackColor = false;
            this.btnMotor.Click += new System.EventHandler(this.btnMotor_Click);
            // 
            // txtTarifPerJam
            // 
            this.txtTarifPerJam.Enabled = false;
            this.txtTarifPerJam.Location = new System.Drawing.Point(120, 201);
            this.txtTarifPerJam.Name = "txtTarifPerJam";
            this.txtTarifPerJam.ReadOnly = true;
            this.txtTarifPerJam.Size = new System.Drawing.Size(196, 20);
            this.txtTarifPerJam.TabIndex = 58;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(17, 204);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(52, 13);
            this.label11.TabIndex = 57;
            this.label11.Text = "Tarif/Jam";
            // 
            // txtTarif
            // 
            this.txtTarif.Enabled = false;
            this.txtTarif.Location = new System.Drawing.Point(120, 165);
            this.txtTarif.Name = "txtTarif";
            this.txtTarif.ReadOnly = true;
            this.txtTarif.Size = new System.Drawing.Size(196, 20);
            this.txtTarif.TabIndex = 56;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(17, 167);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(58, 13);
            this.label10.TabIndex = 55;
            this.label10.Text = "Tarif Parkir";
            // 
            // btnMobil
            // 
            this.btnMobil.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnMobil.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMobil.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnMobil.Location = new System.Drawing.Point(338, 198);
            this.btnMobil.Name = "btnMobil";
            this.btnMobil.Size = new System.Drawing.Size(75, 25);
            this.btnMobil.TabIndex = 52;
            this.btnMobil.Text = "F1/Mobil";
            this.btnMobil.UseVisualStyleBackColor = false;
            this.btnMobil.Click += new System.EventHandler(this.btnMobil_Click);
            // 
            // txtJenisKendaraan
            // 
            this.txtJenisKendaraan.Enabled = false;
            this.txtJenisKendaraan.Location = new System.Drawing.Point(120, 54);
            this.txtJenisKendaraan.Name = "txtJenisKendaraan";
            this.txtJenisKendaraan.ReadOnly = true;
            this.txtJenisKendaraan.Size = new System.Drawing.Size(196, 20);
            this.txtJenisKendaraan.TabIndex = 7;
            // 
            // txtIdTarif
            // 
            this.txtIdTarif.Enabled = false;
            this.txtIdTarif.Location = new System.Drawing.Point(120, 17);
            this.txtIdTarif.Name = "txtIdTarif";
            this.txtIdTarif.ReadOnly = true;
            this.txtIdTarif.Size = new System.Drawing.Size(196, 20);
            this.txtIdTarif.TabIndex = 6;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(17, 130);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 13);
            this.label9.TabIndex = 3;
            this.label9.Text = "Tanggal Masuk";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(17, 94);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 13);
            this.label8.TabIndex = 2;
            this.label8.Text = "Jam Masuk";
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
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "ID Transaksi";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(5, 47);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Kode Parkir";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Location = new System.Drawing.Point(312, 19);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 45);
            this.label5.TabIndex = 2;
            this.label5.Text = "Nomor Plat Kendaraan";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtIDTransaksi
            // 
            this.txtIDTransaksi.Enabled = false;
            this.txtIDTransaksi.Location = new System.Drawing.Point(83, 19);
            this.txtIDTransaksi.Name = "txtIDTransaksi";
            this.txtIDTransaksi.ReadOnly = true;
            this.txtIDTransaksi.Size = new System.Drawing.Size(196, 20);
            this.txtIDTransaksi.TabIndex = 3;
            // 
            // txtKodeParkir
            // 
            this.txtKodeParkir.Location = new System.Drawing.Point(83, 44);
            this.txtKodeParkir.Name = "txtKodeParkir";
            this.txtKodeParkir.ReadOnly = true;
            this.txtKodeParkir.Size = new System.Drawing.Size(196, 20);
            this.txtKodeParkir.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtNomorPlat);
            this.groupBox1.Controls.Add(this.txtKodeParkir);
            this.groupBox1.Controls.Add(this.txtIDTransaksi);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(250, 36);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(673, 79);
            this.groupBox1.TabIndex = 50;
            this.groupBox1.TabStop = false;
            // 
            // txtNomorPlat
            // 
            this.txtNomorPlat.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNomorPlat.Location = new System.Drawing.Point(420, 19);
            this.txtNomorPlat.MaxLength = 11;
            this.txtNomorPlat.Name = "txtNomorPlat";
            this.txtNomorPlat.Size = new System.Drawing.Size(246, 47);
            this.txtNomorPlat.TabIndex = 5;
            this.txtNomorPlat.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNomorPlat.TextChanged += new System.EventHandler(this.txtNomorPlat_TextChanged);
            this.txtNomorPlat.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormGateIn_KeyDown);
            // 
            // lblGate
            // 
            this.lblGate.BackColor = System.Drawing.SystemColors.Info;
            this.lblGate.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblGate.Font = new System.Drawing.Font("Tahoma", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGate.Location = new System.Drawing.Point(249, 394);
            this.lblGate.Name = "lblGate";
            this.lblGate.Size = new System.Drawing.Size(121, 37);
            this.lblGate.TabIndex = 52;
            this.lblGate.Text = "GATE A";
            this.lblGate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Maroon;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(822, 390);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(99, 41);
            this.btnClose.TabIndex = 54;
            this.btnClose.Text = "Esc/CLOSE";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Maroon;
            this.btnDelete.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(717, 390);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(99, 41);
            this.btnDelete.TabIndex = 55;
            this.btnDelete.Text = "Del/CLEAR";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnBuka
            // 
            this.btnBuka.BackColor = System.Drawing.Color.Indigo;
            this.btnBuka.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuka.ForeColor = System.Drawing.Color.White;
            this.btnBuka.Location = new System.Drawing.Point(535, 390);
            this.btnBuka.Name = "btnBuka";
            this.btnBuka.Size = new System.Drawing.Size(176, 41);
            this.btnBuka.TabIndex = 56;
            this.btnBuka.Text = "Enter/BUKA PORTAL";
            this.btnBuka.UseVisualStyleBackColor = false;
            this.btnBuka.Click += new System.EventHandler(this.btnBuka_Click);
            // 
            // FormGateIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(943, 450);
            this.Controls.Add(this.btnBuka);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblGate);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "FormGateIn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormGateIn";
            this.Load += new System.EventHandler(this.FormGateIn_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormGateIn_KeyDown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.gbFreeParkir.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataKendaraan)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtIDTransaksi;
        private System.Windows.Forms.TextBox txtKodeParkir;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtJenisKendaraan;
        private System.Windows.Forms.TextBox txtIdTarif;
        private System.Windows.Forms.Button btnMobil;
        private System.Windows.Forms.TextBox txtTarifPerJam;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtTarif;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnLocal;
        private System.Windows.Forms.Button btnPickup;
        private System.Windows.Forms.Button btnMotor;
        private System.Windows.Forms.GroupBox gbFreeParkir;
        private System.Windows.Forms.DataGridView dataKendaraan;
        private System.Windows.Forms.Label lblGate;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnBuka;
        private System.Windows.Forms.DateTimePicker dtpTanggalMasuk;
        private System.Windows.Forms.TextBox txtJamMasuk;
        private System.Windows.Forms.TextBox txtNomorPlat;
    }
}