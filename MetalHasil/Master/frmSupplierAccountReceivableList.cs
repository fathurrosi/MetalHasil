using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Dta;
using MetalHasil.Dto;
using Newtonsoft.Json;
using MetalHasil.Logic;

namespace MetalHasil.v2.Master
{
    public partial class frmSupplierAccountReceivableList : MasterPage, IMasterHeader, IMasterFooter
    {
        public frmSupplierAccountReceivableList()
        {
            InitializeComponent();

            //this.KeyPreview = true; this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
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
            grid.AutoGenerateColumns = false;
            List<SupplierAccountReceivable> list = SupplierAccountReceivableItem.GetPaging(text, offset, pageSize);
            grid.DataSource = list;//.Select(o => new { o.Code, o.Name,o.Description,o.Barcode,o.QuantityInStock}).ToList();
            ctlFooter1.TotalRows = SupplierAccountReceivableItem.GetRecordCount(text);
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
            frmSupplierAccountReceivable f = new frmSupplierAccountReceivable();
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
            frmSupplierAccountReceivable f = new frmSupplierAccountReceivable();
            f.Text = this.Text;
            int Row = grid.CurrentRow.Index;

            f.Code = string.Format("{0}", grid["colCode", Row].Value);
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
                SupplierAccountReceivable item = SupplierAccountReceivableItem.GetExisting(string.Format("{0}", grid["colCode", Row].Value));
                if (item != null)
                {
                    int result = SupplierAccountReceivableItem.Delete(item.Supplier);
                    if (result > 0)
                    {
                        decimal _amount = item.Amount.Value;
                        if (_amount > 0)
                        {
                            string trans_desc = string.Format("Bayar hutang (hapus) ke {0}", item.SupplierName);
                            p_account_recievable p_ar = new p_account_recievable();
                            p_ar.amount = (-1) * _amount;
                            p_ar.created = DateTime.Now;
                            p_ar.created_by = Utilities.Username;
                            p_ar.supplier = item.Supplier;
                            p_ar.trans_no = item.ID.ToString();
                            p_ar.trans_date = DateTime.Now;
                            p_ar.trans_desc = trans_desc;
                            p_account_recievableItem.Insert(p_ar);
                        }

                        Log.Delete(JsonConvert.SerializeObject(item));
                        Search();
                    }
                }
            }
        }

        private void FormLoad(object sender, EventArgs e)
        {
            Search();
        }

        private void grid_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            DataGridView dv = (DataGridView)sender;
            DataGridViewRow row = dv.Rows[e.RowIndex];
            row.MinimumHeight = 200;

        }


        static frmSupplierAccountReceivableList _instance;
        public static frmSupplierAccountReceivableList GetInstance()
        {
            if (_instance == null)
            {
                _instance = new frmSupplierAccountReceivableList();
            }
            return _instance;
        }

        private void FormClosed(object sender, FormClosedEventArgs e)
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

    }
}
