using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Logic;
using Newtonsoft.Json;
using MetalHasil.Dta;
using MetalHasil.Dto;

namespace MetalHasil.v2.Master
{
    public partial class frmSupplierAccountReceivable : MasterPage, ITransButton
    {
        public frmSupplierAccountReceivable()
        {
            InitializeComponent();
            cboSupplier.SelectedIndexChanged += new EventHandler(SelectedIndexChanged);


            txtHutangJalan.TextAlign = HorizontalAlignment.Right;
            txtHutangJalan.Enter += new EventHandler(tb_Enter);
            txtHutangJalan.Leave += new EventHandler(tb_Leave);
            txtHutangJalan.KeyPress += new KeyPressEventHandler(tb_KeyPress);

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
            decimal currentAmount = PiutangPemasok != null && PiutangPemasok.Amount.HasValue ? PiutangPemasok.Amount.Value : 0;

            Code = string.Format("{0}", cboSupplier.SelectedValue);
            SupplierAccountReceivable supp = new SupplierAccountReceivable()
            {
                Supplier = Code,
                Amount = Utilities.ToDecimal(txtHutangJalan.Text),
                Installment = 0//Utilities.ToDecimal(txtHutangCicil.Text)

            };

            SupplierAccountReceivable result = SupplierAccountReceivableItem.Save(supp, Utilities.Username);

            if (result != null)
            {
                if (supp.Amount != currentAmount)
                {
                    string trans_desc = "";
                    decimal _amount = supp.Amount.Value - currentAmount;
                    if (_amount > 0) trans_desc = string.Format("Tambah hutang ke {0}", result.SupplierName);
                    else if (_amount < 0) trans_desc = string.Format("Bayar hutang ke {0}", result.SupplierName);
                    if (!string.IsNullOrEmpty(trans_desc))
                    {
                        p_account_recievable p_ar = new p_account_recievable();
                        p_ar.amount = _amount;
                        p_ar.created = DateTime.Now;
                        p_ar.created_by = Utilities.Username;
                        p_ar.supplier = result.Supplier;
                        p_ar.trans_no = result.ID.ToString();
                        p_ar.trans_date = DateTime.Now;
                        p_ar.trans_desc = trans_desc;
                        p_account_recievableItem.Insert(p_ar);
                    }
                }
                if (string.Format("{0}", Code).Length > 0)
                    Log.Update(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(supp)));
                else Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(supp)));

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

        public SupplierAccountReceivable PiutangPemasok { get; set; }

        private void SelectedIndexChanged(object sender, EventArgs e)
        {
            txtHutangJalan.Text = Utilities.FormatToMoney(0);
            ComboBox cbo = sender as ComboBox;
            string _Code = cbo == null ? "" : string.Format("{0}", cbo.SelectedValue);
            Supplier supp = SupplierItem.GetByCode(_Code);
            if (supp != null)
            {
                txtAddress.Text = supp.Address;
                SupplierAccountReceivable prd = SupplierAccountReceivableItem.GetBySupplierCode(supp.Code);
                if (prd != null)
                {
                    PiutangPemasok = prd;
                    txtHutangJalan.Text = Utilities.FormatToMoney(prd.Amount);
                    //txtHutangCicil.Text = Utilities.FormatToMoney(prd.Installment);

                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
