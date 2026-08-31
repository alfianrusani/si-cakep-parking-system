namespace Aplikasi_Parkir
{
    partial class Form_LogParkir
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.btnKembali = new System.Windows.Forms.Button();
            this.dataParking_Log = new System.Windows.Forms.DataGridView();
            this.btnInput = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtLogParkir = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPlat_Nomor = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.rtxDeskripsi = new System.Windows.Forms.RichTextBox();
            this.lblTimeNow = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtWaktuLog = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataParking_Log)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Indigo;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(231, 419);
            this.panel1.TabIndex = 14;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(67, 279);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Form Log Parkir";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Aplikasi_Parkir.Properties.Resources.search_user;
            this.pictureBox1.Location = new System.Drawing.Point(19, 120);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(180, 172);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Indigo;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(237, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(594, 62);
            this.panel2.TabIndex = 15;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(590, 58);
            this.label2.TabIndex = 2;
            this.label2.Text = "Parking Log";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnKembali
            // 
            this.btnKembali.BackColor = System.Drawing.Color.Maroon;
            this.btnKembali.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKembali.ForeColor = System.Drawing.Color.White;
            this.btnKembali.Location = new System.Drawing.Point(680, 174);
            this.btnKembali.Name = "btnKembali";
            this.btnKembali.Size = new System.Drawing.Size(120, 35);
            this.btnKembali.TabIndex = 20;
            this.btnKembali.Text = "Esc/KEMBALI";
            this.btnKembali.UseVisualStyleBackColor = false;
            this.btnKembali.Click += new System.EventHandler(this.btnKembali_Click);
            // 
            // dataParking_Log
            // 
            this.dataParking_Log.AllowUserToAddRows = false;
            this.dataParking_Log.AllowUserToDeleteRows = false;
            this.dataParking_Log.AllowUserToOrderColumns = true;
            this.dataParking_Log.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataParking_Log.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dataParking_Log.BackgroundColor = System.Drawing.SystemColors.ControlDarkDark;
            this.dataParking_Log.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataParking_Log.Location = new System.Drawing.Point(237, 219);
            this.dataParking_Log.Name = "dataParking_Log";
            this.dataParking_Log.ReadOnly = true;
            this.dataParking_Log.Size = new System.Drawing.Size(591, 188);
            this.dataParking_Log.TabIndex = 19;
            // 
            // btnInput
            // 
            this.btnInput.BackColor = System.Drawing.Color.Indigo;
            this.btnInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInput.ForeColor = System.Drawing.Color.White;
            this.btnInput.Location = new System.Drawing.Point(680, 121);
            this.btnInput.Name = "btnInput";
            this.btnInput.Size = new System.Drawing.Size(93, 25);
            this.btnInput.TabIndex = 18;
            this.btnInput.Text = "F1/INPUT";
            this.btnInput.UseVisualStyleBackColor = false;
            this.btnInput.Click += new System.EventHandler(this.btnInput_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(266, 100);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 13);
            this.label4.TabIndex = 17;
            this.label4.Text = "ID Log Parkir";
            // 
            // txtLogParkir
            // 
            this.txtLogParkir.Location = new System.Drawing.Point(343, 97);
            this.txtLogParkir.Name = "txtLogParkir";
            this.txtLogParkir.Size = new System.Drawing.Size(121, 20);
            this.txtLogParkir.TabIndex = 16;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(266, 129);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 22;
            this.label1.Text = "Plat Nomor";
            // 
            // txtPlat_Nomor
            // 
            this.txtPlat_Nomor.Location = new System.Drawing.Point(343, 126);
            this.txtPlat_Nomor.Name = "txtPlat_Nomor";
            this.txtPlat_Nomor.Size = new System.Drawing.Size(121, 20);
            this.txtPlat_Nomor.TabIndex = 21;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(266, 154);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 13);
            this.label5.TabIndex = 24;
            this.label5.Text = "Deskripsi";
            // 
            // rtxDeskripsi
            // 
            this.rtxDeskripsi.Location = new System.Drawing.Point(343, 155);
            this.rtxDeskripsi.Name = "rtxDeskripsi";
            this.rtxDeskripsi.Size = new System.Drawing.Size(308, 56);
            this.rtxDeskripsi.TabIndex = 25;
            this.rtxDeskripsi.Text = "";
            // 
            // lblTimeNow
            // 
            this.lblTimeNow.BackColor = System.Drawing.SystemColors.Info;
            this.lblTimeNow.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTimeNow.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeNow.Location = new System.Drawing.Point(680, 77);
            this.lblTimeNow.Name = "lblTimeNow";
            this.lblTimeNow.Size = new System.Drawing.Size(151, 36);
            this.lblTimeNow.TabIndex = 68;
            this.lblTimeNow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(482, 110);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 13);
            this.label6.TabIndex = 69;
            this.label6.Text = "Waktu Log";
            // 
            // txtWaktuLog
            // 
            this.txtWaktuLog.Enabled = false;
            this.txtWaktuLog.Location = new System.Drawing.Point(485, 126);
            this.txtWaktuLog.Name = "txtWaktuLog";
            this.txtWaktuLog.ReadOnly = true;
            this.txtWaktuLog.Size = new System.Drawing.Size(121, 20);
            this.txtWaktuLog.TabIndex = 70;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Indigo;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(680, 147);
            this.btnClear.Margin = new System.Windows.Forms.Padding(5, 2, 3, 3);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(93, 26);
            this.btnClear.TabIndex = 71;
            this.btnClear.Text = "F3/CLEAR";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // Form_LogParkir
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(839, 419);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtWaktuLog);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblTimeNow);
            this.Controls.Add(this.rtxDeskripsi);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPlat_Nomor);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnKembali);
            this.Controls.Add(this.dataParking_Log);
            this.Controls.Add(this.btnInput);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtLogParkir);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "Form_LogParkir";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form_LogParkir";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form_LogParkir_KeyDown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataParking_Log)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnKembali;
        private System.Windows.Forms.DataGridView dataParking_Log;
        private System.Windows.Forms.Button btnInput;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtLogParkir;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPlat_Nomor;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RichTextBox rtxDeskripsi;
        private System.Windows.Forms.Label lblTimeNow;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtWaktuLog;
        private System.Windows.Forms.Button btnClear;
    }
}