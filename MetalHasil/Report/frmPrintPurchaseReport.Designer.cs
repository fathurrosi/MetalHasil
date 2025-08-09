namespace MetalHasil.v2.Report
{
    partial class frmPrintPurchaseReport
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
            this.txtDP = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cboFilter = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cboPlatnomor = new System.Windows.Forms.ComboBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.txtNo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cboSupir = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cboMandor = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cboSales = new System.Windows.Forms.ComboBox();
            this.reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtDP);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.cboFilter);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.cboPlatnomor);
            this.panel1.Controls.Add(this.btnApply);
            this.panel1.Controls.Add(this.txtNo);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cboSupir);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cboMandor);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.cboSales);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(788, 136);
            this.panel1.TabIndex = 1;
            // 
            // txtDP
            // 
            this.txtDP.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDP.Location = new System.Drawing.Point(598, 61);
            this.txtDP.Name = "txtDP";
            this.txtDP.Size = new System.Drawing.Size(178, 20);
            this.txtDP.TabIndex = 72;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(521, 65);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 13);
            this.label7.TabIndex = 73;
            this.label7.Text = "Potong DP : ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(45, 17);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 13);
            this.label6.TabIndex = 71;
            this.label6.Text = "Tipe Struk : ";
            // 
            // cboFilter
            // 
            this.cboFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilter.FormattingEnabled = true;
            this.cboFilter.Items.AddRange(new object[] {
            "Pembelian",
            "Penjualan"});
            this.cboFilter.Location = new System.Drawing.Point(116, 12);
            this.cboFilter.Name = "cboFilter";
            this.cboFilter.Size = new System.Drawing.Size(178, 21);
            this.cboFilter.TabIndex = 2;
            this.cboFilter.SelectedIndexChanged += new System.EventHandler(this.cboFilter_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(28, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 13);
            this.label5.TabIndex = 70;
            this.label5.Text = "No. Pol. Mobil : ";
            // 
            // cboPlatnomor
            // 
            this.cboPlatnomor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPlatnomor.FormattingEnabled = true;
            this.cboPlatnomor.Items.AddRange(new object[] {
            "Pembelian",
            "Penjualan"});
            this.cboPlatnomor.Location = new System.Drawing.Point(116, 65);
            this.cboPlatnomor.Name = "cboPlatnomor";
            this.cboPlatnomor.Size = new System.Drawing.Size(178, 21);
            this.cboPlatnomor.TabIndex = 1;
            this.cboPlatnomor.SelectedIndexChanged += new System.EventHandler(this.cbo_SelectedIndexChanged);
            // 
            // btnApply
            // 
            this.btnApply.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApply.Location = new System.Drawing.Point(645, 88);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(131, 26);
            this.btnApply.TabIndex = 6;
            this.btnApply.Text = "Buat Laporan";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // txtNo
            // 
            this.txtNo.Location = new System.Drawing.Point(116, 39);
            this.txtNo.Name = "txtNo";
            this.txtNo.Size = new System.Drawing.Size(178, 20);
            this.txtNo.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(49, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 13);
            this.label4.TabIndex = 67;
            this.label4.Text = "No. Struk : ";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(518, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 13);
            this.label2.TabIndex = 65;
            this.label2.Text = "Nama Supir : ";
            // 
            // cboSupir
            // 
            this.cboSupir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSupir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupir.FormattingEnabled = true;
            this.cboSupir.Items.AddRange(new object[] {
            "Pembelian",
            "Penjualan"});
            this.cboSupir.Location = new System.Drawing.Point(598, 36);
            this.cboSupir.Name = "cboSupir";
            this.cboSupir.Size = new System.Drawing.Size(178, 21);
            this.cboSupir.TabIndex = 5;
            this.cboSupir.SelectedIndexChanged += new System.EventHandler(this.cbo_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(506, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 13);
            this.label1.TabIndex = 63;
            this.label1.Text = "Nama Mandor : ";
            // 
            // cboMandor
            // 
            this.cboMandor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboMandor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMandor.FormattingEnabled = true;
            this.cboMandor.Items.AddRange(new object[] {
            "Pembelian",
            "Penjualan"});
            this.cboMandor.Location = new System.Drawing.Point(598, 9);
            this.cboMandor.Name = "cboMandor";
            this.cboMandor.Size = new System.Drawing.Size(178, 21);
            this.cboMandor.TabIndex = 4;
            this.cboMandor.SelectedIndexChanged += new System.EventHandler(this.cbo_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(37, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 61;
            this.label3.Text = "Nama Sales : ";
            // 
            // cboSales
            // 
            this.cboSales.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSales.FormattingEnabled = true;
            this.cboSales.Items.AddRange(new object[] {
            "Pembelian",
            "Penjualan"});
            this.cboSales.Location = new System.Drawing.Point(116, 92);
            this.cboSales.Name = "cboSales";
            this.cboSales.Size = new System.Drawing.Size(178, 21);
            this.cboSales.TabIndex = 2;
            this.cboSales.SelectedIndexChanged += new System.EventHandler(this.cbo_SelectedIndexChanged);
            // 
            // reportViewer
            // 
            this.reportViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer.Location = new System.Drawing.Point(0, 136);
            this.reportViewer.Name = "reportViewer";
            this.reportViewer.ShowBackButton = false;
            this.reportViewer.ShowContextMenu = false;
            this.reportViewer.ShowCredentialPrompts = false;
            this.reportViewer.ShowDocumentMapButton = false;
            this.reportViewer.ShowExportButton = false;
            this.reportViewer.ShowFindControls = false;
            this.reportViewer.ShowPageNavigationControls = false;
            this.reportViewer.ShowParameterPrompts = false;
            this.reportViewer.ShowProgress = false;
            this.reportViewer.ShowPromptAreaButton = false;
            this.reportViewer.ShowRefreshButton = false;
            this.reportViewer.ShowStopButton = false;
            this.reportViewer.Size = new System.Drawing.Size(788, 400);
            this.reportViewer.TabIndex = 1;
            // 
            // frmPrintPurchaseReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(788, 536);
            this.Controls.Add(this.reportViewer);
            this.Controls.Add(this.panel1);
            this.Name = "frmPrintPurchaseReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cetak Laporan Penjualan";
            this.Load += new System.EventHandler(this.frmPrintReport_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboSupir;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboMandor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboSales;
        private System.Windows.Forms.TextBox txtNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboPlatnomor;
        public System.Windows.Forms.ComboBox cboFilter;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtDP;
        private System.Windows.Forms.Label label7;
    }
}