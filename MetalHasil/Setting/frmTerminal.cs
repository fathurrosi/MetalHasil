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

namespace MetalHasil.v2.Setting
{
    public partial class frmTerminal : MasterPage, ITransButton
    {
        public frmTerminal()
        {
            InitializeComponent();
        }

        private void frmTerminal_Load(object sender, EventArgs e)
        {
            List<DataItem> list = new List<DataItem>();
            list.Add(new DataItem() { Code = "1", Text = "Kecil" });
            list.Add(new DataItem() { Code = "2", Text = "Besar" });
            cboUkuran.DisplayMember = "Text";
            cboUkuran.ValueMember = "Code";
            cboUkuran.DataSource = list;

            terminal term = terminalItem.GetByPK(Utilities.BaseID, Utilities.DiskID);
            if (term != null)
            {
                txtIPAddress.Text = term.ip_address;
                txtTerminal.Text = term.machine_name;
                settings setting = settingsItem.GetByTerminal(term.base_id, term.disk_id);
                cboUkuran.SelectedValue = (setting == null) ? "1" : setting.ukuran_struk.ToString();
            }
            //else
            //{

            //    ctlTransButton1.Visible = false;
            //}
        }

        public override void _Save()
        {
            if (IsValid())
                Save();
        }

        public bool IsValid()
        {
            if (cboUkuran.SelectedIndex == -1)
            {
                Utilities.ShowValidation("Silahkan pilih ukuran struk");
                cboUkuran.Focus();
                return false;
            }

            return true;
        }


        public void Save()
        {
            int ukuran_struk = 0;
            terminal term = terminalItem.GetByPK(Utilities.BaseID, Utilities.DiskID);
            if (term == null)
            {
                term = new terminal()
                {
                    machine_name = Utilities.GetComputerName(),
                    disk_id = Utilities.DiskID,
                    base_id = Utilities.BaseID,
                    ip_address = Utilities.GetIpAddress()
                };

                term = terminalItem.Update(term);
            }

            int.TryParse(string.Format("{0}", cboUkuran.SelectedValue), out ukuran_struk);

            settings existing = settingsItem.GetByTerminal(term.base_id, term.disk_id);

            settings result = null;
            if (existing == null)
            {
                result = settingsItem.Insert(new settings()
                {
                    ukuran_struk = ukuran_struk,
                    disk_id = Utilities.DiskID,
                    base_id = Utilities.BaseID
                });
            }
            else
            {
                existing.ukuran_struk = ukuran_struk;
                settingsItem.Update(existing);
            }

            if (result != null)
            {
                Utilities.ShowInformation("Seting ukuran struk sudah berhasil disimpan");
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
            else this.DialogResult = System.Windows.Forms.DialogResult.Retry;
        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

    }
}
