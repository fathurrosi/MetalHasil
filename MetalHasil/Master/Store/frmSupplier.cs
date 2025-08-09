//using MetalHasil.Dta;
////using MetalHasil.Dto;
//using LogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using MetalHasil.Logic;
using MetalHasil.Dta;
using MetalHasil.Dto;

namespace MetalHasil.v2.Master.Store
{
    public partial class frmSupplier : MasterPage, ITransButton
    {
        public frmSupplier()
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
            //if (txtCode.Text.Length == 0)
            //{
            //    Utilities.ShowValidation("Supplier code is empty!");
            //    txtCode.Focus();
            //    return false;
            //}
            //else
            if (txtName.Text.Length == 0)
            {
                Utilities.ShowValidation("Name supplier tidak boleh kosong!");
                txtName.Focus();
                return false;
            }
            else if (txtAddress.Text.Length == 0)
            {
                Utilities.ShowValidation("Alamat Supplier tidak boleh kosong!");
                txtAddress.Focus();
                return false;
            }

            return true;
        }

        public void Save()
        {
            Supplier supp = new Supplier()
            {
                Code = Code,
                Name = txtName.Text,
                Address = txtAddress.Text,
                Phone = txtPhone.Text,
                Class = cboClass.Text,
                Description = txtDescription.Text
            };
            Supplier result = null;
            if (string.Format("{0}", Code).Length > 0)
            {
                result = SupplierItem.Update(supp, Utilities.Username);
            }
            else
            {
                string name = txtName.Text.Trim().Replace(" ", "");
                string code = Utilities.Crop(name, name.Length > 5 ? 5 : name.Length);
                Code = string.Format("{0}{1}", code, DateTime.Now.ToString(Utilities.FORMAT_DateTime_Flat));
                supp.Code = code;
                result = SupplierItem.Insert(supp, Utilities.Username);
            }
            if (result !=null)
            {

                if (string.Format("{0}", Code).Length > 0)
                    Log.Update(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(supp)));
                else Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(supp)));

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
        }

        private void frm_Load(object sender, EventArgs e)
        {
            List<Variable> vList = VariableItem.GetValiable("class");
            vList.ForEach(t => { cboClass.Items.Add(t.Value); });
            // txtCode.Enabled = true;
            if (string.Format("{0}", Code).Length == 0) return;
            Supplier prd = SupplierItem.GetByCode(Code);
            if (prd != null)
            {
                Code = prd.Code;
                //txtCode.Enabled = false;
                txtAddress.Text = prd.Address;
                txtName.Text = prd.Name;
                txtPhone.Text = prd.Phone;
                txtDescription.Text = prd.Description;
                cboClass.SelectedText = prd.Class;
            }
        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        public string Code { get; set; }
    }
}
