namespace MetalHasil.v2.Transaction
{
    partial class frmSalePayment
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
            this.txtCustomerARInstallment = new System.Windows.Forms.TextBox();
            this.chkPiutangCicil = new System.Windows.Forms.CheckBox();
            this.chkPiutangJalan = new System.Windows.Forms.CheckBox();
            this.chkHutang = new System.Windows.Forms.CheckBox();
            this.txtCustomerARAmount = new System.Windows.Forms.TextBox();
            this.txtCustomerAPAmount = new System.Windows.Forms.TextBox();
            this.gbCustomer = new System.Windows.Forms.GroupBox();
            this.ctlTransButton1 = new MetalHasil.v2.Control.ctlTransButton();
            this.gpSisa = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtHutang = new System.Windows.Forms.TextBox();
            this.txtPiutangJalan = new System.Windows.Forms.TextBox();
            this.txtPiutangCicil = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTotalYangHarusdibayar = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.txtGrandTotal = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblJumlahBayar = new System.Windows.Forms.Label();
            this.txtTotalBayar = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cboPaymentType = new System.Windows.Forms.ComboBox();
            this.gbCustomer.SuspendLayout();
            this.gpSisa.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtCustomerARInstallment
            // 
            this.txtCustomerARInstallment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCustomerARInstallment.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerARInstallment.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomerARInstallment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerARInstallment.Location = new System.Drawing.Point(113, 78);
            this.txtCustomerARInstallment.Multiline = true;
            this.txtCustomerARInstallment.Name = "txtCustomerARInstallment";
            this.txtCustomerARInstallment.ReadOnly = true;
            this.txtCustomerARInstallment.Size = new System.Drawing.Size(207, 20);
            this.txtCustomerARInstallment.TabIndex = 80;
            this.txtCustomerARInstallment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chkPiutangCicil
            // 
            this.chkPiutangCicil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkPiutangCicil.AutoSize = true;
            this.chkPiutangCicil.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkPiutangCicil.Enabled = false;
            this.chkPiutangCicil.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.chkPiutangCicil.Location = new System.Drawing.Point(22, 80);
            this.chkPiutangCicil.Name = "chkPiutangCicil";
            this.chkPiutangCicil.Size = new System.Drawing.Size(84, 17);
            this.chkPiutangCicil.TabIndex = 76;
            this.chkPiutangCicil.Text = "Piutang Cicil";
            this.chkPiutangCicil.UseVisualStyleBackColor = true;
            // 
            // chkPiutangJalan
            // 
            this.chkPiutangJalan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkPiutangJalan.AutoSize = true;
            this.chkPiutangJalan.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkPiutangJalan.Enabled = false;
            this.chkPiutangJalan.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.chkPiutangJalan.Location = new System.Drawing.Point(16, 54);
            this.chkPiutangJalan.Name = "chkPiutangJalan";
            this.chkPiutangJalan.Size = new System.Drawing.Size(90, 17);
            this.chkPiutangJalan.TabIndex = 75;
            this.chkPiutangJalan.Text = "Piutang Jalan";
            this.chkPiutangJalan.UseVisualStyleBackColor = true;
            // 
            // chkHutang
            // 
            this.chkHutang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkHutang.AutoSize = true;
            this.chkHutang.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkHutang.Enabled = false;
            this.chkHutang.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.chkHutang.Location = new System.Drawing.Point(45, 29);
            this.chkHutang.Name = "chkHutang";
            this.chkHutang.Size = new System.Drawing.Size(61, 17);
            this.chkHutang.TabIndex = 74;
            this.chkHutang.Text = "Hutang";
            this.chkHutang.UseVisualStyleBackColor = true;
            // 
            // txtCustomerARAmount
            // 
            this.txtCustomerARAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCustomerARAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerARAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomerARAmount.Enabled = false;
            this.txtCustomerARAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerARAmount.Location = new System.Drawing.Point(113, 52);
            this.txtCustomerARAmount.Multiline = true;
            this.txtCustomerARAmount.Name = "txtCustomerARAmount";
            this.txtCustomerARAmount.ReadOnly = true;
            this.txtCustomerARAmount.Size = new System.Drawing.Size(207, 20);
            this.txtCustomerARAmount.TabIndex = 79;
            this.txtCustomerARAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtCustomerAPAmount
            // 
            this.txtCustomerAPAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCustomerAPAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerAPAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomerAPAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerAPAmount.Location = new System.Drawing.Point(113, 26);
            this.txtCustomerAPAmount.Multiline = true;
            this.txtCustomerAPAmount.Name = "txtCustomerAPAmount";
            this.txtCustomerAPAmount.ReadOnly = true;
            this.txtCustomerAPAmount.Size = new System.Drawing.Size(207, 20);
            this.txtCustomerAPAmount.TabIndex = 78;
            this.txtCustomerAPAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // gbCustomer
            // 
            this.gbCustomer.Controls.Add(this.txtCustomerAPAmount);
            this.gbCustomer.Controls.Add(this.txtCustomerARAmount);
            this.gbCustomer.Controls.Add(this.txtCustomerARInstallment);
            this.gbCustomer.Controls.Add(this.chkHutang);
            this.gbCustomer.Controls.Add(this.chkPiutangJalan);
            this.gbCustomer.Controls.Add(this.chkPiutangCicil);
            this.gbCustomer.Location = new System.Drawing.Point(334, 133);
            this.gbCustomer.Name = "gbCustomer";
            this.gbCustomer.Size = new System.Drawing.Size(339, 119);
            this.gbCustomer.TabIndex = 84;
            this.gbCustomer.TabStop = false;
            this.gbCustomer.Text = "Kosong";
            // 
            // ctlTransButton1
            // 
            this.ctlTransButton1.CancelButtonEnabled = true;
            this.ctlTransButton1.CancelButtonText = "Cancel";
            this.ctlTransButton1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ctlTransButton1.Location = new System.Drawing.Point(0, 366);
            this.ctlTransButton1.Name = "ctlTransButton1";
            this.ctlTransButton1.SaveButtonEnabled = true;
            this.ctlTransButton1.SaveButtonText = "Cetak";
            this.ctlTransButton1.Size = new System.Drawing.Size(688, 43);
            this.ctlTransButton1.TabIndex = 77;
            // 
            // gpSisa
            // 
            this.gpSisa.Controls.Add(this.label6);
            this.gpSisa.Controls.Add(this.label5);
            this.gpSisa.Controls.Add(this.label3);
            this.gpSisa.Controls.Add(this.txtHutang);
            this.gpSisa.Controls.Add(this.txtPiutangJalan);
            this.gpSisa.Controls.Add(this.txtPiutangCicil);
            this.gpSisa.Location = new System.Drawing.Point(13, 133);
            this.gpSisa.Name = "gpSisa";
            this.gpSisa.Size = new System.Drawing.Size(305, 119);
            this.gpSisa.TabIndex = 85;
            this.gpSisa.TabStop = false;
            this.gpSisa.Text = "Sisa Hutang-Piutang";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(18, 83);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 13);
            this.label6.TabIndex = 83;
            this.label6.Text = "Piutang Cicil";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 53);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 13);
            this.label5.TabIndex = 82;
            this.label5.Text = "Piutang Jalan";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(41, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 13);
            this.label3.TabIndex = 81;
            this.label3.Text = "Hutang";
            // 
            // txtHutang
            // 
            this.txtHutang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHutang.BackColor = System.Drawing.SystemColors.Window;
            this.txtHutang.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtHutang.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHutang.Location = new System.Drawing.Point(105, 28);
            this.txtHutang.Multiline = true;
            this.txtHutang.Name = "txtHutang";
            this.txtHutang.ReadOnly = true;
            this.txtHutang.Size = new System.Drawing.Size(184, 20);
            this.txtHutang.TabIndex = 78;
            this.txtHutang.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtPiutangJalan
            // 
            this.txtPiutangJalan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPiutangJalan.BackColor = System.Drawing.SystemColors.Window;
            this.txtPiutangJalan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPiutangJalan.Enabled = false;
            this.txtPiutangJalan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPiutangJalan.Location = new System.Drawing.Point(105, 54);
            this.txtPiutangJalan.Multiline = true;
            this.txtPiutangJalan.Name = "txtPiutangJalan";
            this.txtPiutangJalan.ReadOnly = true;
            this.txtPiutangJalan.Size = new System.Drawing.Size(184, 20);
            this.txtPiutangJalan.TabIndex = 79;
            this.txtPiutangJalan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtPiutangCicil
            // 
            this.txtPiutangCicil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPiutangCicil.BackColor = System.Drawing.SystemColors.Window;
            this.txtPiutangCicil.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPiutangCicil.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPiutangCicil.Location = new System.Drawing.Point(105, 80);
            this.txtPiutangCicil.Multiline = true;
            this.txtPiutangCicil.Name = "txtPiutangCicil";
            this.txtPiutangCicil.ReadOnly = true;
            this.txtPiutangCicil.Size = new System.Drawing.Size(184, 20);
            this.txtPiutangCicil.TabIndex = 80;
            this.txtPiutangCicil.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.SystemColors.Control;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(4, 7);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(511, 43);
            this.label9.TabIndex = 87;
            this.label9.Text = "Kalkulator Penjualan";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.panel6);
            this.panel1.Controls.Add(this.panel5);
            this.panel1.Location = new System.Drawing.Point(13, 54);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(660, 61);
            this.panel1.TabIndex = 86;
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.label7);
            this.panel6.Controls.Add(this.label2);
            this.panel6.Controls.Add(this.label1);
            this.panel6.Controls.Add(this.txtTotalYangHarusdibayar);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel6.Location = new System.Drawing.Point(0, 19);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(660, 42);
            this.panel6.TabIndex = 75;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.SystemColors.Desktop;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.SystemColors.Window;
            this.label7.Location = new System.Drawing.Point(318, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(10, 42);
            this.label7.TabIndex = 76;
            this.label7.Text = ":";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.Desktop;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Window;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(319, 26);
            this.label2.TabIndex = 77;
            this.label2.Text = "Jumlah yang harus diterima";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.Desktop;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Window;
            this.label1.Location = new System.Drawing.Point(0, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(319, 26);
            this.label1.TabIndex = 76;
            this.label1.Text = "(Setelah Hutang-Piutang)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtTotalYangHarusdibayar
            // 
            this.txtTotalYangHarusdibayar.BackColor = System.Drawing.SystemColors.Desktop;
            this.txtTotalYangHarusdibayar.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalYangHarusdibayar.ForeColor = System.Drawing.SystemColors.Window;
            this.txtTotalYangHarusdibayar.Location = new System.Drawing.Point(328, 0);
            this.txtTotalYangHarusdibayar.Name = "txtTotalYangHarusdibayar";
            this.txtTotalYangHarusdibayar.Size = new System.Drawing.Size(332, 42);
            this.txtTotalYangHarusdibayar.TabIndex = 75;
            this.txtTotalYangHarusdibayar.Text = "0";
            this.txtTotalYangHarusdibayar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.txtGrandTotal);
            this.panel5.Controls.Add(this.label4);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel5.Location = new System.Drawing.Point(0, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(660, 19);
            this.panel5.TabIndex = 74;
            // 
            // txtGrandTotal
            // 
            this.txtGrandTotal.BackColor = System.Drawing.SystemColors.Desktop;
            this.txtGrandTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGrandTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtGrandTotal.ForeColor = System.Drawing.SystemColors.Window;
            this.txtGrandTotal.Location = new System.Drawing.Point(328, 0);
            this.txtGrandTotal.Name = "txtGrandTotal";
            this.txtGrandTotal.Size = new System.Drawing.Size(332, 19);
            this.txtGrandTotal.TabIndex = 74;
            this.txtGrandTotal.Text = "0";
            this.txtGrandTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.SystemColors.Desktop;
            this.label4.Dock = System.Windows.Forms.DockStyle.Left;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.Window;
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(328, 19);
            this.label4.TabIndex = 0;
            this.label4.Text = "Total Penjualan :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblJumlahBayar
            // 
            this.lblJumlahBayar.BackColor = System.Drawing.SystemColors.Desktop;
            this.lblJumlahBayar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJumlahBayar.ForeColor = System.Drawing.SystemColors.Window;
            this.lblJumlahBayar.Location = new System.Drawing.Point(11, 295);
            this.lblJumlahBayar.Name = "lblJumlahBayar";
            this.lblJumlahBayar.Size = new System.Drawing.Size(662, 19);
            this.lblJumlahBayar.TabIndex = 91;
            this.lblJumlahBayar.Text = "Jumlah Pembayaran (DP)";
            // 
            // txtTotalBayar
            // 
            this.txtTotalBayar.BackColor = System.Drawing.SystemColors.Window;
            this.txtTotalBayar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTotalBayar.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalBayar.Location = new System.Drawing.Point(11, 317);
            this.txtTotalBayar.Multiline = true;
            this.txtTotalBayar.Name = "txtTotalBayar";
            this.txtTotalBayar.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTotalBayar.Size = new System.Drawing.Size(662, 35);
            this.txtTotalBayar.TabIndex = 88;
            this.txtTotalBayar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.SystemColors.Control;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(276, 273);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(164, 19);
            this.label8.TabIndex = 90;
            this.label8.Text = "Metode Pembayaran :";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboPaymentType
            // 
            this.cboPaymentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPaymentType.FormattingEnabled = true;
            this.cboPaymentType.Location = new System.Drawing.Point(447, 273);
            this.cboPaymentType.Name = "cboPaymentType";
            this.cboPaymentType.Size = new System.Drawing.Size(226, 21);
            this.cboPaymentType.TabIndex = 89;
            // 
            // frmSalePayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(688, 409);
            this.Controls.Add(this.lblJumlahBayar);
            this.Controls.Add(this.txtTotalBayar);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cboPaymentType);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gpSisa);
            this.Controls.Add(this.gbCustomer);
            this.Controls.Add(this.ctlTransButton1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmSalePayment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmSalePayment";
            this.Load += new System.EventHandler(this.frmSalePayment_Load);
            this.gbCustomer.ResumeLayout(false);
            this.gbCustomer.PerformLayout();
            this.gpSisa.ResumeLayout(false);
            this.gpSisa.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtCustomerARInstallment;
        private Control.ctlTransButton ctlTransButton1;
        private System.Windows.Forms.CheckBox chkPiutangCicil;
        private System.Windows.Forms.CheckBox chkPiutangJalan;
        private System.Windows.Forms.CheckBox chkHutang;
        private System.Windows.Forms.TextBox txtCustomerARAmount;
        private System.Windows.Forms.TextBox txtCustomerAPAmount;
        private System.Windows.Forms.GroupBox gbCustomer;
        private System.Windows.Forms.GroupBox gpSisa;
        private System.Windows.Forms.TextBox txtHutang;
        private System.Windows.Forms.TextBox txtPiutangJalan;
        private System.Windows.Forms.TextBox txtPiutangCicil;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label txtTotalYangHarusdibayar;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label txtGrandTotal;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblJumlahBayar;
        private System.Windows.Forms.TextBox txtTotalBayar;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cboPaymentType;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
    }
}