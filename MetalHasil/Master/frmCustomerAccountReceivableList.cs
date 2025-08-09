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
using MetalHasil.Logic;
using Newtonsoft.Json;

namespace MetalHasil.v2.Master
{
    public partial class frmCustomerAccountReceivableList : MasterPage, IMasterHeader, IMasterFooter
    {
        public frmCustomerAccountReceivableList()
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
            List<CustomerAccountReceivable> list = CustomerAccountReceivableItem.GetPaging(text, offset, pageSize);
            grid.DataSource = list;//.Select(o => new { o.Code, o.Name,o.Description,o.Barcode,o.QuantityInStock}).ToList();
            ctlFooter1.TotalRows = CustomerAccountReceivableItem.GetRecordCount(text);
        }

        public override void _Add()
        {
            Add();
        }

        public void Add()
        {
            frmCustomerAccountReceivable f = new frmCustomerAccountReceivable();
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
            frmCustomerAccountReceivable f = new frmCustomerAccountReceivable();
            f.Text = this.Text;
            int Row = grid.CurrentRow.Index;

            f.Code = string.Format("{0}", grid["colCode", Row].Value);
            //f.Username = Utilities.Username;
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
            int Row = grid.CurrentRow.Index;
            DialogResult dialogResult = MessageBox.Show("Apakah anda yakin ingin menghapus data ini??", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == System.Windows.Forms.DialogResult.Yes)
            {
                CustomerAccountReceivable item = CustomerAccountReceivableItem.GetByCustomerCode(string.Format("{0}", grid["colCode", Row].Value));
                if (item != null)
                {
                    int result = CustomerAccountReceivableItem.Delete(item.Customer);
                    if (result > 0)
                    {
                        decimal _amount = (-1) * item.Amount.Value;
                        decimal _installment = (-1) * item.Installment.Value;
                        if (_amount + _installment < 0)
                        {
                            string trans_desc = "";
                            if (_amount < 0 && _installment < 0)
                                trans_desc = string.Format("Pembayaran HJ + HC (hapus)  kepada {0}", item.CustomerName);
                            else if (_amount == 0 && _installment < 0)
                                trans_desc = string.Format("Pembayaran HC (hapus) kepada {0}", item.CustomerName);
                            else if (_amount < 0 && _installment == 0)
                                trans_desc = string.Format("Pembayaran HJ (hapus) kepada {0}", item.CustomerName);

                            s_account_recievable s_ar = new s_account_recievable();
                            s_ar.amount = _amount;
                            s_ar.installment = _installment;
                            s_ar.created = DateTime.Now;
                            s_ar.created_by = Utilities.Username;
                            s_ar.customer = item.Customer;
                            s_ar.trans_no = item.ID.ToString();
                            s_ar.trans_date = DateTime.Now;
                            s_ar.trans_desc = trans_desc;
                            s_account_recievableItem.Insert(s_ar);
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


        static frmCustomerAccountReceivableList _instance;
        public static frmCustomerAccountReceivableList GetInstance()
        {
            if (_instance == null)
            {
                _instance = new frmCustomerAccountReceivableList();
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
