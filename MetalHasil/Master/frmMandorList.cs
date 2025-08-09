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

namespace MetalHasil.v2.Master
{
    public partial class frmMandorList : MasterPage, IMasterHeader, IMasterFooter
    {
        public frmMandorList()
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
            List<personel> list = personelItem.GetPaging(text, offset, pageSize, personelType.MANDOR);
            grid.AutoGenerateColumns = false;
            grid.DataSource = list;
            ctlFooter1.TotalRows = personelItem.GetRecordCount(text, personelType.MANDOR);
        }

        public void Add()
        {
            frmMandor f = new frmMandor();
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
            frmMandor f = new frmMandor();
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
                personel item = personelItem.GetByPK(id);
                int result = personelItem.Delete(id);
                if (result > 0)
                {
                    Log.Delete(JsonConvert.SerializeObject(item));
                    Search();
                }
            }
        }

        private void frmMandorList_Load(object sender, EventArgs e)
        {
            Search();
        }

        static frmMandorList _instance;
        public static frmMandorList GetInstance()
        {
            if (_instance == null)
            {
                _instance = new frmMandorList();
            }
            return _instance;
        }

        private void frmMandorList_FormClosed(object sender, FormClosedEventArgs e)
        {
            _instance = null;
        }




        public void Print()
        {
            throw new NotImplementedException();
        }
    }
}
