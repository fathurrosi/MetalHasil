//using MetalHasil.Dta;
////using MetalHasil.Dto;
//using LogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using MetalHasil.Logic;
using MetalHasil.Dto;
using MetalHasil.Dta;

namespace MetalHasil.v2.Master.Store
{
    public partial class frmCustomerList : MasterPage, IMasterHeader, IMasterFooter
    {


        public frmCustomerList()
        {
            InitializeComponent();

            //this.KeyPreview = true;this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
        }

        //private void FormKeyDown(object sender, KeyEventArgs e)
        //{
        //     if (e.Control && e.KeyCode == Keys.Enter)  Add();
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

        public void Search()
        {
            string textToSearch = ctlHeader1.TextToSearch;
            LoadData(textToSearch, ctlFooter1.Offset, ctlFooter1.PageSize);
        }

        void LoadData(string text, int offset, int pageSize)
        {

            List<Customer> list = CustomerItem.GetPaging(text, offset, pageSize);
            grid.DataSource = list;
            ctlFooter1.TotalRows = CustomerItem.GetRecordCount(text);
        }

        public override void _Add()
        {
            Add();
        }

        public void Add()
        {
            frmCustomer f = new frmCustomer();
            //f.Username = Utilities.Username;
            f.Text = this.Text;
            if (f.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Search();
            }
        }

        public override void _Edit()
        {
            Edit();
        }

        public void Edit()
        {
            DataGridViewRow vRow = grid.CurrentRow;
            if (vRow == null) return;
            frmCustomer f = new frmCustomer();
            int rowIndex = grid.CurrentRow.Index;
            f.Code = string.Format("{0}", grid.Rows[rowIndex].Cells["colID"].Value);
            //f.Username = Utilities.Username;
            f.Text = this.Text;
            if (f.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Search();
            }
        }

        public override void _Delete()
        {
            Delete();
        }
        public void Delete()
        {
            DataGridViewRow vRow = grid.CurrentRow;
            if (vRow == null) return;
            int rowIndex = grid.CurrentRow.Index;
            DialogResult dialogResult = MessageBox.Show("Apakah anda yakin ingin menghapus data ini??", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == System.Windows.Forms.DialogResult.Yes)
            {
                string code = string.Format("{0}", grid.Rows[rowIndex].Cells["colID"].Value);
                Customer item = CustomerItem.GetByCode(code);
                int result = CustomerItem.Delete(item.Code);
                if (result > 0)
                {
                    Log.Delete(JsonConvert.SerializeObject(item));
                    Search();
                }
            }
        }


        private void frmCustomerList_Load(object sender, EventArgs e)
        {
            Search();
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
    }
}
