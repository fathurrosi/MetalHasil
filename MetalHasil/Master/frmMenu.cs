using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
//using LogicLayer;
using Newtonsoft.Json;
using MetalHasil.Logic;


namespace MetalHasil.v2.Master
{
    public partial class frmMenu : Form, ITransButton
    {
        public frmMenu()
        {
            InitializeComponent();
        }
        public int ID { get; set; }
        public void Save()
        {
            try
            {
                int result = -1;
                int seq = 0;
                int parentID = 0;
                int.TryParse(cboParentMenu.SelectedValue.ToString(), out parentID);
                int.TryParse(txtSequence.Text, out seq);
                if (ID > 0)
                {
                    result = MetalHasil.Dta.MenuItem.Update(ID, txtCode.Text, txtName.Text, txtDesc.Text, parentID, seq, null, Utilities.Username, cboKey.Text, chkCtrl.Checked, chkShift.Checked, chkAlt.Checked);
                }
                else
                {
                    result = MetalHasil.Dta.MenuItem.Insert(txtCode.Text, txtName.Text, txtDesc.Text, parentID, seq, null, Utilities.Username, cboKey.Text, chkCtrl.Checked, chkShift.Checked, chkAlt.Checked);
                }

                if (result > 0)
                {
                    if (ID > 0)
                        Log.Update(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(new MetalHasil.Dto.Menu() { ID = ID, Code = txtCode.Text, Description = txtDesc.Text, ParentID = parentID, Name = txtName.Text, Sequence = seq })));
                    else Log.Insert(string.Format("{0}-{1}", this.Text, (JsonConvert.SerializeObject(new MetalHasil.Dto.Menu() { ID = ID, Code = txtCode.Text, Description = txtDesc.Text, ParentID = parentID, Name = txtName.Text, Sequence = seq }))));

                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                }
                else this.DialogResult = System.Windows.Forms.DialogResult.Retry;
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                MessageBox.Show(ex.Message);
                this.DialogResult = System.Windows.Forms.DialogResult.Retry;
            }
        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        public bool IsValid()
        {
            string shortcut = cboKey.Text;
            string ShortcutKeyDisplayString = string.Empty;
            ShortcutKeyDisplayString += chkCtrl.Checked ? "Ctrl+" : "";
            ShortcutKeyDisplayString += chkAlt.Checked ? "Alt+" : "";
            ShortcutKeyDisplayString += chkShift.Checked ? "Shift+" : "";
            
            if (!string.IsNullOrEmpty(shortcut)) ShortcutKeyDisplayString += shortcut;
            else if (!string.IsNullOrEmpty(ShortcutKeyDisplayString)) ShortcutKeyDisplayString = ShortcutKeyDisplayString.Substring(0, ShortcutKeyDisplayString.Length - 2);

            //bool shorcutExist = false;
            //if (cboKey.Text.Length > 0) shorcutExist = MetalHasil.Dta.MenuItem.ShortcutExist(ID, cboKey.Text, chkCtrl.Checked, chkShift.Checked, chkAlt.Checked);
            if (txtCode.Text.Length == 0)
            {
                Utilities.ShowValidation("Kode tidak boleh kosong");
                txtCode.Focus();
                return false;
            }
            else if (txtName.Text.Length == 0)
            {
                Utilities.ShowValidation("Nama tidak boleh kosong");
                txtName.Focus();
                return false;
            }
            else if (!chkCtrl.Checked && !chkAlt.Checked)
            {
                Utilities.ShowValidation("Harus pilih salah satu dari (Ctrl, Alt) + (Shift atau Huruf)");
                chkCtrl.Focus();
                return false;
            }
            //else if (shorcutExist)
            //{
            //    Utilities.ShowValidation(string.Format("Shortcut huruf '{0}' sudah ada. dan tidak boleh di pakai lagi", ShortcutKeyDisplayString));
            //    cboKey.Focus();
            //    return false;
            //}

            return true;
        }

        void LoadMenu()
        {
            List<MetalHasil.Dto.Menu> list = MetalHasil.Dta.MenuItem.GetMenus();

            list.Insert(0, new MetalHasil.Dto.Menu() { ID = 0, Code = "", Name = "", Description = "" });

            cboParentMenu.DisplayMember = "Name";
            cboParentMenu.ValueMember = "ID";
            cboParentMenu.DataSource = list;
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            LoadMenu();
            if (ID == 0) return;
            MetalHasil.Dto.Menu mn = MetalHasil.Dta.MenuItem.GetMenuByID(ID);
            if (mn != null)
            {
                txtCode.Enabled = false;
                txtCode.Text = mn.Code;
                txtDesc.Text = mn.Description;
                txtName.Text = mn.Name;
                txtSequence.Text = mn.Sequence.ToString();
                cboParentMenu.SelectedValue = mn.ParentID;

                chkAlt.Checked = mn.Alt;
                chkCtrl.Checked = mn.Ctrl;
                chkShift.Checked = mn.Shift;
                cboKey.Text = mn.Shortcut;
            }
        }
    }
}
