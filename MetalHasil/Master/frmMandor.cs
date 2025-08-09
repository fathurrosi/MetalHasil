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
    public partial class frmMandor: MasterPage, ITransButton
    {
        public frmMandor()
        {
            InitializeComponent();
        }

        public bool IsValid()
        {
            if (txtName.Text.Length == 0)
            {
                Utilities.ShowValidation("Nama Mandor tidak boleh kosong!");
                txtName.Focus();
                return false;
            }
            else if (txtAddres.Text.Length == 0)
            {
                Utilities.ShowValidation("Alamat tidak boleh kosong!");
                txtAddres.Focus();
                return false;
            }
            else if (txtPhone1.Text.Length == 0)
            {
                Utilities.ShowValidation("Telp 1 tidak boleh kosong!");
                txtPhone1.Focus();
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
            personel result = null;
            if (item != null)
            {
                //update
                item.name = txtName.Text;
                item.address = txtAddres.Text;
                item.phone1 = txtPhone1.Text;
                item.phone2 = txtPhone2.Text;
                item.pType = personelType.MANDOR;
                result = personelItem.Update(item, Utilities.Username, DateTime.Now);
            }
            else
            {
                //insert
                item = new personel();
                item.name = txtName.Text;
                item.address = txtAddres.Text;
                item.phone1 = txtPhone1.Text;
                item.phone2 = txtPhone2.Text;
                item.pType = personelType.MANDOR;
                result = personelItem.Insert(item, Utilities.Username);
            }


            if (result != null)
            {
                if (item != null)
                    Log.Update(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(result)));
                else Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(result)));

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
            else this.DialogResult = System.Windows.Forms.DialogResult.Retry;
        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        public int ID { get; set; }
        public personel item { get; set; }
        private void frm_Load(object sender, EventArgs e)
        {
            if (ID > 0)
            {
                item = personelItem.GetByPK(ID);
                if (item != null)
                {
                    txtName.Text = item.name;
                    txtAddres.Text = item.address;
                    txtPhone1.Text = item.phone1;
                    txtPhone2.Text = item.phone2;
                }
            }
        }
    }
}
