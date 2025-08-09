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

namespace MetalHasil.v2.Master.Store
{
    public partial class frmCategoryList : MasterPage, IMasterFooter
    {
        public Form ParentMDI { get; set; }
        public frmCategoryList()
        {
            InitializeComponent();
            this.btnTambah.Image = global::MetalHasil.v2.Properties.Resources.add;
            this.btnEdit.Image = global::MetalHasil.v2.Properties.Resources.pencil;
            this.btnHapus.Image = global::MetalHasil.v2.Properties.Resources.delete;
            this.btnUbahHarga.Image = global::MetalHasil.v2.Properties.Resources.edit;
            this.btnDetailBarang.Image = global::MetalHasil.v2.Properties.Resources.application_view_list;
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
            string textToSearch = "";//ctlHeader1.TextToSearch;
            LoadData(textToSearch, ctlFooter1.Offset, ctlFooter1.PageSize);
        }

        void LoadData(string text, int offset, int pageSize)
        {

            List<Category> list = CategoryItem.GetPaging(text, offset, pageSize);
            grid.DataSource = list;
            ctlFooter1.TotalRows = CategoryItem.GetRecordCount(text);
        }

        public override void _Add()
        {
            Add();
        }
        public void Add()
        {
            frmCategory f = new frmCategory();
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
            frmCategory f = new frmCategory();
            f.Text = this.Text;
            int Row = grid.CurrentRow.Index;
            f.Code = string.Format("{0}", grid[0, Row].Value);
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
            Category item = CategoryItem.GetByCode(grid[0, Row].Value.ToString());
            if (item == null) return;

            DialogResult dialogResult = MessageBox.Show(string.Format("Anda yakin ingin menghapus ini?\nMenghapus ini akan menghapus semua barang yang mempunyai kategori {0}", item.Name), "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == System.Windows.Forms.DialogResult.Yes)
            {
                int result = CategoryItem.Delete(item.Code);
                if (result > 0)
                {
                    Log.Delete(JsonConvert.SerializeObject(item));
                    Search();
                }
            }
        }

        private void frmCategoryList_Load(object sender, EventArgs e)
        {
            Search();
        }

        private void grid_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            DataGridView dv = (DataGridView)sender;
            DataGridViewRow row = dv.Rows[e.RowIndex];
            row.MinimumHeight = 200;

        }


        static frmCategoryList _instance;
        public static frmCategoryList GetInstance()
        {
            if (_instance == null)
            {
                _instance = new frmCategoryList();
            }
            return _instance;
        }

        private void frmCategoryList_FormClosed(object sender, FormClosedEventArgs e)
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

        private void btnTambah_Click(object sender, EventArgs e)
        {
            Add();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Edit();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            Delete();
        }

        private void btnUbahHarga_Click(object sender, EventArgs e)
        {
            int Row = grid.CurrentRow.Index;
            string Code = string.Format("{0}", grid[0, Row].Value);
            var activeForm = new frmCategoryUpdate();
            activeForm.UpdateAll = true;
            activeForm.Code = Code;
            activeForm.ShowDialog();
        }

        private void btnDetailBarang_Click(object sender, EventArgs e)
        {
            CategoryParent cpItem = CategoryParentItem.GetDefault();
            int Row = grid.CurrentRow.Index;
            string Code = string.Format("{0}", grid[0, Row].Value);
            var activeForm = new frmCatalogList();
            if (cpItem.Code == Config.GetApplicationCode())
                activeForm = new MetalHasil.v2.Master.Store.frmCatalogList();            
            activeForm.Category = Code;
            activeForm.MdiParent = this.MdiParent;
            activeForm.Tag = this.MdiParent.Tag;
            activeForm.WindowState = FormWindowState.Maximized;
            activeForm.Show();
        }

    }
}
