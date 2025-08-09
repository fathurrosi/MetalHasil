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
    public partial class frmVehicleList : MasterPage, IMasterHeader, IMasterFooter
    {
        public frmVehicleList()
        {
            InitializeComponent();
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
        public void Search()
        {
            string textToSearch = ctlHeader1.TextToSearch;
            LoadData(textToSearch, ctlFooter1.Offset, ctlFooter1.PageSize);
        }

        void LoadData(string text, int offset, int pageSize)
        {
            List<vehicle> list = vehicleItem.GetPaging(text, offset, pageSize);
            grid.AutoGenerateColumns = false;
            grid.DataSource = list;
            ctlFooter1.TotalRows = vehicleItem.GetRecordCount(text);
        }

        public void Add()
        {
            frmVehicle f = new frmVehicle();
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
            frmVehicle f = new frmVehicle();
            int Row = grid.CurrentRow.Index;
            int id = 0;
            int.TryParse(grid[0, Row].Value.ToString(), out id);
            f.ID = id;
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
                vehicle item = vehicleItem.GetByPK(id);
                int result = vehicleItem.Delete(id);
                if (result > 0)
                {
                    Log.Delete(JsonConvert.SerializeObject(item));
                    Search();
                }
            }
        }

        private void frmvehicleList_Load(object sender, EventArgs e)
        {
            Search();
        }

        static frmVehicleList _instance;
        public static frmVehicleList GetInstance()
        {
            if (_instance == null)
            {
                _instance = new frmVehicleList();
            }
            return _instance;
        }

        private void frmvehicleList_FormClosed(object sender, FormClosedEventArgs e)
        {
            _instance = null;
        }




        public void Print()
        {
            throw new NotImplementedException();
        }
    }
}
