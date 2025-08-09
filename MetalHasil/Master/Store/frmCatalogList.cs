using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using MetalHasil.Logic;
using MetalHasil.Dta;
using MetalHasil.Dto;


namespace MetalHasil.v2.Master.Store
{
    public partial class frmCatalogList : MasterPage, IMasterHeader, IMasterFooter
    {
        public frmCatalogList()
        {
            InitializeComponent();
            this.btnTambah.Image = global::MetalHasil.v2.Properties.Resources.add;
            this.btnEdit.Image = global::MetalHasil.v2.Properties.Resources.pencil;
            this.btnHapus.Image = global::MetalHasil.v2.Properties.Resources.delete;
            this.btnUbahHarga.Image = global::MetalHasil.v2.Properties.Resources.edit;
            //this.btnDetailBarang.Image =  global::MetalHasil.v2.Properties.Resources.application_view_list;
            this.btnSearch.Image = global::MetalHasil.v2.Properties.Resources.zoom;
            //this.KeyPreview = true;             
            //this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
            txtSearch.KeyUp += new KeyEventHandler(txtSearch_KeyUp);
        }

        void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            btnSearch_Click(null, null);
        }

        public string Category { get; set; }
        private void FormKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter) Add();
            else if (e.Alt && e.KeyCode == Keys.Enter) Edit();
            else if (e.KeyCode == Keys.Delete) Delete();
            else if (e.KeyCode == Keys.Escape)
            {
                if (this.Modal) DialogResult = System.Windows.Forms.DialogResult.Cancel;
                else
                {
                    if (MessageBox.Show("Anda yakin ingin menutup halaman ini?", "Confirmation", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                    {
                        this.Close();
                    }
                }
            }
        }


        public void Search()
        {
            string textToSearch = txtSearch.Text;
            LoadData(textToSearch, ctlFooter1.Offset, ctlFooter1.PageSize);
        }

        void LoadData(string text, int offset, int pageSize)
        {
            grid.AutoGenerateColumns = false;
            //List<Catalog> list = new List<Catalog>();

            DataTable list = new DataTable();
            if (!string.IsNullOrEmpty(Category))
                list = CatalogItem.GetPagingTable(text, offset, pageSize, Category);
            else
                list = CatalogItem.GetPagingTable(text, offset, pageSize);


            //DataView dv = new DataView(list, "type = 'business' ", "Name Desc", DataViewRowState.CurrentRows);
            DataView dv = new DataView(list, "Name <> '' ", "Name Asc", DataViewRowState.CurrentRows);
            grid.DataSource = dv;
            ctlFooter1.TotalRows = CatalogItem.GetRecordCount(text);
        }

        public override void _Add()
        {
            Add();
        }
        public void Add()
        {
            frmCatalog f = new frmCatalog();
            //f.Username = Utilities.Username;
            f.Text = this.Text;
            f.CategoryCode = Category;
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
            frmCatalog f = new frmCatalog();
            f.Text = this.Text;
            int Row = grid.CurrentRow.Index;
            f.Code = string.Format("{0}", grid["Code", Row].Value);
            f.CategoryCode = Category;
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
            string reportPath = Directory.GetCurrentDirectory() + "\\Report\\Catalog.rdlc";
            MetalHasil.Logic.Helper.Report rpt = new MetalHasil.Logic.Helper.Report();
            rpt.Print(reportPath, "Catalog", CatalogItem.GetAll());
        }

        //private void grid_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        //{
        //    DataGridView dv = (DataGridView)sender;
        //    DataGridViewRow row = dv.Rows[e.RowIndex];
        //    //row.MinimumHeight = 200;

        //}

        private void frmCatalogList_Load(object sender, EventArgs e)
        {
            Search();
        }



        private void btnTambah_Click(object sender, EventArgs e)
        {
            Add();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search();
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
            //string Code = string.Format("{0}", grid[0, Row].Value);
            string code = string.Format("{0}", grid["Code", Row].Value);
            var activeForm = new frmCategoryUpdate();
            activeForm.UpdateAll = false;
            activeForm.Code = code;
            if (activeForm.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Search();
            }
        }

        private void btnDetailBarang_Click(object sender, EventArgs e)
        {

        }
        //private void button1_Click(object sender, EventArgs e)
        //{
        //    DataView dv;
        //    dv = new DataView(ds.Tables[0], "type = 'business' ", "type Desc", DataViewRowState.CurrentRows);
        //    grid.DataSource = dv;
        //}

        //private void button2_Click(object sender, EventArgs e)
        //{
        //    grid.Sort(grid.Columns[1], ListSortDirection.Ascending);
        //}

        public int CurrentSortedColumnIndex { get; set; }
        public ListSortDirection CurrentSortedDirection { get; set; }
        private void grid_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (CurrentSortedColumnIndex == e.ColumnIndex && CurrentSortedDirection == ListSortDirection.Ascending)
            {
                CurrentSortedDirection = ListSortDirection.Descending;
            }
            else if (CurrentSortedColumnIndex == e.ColumnIndex && CurrentSortedDirection == ListSortDirection.Descending)
            {
                CurrentSortedDirection = ListSortDirection.Ascending;
            }
            else if (CurrentSortedColumnIndex != e.ColumnIndex)
            {
                CurrentSortedDirection = ListSortDirection.Ascending;
            }
            CurrentSortedColumnIndex = e.ColumnIndex;
            grid.Sort(grid.Columns[CurrentSortedColumnIndex], CurrentSortedDirection);
        }
    }
}
