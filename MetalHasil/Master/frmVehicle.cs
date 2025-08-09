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
    public partial class frmVehicle : MasterPage, ITransButton
    {
        public frmVehicle()
        {
            InitializeComponent();
        }

        public bool IsValid()
        {
            if (txtJenis.Text.Length == 0)
            {
                Utilities.ShowValidation("Jenis mobil tidak boleh kosong!");
                txtJenis.Focus();
                return false;
            }
            else if (txtPlat.Text.Length == 0)
            {
                Utilities.ShowValidation("Planomor tidak boleh kosong!");
                txtPlat.Focus();
                return false;
            }
            else if (txtKapasitas.Text.Length == 0)
            {
                Utilities.ShowValidation("Telp 1 tidak boleh kosong!");
                txtKapasitas.Focus();
                return false;
            }

            vehicle existing = vehicleItem.GetByPlatnomor(txtPlat.Text.Replace(" ", ""));
            if (existing != null && existing.id != ID)
            {
                Utilities.ShowValidation("Plat Nomor sudah ada!");
                txtPlat.Focus();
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
            vehicle result = null;
            if (item != null)
            {
                //update
                item.Jenis = txtJenis.Text;
                item.PlatDisplay = txtPlat.Text;
                item.Kapasitas = txtKapasitas.Text;
                item.Unit = string.Format("{0}", cboUnit.SelectedValue);
                item.Platnomor = item.PlatDisplay.Replace(" ", "");
                result = vehicleItem.Update(item, Utilities.Username);
            }
            else
            {
                //insert
                item = new vehicle();
                item.Jenis = txtJenis.Text;
                item.PlatDisplay = txtPlat.Text;
                item.Kapasitas = txtKapasitas.Text;
                item.Unit = string.Format("{0}", cboUnit.SelectedValue);
                item.Platnomor = item.PlatDisplay.Replace(" ", "");
                result = vehicleItem.Insert(item, Utilities.Username);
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
        public vehicle item { get; set; }
        private void frm_Load(object sender, EventArgs e)
        {
            List<Unit> uList = UnitItem.GetAll();
            cboUnit.DisplayMember = "Name";
            cboUnit.ValueMember = "Code";
            cboUnit.DataSource = uList;

            if (ID > 0)
            {
                item = vehicleItem.GetByPK(ID);
                if (item != null)
                {
                    txtJenis.Text = item.Jenis;
                    txtKapasitas.Text = item.Kapasitas;
                    txtPlat.Text = item.PlatDisplay;
                    cboUnit.SelectedValue = item.Unit;
                }
            }
        }
    }
}
