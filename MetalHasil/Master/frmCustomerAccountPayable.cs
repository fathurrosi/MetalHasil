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
    public partial class frmCustomerAccountPayable : MasterPage, ITransButton
    {
        public frmCustomerAccountPayable()
        {
            InitializeComponent();

            txtHutangJalan.TextAlign = HorizontalAlignment.Right;
            txtHutangJalan.Enter += new EventHandler(tb_Enter);
            txtHutangJalan.Leave += new EventHandler(tb_Leave);
            txtHutangJalan.KeyPress += new KeyPressEventHandler(tb_KeyPress);

            this.Load += new EventHandler(frm_Load);

        }

        public override void _Save()
        {
            if (IsValid()) Save();
            base._Save();
        }

        private void frm_Load(object sender, EventArgs e)
        {
            List<Customer> list = CustomerItem.GetAll();
            list.Insert(0, new Customer());
            cboCustomer.DataSource = list.OrderBy(t => t.Name).ToList();
            cboCustomer.DisplayMember = "Name";
            cboCustomer.ValueMember = "Code";

            if (string.Format("{0}", Code).Length == 0) return;

            cboCustomer.SelectedValue = string.Format("{0}", Code);

            Customer cust = CustomerItem.GetByCode(Code);
            if (cust != null)
            {
                txtAddress.Text = cust.Address;
                cboCustomer.SelectedValue = cust.Code;
                cboCustomer.Enabled = false;
                CustomerAccountPayable cap = CustomerAccountPayableItem.GetByCustomerCode(Code);
                if (cap != null)
                {
                    HutangPelanggan = cap;
                    txtHutangJalan.Text = Utilities.FormatToMoney(cap.Amount);
                }
                else
                {
                    txtHutangJalan.Text = Utilities.FormatToMoney(0);
                }
            }
        }


        public bool IsValid()
        {
            if (string.Format("{0}", cboCustomer.SelectedValue).Length == 0)
            {
                Utilities.ShowValidation("Customer harus diisi!");
                cboCustomer.Focus();
                return false;
            }
            //else if (txtAddress.Text.Length == 0)
            //{
            //    Utilities.ShowValidation("Customer address is empty!");
            //    txtAddress.Focus();
            //    return false;
            //}

            return true;
        }

        public CustomerAccountPayable HutangPelanggan { get; set; }
        public void Save()
        {
            decimal currentAmount = HutangPelanggan == null ? 0 : (HutangPelanggan.Amount + HutangPelanggan.Installment).Value;
            Code = string.Format("{0}", cboCustomer.SelectedValue);
            CustomerAccountPayable custAP = new CustomerAccountPayable()
            {
                Customer = Code,
                Amount = Utilities.ToDecimal(txtHutangJalan.Text),
                Installment = 0

            };

            CustomerAccountPayable result = CustomerAccountPayableItem.Save(custAP, Utilities.Username);

            if (result != null)
            {
                if ((custAP.Amount + custAP.Installment) != currentAmount)
                {
                    decimal _amount = custAP.Amount.Value - ((HutangPelanggan != null) ? HutangPelanggan.Amount.Value : 0);

                    string trans_desc = "";
                    if (_amount < 0)
                        trans_desc = string.Format("Pembayaran Hutang dari {0}", result.CustomerName);
                    else if (_amount > 0)
                        trans_desc = string.Format("Pemberian Hutang ke {0}", result.CustomerName);

                    if (!string.IsNullOrEmpty(trans_desc))
                    {
                        s_account_payable s_ap = new s_account_payable();
                        s_ap.amount = _amount;
                        s_ap.created = DateTime.Now;
                        s_ap.created_by = Utilities.Username;
                        s_ap.customer = result.Customer;
                        s_ap.trans_no = result.ID.ToString();
                        s_ap.trans_date = DateTime.Now;
                        s_ap.trans_desc = trans_desc;
                        s_account_payableItem.Insert(s_ap);
                    }
                }

                if (string.Format("{0}", Code).Length > 0)
                    Log.Update(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(custAP)));
                else Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(custAP)));

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        public string Code { get; set; }

        void tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Utilities.IsValidNumberWithComma(sender, e.KeyChar))
            {
                e.Handled = true;
            }
        }

        void tb_Enter(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb != null)
            {
                tb.Text = Utilities.RawNumberFormat(tb.Text);
            }
        }
        void tb_Leave(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb != null)
            {
                tb.Text = Utilities.CorrectFormat(tb.Text);
            }
        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cbo = (ComboBox)sender;
            if (cbo != null)
            {
                string code = string.Format("{0}", cbo.SelectedValue);
                Customer cust = CustomerItem.GetByCode(code);
                if (cust != null)
                {
                    txtAddress.Text = cust.Address;
                    //cboCustomer.SelectedValue = cust.Code;
                    //cboCustomer.Enabled = false;
                    CustomerAccountPayable cap = CustomerAccountPayableItem.GetByCustomerCode(cust.Code);
                    if (cap != null)
                    {
                        HutangPelanggan = cap;
                        txtHutangJalan.Text = Utilities.FormatToMoney(cap.Amount);
                    }
                    else
                    {
                        txtHutangJalan.Text = Utilities.FormatToMoney(0);
                    }
                }
            }
        }


    }
}
