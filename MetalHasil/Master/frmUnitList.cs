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

namespace MetalHasil.v2.Master
{
    public partial class frmUnitList : MasterPage, IMasterHeader, IMasterFooter
    {
        public frmUnitList()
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

            List<Unit> list = UnitItem.GetPaging(text, offset, pageSize);
            grid.DataSource = list;
            ctlFooter1.TotalRows = UnitItem.GetRecordCount(text);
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
            frmUnit f = new frmUnit();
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
            frmUnit f = new frmUnit();
            f.Text = this.Text;
            int Row = grid.CurrentRow.Index;
            f.Code = string.Format("{0}", grid[0, Row].Value);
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
                Unit item = UnitItem.GetByCode(grid[0, Row].Value.ToString());
                int result = UnitItem.Delete(grid[0, Row].Value.ToString());
                if (result > 0)
                {
                    Log.Delete(JsonConvert.SerializeObject(item));
                    Search();
                }
            }
        }

        private void frmUnitList_Load(object sender, EventArgs e)
        {
            Search();
        }

        private void grid_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            DataGridView dv = (DataGridView)sender;
            DataGridViewRow row = dv.Rows[e.RowIndex];
            row.MinimumHeight = 200;

        }


        static frmUnitList _instance;
        public static frmUnitList GetInstance()
        {
            if (_instance == null)
            {
                _instance = new frmUnitList();
            }
            return _instance;
        }

        private void frmUnitList_FormClosed(object sender, FormClosedEventArgs e)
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
