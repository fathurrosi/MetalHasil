using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Logic;
using MetalHasil.Dta;
using MetalHasil.Dto;
using MetalHasil.v2.Master;
using Newtonsoft.Json;

namespace MetalHasil.v2.Transaction
{
    public partial class frmCustomerLookup :  MasterPage, IMasterHeader, IMasterFooter, ITransButton
    {
        public frmCustomerLookup()
        {
            InitializeComponent();
            grid.CellContentDoubleClick += new DataGridViewCellEventHandler(grid_CellDoubleClick); 
            ctlTransButton1.SaveButtonText = "OK";
            //this.KeyPreview = true; this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
            txtSearch.KeyUp+=new KeyEventHandler(txtSearch_KeyUp);

        }


        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                this.ActiveControl = grid;
            }
            else
            {
                Search();
            }
        }
        //private void FormKeyDown(object sender, KeyEventArgs e)
        //{
        //     if (e.Control && e.KeyCode == Keys.Enter)  Add();
        //    else if (e.KeyCode == Keys.Enter) Save();
        //    else if (e.Alt && e.KeyCode == Keys.Enter) Edit();
        //    else if (e.KeyCode == Keys.Delete) Delete();
        //    else if (e.KeyCode == Keys.Escape)
        //    {
        //        if (this.Modal) DialogResult = System.Windows.Forms.DialogResult.Cancel;
        //        else
        //        {
        //            if (MessageBox.Show("Anda yakin ingin menutup halaman ini?", "Confirmation", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
        //            {
        //                this.Close();
        //            }
        //        }
        //    }
        //}
        
        public string Address { get; set; }
  
        public string TextToSearch { get; set; }
        public string SelectedValue { get; set; }
        public string SelectedText { get; set; }
        
        
     
        public void Search()
        {
            LoadData(txtSearch.Text, ctlFooter1.Offset, ctlFooter1.PageSize);
        }

        void LoadData(string text, int offset, int pageSize)
        {

            List<Customer> list = CustomerItem.GetPaging(text, offset, pageSize);
            grid.DataSource = list;//.Select(o => new { o.Code, o.Name,o.Description,o.Barcode,o.QuantityInStock}).ToList();
            ctlFooter1.TotalRows = CustomerItem.GetRecordCount(text);
        }
        public override void _Add()
        {
            Add();
        }
        public override void _Edit()
        {
            Edit();
        }

        public override void _Delete()
        {
            Delete();
        }
        public void Add()
        {
            frmCustomer f = new frmCustomer();
            f.Text = this.Text;
            if (f.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Search();
            }
        }

        public void Edit()
        {
            DataGridViewRow vRow = grid.CurrentRow;
            if (vRow == null) return;
            frmCustomer f = new frmCustomer();
            f.Text = this.Text;
            int Row = grid.CurrentRow.Index;
            f.Code = string.Format("{0}", grid[0, Row].Value);
            //f.Username = Utilities.Username;
            if (f.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Search();
            }
        }

        public void Delete()
        {
            DataGridViewRow vRow = grid.CurrentRow;
            if (vRow == null) return;
            int Row = grid.CurrentRow.Index;
            DialogResult dialogResult = MessageBox.Show("Apakah anda yakin ingin menghapus data ini??", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == System.Windows.Forms.DialogResult.Yes)
            {
                Customer item = CustomerItem.GetByCode(grid[0, Row].Value.ToString());
                int result = CustomerItem.Delete(grid[0, Row].Value.ToString());
                if (result > 0)
                {
                    Log.Delete(JsonConvert.SerializeObject(item));
                    Search();
                }
            }
        }

        private void grid_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            DataGridView dv = (DataGridView)sender;
            DataGridViewRow row = dv.Rows[e.RowIndex];
            row.MinimumHeight = 200;

        }


        static frmCustomerList _instance;
        public static frmCustomerList GetInstance()
        {
            if (_instance == null)
            {
                _instance = new frmCustomerList();
            }
            return _instance;
        }

        private void frmCustomerList_FormClosed(object sender, FormClosedEventArgs e)
        {
            _instance = null;
        }


        public void Print()
        {
            //string reportPath = Directory.GetCurrentDirectory() + "\\Report\\Catalog.rdlc";
            //Report.frmReportViewer f = new Report.frmReportViewer();
            //f.ReportName = "Catalog";
            //f.ReportPath = reportPath;
            //f.DataSource = CatalogItem.GetAll();
            //f.ShowDialog();
        }

        public bool IsValid()
        {
            DataGridViewRow vRow = grid.CurrentRow;
            if (vRow == null)
            {
                Utilities.ShowValidation("Anda belom memilih record!");
                return false;
            }
            return true;
        }

        public void Save()
        {
            DataGridViewRow vRow = grid.CurrentRow;
            if (vRow == null) return;

            SelectedValue = string.Format("{0}", grid["colCode", vRow.Index].Value);
            SelectedText = string.Format("{0}", grid["colName", vRow.Index].Value);
            Address = string.Format("{0}", grid["colAddress", vRow.Index].Value);

            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        public void Cancel()
        {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void frmCustomerLookup_Load(object sender, EventArgs e)
        {            
            Search();
            txtSearch.Focus();
        }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Save();
        }   
    }
}
