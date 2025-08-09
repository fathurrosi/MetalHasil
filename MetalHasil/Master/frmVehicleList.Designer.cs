namespace MetalHasil.v2.Master
{
    partial class frmVehicleList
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
            this.ctlFooter1 = new MetalHasil.v2.Control.ctlFooter();
            this.ctlHeader1 = new MetalHasil.v2.Control.ctlHeader();
            this.grid = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlatnomor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlatDisplay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKapasitas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // ctlFooter1
            // 
            this.ctlFooter1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ctlFooter1.Location = new System.Drawing.Point(0, 238);
            this.ctlFooter1.Name = "ctlFooter1";
            this.ctlFooter1.Offset = 0;
            this.ctlFooter1.PageIndex = 1;
            this.ctlFooter1.Size = new System.Drawing.Size(724, 23);
            this.ctlFooter1.TabIndex = 0;
            this.ctlFooter1.TotalRows = 0;
            // 
            // ctlHeader1
            // 
            this.ctlHeader1.DeleteButton = null;
            this.ctlHeader1.DeleteButtonEnabled = true;
            this.ctlHeader1.DeleteButtonText = "&Delete";
            this.ctlHeader1.DeleteButtonVisible = true;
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
            this.ctlHeader1.PrintButtonText = "Report";
            this.ctlHeader1.PrintButtonVisible = false;
            this.ctlHeader1.Size = new System.Drawing.Size(724, 25);
            this.ctlHeader1.TabIndex = 1;
            this.ctlHeader1.TextToSearch = "";
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.colName,
            this.colPlatnomor,
            this.colPlatDisplay,
            this.colKapasitas,
            this.colUnit});
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 25);
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(724, 213);
            this.grid.TabIndex = 4;
            // 
            // ID
            // 
            this.ID.DataPropertyName = "ID";
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ID.Visible = false;
            // 
            // colName
            // 
            this.colName.DataPropertyName = "Jenis";
            this.colName.HeaderText = "Jenis";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.Width = 200;
            // 
            // colPlatnomor
            // 
            this.colPlatnomor.DataPropertyName = "Platnomor";
            this.colPlatnomor.HeaderText = "Platnomor";
            this.colPlatnomor.Name = "colPlatnomor";
            this.colPlatnomor.ReadOnly = true;
            this.colPlatnomor.Visible = false;
            // 
            // colPlatDisplay
            // 
            this.colPlatDisplay.DataPropertyName = "PlatDisplay";
            this.colPlatDisplay.HeaderText = "Plat Nomor";
            this.colPlatDisplay.Name = "colPlatDisplay";
            this.colPlatDisplay.ReadOnly = true;
            // 
            // colKapasitas
            // 
            this.colKapasitas.DataPropertyName = "Kapasitas";
            this.colKapasitas.HeaderText = "Daya Muat (Kapasitas)";
            this.colKapasitas.Name = "colKapasitas";
            this.colKapasitas.ReadOnly = true;
            this.colKapasitas.Width = 200;
            // 
            // colUnit
            // 
            this.colUnit.DataPropertyName = "Unit";
            this.colUnit.HeaderText = "Satuan Berat";
            this.colUnit.Name = "colUnit";
            this.colUnit.ReadOnly = true;
            // 
            // frmVehicleList
            // 
            this.AllowCreate = true;
            this.AllowDelete = true;
            this.AllowEdit = true;
            this.AllowPrint = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(724, 261);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.ctlHeader1);
            this.Controls.Add(this.ctlFooter1);
            this.Name = "frmVehicleList";
            this.Text = "frmVehicleList";
            this.Load += new System.EventHandler(this.frmvehicleList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Control.ctlFooter ctlFooter1;
        private Control.ctlHeader ctlHeader1;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlatnomor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlatDisplay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKapasitas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
    }
}