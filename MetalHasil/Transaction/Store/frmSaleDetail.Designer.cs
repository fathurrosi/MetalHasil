namespace MetalHasil.v2.Transaction.Store
{
    partial class frmSaleDetail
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
            this.ctlMaster1 = new MetalHasil.v2.Control.ctlTransButton();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.grid = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colqty1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colbp_1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colqty2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colbp_2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colqty3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colbp_3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colqty4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colbp_4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colqty5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colbp_5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // ctlMaster1
            // 
            this.ctlMaster1.CancelButtonEnabled = true;
            this.ctlMaster1.CancelButtonText = "Cancel";
            this.ctlMaster1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ctlMaster1.Location = new System.Drawing.Point(0, 330);
            this.ctlMaster1.Name = "ctlMaster1";
            this.ctlMaster1.SaveButtonEnabled = true;
            this.ctlMaster1.SaveButtonText = "Ok";
            this.ctlMaster1.SaveButtonVisible = true;
            this.ctlMaster1.Size = new System.Drawing.Size(942, 45);
            this.ctlMaster1.TabIndex = 2;
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Location = new System.Drawing.Point(12, 36);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(914, 20);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyUp);
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Code,
            this.colName,
            this.colUnitName,
            this.colStock,
            this.colqty1,
            this.colbp_1,
            this.colqty2,
            this.colbp_2,
            this.colqty3,
            this.colbp_3,
            this.colqty4,
            this.colbp_4,
            this.colqty5,
            this.colbp_5,
            this.colCategory});
            this.grid.Location = new System.Drawing.Point(12, 62);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(914, 262);
            this.grid.TabIndex = 1;
            this.grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellDoubleClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(8, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 20);
            this.label1.TabIndex = 48;
            this.label1.Text = "Cari Barang :";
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
            this.colName.HeaderText = "Nama Barang";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.Width = 160;
            // 
            // colUnitName
            // 
            this.colUnitName.DataPropertyName = "UnitName";
            this.colUnitName.HeaderText = "Satuan";
            this.colUnitName.Name = "colUnitName";
            this.colUnitName.ReadOnly = true;
            this.colUnitName.Width = 50;
            // 
            // colStock
            // 
            this.colStock.DataPropertyName = "Stock";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N2";
            this.colStock.DefaultCellStyle = dataGridViewCellStyle2;
            this.colStock.HeaderText = "Stock";
            this.colStock.Name = "colStock";
            this.colStock.ReadOnly = true;
            // 
            // colqty1
            // 
            this.colqty1.DataPropertyName = "qty_1";
            this.colqty1.HeaderText = "Qty 1";
            this.colqty1.Name = "colqty1";
            this.colqty1.ReadOnly = true;
            this.colqty1.Visible = false;
            this.colqty1.Width = 50;
            // 
            // colbp_1
            // 
            this.colbp_1.DataPropertyName = "sp_1";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "n0";
            this.colbp_1.DefaultCellStyle = dataGridViewCellStyle3;
            this.colbp_1.HeaderText = "Harga Jual 1";
            this.colbp_1.Name = "colbp_1";
            this.colbp_1.ReadOnly = true;
            // 
            // colqty2
            // 
            this.colqty2.DataPropertyName = "qty_2";
            this.colqty2.HeaderText = "Qty2";
            this.colqty2.Name = "colqty2";
            this.colqty2.ReadOnly = true;
            this.colqty2.Visible = false;
            this.colqty2.Width = 50;
            // 
            // colbp_2
            // 
            this.colbp_2.DataPropertyName = "sp_2";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "n0";
            this.colbp_2.DefaultCellStyle = dataGridViewCellStyle4;
            this.colbp_2.HeaderText = "Harga Jual 2";
            this.colbp_2.Name = "colbp_2";
            this.colbp_2.ReadOnly = true;
            // 
            // colqty3
            // 
            this.colqty3.DataPropertyName = "qty_3";
            this.colqty3.HeaderText = "Qty3";
            this.colqty3.Name = "colqty3";
            this.colqty3.ReadOnly = true;
            this.colqty3.Visible = false;
            this.colqty3.Width = 50;
            // 
            // colbp_3
            // 
            this.colbp_3.DataPropertyName = "sp_3";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "n0";
            this.colbp_3.DefaultCellStyle = dataGridViewCellStyle5;
            this.colbp_3.HeaderText = "Harga Jual 3";
            this.colbp_3.Name = "colbp_3";
            this.colbp_3.ReadOnly = true;
            // 
            // colqty4
            // 
            this.colqty4.DataPropertyName = "qty_4";
            this.colqty4.HeaderText = "Qty4";
            this.colqty4.Name = "colqty4";
            this.colqty4.ReadOnly = true;
            this.colqty4.Visible = false;
            this.colqty4.Width = 50;
            // 
            // colbp_4
            // 
            this.colbp_4.DataPropertyName = "sp_4";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "n0";
            this.colbp_4.DefaultCellStyle = dataGridViewCellStyle6;
            this.colbp_4.HeaderText = "Harga Jual 4";
            this.colbp_4.Name = "colbp_4";
            this.colbp_4.ReadOnly = true;
            // 
            // colqty5
            // 
            this.colqty5.DataPropertyName = "qty_5";
            this.colqty5.HeaderText = "Qty5";
            this.colqty5.Name = "colqty5";
            this.colqty5.ReadOnly = true;
            this.colqty5.Visible = false;
            this.colqty5.Width = 50;
            // 
            // colbp_5
            // 
            this.colbp_5.DataPropertyName = "sp_5";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "n0";
            this.colbp_5.DefaultCellStyle = dataGridViewCellStyle7;
            this.colbp_5.HeaderText = "Harga Jual 5";
            this.colbp_5.Name = "colbp_5";
            this.colbp_5.ReadOnly = true;
            // 
            // colCategory
            // 
            this.colCategory.DataPropertyName = "CategoryName";
            this.colCategory.HeaderText = "Kategori";
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            // 
            // frmSaleDetail
            // 
            this.AllowCreate = true;
            this.AllowDelete = true;
            this.AllowEdit = true;
            this.AllowPrint = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.ClientSize = new System.Drawing.Size(942, 375);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.ctlMaster1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSaleDetail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Pilih Barang";
            this.Load += new System.EventHandler(this.frmSaleDetail_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Control.ctlTransButton ctlMaster1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colqty1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colbp_1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colqty2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colbp_2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colqty3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colbp_3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colqty4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colbp_4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colqty5;
        private System.Windows.Forms.DataGridViewTextBoxColumn colbp_5;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
    }
}