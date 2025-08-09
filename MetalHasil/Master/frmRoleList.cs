using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
//using LogicLayer;
////using MetalHasil.Dto;
//using MetalHasil.Dta;
using Newtonsoft.Json;
using MetalHasil.Logic;
using MetalHasil.Dta;
using MetalHasil.Dto;


namespace MetalHasil.v2.Master
{
    public partial class frmRoleList : MasterPage, IMasterHeader, IMasterFooter
    {
        public frmRoleList()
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
        public void Search()
        {
            string textToSearch = ctlHeader1.TextToSearch;
            LoadData(textToSearch, ctlFooter1.Offset, ctlFooter1.PageSize);
        }

        void LoadData(string text, int offset, int pageSize)
        {
            List<Role> list = RoleItem.GetPaging(text, offset, pageSize);
            grid.AutoGenerateColumns = false;
            grid.DataSource = list;
            ctlFooter1.TotalRows = RoleItem.GetRecordCount(text);
        }

        public void Add()
        {
            frmRole f = new frmRole();
            //f.Username = Utilities.Username;
            if (f.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Search();
            }
        }

        public void Edit()
        {
            DataGridViewRow vRow = grid.CurrentRow;
            if (vRow == null) return;
            frmRole f = new frmRole();
            int Row = grid.CurrentRow.Index;
            int id = 0;
            int.TryParse(grid[0, Row].Value.ToString(), out id);
            f.ID = id;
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
                int id = 0;
                int.TryParse(grid[0, Row].Value.ToString(), out id);
                Role item = RoleItem.GetRoleByID(id);
                int result = RoleItem.Delete(id);
                if (result > 0)
                {
                    Log.Delete(JsonConvert.SerializeObject(item));
                    Search();
                }
            }
        }

        private void frmRoleList_Load(object sender, EventArgs e)
        {
            Search();
        }

        static frmRoleList _instance;
        public static frmRoleList GetInstance()
        {
            if (_instance == null)
            {
                _instance = new frmRoleList();
            }
            return _instance;
        }

        private void frmRoleList_FormClosed(object sender, FormClosedEventArgs e)
        {
            _instance = null;
        }


        public void Print()
        {  //string reportPath = Directory.GetCurrentDirectory() + "\\Report\\Catalog.rdlc";
            //Report.frmReportViewer f = new Report.frmReportViewer();
            //f.ReportName = "Catalog";
            //f.ReportPath = reportPath;
            //f.DataSource = CatalogItem.GetAll();
            //f.ShowDialog();
        }
    }
}
