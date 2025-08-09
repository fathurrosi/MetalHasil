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
using Newtonsoft.Json;

namespace MetalHasil.v2.Transaction.Store
{
    public partial class frmSaleList : MasterPage, IMasterHeader, IMasterFooter
    {
        public frmSaleList()
        {
            InitializeComponent();

            //this.KeyPreview = true; this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
        }

        //toolStripStatusLabel.Text = "Ctrl + Enter =Tambah, Alt + Enter=Edit, Delete=Hapus, Escape=Tutup, Ctrl + Shft + Enter=Bayar";
        //private void FormKeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.Control && e.KeyCode == Keys.Enter) Add();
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
            List<Sale> list = SaleItem.GetCstmPaging(text, offset, pageSize);
            grid.AutoGenerateColumns = false;
            grid.DataSource = list;
            ctlFooter1.TotalRows = SaleItem.GetCstmRecordCount(text);
        }

        public override void _Add()
        {
            Add();
        }

        public void Add()
        {
            frmSale f = new frmSale();
            f.Text = this.Text;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ControlBox = false;
            f.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            //f.Username = Utilities.Username;
            f.SaleNo = string.Empty;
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
            frmSale f = new frmSale();
            f.Text = this.Text;
            f.ControlBox = false;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            int Row = grid.CurrentRow.Index;
            f.SaleNo = string.Format("{0}", grid["colSaleNo", Row].Value);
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
            DialogResult dialogResult = MessageBox.Show("Doing this will delete data permanently\nApakah anda yakin ingin menghapus data ini??", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == System.Windows.Forms.DialogResult.Yes)
            {

                string SaleNo = string.Format("{0}", grid["colSaleNo", rowIndex].Value);
                Sale result = SaleItem.Delete(SaleNo, Utilities.Username);
                if (result != null)
                {
                    Log.Delete(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(result)));
                    Search();
                }
            }
        }

        public void Print()
        {
            throw new NotImplementedException();
        }

        private void frmSaleList_Load(object sender, EventArgs e)
        {
            Search();
        }
    }
}
