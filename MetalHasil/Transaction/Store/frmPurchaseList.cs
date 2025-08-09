
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Logic;
using MetalHasil.Dto;
using MetalHasil.Dta;
using Newtonsoft.Json;

namespace MetalHasil.v2.Transaction.Store
{
    public partial class frmPurchaseList : MasterPage, IMasterHeader, IMasterFooter
    {
        public frmPurchaseList()
        {
            InitializeComponent();

            //this.KeyPreview = true; this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
        }
        //private void FormKeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter && e.Modifiers == Keys.Control) Add();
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

        public override void _Add()
        {
            Add();
        }
        public void Search()
        {
            string textToSearch = ctlHeader1.TextToSearch;
            LoadData(textToSearch, ctlFooter1.Offset, ctlFooter1.PageSize);
        }

        void LoadData(string text, int offset, int pageSize)
        {
            List<Purchase> list = PurchaseItem.GetCstmPaging(text, offset, pageSize);
            grid.AutoGenerateColumns = false;
            grid.DataSource = list;
            ctlFooter1.TotalRows = PurchaseItem.GetCstmRecordCount(text);
        }

        public void Add()
        {
            frmPurchase f = new frmPurchase();
            f.Text = this.Text;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ControlBox = false;
            f.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            //f.Username = Utilities.Username;
            f.PurchaseNo = string.Empty;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.ShowDialog();

            Search();

        }

        public override void _Edit()
        {
            Edit();
        }
        public void Edit()
        {
            if (grid.CurrentRow == null) return;
            frmPurchase f = new frmPurchase();
            f.Text = this.Text;
            f.ControlBox = false;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            int Row = grid.CurrentRow.Index;
            f.PurchaseNo = string.Format("{0}", grid["colPurchaseNo", Row].Value);
            f.IsView = true;
            //f.Username = Utilities.Username;
            f.ShowDialog();
            Search();

        }

        public override void _Delete()
        {
            Delete();
        }
        public void Delete()
        {
            if (grid.CurrentRow == null) return;
            int rowIndex = grid.CurrentRow.Index;
            DialogResult dialogResult = MessageBox.Show("Apakah anda yakin ingin menghapus data ini??\nDeleting this would update current stock", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == System.Windows.Forms.DialogResult.Yes)
            {
                string PurchaseNo = string.Format("{0}", grid["colPurchaseNo", rowIndex].Value);
                Purchase result = PurchaseItem.Delete(PurchaseNo, Utilities.Username);
                if (result != null)
                {
                    Log.Delete(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(result)));
                    Search();
                }
            }
        }

        private void frmPurchaseList_Load(object sender, EventArgs e)
        {
            Search();
        }

        public void Print()
        {
            throw new NotImplementedException();
        }
    }
}
