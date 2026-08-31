namespace Aplikasi_Parkir
{
    partial class FormGate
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
            this.lblUser = new System.Windows.Forms.Label();
            this.dataGate = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdbKeluar = new System.Windows.Forms.RadioButton();
            this.rdbMasuk = new System.Windows.Forms.RadioButton();
            this.txtNamaArea = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnClearUser = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnInput = new System.Windows.Forms.Button();
            this.txtKapasitas = new System.Windows.Forms.TextBox();
            this.txtID_Area = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTimeNow = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGate)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel1.Controls.Add(this.lblUser);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(598, 57);
            this.panel1.TabIndex = 66;
            // 
            // lblUser
            // 
            this.lblUser.BackColor = System.Drawing.Color.Indigo;
            this.lblUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUser.ForeColor = System.Drawing.Color.White;
            this.lblUser.Location = new System.Drawing.Point(0, 0);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(598, 57);
            this.lblUser.TabIndex = 0;
            this.lblUser.Text = "GATE MANAGEMENT";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dataGate
            // 
            this.dataGate.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGate.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dataGate.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.dataGate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGate.Location = new System.Drawing.Point(12, 234);
            this.dataGate.Name = "dataGate";
            this.dataGate.Size = new System.Drawing.Size(598, 187);
            this.dataGate.TabIndex = 65;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbKeluar);
            this.groupBox1.Controls.Add(this.rdbMasuk);
            this.groupBox1.Controls.Add(this.txtNamaArea);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.btnClearUser);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.btnClose);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.btnEdit);
            this.groupBox1.Controls.Add(this.btnInput);
            this.groupBox1.Controls.Add(this.txtKapasitas);
            this.groupBox1.Controls.Add(this.txtID_Area);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 72);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(598, 156);
            this.groupBox1.TabIndex = 64;
            this.groupBox1.TabStop = false;
            // 
            // rdbKeluar
            // 
            this.rdbKeluar.AutoSize = true;
            this.rdbKeluar.Location = new System.Drawing.Point(234, 88);
            this.rdbKeluar.Name = "rdbKeluar";
            this.rdbKeluar.Size = new System.Drawing.Size(81, 17);
            this.rdbKeluar.TabIndex = 29;
            this.rdbKeluar.TabStop = true;
            this.rdbKeluar.Text = "Gate Keluar";
            this.rdbKeluar.UseVisualStyleBackColor = true;
            // 
            // rdbMasuk
            // 
            this.rdbMasuk.AutoSize = true;
            this.rdbMasuk.Location = new System.Drawing.Point(143, 88);
            this.rdbMasuk.Name = "rdbMasuk";
            this.rdbMasuk.Size = new System.Drawing.Size(83, 17);
            this.rdbMasuk.TabIndex = 28;
            this.rdbMasuk.TabStop = true;
            this.rdbMasuk.Text = "Gate Masuk";
            this.rdbMasuk.UseVisualStyleBackColor = true;
            // 
            // txtNamaArea
            // 
            this.txtNamaArea.Location = new System.Drawing.Point(143, 56);
            this.txtNamaArea.Name = "txtNamaArea";
            this.txtNamaArea.Size = new System.Drawing.Size(172, 20);
            this.txtNamaArea.TabIndex = 27;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(42, 59);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 13);
            this.label4.TabIndex = 26;
            this.label4.Text = "Nama Area";
            // 
            // btnClearUser
            // 
            this.btnClearUser.BackColor = System.Drawing.Color.Indigo;
            this.btnClearUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearUser.ForeColor = System.Drawing.Color.White;
            this.btnClearUser.Location = new System.Drawing.Point(453, 23);
            this.btnClearUser.Margin = new System.Windows.Forms.Padding(5, 2, 3, 3);
            this.btnClearUser.Name = "btnClearUser";
            this.btnClearUser.Size = new System.Drawing.Size(90, 35);
            this.btnClearUser.TabIndex = 25;
            this.btnClearUser.Text = "F3/CLEAR";
            this.btnClearUser.UseVisualStyleBackColor = false;
            this.btnClearUser.Click += new System.EventHandler(this.btnClearUser_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(42, 90);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(38, 13);
            this.label5.TabIndex = 15;
            this.label5.Text = "Fungsi";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Maroon;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(453, 103);
            this.btnClose.Margin = new System.Windows.Forms.Padding(5, 2, 3, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 35);
            this.btnClose.TabIndex = 14;
            this.btnClose.Text = "Esc/CLOSE";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Indigo;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(453, 63);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(5, 2, 3, 3);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 35);
            this.btnDelete.TabIndex = 13;
            this.btnDelete.Text = "Del/DELETE";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.Indigo;
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(355, 83);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(5, 2, 3, 3);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(90, 35);
            this.btnEdit.TabIndex = 12;
            this.btnEdit.Text = "F2/EDIT";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnInput
            // 
            this.btnInput.BackColor = System.Drawing.Color.Indigo;
            this.btnInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInput.ForeColor = System.Drawing.Color.White;
            this.btnInput.Location = new System.Drawing.Point(355, 43);
            this.btnInput.Margin = new System.Windows.Forms.Padding(5, 2, 3, 3);
            this.btnInput.Name = "btnInput";
            this.btnInput.Size = new System.Drawing.Size(90, 35);
            this.btnInput.TabIndex = 11;
            this.btnInput.Text = "F1/INPUT";
            this.btnInput.UseVisualStyleBackColor = false;
            this.btnInput.Click += new System.EventHandler(this.btnInput_Click);
            // 
            // txtKapasitas
            // 
            this.txtKapasitas.Location = new System.Drawing.Point(143, 118);
            this.txtKapasitas.Name = "txtKapasitas";
            this.txtKapasitas.Size = new System.Drawing.Size(172, 20);
            this.txtKapasitas.TabIndex = 7;
            // 
            // txtID_Area
            // 
            this.txtID_Area.Location = new System.Drawing.Point(143, 24);
            this.txtID_Area.Name = "txtID_Area";
            this.txtID_Area.Size = new System.Drawing.Size(107, 20);
            this.txtID_Area.TabIndex = 6;
            this.txtID_Area.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtID_Area_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(42, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Kapasitas";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(42, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "ID Area";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 0;
            // 
            // lblTimeNow
            // 
            this.lblTimeNow.BackColor = System.Drawing.SystemColors.Info;
            this.lblTimeNow.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTimeNow.Font = new System.Drawing.Font("Tahoma", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeNow.Location = new System.Drawing.Point(12, 437);
            this.lblTimeNow.Name = "lblTimeNow";
            this.lblTimeNow.Size = new System.Drawing.Size(188, 37);
            this.lblTimeNow.TabIndex = 63;
            this.lblTimeNow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormGate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(623, 486);
            this.Controls.Add(this.lblTimeNow);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGate);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "FormGate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormGate";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormGate_FormClosed);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormGate_KeyDown);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGate)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblUser;
        public System.Windows.Forms.DataGridView dataGate;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnClearUser;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnInput;
        private System.Windows.Forms.TextBox txtKapasitas;
        private System.Windows.Forms.TextBox txtID_Area;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTimeNow;
        private System.Windows.Forms.TextBox txtNamaArea;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton rdbKeluar;
        private System.Windows.Forms.RadioButton rdbMasuk;
    }
}