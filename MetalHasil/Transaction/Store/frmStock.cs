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
using MetalHasil.v2.Master;
using MetalHasil.v2.Transaction.Stock;
using Newtonsoft.Json;
using System.IO;
using MetalHasil.Logic.Helper;

namespace MetalHasil.v2.Transaction.Store
{
    public partial class frmStock : MasterPage, IMasterFooter, IMasterHeader
    {
        public frmStock()
        {
            InitializeComponent();
            //this.KeyPreview = true;
            //this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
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
        public List<Category> Categories { get; set; }
        private void frmStock_Load(object sender, EventArgs e)
        {
            Categories = CategoryItem.GetAll();
            List<Category> cList = Categories;
            cList.Insert(0, new Category() { Code = "", Name = "Semua" });

            cboCategory.DisplayMember = "Name";
            cboCategory.ValueMember = "Code";
            cboCategory.DataSource = cList;
        }


        void LoadData(string categoryCode)
        {
            grid.AutoGenerateColumns = false;
            string text = ctlHeader1.txtSearch.Text;
            int offset = ctlFooter1.Offset;
            int pageSize = ctlFooter1.PageSize;

            DataTable list = CatalogItem.GetPagingTableStock(text, offset, pageSize, categoryCode);


            DataView dv = new DataView(list, "Name <> '' ", "Stock DESC", DataViewRowState.CurrentRows);
            grid.DataSource = dv;
            ctlFooter1.TotalRows = CatalogItem.GetRecordCount(text);
        }

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cbo = (ComboBox)sender;
            if (cbo != null)
            {
                LoadData(string.Format("{0}", cbo.SelectedValue));
            }
        }

        public void Search()
        {
            LoadData(string.Format("{0}", cboCategory.SelectedValue));
        }

        public override void _Add()
        {
            Add();
            base._Add();
        }
        public void Add()
        {
            frmUpdateStock f = new frmUpdateStock();
            f.Text = this.Text;
            if (f.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Search();
            }
        }

        public override void _Edit()
        {
            Edit();
            base._Edit();
        }
        //public override void _Edit()
        //{
        //    Edit();

        //}
        public void Edit()
        {
            DataGridViewRow vRow = grid.CurrentRow;
            if (vRow == null) return;
            frmUpdateStock f = new frmUpdateStock();
            f.Text = this.Text;
            int Row = grid.CurrentRow.Index;
            f.Code = string.Format("{0}", grid["Code", Row].Value);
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

                string code = string.Format("{0}", grid["Code", Row].Value);
                Catalog item = CatalogItem.GetByCode(code);
                int result = CatalogItem.Delete(code);
                if (result > 0)
                {
                    Log.Delete(JsonConvert.SerializeObject(item));
                    Search();
                }
            }
        }
        public void Print()
        {
            //MessageBox.Show(string.Format("{0}", cboCategory.SelectedValue));
            if (string.Format("{0}", cboCategory.SelectedValue).Trim().Length == 0)
            {
                List<Catalog> catalogs = CatalogItem.GetAll();
                Excel.GenerateStock(catalogs, string.Format("STOK GUDANG {0:dd-MMM-yyyy HH-mm-ss}.xls", DateTime.Now).ToUpper()
                    , string.Format("STOK BARANG {0} JAM :{1:HH:mm}", DateTime.Now.ToString("dddd, dd-MMMM-yyyy", new System.Globalization.CultureInfo("id-ID")), DateTime.Now).ToUpper()
                    , grid);
            }
            else
            {
                Excel.GenerateStock(cboCategory.Text, string.Format("STOK GUDANG {0:dd-MMM-yyyy HH-mm-ss}.xls", DateTime.Now).ToUpper()
                        , string.Format("STOK BARANG {0} JAM :{1:HH:mm}", DateTime.Now.ToString("dddd, dd-MMMM-yyyy", new System.Globalization.CultureInfo("id-ID")), DateTime.Now).ToUpper()
                        , grid);
            }
        }
    }
}
