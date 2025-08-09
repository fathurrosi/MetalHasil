using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using Newtonsoft.Json;
using MetalHasil.Dta;
using MetalHasil.Dto;
using MetalHasil.Logic;

namespace MetalHasil.v2.Master
{
    public partial class frmUserList : MasterPage, IMasterHeader, IMasterFooter
    {
        static frmUserList _instance;
        public static frmUserList GetInstance()
        {
            if (_instance == null)
            {
                _instance = new frmUserList();
            }
            return _instance;
        }
        public frmUserList()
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
            string textToSearch = ctlHeader2.TextToSearch;
            LoadData(textToSearch, ctlFooter2.Offset, ctlFooter2.PageSize);
        }

        void LoadData(string text, int offset, int pageSize)
        {
            List<User> list = UserItem.GetPaging(text, offset, pageSize);
            grid.AutoGenerateColumns = false;
            grid.DataSource = list;
            ctlFooter2.TotalRows = UserItem.GetRecordCount(text);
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
            frmUser f = new frmUser();
            f.Text = Utilities.KEY_ADD_USER;
            if (f.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Search();
            }
        }

        public void Edit()
        {
            DataGridViewRow vRow = grid.CurrentRow;
            if (vRow == null) return;
            frmUser f = new frmUser();
            f.Text = Utilities.KEY_EDIT_USER;
            int Row = vRow.Index;
            f.SelectedUsername = grid[0, Row].Value.ToString();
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
                string username = string.Format("{0}", grid["colCode", Row].Value);
                User item = UserItem.GetUser(username);
                int result = UserItem.Delete(username);
                if (result > 0)
                {
                    Log.Delete(JsonConvert.SerializeObject(item));
                    Search();
                }
            }
        }

        private void frmUserList_Load(object sender, EventArgs e)
        {
            Search();
        }

        private void frmUserList_FormClosed(object sender, FormClosedEventArgs e)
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
