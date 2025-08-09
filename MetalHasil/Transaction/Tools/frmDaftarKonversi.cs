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

namespace MetalHasil.v2.Transaction.Tools
{
    public partial class frmDaftarKonversi : MasterPage, IMasterFooter, IMasterHeader
    {
        public frmDaftarKonversi()
        {
            InitializeComponent();

            //this.KeyPreview = true;
            //this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
        }

        public override void _Add()
        {
        
            Add();
            base._Add();
        }
        public override void _Edit()
        {
            Edit();
            base._Edit();
        }

        public override void _Delete()
        {
            Delete();
            base._Delete();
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

            List<CatalogConvertion> list = CatalogConvertionItem.GetPaging(text, offset, pageSize);
            grid.DataSource = list;
            ctlFooter1.TotalRows = CatalogConvertionItem.GetRecordCount(text);
        }

        public void Add()
        {
            frmKonversiBarang f = new frmKonversiBarang();
            f.Text = this.Text;
            System.Windows.Forms.DialogResult result = f.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK || result == System.Windows.Forms.DialogResult.Yes)
            {
                Search();
            }
        }

        public void Edit()
        {
            DataGridViewRow vRow = grid.CurrentRow;
            if (vRow == null) return;
            frmKonversiBarang f = new frmKonversiBarang();
            f.Text = this.Text;
            int Row = grid.CurrentRow.Index;
            int id = 0;
            int.TryParse(string.Format("{0}", grid[0, Row].Value), out id);
            if (id == 0) return;
            f.ConvertionID = id;
            System.Windows.Forms.DialogResult result = f.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK || result == System.Windows.Forms.DialogResult.Yes)
            {
                Search();
            }
        }

        public void Delete()
        {
            DataGridViewRow vRow = grid.CurrentRow;
            if (vRow == null) return;
            int Row = grid.CurrentRow.Index;

            int id = 0;
            int.TryParse(string.Format("{0}", grid[0, Row].Value), out id);
            if (id == 0) return;
            CatalogConvertion item = CatalogConvertionItem.GetByID(id);
            if (item == null)
            {
                return;
            }

            DialogResult dialogResult = MessageBox.Show(string.Format("Anda yakin ingin menghapus ini?"), "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == System.Windows.Forms.DialogResult.Yes)
            {

                Catalog p1 = CatalogItem.GetByCode(item.catalog_from);
                Catalog p2 = CatalogItem.GetByCode(item.catalog_to);

                int result = CatalogConvertionItem.Delete(id);
                if (result > 0)
                {
                    CatalogItem.UpdateStock(p1.Code, p1.Stock + item.dec_stock);

                    //tambah stik baru
                    CatalogItem.UpdateStock(p2.Code, p2.Stock - item.inc_stock);

                    Log.Delete(JsonConvert.SerializeObject(item));
                    Search();
                }
            }
        }

        static frmDaftarKonversi _instance;
        public static frmDaftarKonversi GetInstance()
        {
            if (_instance == null)
            {
                _instance = new frmDaftarKonversi();
            }
            return _instance;
        }

        private void frmRoleList_FormClosed(object sender, FormClosedEventArgs e)
        {
            _instance = null;
        }


        public void Print()
        {
            //throw new NotImplementedException();
        }

        private void frmDaftarKonversi_Load(object sender, EventArgs e)
        {
            Search();
        }
    }
}
