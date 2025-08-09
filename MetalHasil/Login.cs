using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Data.SqlClient;

using MetalHasil.Logic;
using MetalHasil.Dta;
using MetalHasil.Dto;
////using MetalHasil.Dta;
//////using MetalHasil.Dto;

namespace MetalHasil.v2
{
    public partial class Login : MetroFramework.Forms.MetroForm// Form
    {
        public Login()
        {
            InitializeComponent();
#if DEBUG
            txtPassword.Text = "admin";
            txtUsername.Text = "admin";
#endif
        }


        private void btnOK_Click(object sender, EventArgs e)
        {
            //MetalHasil.Logic.Log log = MetalHasil.Logic.Log.CreateInstance();
            if (txtUsername.Text.Trim() == "")
            {
                MessageBox.Show("Username kosong, masukan username!");
                txtUsername.Focus();
                return;
            }
            else if (txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Password kosong, masukan password!");
                txtPassword.Focus();
                return;
            }

            try
            {
                User user = UserItem.GetUser(txtUsername.Text);
                if (user == null)
                {
                    MessageBox.Show("Username tidak ditemukan!");
                }
                else if (user.Password == Security.Encrypt(txtPassword.Text.Trim()))
                {
                    Utilities.DiskID = Utilities.GetDiskId();
                    Utilities.BaseID = Utilities.GetBaseId();
                    Utilities.Username = user.Username;
                    Utilities.CurrentUser = user;
                    UserItem.UpdateLogin(Utilities.Username, Utilities.GetComputerName(), Utilities.GetIpAddress());
                    terminalItem.Update(new terminal()
                    {
                        machine_name = Utilities.GetComputerName(),
                        disk_id = Utilities.DiskID,
                        base_id = Utilities.BaseID,
                        ip_address = Utilities.GetIpAddress()
                    });
                    Log.Info(string.Format("{0} logged in", user.Username));
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                }
                else
                {
                    Log.Info(string.Format("{0} tried to login", txtUsername.Text));
                    MessageBox.Show("Username or Password tidak sesuai!");
                    //this.DialogResult = System.Windows.Forms.DialogResult.Retry;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Ups...! {0}", ex.Message));
                Log.Error(ex.ToString());
                //this.DialogResult = System.Windows.Forms.DialogResult.Retry;               
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //private void txtUsername_Enter(object sender, EventArgs e)
        //{
        //    txtPassword.Focus();
        //}

        //private void txtPassword_Enter(object sender, EventArgs e)
        //{
        //    btnOK_Click(sender, e);
        //}

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Alt && e.KeyCode == Keys.Enter) btnOK_Click(sender, null);
            else if (e.KeyCode == Keys.Enter) txtPassword.Focus();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Alt && e.KeyCode == Keys.Enter) btnOK_Click(sender, null);
            else if (e.KeyCode == Keys.Enter) btnOK_Click(sender, null);

        }
    }
}
