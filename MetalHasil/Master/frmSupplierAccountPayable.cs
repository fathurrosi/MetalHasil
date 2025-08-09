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
    public partial class frmSupplierAccountPayable : MasterPage, ITransButton
    {
        public frmSupplierAccountPayable()
        {
            InitializeComponent();

            cboSupplier.SelectedIndexChanged += new EventHandler(SelectedIndexChanged);

            txtHutangCicil.TextAlign = HorizontalAlignment.Right;
            txtHutangCicil.Enter += new EventHandler(tb_Enter);
            txtHutangCicil.Leave += new EventHandler(tb_Leave);
            txtHutangCicil.KeyPress += new KeyPressEventHandler(tb_KeyPress);

            txtHutangJalan.TextAlign = HorizontalAlignment.Right;
            txtHutangJalan.Enter += new EventHandler(tb_Enter);
            txtHutangJalan.Leave += new EventHandler(tb_Leave);
            txtHutangJalan.KeyPress += new KeyPressEventHandler(tb_KeyPress);

            txtHutangTotal.TextAlign = HorizontalAlignment.Right;
            txtHutangTotal.ReadOnly = true;
        }



        private void frm_Load(object sender, EventArgs e)
        {
            List<Supplier> list = SupplierItem.GetAll();
            list.Insert(0, new Supplier() { Code = "", Address = "", Name = "" });
            cboSupplier.DisplayMember = "Name";
            cboSupplier.ValueMember = "Code";
            cboSupplier.DataSource = list;

            cboSupplier.SelectedValue = string.Format("{0}", Code);

            if (!string.IsNullOrEmpty(Code)) { cboSupplier.Enabled = false; }
        }

        public SupplierAccountPayable HutangPemasok { get; set; }
        private void SelectedIndexChanged(object sender, EventArgs e)
        {
            txtHutangTotal.Text = Utilities.FormatToMoney(0);
            txtHutangJalan.Text = Utilities.FormatToMoney(0);
            txtHutangCicil.Text = Utilities.FormatToMoney(0);
            ComboBox cbo = sender as ComboBox;
            string _Code = (cbo == null) ? "" : string.Format("{0}", cbo.SelectedValue);
            Supplier supp = SupplierItem.GetByCode(_Code);
            if (supp != null)
            {
                txtAddress.Text = supp.Address;
                SupplierAccountPayable prd = SupplierAccountPayableItem.GetBySupplierCode(supp.Code);
                if (prd != null)
                {
                    HutangPemasok = prd;
                    txtHutangJalan.Text = Utilities.FormatToMoney(prd.Amount);
                    txtHutangCicil.Text = Utilities.FormatToMoney(prd.Installment);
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
            if (cboSupplier.SelectedValue == null)
            {
                Utilities.ShowValidation("Pemasok harus diisi!");
                cboSupplier.Focus();
                return false;
            }

            return true;
        }

        public void Save()
        {
            decimal currentAmount = HutangPemasok != null ? HutangPemasok.Amount.Value + HutangPemasok.Installment.Value : 0;

            Code = string.Format("{0}", cboSupplier.SelectedValue);
            SupplierAccountPayable supp = new SupplierAccountPayable()
            {
                Supplier = Code,
                Amount = Utilities.ToDecimal(txtHutangJalan.Text),
                Installment = Utilities.ToDecimal(txtHutangCicil.Text)
            };

            SupplierAccountPayable result = SupplierAccountPayableItem.Save(supp, Utilities.Username);

            if (result != null)
            {
                if ((supp.Amount + supp.Installment) != currentAmount)
                {
                    decimal _amount = supp.Amount.Value - ((HutangPemasok != null) ? HutangPemasok.Amount.Value : 0);
                    decimal _installment = supp.Installment.Value - ((HutangPemasok != null) ? HutangPemasok.Installment.Value : 0);

                    string trans_desc = "";
                    if (_amount < 0 && _installment < 0)
                        trans_desc = string.Format("Pembayaran PJ + PC dari {0}", result.SupplierName);
                    else if (_amount == 0 && _installment < 0)
                        trans_desc = string.Format("Pembayaran PC dari {0}", result.SupplierName);
                    else if (_amount < 0 && _installment == 0)
                        trans_desc = string.Format("Pembayaran PJ dari {0}", result.SupplierName);
                    else if (_amount > 0 && _installment > 0)
                        trans_desc = string.Format("Penambahan PJ + PC oleh {0}", result.SupplierName);
                    else if (_amount == 0 && _installment > 0)
                        trans_desc = string.Format("Penambahan PC oleh {0}", result.SupplierName);
                    else if (_amount > 0 && _installment == 0)
                        trans_desc = string.Format("Penambahan PJ oleh {0}", result.SupplierName);

                    if (!string.IsNullOrEmpty(trans_desc))
                    {
                        p_account_payable p_ap = new p_account_payable();
                        p_ap.amount = _amount;
                        p_ap.installment = _installment;
                        p_ap.created = DateTime.Now;
                        p_ap.created_by = Utilities.Username;
                        p_ap.supplier = result.Supplier;
                        p_ap.trans_no = result.ID.ToString();
                        p_ap.trans_date = DateTime.Now;
                        p_ap.trans_desc = trans_desc;
                        p_account_payableItem.Insert(p_ap);
                    }
                }
                if (string.Format("{0}", Code).Length > 0)
                    Log.Update(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(supp)));
                else Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(supp)));

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
            else
            {
                Utilities.ShowValidation("Data gagal tersimpan");
            }
        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        public string Code { get; set; }


        void Calculate()
        {
            decimal temp = Utilities.ToDecimal(txtHutangCicil.Text) + Utilities.ToDecimal(txtHutangJalan.Text);
            txtHutangTotal.Text = Utilities.FormatToMoney(temp);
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

    }
}
