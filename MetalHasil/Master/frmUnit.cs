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
using MetalHasil.Dto;
using MetalHasil.Dta;

namespace MetalHasil.v2.Master
{
    public partial class frmUnit : MasterPage, ITransButton
    {
        public string Code { get; set; }
        public frmUnit()
        {
            InitializeComponent();
        }

        public override void _Save()
        {
            if (IsValid()) Save();
            base._Save();
        }


        public bool IsValid()
        {
            if (txtCode.Text.Length == 0)
            {
                Utilities.ShowValidation("Kode tidak boleh kosong!");
                txtCode.Focus();
                return false;
            }
            else if (txtName.Text.Length == 0)
            {
                Utilities.ShowValidation("Nama Satuan tidak boleh kosong!");
                txtName.Focus();
                return false;
            }
            //else if (txtDesc.Text.Length == 0)
            //{
            //    Utilities.ShowValidation("Penej!");
            //    txtDesc.Focus();
            //    return false;
            //}
            return true;
        }

        public void Save()
        {
            if (!IsValid()) return;

            if (item == null)
            {
                item = new Unit();
                item.Created = DateTime.Now;
                item.CreatedBy = Utilities.Username;
                item.Code = txtCode.Text;
            }
            else
            {
                item.Code = txtCode.Text;
                item.Edited = DateTime.Now;
                item.EditedBy = Utilities.Username;
            }

            //update
            item.Name = txtName.Text;
            item.Description = txtDesc.Text;

            item = UnitItem.Save(item);

            if (item != null)
            {
                if (item != null)
                    Log.Update(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(item)));
                else Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(item)));

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
            else this.DialogResult = System.Windows.Forms.DialogResult.Retry;
        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }


        public Unit item { get; set; }

        private void frmUnit_Load(object sender, EventArgs e)
        {
            item = UnitItem.GetByCode(Code);
            if (item != null)
            {
                txtCode.Enabled = false;
                txtCode.Text = item.Code;
                txtName.Text = item.Name;
                txtDesc.Text = item.Description;
            }
            else txtCode.Enabled = true;
        }

    }
}
