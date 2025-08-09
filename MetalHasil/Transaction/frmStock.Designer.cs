namespace MetalHasil.v2.Transaction
{
    partial class frmStock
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.ctlHeader1 = new MetalHasil.v2.Control.ctlHeader();
            this.ctlFooter1 = new MetalHasil.v2.Control.ctlFooter();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Satuan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_bp_1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_bp_2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col__bp_3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col__bp_4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col__bp_5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TotalStock_Beli = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TotalRupiah_Beli = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TotalStock_Jual = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TotalRupiah_Jual = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Stok_Awal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKeterangan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.grid);
            this.panel1.Controls.Add(this.ctlHeader1);
            this.panel1.Controls.Add(this.ctlFooter1);
            this.panel1.Location = new System.Drawing.Point(3, 39);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1015, 462);
            this.panel1.TabIndex = 2;
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Code,
            this.colName,
            this.colStock,
            this.Satuan,
            this.col_bp_1,
            this.col_bp_2,
            this.col__bp_3,
            this.col__bp_4,
            this.col__bp_5,
            this.total,
            this.col_TotalStock_Beli,
            this.col_TotalRupiah_Beli,
            this.col_TotalStock_Jual,
            this.col_TotalRupiah_Jual,
            this.col_Stok_Awal,
            this.colKeterangan});
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 25);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1015, 414);
            this.grid.TabIndex = 9;
            // 
            // ctlHeader1
            // 
            this.ctlHeader1.DeleteButton = null;
            this.ctlHeader1.DeleteButtonEnabled = false;
            this.ctlHeader1.DeleteButtonText = "&Delete";
            this.ctlHeader1.DeleteButtonVisible = false;
            this.ctlHeader1.Dock = System.Windows.Forms.DockStyle.Top;
            this.ctlHeader1.EditButton = null;
            this.ctlHeader1.EditButtonEnabled = true;
            this.ctlHeader1.EditButtonText = "&Edit";
            this.ctlHeader1.EditButtonVisible = true;
            this.ctlHeader1.EnableSearch = true;
            this.ctlHeader1.IsLookup = false;
            this.ctlHeader1.Location = new System.Drawing.Point(0, 0);
            this.ctlHeader1.Name = "ctlHeader1";
            this.ctlHeader1.NewButton = null;
            this.ctlHeader1.NewButtonEnabled = true;
            this.ctlHeader1.NewButtonText = "&Add";
            this.ctlHeader1.NewButtonVisible = true;
            this.ctlHeader1.PrintButtonText = "Print to Excel";
            this.ctlHeader1.PrintButtonVisible = true;
            this.ctlHeader1.Size = new System.Drawing.Size(1015, 25);
            this.ctlHeader1.TabIndex = 8;
            this.ctlHeader1.TextToSearch = "";
            // 
            // ctlFooter1
            // 
            this.ctlFooter1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ctlFooter1.Location = new System.Drawing.Point(0, 439);
            this.ctlFooter1.Name = "ctlFooter1";
            this.ctlFooter1.Offset = 0;
            this.ctlFooter1.PageIndex = 1;
            this.ctlFooter1.Size = new System.Drawing.Size(1015, 23);
            this.ctlFooter1.TabIndex = 7;
            this.ctlFooter1.TotalRows = 0;
            // 
            // cboCategory
            // 
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Location = new System.Drawing.Point(57, 12);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(188, 21);
            this.cboCategory.TabIndex = 3;
            this.cboCategory.SelectedIndexChanged += new System.EventHandler(this.cboCategory_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Barang :";
            // 
            // Code
            // 
            this.Code.DataPropertyName = "Code";
            this.Code.HeaderText = "Code";
            this.Code.Name = "Code";
            this.Code.ReadOnly = true;
            this.Code.Visible = false;
            // 
            // colName
            // 
            this.colName.DataPropertyName = "Name";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colName.DefaultCellStyle = dataGridViewCellStyle1;
            this.colName.HeaderText = "Jenis Barang";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.Width = 170;
            // 
            // colStock
            // 
            this.colStock.DataPropertyName = "Stock";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N0";
            this.colStock.DefaultCellStyle = dataGridViewCellStyle2;
            this.colStock.HeaderText = "Stok";
            this.colStock.Name = "colStock";
            this.colStock.ReadOnly = true;
            // 
            // Satuan
            // 
            this.Satuan.DataPropertyName = "UnitName";
            this.Satuan.HeaderText = "Satuan";
            this.Satuan.Name = "Satuan";
            this.Satuan.ReadOnly = true;
            this.Satuan.Width = 50;
            // 
            // col_bp_1
            // 
            this.col_bp_1.DataPropertyName = "bp_1";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "n2";
            dataGridViewCellStyle3.NullValue = "0";
            this.col_bp_1.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_bp_1.HeaderText = "Harga 0";
            this.col_bp_1.Name = "col_bp_1";
            this.col_bp_1.ReadOnly = true;
            this.col_bp_1.Visible = false;
            // 
            // col_bp_2
            // 
            this.col_bp_2.DataPropertyName = "bp_2";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "n2";
            dataGridViewCellStyle4.NullValue = "0";
            this.col_bp_2.DefaultCellStyle = dataGridViewCellStyle4;
            this.col_bp_2.HeaderText = "Harga 1";
            this.col_bp_2.Name = "col_bp_2";
            this.col_bp_2.ReadOnly = true;
            // 
            // col__bp_3
            // 
            this.col__bp_3.DataPropertyName = "bp_3";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "n2";
            dataGridViewCellStyle5.NullValue = "0";
            this.col__bp_3.DefaultCellStyle = dataGridViewCellStyle5;
            this.col__bp_3.HeaderText = "Harga 2";
            this.col__bp_3.Name = "col__bp_3";
            this.col__bp_3.ReadOnly = true;
            // 
            // col__bp_4
            // 
            this.col__bp_4.DataPropertyName = "bp_4";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "n2";
            dataGridViewCellStyle6.NullValue = "0";
            this.col__bp_4.DefaultCellStyle = dataGridViewCellStyle6;
            this.col__bp_4.HeaderText = "Harga 3";
            this.col__bp_4.Name = "col__bp_4";
            this.col__bp_4.ReadOnly = true;
            // 
            // col__bp_5
            // 
            this.col__bp_5.DataPropertyName = "bp_4";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "n2";
            dataGridViewCellStyle7.NullValue = "0";
            this.col__bp_5.DefaultCellStyle = dataGridViewCellStyle7;
            this.col__bp_5.HeaderText = "Harga 4";
            this.col__bp_5.Name = "col__bp_5";
            this.col__bp_5.ReadOnly = true;
            // 
            // total
            // 
            this.total.DataPropertyName = "TotalRupiah_Harga3";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.Format = "n2";
            dataGridViewCellStyle8.NullValue = "0";
            this.total.DefaultCellStyle = dataGridViewCellStyle8;
            this.total.HeaderText = "Total (Rp. Harga 3)";
            this.total.Name = "total";
            this.total.ReadOnly = true;
            // 
            // col_TotalStock_Beli
            // 
            this.col_TotalStock_Beli.DataPropertyName = "TotalStock_Beli";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle9.Format = "n2";
            dataGridViewCellStyle9.NullValue = "0";
            this.col_TotalStock_Beli.DefaultCellStyle = dataGridViewCellStyle9;
            this.col_TotalStock_Beli.HeaderText = "Stok Masuk";
            this.col_TotalStock_Beli.Name = "col_TotalStock_Beli";
            this.col_TotalStock_Beli.ReadOnly = true;
            // 
            // col_TotalRupiah_Beli
            // 
            this.col_TotalRupiah_Beli.DataPropertyName = "TotalRupiah_Beli";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle10.Format = "n2";
            dataGridViewCellStyle10.NullValue = "0";
            this.col_TotalRupiah_Beli.DefaultCellStyle = dataGridViewCellStyle10;
            this.col_TotalRupiah_Beli.HeaderText = "Uang Keluar";
            this.col_TotalRupiah_Beli.Name = "col_TotalRupiah_Beli";
            this.col_TotalRupiah_Beli.ReadOnly = true;
            // 
            // col_TotalStock_Jual
            // 
            this.col_TotalStock_Jual.DataPropertyName = "TotalStock_Jual";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle11.Format = "n2";
            dataGridViewCellStyle11.NullValue = "0";
            this.col_TotalStock_Jual.DefaultCellStyle = dataGridViewCellStyle11;
            this.col_TotalStock_Jual.HeaderText = "Stok Keluar";
            this.col_TotalStock_Jual.Name = "col_TotalStock_Jual";
            this.col_TotalStock_Jual.ReadOnly = true;
            // 
            // col_TotalRupiah_Jual
            // 
            this.col_TotalRupiah_Jual.DataPropertyName = "TotalRupiah_Jual";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle12.Format = "n2";
            dataGridViewCellStyle12.NullValue = "0";
            this.col_TotalRupiah_Jual.DefaultCellStyle = dataGridViewCellStyle12;
            this.col_TotalRupiah_Jual.HeaderText = "Uang Masuk";
            this.col_TotalRupiah_Jual.Name = "col_TotalRupiah_Jual";
            this.col_TotalRupiah_Jual.ReadOnly = true;
            // 
            // col_Stok_Awal
            // 
            this.col_Stok_Awal.DataPropertyName = "Stok_Awal";
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle13.Format = "n2";
            dataGridViewCellStyle13.NullValue = "0";
            this.col_Stok_Awal.DefaultCellStyle = dataGridViewCellStyle13;
            this.col_Stok_Awal.HeaderText = "Stok Awal";
            this.col_Stok_Awal.Name = "col_Stok_Awal";
            this.col_Stok_Awal.ReadOnly = true;
            // 
            // colKeterangan
            // 
            this.colKeterangan.DataPropertyName = "stock_remark";
            this.colKeterangan.HeaderText = "Keterangan";
            this.colKeterangan.Name = "colKeterangan";
            this.colKeterangan.ReadOnly = true;
            this.colKeterangan.Width = 300;
            // 
            // frmStock
            // 
            this.AllowCreate = true;
            this.AllowDelete = true;
            this.AllowEdit = true;
            this.AllowPrint = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 502);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.panel1);
            this.Name = "frmStock";
            this.Text = "Stok Barang";
            this.Load += new System.EventHandler(this.frmStock_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label label1;
        private Control.ctlFooter ctlFooter1;
        private System.Windows.Forms.DataGridView grid;
        private Control.ctlHeader ctlHeader1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn Satuan;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_bp_1;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_bp_2;
        private System.Windows.Forms.DataGridViewTextBoxColumn col__bp_3;
        private System.Windows.Forms.DataGridViewTextBoxColumn col__bp_4;
        private System.Windows.Forms.DataGridViewTextBoxColumn col__bp_5;
        private System.Windows.Forms.DataGridViewTextBoxColumn total;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_TotalStock_Beli;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_TotalRupiah_Beli;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_TotalStock_Jual;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_TotalRupiah_Jual;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Stok_Awal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKeterangan;
    }
}