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
    public partial class frmCustomerAccountReceivable : MasterPage, ITransButton
    {
        public frmCustomerAccountReceivable()
        {
            InitializeComponent();

            txtPiutangCicil.TextAlign = HorizontalAlignment.Right;
            txtPiutangCicil.Enter += new EventHandler(tb_Enter);
            txtPiutangCicil.Leave += new EventHandler(tb_Leave);
            txtPiutangCicil.KeyPress += new KeyPressEventHandler(tb_KeyPress);

            txtPiutangJalan.TextAlign = HorizontalAlignment.Right;
            txtPiutangJalan.Enter += new EventHandler(tb_Enter);
            txtPiutangJalan.Leave += new EventHandler(tb_Leave);
            txtPiutangJalan.KeyPress += new KeyPressEventHandler(tb_KeyPress);

            txtPiutangTotal.TextAlign = HorizontalAlignment.Right;
            txtPiutangTotal.ReadOnly = true;
            this.Load += new EventHandler(frm_Load);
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
                CustomerAccountReceivable prd = CustomerAccountReceivableItem.GetByCustomerCode(Code);
                if (prd != null)
                {
                    PiutangPelanggan = prd;
                    txtPiutangJalan.Text = Utilities.FormatToMoney(prd.Amount);
                    txtPiutangCicil.Text = Utilities.FormatToMoney(prd.Installment);
                    Calculate();
                }
            }
        }

        public override void _Save()
        {
            if (IsValid()) Save();
            base._Save();
        }
        public bool IsValid()
        {
            if (string.Format("{0}", cboCustomer.SelectedValue).Length == 0)
            {
                Utilities.ShowValidation("Pelanggan tidak boleh kosong!");
                cboCustomer.Focus();
                return false;
            }
            return true;
        }

        public CustomerAccountReceivable PiutangPelanggan { get; set; }
        public void Save()
        {
            decimal currentAmount = PiutangPelanggan == null ? 0 : (PiutangPelanggan.Amount + PiutangPelanggan.Installment).Value;
            Code = string.Format("{0}", cboCustomer.SelectedValue);
            CustomerAccountReceivable custAR = new CustomerAccountReceivable()
            {
                Customer = Code,
                Amount = Utilities.ToDecimal(txtPiutangJalan.Text),
                Installment = Utilities.ToDecimal(txtPiutangCicil.Text)
            };

            CustomerAccountReceivable result = CustomerAccountReceivableItem.Save(custAR, Utilities.Username);

            if (result != null)
            {
                if ((custAR.Amount + custAR.Installment) != currentAmount)
                {
                    decimal _amount = result.Amount.Value - ((PiutangPelanggan != null) ? PiutangPelanggan.Amount.Value : 0);
                    decimal _installment = result.Installment.Value - ((PiutangPelanggan != null) ? PiutangPelanggan.Installment.Value : 0);

                    string trans_desc = "";
                    if (_amount < 0 && _installment < 0)
                        trans_desc = string.Format("Pembayaran HJ + HC kepada {0}", result.CustomerName);
                    else if (_amount == 0 && _installment < 0)
                        trans_desc = string.Format("Pembayaran HC kepada {0}", result.CustomerName);
                    else if (_amount < 0 && _installment == 0)
                        trans_desc = string.Format("Pembayaran HJ kepada {0}", result.CustomerName);
                    else if (_amount > 0 && _installment > 0)
                        trans_desc = string.Format("Pemberian HJ + HC dari {0}", result.CustomerName);
                    else if (_amount == 0 && _installment > 0)
                        trans_desc = string.Format("Pemberian HC dari {0}", result.CustomerName);
                    else if (_amount > 0 && _installment == 0)
                        trans_desc = string.Format("Pemberian HJ dari {0}", result.CustomerName);

                    if (!string.IsNullOrEmpty(trans_desc))
                    {
                        s_account_recievable s_ar = new s_account_recievable();
                        s_ar.amount = _amount;
                        s_ar.installment = _installment;
                        s_ar.created = DateTime.Now;
                        s_ar.created_by = Utilities.Username;
                        s_ar.customer = result.Customer;
                        s_ar.trans_no = result.ID.ToString();
                        s_ar.trans_date = DateTime.Now;
                        s_ar.trans_desc = trans_desc;
                        s_account_recievableItem.Insert(s_ar);
                    }
                }


                if (string.Format("{0}", Code).Length > 0)
                    Log.Update(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(result)));
                else Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(result)));

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        public string Code { get; set; }


        void Calculate()
        {
            decimal temp = Utilities.ToDecimal(txtPiutangCicil.Text) + Utilities.ToDecimal(txtPiutangJalan.Text);
            txtPiutangTotal.Text = Utilities.FormatToMoney(temp);
        }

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
                Calculate();
            }
        }

        private void frmCustomerAccountReceivable_Load(object sender, EventArgs e)
        {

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
                    cboCustomer.SelectedValue = cust.Code;
                    //cboCustomer.Enabled = false;
                    CustomerAccountReceivable prd = CustomerAccountReceivableItem.GetByCustomerCode(cust.Code);
                    if (prd != null)
                    {
                        PiutangPelanggan = prd;
                        txtPiutangJalan.Text = Utilities.FormatToMoney(prd.Amount);
                        txtPiutangCicil.Text = Utilities.FormatToMoney(prd.Installment);
                        Calculate();
                    }
                }
            }
        }

    }
}
