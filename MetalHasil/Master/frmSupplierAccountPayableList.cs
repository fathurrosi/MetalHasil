using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Dto;
using MetalHasil.Dta;
using MetalHasil.Logic;
using Newtonsoft.Json;

namespace MetalHasil.v2.Master
{
    public partial class frmSupplierAccountPayableList : MasterPage, IMasterHeader, IMasterFooter
    {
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
        public frmSupplierAccountPayableList()
        {
            InitializeComponent();
            this.Load += new EventHandler(FormLoad);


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
            List<SupplierAccountPayable> list = SupplierAccountPayableItem.GetPaging(text, offset, pageSize);
            grid.DataSource = list;//.Select(o => new { o.Code, o.Name,o.Description,o.Barcode,o.QuantityInStock}).ToList();
            ctlFooter1.TotalRows = SupplierAccountPayableItem.GetRecordCount(text);
        }

        public void Add()
        {
            frmSupplierAccountPayable f = new frmSupplierAccountPayable();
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
            frmSupplierAccountPayable f = new frmSupplierAccountPayable();
            f.Text = this.Text;
            int Row = grid.CurrentRow.Index;

            f.Code = string.Format("{0}", grid["colCode", Row].Value);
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
                SupplierAccountPayable item = SupplierAccountPayableItem.GetExisting(string.Format("{0}", grid["colCode", Row].Value));
                if (item != null)
                {
                    int result = SupplierAccountPayableItem.Delete(item.Supplier);
                    if (result > 0)
                    {
                        decimal _amount = item.Amount.Value;
                        decimal _installment = item.Installment.Value;
                        if ((_amount + _installment) > 0)
                        {
                            string trans_desc = "";
                            if (_amount > 0 && _installment > 0)
                                trans_desc = string.Format("Pembayaran PJ + PC (hapus) Oleh {0}", item.SupplierName);
                            else if (_amount == 0 && _installment > 0)
                                trans_desc = string.Format("Pembayaran PC (hapus) Oleh {0}", item.SupplierName);
                            else if (_amount > 0 && _installment == 0)
                                trans_desc = string.Format("Pembayaran PJ (hapus) Oleh {0}", item.SupplierName);
                            p_account_payable p_ap = new p_account_payable();
                            p_ap.amount = (-1) * _amount;
                            p_ap.installment = (-1) * _installment;
                            p_ap.created = DateTime.Now;
                            p_ap.created_by = Utilities.Username;
                            p_ap.supplier = item.Supplier;
                            p_ap.trans_no = item.ID.ToString();
                            p_ap.trans_date = DateTime.Now;
                            p_ap.trans_desc = trans_desc;
                            p_account_payableItem.Insert(p_ap);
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


        static frmSupplierAccountPayableList _instance;
        public static frmSupplierAccountPayableList GetInstance()
        {
            if (_instance == null)
            {
                _instance = new frmSupplierAccountPayableList();
            }
            return _instance;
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
