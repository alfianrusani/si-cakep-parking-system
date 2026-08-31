namespace Aplikasi_Parkir
{
    partial class Form_KendaraanDenda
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_KendaraanDenda));
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnKembali = new System.Windows.Forms.Button();
            this.dataKendDenda = new System.Windows.Forms.DataGridView();
            this.btnSearchFine = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtIDTransDenda = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dtpTanggalMasuk = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataKendDenda)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Name = "label2";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Indigo;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.pictureBox1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Name = "label3";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Aplikasi_Parkir.Properties.Resources.search_user;
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // btnKembali
            // 
            this.btnKembali.BackColor = System.Drawing.Color.Maroon;
            resources.ApplyResources(this.btnKembali, "btnKembali");
            this.btnKembali.ForeColor = System.Drawing.Color.White;
            this.btnKembali.Name = "btnKembali";
            this.btnKembali.UseVisualStyleBackColor = false;
            this.btnKembali.Click += new System.EventHandler(this.btnKembali_Click);
            // 
            // dataKendDenda
            // 
            this.dataKendDenda.AllowUserToAddRows = false;
            this.dataKendDenda.AllowUserToDeleteRows = false;
            this.dataKendDenda.AllowUserToOrderColumns = true;
            this.dataKendDenda.BackgroundColor = System.Drawing.SystemColors.ControlDarkDark;
            this.dataKendDenda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(this.dataKendDenda, "dataKendDenda");
            this.dataKendDenda.Name = "dataKendDenda";
            this.dataKendDenda.ReadOnly = true;
            // 
            // btnSearchFine
            // 
            this.btnSearchFine.BackColor = System.Drawing.Color.Indigo;
            resources.ApplyResources(this.btnSearchFine, "btnSearchFine");
            this.btnSearchFine.ForeColor = System.Drawing.Color.White;
            this.btnSearchFine.Name = "btnSearchFine";
            this.btnSearchFine.UseVisualStyleBackColor = false;
            this.btnSearchFine.Click += new System.EventHandler(this.btnSearchFine_Click);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // txtIDTransDenda
            // 
            resources.ApplyResources(this.txtIDTransDenda, "txtIDTransDenda");
            this.txtIDTransDenda.Name = "txtIDTransDenda";
            this.txtIDTransDenda.TextChanged += new System.EventHandler(this.txtIDTransDenda_TextChanged);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Indigo;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.label2);
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // dtpTanggalMasuk
            // 
            resources.ApplyResources(this.dtpTanggalMasuk, "dtpTanggalMasuk");
            this.dtpTanggalMasuk.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTanggalMasuk.Name = "dtpTanggalMasuk";
            this.dtpTanggalMasuk.ValueChanged += new System.EventHandler(this.dtpTanggalMasuk_ValueChanged);
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // Form_KendaraanDenda
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.Controls.Add(this.dtpTanggalMasuk);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnKembali);
            this.Controls.Add(this.dataKendDenda);
            this.Controls.Add(this.btnSearchFine);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtIDTransDenda);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "Form_KendaraanDenda";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form_KendaraanDenda_KeyDown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataKendDenda)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnKembali;
        private System.Windows.Forms.DataGridView dataKendDenda;
        private System.Windows.Forms.Button btnSearchFine;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtIDTransDenda;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DateTimePicker dtpTanggalMasuk;
        private System.Windows.Forms.Label label9;
    }
}