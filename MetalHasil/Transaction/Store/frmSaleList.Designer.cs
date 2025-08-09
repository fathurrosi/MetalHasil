namespace MetalHasil.v2.Transaction.Store
{
    partial class frmSaleList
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ctlHeader1 = new MetalHasil.v2.Control.ctlHeader();
            this.ctlFooter1 = new MetalHasil.v2.Control.ctlFooter();
            this.grid = new System.Windows.Forms.DataGridView();
            this.colSaleDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSaleNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.conStruk = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaymentTypeDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colJumlahBayar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // ctlHeader1
            // 
            this.ctlHeader1.DeleteButton = null;
            this.ctlHeader1.DeleteButtonEnabled = false;
            this.ctlHeader1.DeleteButtonText = "Hapus";
            this.ctlHeader1.Dock = System.Windows.Forms.DockStyle.Top;
            this.ctlHeader1.EditButton = null;
            this.ctlHeader1.EditButtonEnabled = true;
            this.ctlHeader1.EditButtonText = "View";
            this.ctlHeader1.EnableSearch = true;
            this.ctlHeader1.IsLookup = false;
            this.ctlHeader1.Location = new System.Drawing.Point(0, 0);
            this.ctlHeader1.Name = "ctlHeader1";
            this.ctlHeader1.NewButton = null;
            this.ctlHeader1.NewButtonEnabled = true;
            this.ctlHeader1.NewButtonText = "New Transaction";
            this.ctlHeader1.Size = new System.Drawing.Size(777, 25);
            this.ctlHeader1.TabIndex = 5;
            this.ctlHeader1.TextToSearch = "";
            // 
            // ctlFooter1
            // 
            this.ctlFooter1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ctlFooter1.Location = new System.Drawing.Point(0, 322);
            this.ctlFooter1.Name = "ctlFooter1";
            this.ctlFooter1.Offset = 0;
            this.ctlFooter1.PageIndex = 1;
            this.ctlFooter1.Size = new System.Drawing.Size(777, 23);
            this.ctlFooter1.TabIndex = 6;
            this.ctlFooter1.TotalRows = 0;
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSaleDate,
            this.colCustomerName,
            this.colSaleNo,
            this.conStruk,
            this.colTotalQty,
            this.colNotes,
            this.colTotalPrice,
            this.colPaymentTypeDesc,
            this.colJumlahBayar});
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 25);
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(777, 297);
            this.grid.TabIndex = 7;
            // 
            // colSaleDate
            // 
            this.colSaleDate.DataPropertyName = "SaleDate";
            dataGridViewCellStyle5.Format = "dd - MMM - yyyy";
            this.colSaleDate.DefaultCellStyle = dataGridViewCellStyle5;
            this.colSaleDate.HeaderText = "Tgl Transaksi";
            this.colSaleDate.Name = "colSaleDate";
            this.colSaleDate.ReadOnly = true;
            // 
            // colCustomerName
            // 
            this.colCustomerName.DataPropertyName = "CustomerName";
            this.colCustomerName.HeaderText = "Pelanggan";
            this.colCustomerName.Name = "colCustomerName";
            this.colCustomerName.ReadOnly = true;
            // 
            // colSaleNo
            // 
            this.colSaleNo.DataPropertyName = "SaleNo";
            this.colSaleNo.HeaderText = "Nomor Transaksi";
            this.colSaleNo.Name = "colSaleNo";
            this.colSaleNo.ReadOnly = true;
            this.colSaleNo.Visible = false;
            this.colSaleNo.Width = 150;
            // 
            // conStruk
            // 
            this.conStruk.DataPropertyName = "Counter";
            this.conStruk.HeaderText = "No Struk";
            this.conStruk.Name = "conStruk";
            this.conStruk.ReadOnly = true;
            // 
            // colTotalQty
            // 
            this.colTotalQty.DataPropertyName = "TotalQty";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.NullValue = null;
            this.colTotalQty.DefaultCellStyle = dataGridViewCellStyle6;
            this.colTotalQty.HeaderText = "Total Penjualan";
            this.colTotalQty.Name = "colTotalQty";
            this.colTotalQty.ReadOnly = true;
            this.colTotalQty.Visible = false;
            this.colTotalQty.Width = 200;
            // 
            // colNotes
            // 
            this.colNotes.DataPropertyName = "Notes";
            this.colNotes.HeaderText = "Total Barang";
            this.colNotes.Name = "colNotes";
            this.colNotes.ReadOnly = true;
            // 
            // colTotalPrice
            // 
            this.colTotalPrice.DataPropertyName = "TotalPrice";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "N2";
            dataGridViewCellStyle7.NullValue = null;
            this.colTotalPrice.DefaultCellStyle = dataGridViewCellStyle7;
            this.colTotalPrice.HeaderText = "Total Harga";
            this.colTotalPrice.Name = "colTotalPrice";
            this.colTotalPrice.ReadOnly = true;
            this.colTotalPrice.Width = 200;
            // 
            // colPaymentTypeDesc
            // 
            this.colPaymentTypeDesc.DataPropertyName = "PaymentTypeDesc";
            this.colPaymentTypeDesc.HeaderText = "Tipe Pembayaran";
            this.colPaymentTypeDesc.Name = "colPaymentTypeDesc";
            this.colPaymentTypeDesc.ReadOnly = true;
            this.colPaymentTypeDesc.Width = 150;
            // 
            // colJumlahBayar
            // 
            this.colJumlahBayar.DataPropertyName = "TotalPayment";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.Format = "N2";
            this.colJumlahBayar.DefaultCellStyle = dataGridViewCellStyle8;
            this.colJumlahBayar.HeaderText = "Total Pembayaran";
            this.colJumlahBayar.Name = "colJumlahBayar";
            this.colJumlahBayar.ReadOnly = true;
            this.colJumlahBayar.Width = 200;
            // 
            // frmSaleList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(777, 345);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.ctlFooter1);
            this.Controls.Add(this.ctlHeader1);
            this.Name = "frmSaleList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmSaleList";
            this.Load += new System.EventHandler(this.frmSaleList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Control.ctlHeader ctlHeader1;
        private Control.ctlFooter ctlFooter1;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaleDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaleNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn conStruk;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentTypeDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJumlahBayar;
    }
}