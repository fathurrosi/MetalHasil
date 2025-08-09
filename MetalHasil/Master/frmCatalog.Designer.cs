namespace MetalHasil.v2.Master
{
    partial class frmCatalog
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
            this.fileDialog = new System.Windows.Forms.OpenFileDialog();
            this.cboUnit = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.ctlMaster1 = new MetalHasil.v2.Control.ctlTransButton();
            this.txtDesc = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.gbPrice = new System.Windows.Forms.GroupBox();
            this.txtsp3 = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtsp2 = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtsp1 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtbp3 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtbp5 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtbp4 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtbp2 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtbp1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.txtUpAndDown = new System.Windows.Forms.NumericUpDown();
            this.gbPriceSetting = new System.Windows.Forms.GroupBox();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtsp5 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtsp4 = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.gbPrice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtUpAndDown)).BeginInit();
            this.gbPriceSetting.SuspendLayout();
            this.SuspendLayout();
            // 
            // fileDialog
            // 
            this.fileDialog.FileName = "openFileDialog1";
            // 
            // cboUnit
            // 
            this.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnit.FormattingEnabled = true;
            this.cboUnit.Location = new System.Drawing.Point(95, 140);
            this.cboUnit.Name = "cboUnit";
            this.cboUnit.Size = new System.Drawing.Size(121, 21);
            this.cboUnit.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(39, 143);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 13);
            this.label6.TabIndex = 41;
            this.label6.Text = "Satuan :";
            // 
            // ctlMaster1
            // 
            this.ctlMaster1.CancelButtonEnabled = true;
            this.ctlMaster1.CancelButtonText = "Cancel";
            this.ctlMaster1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ctlMaster1.Location = new System.Drawing.Point(0, 463);
            this.ctlMaster1.Name = "ctlMaster1";
            this.ctlMaster1.SaveButtonEnabled = true;
            this.ctlMaster1.SaveButtonText = "Save";
            this.ctlMaster1.SaveButtonVisible = true;
            this.ctlMaster1.Size = new System.Drawing.Size(544, 45);
            this.ctlMaster1.TabIndex = 39;
            // 
            // txtDesc
            // 
            this.txtDesc.Location = new System.Drawing.Point(95, 70);
            this.txtDesc.Multiline = true;
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.Size = new System.Drawing.Size(436, 64);
            this.txtDesc.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 13);
            this.label2.TabIndex = 45;
            this.label2.Text = "Penjelasan :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 47);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 13);
            this.label5.TabIndex = 34;
            this.label5.Text = "Nama Barang :";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(95, 44);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(273, 20);
            this.txtName.TabIndex = 1;
            // 
            // gbPrice
            // 
            this.gbPrice.Controls.Add(this.txtsp5);
            this.gbPrice.Controls.Add(this.label14);
            this.gbPrice.Controls.Add(this.txtsp4);
            this.gbPrice.Controls.Add(this.label15);
            this.gbPrice.Controls.Add(this.txtsp3);
            this.gbPrice.Controls.Add(this.label13);
            this.gbPrice.Controls.Add(this.txtsp2);
            this.gbPrice.Controls.Add(this.label12);
            this.gbPrice.Controls.Add(this.txtsp1);
            this.gbPrice.Controls.Add(this.label11);
            this.gbPrice.Controls.Add(this.txtbp3);
            this.gbPrice.Controls.Add(this.label10);
            this.gbPrice.Controls.Add(this.txtbp5);
            this.gbPrice.Controls.Add(this.label9);
            this.gbPrice.Controls.Add(this.txtbp4);
            this.gbPrice.Controls.Add(this.label8);
            this.gbPrice.Controls.Add(this.txtbp2);
            this.gbPrice.Controls.Add(this.label7);
            this.gbPrice.Controls.Add(this.txtbp1);
            this.gbPrice.Controls.Add(this.label4);
            this.gbPrice.Location = new System.Drawing.Point(12, 234);
            this.gbPrice.Name = "gbPrice";
            this.gbPrice.Size = new System.Drawing.Size(519, 198);
            this.gbPrice.TabIndex = 6;
            this.gbPrice.TabStop = false;
            this.gbPrice.Text = "Harga Barang";
            this.gbPrice.Enter += new System.EventHandler(this.gbPrice_Enter);
            // 
            // txtsp3
            // 
            this.txtsp3.Location = new System.Drawing.Point(331, 76);
            this.txtsp3.Name = "txtsp3";
            this.txtsp3.Size = new System.Drawing.Size(134, 20);
            this.txtsp3.TabIndex = 61;
            this.txtsp3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(247, 83);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(70, 13);
            this.label13.TabIndex = 62;
            this.label13.Text = "Harga Jual 3:";
            // 
            // txtsp2
            // 
            this.txtsp2.Location = new System.Drawing.Point(331, 50);
            this.txtsp2.Name = "txtsp2";
            this.txtsp2.Size = new System.Drawing.Size(134, 20);
            this.txtsp2.TabIndex = 59;
            this.txtsp2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(247, 57);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(70, 13);
            this.label12.TabIndex = 60;
            this.label12.Text = "Harga Jual 2:";
            // 
            // txtsp1
            // 
            this.txtsp1.Location = new System.Drawing.Point(331, 24);
            this.txtsp1.Name = "txtsp1";
            this.txtsp1.Size = new System.Drawing.Size(134, 20);
            this.txtsp1.TabIndex = 5;
            this.txtsp1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(247, 31);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(70, 13);
            this.label11.TabIndex = 58;
            this.label11.Text = "Harga Jual 1:";
            // 
            // txtbp3
            // 
            this.txtbp3.Location = new System.Drawing.Point(83, 80);
            this.txtbp3.Name = "txtbp3";
            this.txtbp3.Size = new System.Drawing.Size(134, 20);
            this.txtbp3.TabIndex = 2;
            this.txtbp3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 83);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(71, 13);
            this.label10.TabIndex = 56;
            this.label10.Text = "Harga Beli 3 :";
            // 
            // txtbp5
            // 
            this.txtbp5.Location = new System.Drawing.Point(83, 132);
            this.txtbp5.Name = "txtbp5";
            this.txtbp5.Size = new System.Drawing.Size(134, 20);
            this.txtbp5.TabIndex = 4;
            this.txtbp5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 135);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(71, 13);
            this.label9.TabIndex = 54;
            this.label9.Text = "Harga Beli 5 :";
            // 
            // txtbp4
            // 
            this.txtbp4.Location = new System.Drawing.Point(83, 106);
            this.txtbp4.Name = "txtbp4";
            this.txtbp4.Size = new System.Drawing.Size(134, 20);
            this.txtbp4.TabIndex = 3;
            this.txtbp4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 109);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(71, 13);
            this.label8.TabIndex = 52;
            this.label8.Text = "Harga Beli 4 :";
            // 
            // txtbp2
            // 
            this.txtbp2.Location = new System.Drawing.Point(83, 54);
            this.txtbp2.Name = "txtbp2";
            this.txtbp2.Size = new System.Drawing.Size(134, 20);
            this.txtbp2.TabIndex = 1;
            this.txtbp2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 57);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 13);
            this.label7.TabIndex = 50;
            this.label7.Text = "Harga Beli 2 :";
            // 
            // txtbp1
            // 
            this.txtbp1.Location = new System.Drawing.Point(83, 28);
            this.txtbp1.Name = "txtbp1";
            this.txtbp1.Size = new System.Drawing.Size(134, 20);
            this.txtbp1.TabIndex = 0;
            this.txtbp1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 13);
            this.label4.TabIndex = 48;
            this.label4.Text = "Harga Beli 1 :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(34, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 52;
            this.label3.Text = "Kategori :";
            // 
            // cboCategory
            // 
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Location = new System.Drawing.Point(95, 17);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(121, 21);
            this.cboCategory.TabIndex = 0;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(149, 18);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 23);
            this.btnApply.TabIndex = 1;
            this.btnApply.Text = "Terapkan";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // txtUpAndDown
            // 
            this.txtUpAndDown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUpAndDown.Increment = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.txtUpAndDown.Location = new System.Drawing.Point(23, 19);
            this.txtUpAndDown.Maximum = new decimal(new int[] {
            1410065408,
            2,
            0,
            0});
            this.txtUpAndDown.Minimum = new decimal(new int[] {
            1410065408,
            2,
            0,
            -2147483648});
            this.txtUpAndDown.Name = "txtUpAndDown";
            this.txtUpAndDown.Size = new System.Drawing.Size(120, 20);
            this.txtUpAndDown.TabIndex = 0;
            this.txtUpAndDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtUpAndDown.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            // 
            // gbPriceSetting
            // 
            this.gbPriceSetting.Controls.Add(this.btnApply);
            this.gbPriceSetting.Controls.Add(this.txtUpAndDown);
            this.gbPriceSetting.Location = new System.Drawing.Point(95, 167);
            this.gbPriceSetting.Name = "gbPriceSetting";
            this.gbPriceSetting.Size = new System.Drawing.Size(253, 54);
            this.gbPriceSetting.TabIndex = 5;
            this.gbPriceSetting.TabStop = false;
            this.gbPriceSetting.Text = "Atur Harga Beli (+/-)";
            // 
            // txtStok
            // 
            this.txtStok.Location = new System.Drawing.Point(381, 140);
            this.txtStok.Name = "txtStok";
            this.txtStok.Size = new System.Drawing.Size(134, 20);
            this.txtStok.TabIndex = 4;
            this.txtStok.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(340, 143);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 63;
            this.label1.Text = "Stok :";
            // 
            // txtsp5
            // 
            this.txtsp5.Location = new System.Drawing.Point(331, 128);
            this.txtsp5.Name = "txtsp5";
            this.txtsp5.Size = new System.Drawing.Size(134, 20);
            this.txtsp5.TabIndex = 65;
            this.txtsp5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(247, 135);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(70, 13);
            this.label14.TabIndex = 66;
            this.label14.Text = "Harga Jual 5:";
            // 
            // txtsp4
            // 
            this.txtsp4.Location = new System.Drawing.Point(331, 102);
            this.txtsp4.Name = "txtsp4";
            this.txtsp4.Size = new System.Drawing.Size(134, 20);
            this.txtsp4.TabIndex = 63;
            this.txtsp4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(247, 109);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(70, 13);
            this.label15.TabIndex = 64;
            this.label15.Text = "Harga Jual 4:";
            // 
            // frmCatalog
            // 
            this.AllowCreate = true;
            this.AllowDelete = true;
            this.AllowEdit = true;
            this.AllowPrint = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(544, 508);
            this.ControlBox = false;
            this.Controls.Add(this.txtStok);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gbPriceSetting);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.gbPrice);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtDesc);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cboUnit);
            this.Controls.Add(this.ctlMaster1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCatalog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Input Item";
            this.Load += new System.EventHandler(this.frmCatalog_Load);
            this.gbPrice.ResumeLayout(false);
            this.gbPrice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtUpAndDown)).EndInit();
            this.gbPriceSetting.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.OpenFileDialog fileDialog;
        private MetalHasil.v2.Control.ctlTransButton ctlMaster1;
        private System.Windows.Forms.ComboBox cboUnit;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.GroupBox gbPrice;
        public System.Windows.Forms.TextBox txtbp1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboCategory;
        public System.Windows.Forms.TextBox txtsp1;
        private System.Windows.Forms.Label label11;
        public System.Windows.Forms.TextBox txtbp3;
        private System.Windows.Forms.Label label10;
        public System.Windows.Forms.TextBox txtbp5;
        private System.Windows.Forms.Label label9;
        public System.Windows.Forms.TextBox txtbp4;
        private System.Windows.Forms.Label label8;
        public System.Windows.Forms.TextBox txtbp2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.NumericUpDown txtUpAndDown;
        private System.Windows.Forms.GroupBox gbPriceSetting;
        public System.Windows.Forms.TextBox txtStok;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox txtsp3;
        private System.Windows.Forms.Label label13;
        public System.Windows.Forms.TextBox txtsp2;
        private System.Windows.Forms.Label label12;
        public System.Windows.Forms.TextBox txtsp5;
        private System.Windows.Forms.Label label14;
        public System.Windows.Forms.TextBox txtsp4;
        private System.Windows.Forms.Label label15;
    }
}