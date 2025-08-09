namespace MetalHasil.v2.Transaction.Tools
{
    partial class frmKonversiBarang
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
            this.cboCatalog = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboCatalogTujuan = new System.Windows.Forms.ComboBox();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDesc = new System.Windows.Forms.TextBox();
            this.cboUnit = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtStokTujuan = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cboUnitTujuan = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtDescTujuan = new System.Windows.Forms.TextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtStokSisa = new System.Windows.Forms.TextBox();
            this.txtMenjadi = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.ctlTransButton1 = new MetalHasil.v2.Control.ctlTransButton();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // cboCatalog
            // 
            this.cboCatalog.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cboCatalog.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboCatalog.FormattingEnabled = true;
            this.cboCatalog.Location = new System.Drawing.Point(104, 31);
            this.cboCatalog.Name = "cboCatalog";
            this.cboCatalog.Size = new System.Drawing.Size(165, 21);
            this.cboCatalog.TabIndex = 95;
            this.cboCatalog.SelectedIndexChanged += new System.EventHandler(this.cboCatalog_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 34);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 13);
            this.label4.TabIndex = 96;
            this.label4.Text = "Nama Barang :";
            // 
            // cboCatalogTujuan
            // 
            this.cboCatalogTujuan.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cboCatalogTujuan.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboCatalogTujuan.FormattingEnabled = true;
            this.cboCatalogTujuan.Location = new System.Drawing.Point(104, 31);
            this.cboCatalogTujuan.Name = "cboCatalogTujuan";
            this.cboCatalogTujuan.Size = new System.Drawing.Size(165, 21);
            this.cboCatalogTujuan.TabIndex = 97;
            this.cboCatalogTujuan.SelectedIndexChanged += new System.EventHandler(this.cboCatalogTujuan_SelectedIndexChanged);
            // 
            // txtStok
            // 
            this.txtStok.BackColor = System.Drawing.SystemColors.Info;
            this.txtStok.Location = new System.Drawing.Point(104, 157);
            this.txtStok.Name = "txtStok";
            this.txtStok.Size = new System.Drawing.Size(133, 20);
            this.txtStok.TabIndex = 105;
            this.txtStok.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtStok.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(63, 134);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 109;
            this.label2.Text = "Stok :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(32, 64);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 13);
            this.label3.TabIndex = 108;
            this.label3.Text = "Penjelasan :";
            // 
            // txtDesc
            // 
            this.txtDesc.BackColor = System.Drawing.SystemColors.Info;
            this.txtDesc.Location = new System.Drawing.Point(104, 61);
            this.txtDesc.Multiline = true;
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.ReadOnly = true;
            this.txtDesc.Size = new System.Drawing.Size(227, 64);
            this.txtDesc.TabIndex = 103;
            // 
            // cboUnit
            // 
            this.cboUnit.BackColor = System.Drawing.SystemColors.Info;
            this.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnit.Enabled = false;
            this.cboUnit.FormattingEnabled = true;
            this.cboUnit.Location = new System.Drawing.Point(243, 131);
            this.cboUnit.Name = "cboUnit";
            this.cboUnit.Size = new System.Drawing.Size(88, 21);
            this.cboUnit.TabIndex = 104;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtStokSisa);
            this.groupBox1.Controls.Add(this.cboCatalog);
            this.groupBox1.Controls.Add(this.txtStok);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cboUnit);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtDesc);
            this.groupBox1.Location = new System.Drawing.Point(12, 65);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(357, 171);
            this.groupBox1.TabIndex = 110;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Barang Asal";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.txtMenjadi);
            this.groupBox2.Controls.Add(this.txtStokTujuan);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.cboUnitTujuan);
            this.groupBox2.Controls.Add(this.cboCatalogTujuan);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txtDescTujuan);
            this.groupBox2.Location = new System.Drawing.Point(450, 65);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(357, 188);
            this.groupBox2.TabIndex = 111;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Barang Tujuan";
            // 
            // txtStokTujuan
            // 
            this.txtStokTujuan.Location = new System.Drawing.Point(104, 61);
            this.txtStokTujuan.Name = "txtStokTujuan";
            this.txtStokTujuan.Size = new System.Drawing.Size(133, 20);
            this.txtStokTujuan.TabIndex = 105;
            this.txtStokTujuan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 13);
            this.label5.TabIndex = 96;
            this.label5.Text = "Nama Barang :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(8, 65);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 13);
            this.label6.TabIndex = 109;
            this.label6.Text = "Stok Pengurang :";
            // 
            // cboUnitTujuan
            // 
            this.cboUnitTujuan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnitTujuan.Enabled = false;
            this.cboUnitTujuan.FormattingEnabled = true;
            this.cboUnitTujuan.Location = new System.Drawing.Point(243, 87);
            this.cboUnitTujuan.Name = "cboUnitTujuan";
            this.cboUnitTujuan.Size = new System.Drawing.Size(88, 21);
            this.cboUnitTujuan.TabIndex = 104;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(33, 117);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 13);
            this.label7.TabIndex = 108;
            this.label7.Text = "Penjelasan :";
            // 
            // txtDescTujuan
            // 
            this.txtDescTujuan.Location = new System.Drawing.Point(104, 113);
            this.txtDescTujuan.Multiline = true;
            this.txtDescTujuan.Name = "txtDescTujuan";
            this.txtDescTujuan.Size = new System.Drawing.Size(227, 64);
            this.txtDescTujuan.TabIndex = 103;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::MetalHasil.v2.Properties.Resources.panah_biru;
            this.pictureBox2.Location = new System.Drawing.Point(372, 130);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(75, 60);
            this.pictureBox2.TabIndex = 112;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = global::MetalHasil.v2.Properties.Resources.update_stcok_bg;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(822, 97);
            this.pictureBox1.TabIndex = 99;
            this.pictureBox1.TabStop = false;
            // 
            // txtNotes
            // 
            this.txtNotes.BackColor = System.Drawing.SystemColors.Info;
            this.txtNotes.Location = new System.Drawing.Point(12, 256);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(795, 35);
            this.txtNotes.TabIndex = 113;
            this.txtNotes.Text = "Barang Asal adalah barang yang akan disesuaikan stok nya.\r\nBarang Tujuan adalah b" +
    "arang yang akan bertambah stok nya.";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 240);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 114;
            this.label1.Text = "Catatan";
            // 
            // txtStokSisa
            // 
            this.txtStokSisa.BackColor = System.Drawing.SystemColors.Info;
            this.txtStokSisa.Location = new System.Drawing.Point(104, 131);
            this.txtStokSisa.Name = "txtStokSisa";
            this.txtStokSisa.ReadOnly = true;
            this.txtStokSisa.Size = new System.Drawing.Size(133, 20);
            this.txtStokSisa.TabIndex = 110;
            this.txtStokSisa.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtMenjadi
            // 
            this.txtMenjadi.BackColor = System.Drawing.SystemColors.Info;
            this.txtMenjadi.Location = new System.Drawing.Point(104, 87);
            this.txtMenjadi.Name = "txtMenjadi";
            this.txtMenjadi.ReadOnly = true;
            this.txtMenjadi.Size = new System.Drawing.Size(133, 20);
            this.txtMenjadi.TabIndex = 110;
            this.txtMenjadi.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(48, 91);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 13);
            this.label8.TabIndex = 111;
            this.label8.Text = "Menjadi :";
            // 
            // ctlTransButton1
            // 
            this.ctlTransButton1.CancelButtonEnabled = true;
            this.ctlTransButton1.CancelButtonText = "Cancel";
            this.ctlTransButton1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ctlTransButton1.Location = new System.Drawing.Point(0, 289);
            this.ctlTransButton1.Name = "ctlTransButton1";
            this.ctlTransButton1.SaveButtonEnabled = true;
            this.ctlTransButton1.SaveButtonText = "Save";
            this.ctlTransButton1.Size = new System.Drawing.Size(822, 45);
            this.ctlTransButton1.TabIndex = 101;
            // 
            // frmKonversiBarang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(822, 334);
            this.ControlBox = false;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ctlTransButton1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "frmKonversiBarang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Konversi Barang";
            this.Load += new System.EventHandler(this.frmKonversiBarang_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboCatalog;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboCatalogTujuan;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Control.ctlTransButton ctlTransButton1;
        public System.Windows.Forms.TextBox txtStok;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.ComboBox cboUnit;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        public System.Windows.Forms.TextBox txtStokTujuan;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cboUnitTujuan;
        private System.Windows.Forms.Label label7;
        public System.Windows.Forms.TextBox txtDescTujuan;
        private System.Windows.Forms.PictureBox pictureBox2;
        public System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox txtStokSisa;
        private System.Windows.Forms.Label label8;
        public System.Windows.Forms.TextBox txtMenjadi;
    }
}