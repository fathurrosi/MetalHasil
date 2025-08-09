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
    public partial class frmCustomer : MasterPage, ITransButton
    {
        public frmCustomer()
        {
            InitializeComponent();
        }
        public string Code { get; set; }

        public bool IsValid()
        {
            if (txtName.Text.Length == 0)
            {
                Utilities.ShowValidation("Nama tidak boleh kosong");
                txtName.Focus();
                return false;
            }
            //else
            //{
            //    List<Customer> custList = CustomerItem.GetByName(txtName.Text.Trim());
            //    if (custList.Count > 0 && string.IsNullOrEmpty(Code))
            //    {
            //        //string message = string.Format("Ada {0} nama yang sama didalam database.", custList.Count);
            //        Utilities.ShowValidation(string.Format("Maaf, Nama \"{0}\" sudah ada dalam database kami.\nSilahkan input dengan nama yang berbeda", txtName.Text.Trim()));
            //        txtName.Focus();
            //        return false;
            //    }
            //}
            //else if (txtDesc.Text.Length == 0) return false;
            //else if (txtNote.Text..cou == 0) return false;
            return true;
        }
        public override void _Save()
        {
            if (IsValid()) Save();
            base._Save();
        }
        public void Save()
        {
            Customer result = null;
            if (!string.IsNullOrEmpty(Code))
            {
                result = CustomerItem.Update(Code, txtName.Text, txtAddress.Text, txtPhone.Text, Utilities.Username, cboClass.Text);
            }
            else
            {
                result = CustomerItem.Insert(txtName.Text, txtAddress.Text, txtPhone.Text, Utilities.Username, cboClass.Text);
            }
            if (result != null)
            {

                if (!string.IsNullOrEmpty(Code))
                    Log.Update(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(new Customer() { Code = Code, Name = txtName.Text, Address = txtAddress.Text, Phone = txtPhone.Text, Class = cboClass.Text })));
                else Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(new Customer() { Code = Code, Name = txtName.Text, Address = txtAddress.Text, Phone = txtPhone.Text, Class = cboClass.Text })));

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void frmCustomer_Load(object sender, EventArgs e)
        {
            List<Variable> vList = VariableItem.GetValiable("class");
            vList.ForEach(t => { cboClass.Items.Add(t.Value); });
            Customer prd = CustomerItem.GetByCode(Code);
            if (prd != null)
            {
                txtAddress.Text = prd.Address;
                txtName.Text = prd.Name;
                txtPhone.Text = prd.Phone;
                cboClass.SelectedText = prd.Class;
            }
        }

    }
}
