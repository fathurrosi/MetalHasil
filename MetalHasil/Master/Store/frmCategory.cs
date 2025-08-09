using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Logic;
using Newtonsoft.Json;
using MetalHasil.Dta;
using MetalHasil.Dto;

namespace MetalHasil.v2.Master.Store
{
    public partial class frmCategory : MasterPage, ITransButton
    {
        public string Code { get; set; }
        public frmCategory()
        {
            InitializeComponent();
        }

        public bool IsValid()
        {
            if (txtName.Text.Length == 0)
            {
                Utilities.ShowValidation("Kode harus diisi!");
                txtName.Focus();
                return false;
            }
            if (txtName.Text.Length == 0)
            {
                Utilities.ShowValidation("Nama harus diisi!");
                txtName.Focus();
                return false;
            }
            //else if (txtDesc.Text.Length == 0)
            //{
            //    Utilities.ShowValidation("Diskripsi harus diisi!");
            //    txtDesc.Focus();
            //    return false;
            //}
            if (cboCategory.SelectedValue == null)
            {
                Utilities.ShowValidation("Kategori harus diisi!");
                cboCategory.Focus();
                return false;
            }
            if (cboUnit.SelectedValue == null)
            {
                Utilities.ShowValidation("Satuan harus diisi!");
                cboUnit.Focus();
                return false;
            }
            return true;
        }

        public override void _Save()
        {
            if (IsValid()) Save();
            base._Save();
        }

        public void Save()
        {
            if (!IsValid()) return;

            if (cat == null) cat = new Category();

            //update
            cat.Name = txtName.Text;
            cat.Description = txtDesc.Text;
            cat.Code = txtKode.Text;
            cat.Parent = string.Format("{0}", cboCategory.SelectedValue);
            cat.Unit = string.Format("{0}", cboUnit.SelectedValue);

            cat = CategoryItem.Save(cat);

            if (cat != null)
            {
                if (cat != null)
                    Log.Update(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(cat)));
                else Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(cat)));

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
            else this.DialogResult = System.Windows.Forms.DialogResult.Retry;
        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }


        public Category cat { get; set; }

        private void frmCategory_Load(object sender, EventArgs e)
        {
            List<Unit> uList = UnitItem.GetAll();
            List<CategoryParent> cList = CategoryParentItem.GetAll();
            cboUnit.DisplayMember = "Name";
            cboUnit.ValueMember = "Code";
            cboUnit.DataSource = uList;
            cboUnit.SelectedIndex = -1;

            cboCategory.DisplayMember = "Name";
            cboCategory.ValueMember = "Code";
            cboCategory.DataSource = cList;

            cat = CategoryItem.GetByCode(Code);
            if (cat != null)
            {
                txtKode.Text = cat.Code;
                txtKode.Enabled = false;
                txtName.Text = cat.Name;
                txtDesc.Text = cat.Description;
                cboUnit.SelectedValue = cat.Unit;
                cboCategory.SelectedValue = cat.Parent;
            }
            else
            {
                var temp = cList.Where(t => t.Selected == 1).FirstOrDefault();
                if (temp == null)
                    temp = cList.FirstOrDefault();
                cboCategory.SelectedValue = temp.Code;
            }
        }

    }
}
