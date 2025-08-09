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
using MetalHasil.Dto;
using MetalHasil.Dta;

namespace MetalHasil.v2.Master
{
    public partial class frmSellingPrice : MasterPage, ITransButton
    {
        public string CustomerCode { get; set; }
        public string CatalogCode { get; set; }
        public decimal SelectedPrice { get; set; }
        public bool IsEdit { get; set; }
        public frmSellingPrice()
        {
            InitializeComponent();
            txtHargaJual.TextAlign = HorizontalAlignment.Right;
            txtHargaBarang.TextAlign = HorizontalAlignment.Right;
            txtHargaJual.Enter += new EventHandler(tb_Enter);
            txtHargaJual.Leave += new EventHandler(tb_Leave);
            txtHargaJual.KeyPress += new KeyPressEventHandler(tb_KeyPress);

            this.Load += new EventHandler(frm_Load);

        }


        private void frm_Load(object sender, EventArgs e)
        {
            txtHargaJual.Text = Utilities.FormatToMoney(0);
            List<Customer> list = CustomerItem.GetAll();
            list.Insert(0, new Customer());
            cboCustomer.DataSource = list.OrderBy(t => t.Name).ToList();
            cboCustomer.DisplayMember = "Name";
            cboCustomer.ValueMember = "Code";

            List<Catalog> catalogList = CatalogItem.GetAll();
            catalogList.Insert(0, new Catalog());
            cboCatalog.DataSource = catalogList.OrderBy(t => t.Name).ToList();
            cboCatalog.DisplayMember = "Name";
            cboCatalog.ValueMember = "Code";

            if (IsEdit)
            {
                cboCustomer.SelectedValue = string.Format("{0}", CustomerCode);
                cboCatalog.SelectedValue = string.Format("{0}", CatalogCode);

                cboCatalog.Enabled = false;
                cboCustomer.Enabled = false;

                txtHargaJual.Text = Utilities.FormatToMoney(SelectedPrice);
            }
        }


        public bool IsValid()
        {
            decimal harga = Utilities.ToDecimal(txtHargaJual.Text);
            if (string.Format("{0}", cboCustomer.SelectedValue).Length == 0)
            {
                Utilities.ShowValidation("Pelanggan harus dipilih!");
                cboCustomer.Focus();
                return false;
            }
            if (string.Format("{0}", cboCatalog.SelectedValue).Length == 0)
            {
                Utilities.ShowValidation("Barang harus dipilih!");
                cboCatalog.Focus();
                return false;
            }
            else if (harga <= 0)
            {
                Utilities.ShowValidation("Harga jual tidak boleh nol!");
                txtHargaJual.Focus();
                return false;
            }

            return true;
        }

        public override void _Save()
        {
            if (IsValid())
                Save();
        }
        //public CustomerAccountPayable HutangPelanggan { get; set; }
        public void Save()
        {
            string customerCode = string.Format("{0}", cboCustomer.SelectedValue);
            string catalogCode = string.Format("{0}", cboCatalog.SelectedValue);
            decimal harga = Utilities.ToDecimal(txtHargaJual.Text);

            CustomerSellingPrice result = CustomerSellingPriceItem.UpdateHarga(customerCode, catalogCode, harga, Utilities.Username);
            if (result != null)
            {
                if (string.Format("{0}", CustomerCode).Length > 0)
                    Log.Update(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(result)));
                else Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(result)));

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
            else
            {
                Utilities.ShowInformation("Harga jual tidak berhasil di update!");
            }


        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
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
            }
        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cbo = (ComboBox)sender;
            if (cbo != null)
            {
                string customerCode = string.Format("{0}", cbo.SelectedValue);
                Customer cust = CustomerItem.GetByCode(customerCode);
                if (cust != null)
                { txtAddress.Text = cust.Address; }

                string catalogCode = string.Format("{0}", cboCatalog.SelectedValue);
                LoadHarga(customerCode, catalogCode);
            }
        }

        private void cboCatalog_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cbo = (ComboBox)sender;
            if (cbo != null)
            {
                string catalogCode = string.Format("{0}", cbo.SelectedValue);

                Catalog cat = CatalogItem.GetByCode(catalogCode);
                if (cat != null)
                { txtHargaBarang.Text = Utilities.FormatToMoney(cat.sp_1); }
                else txtHargaBarang.Text = Utilities.FormatToMoney(0);

                string customerCode = string.Format("{0}", cboCustomer.SelectedValue);
                LoadHarga(customerCode, catalogCode);
            }
        }

        void LoadHarga(string customerCode, string catalogCode)
        {
            CustomerSellingPrice custSellingPrice = CustomerSellingPriceItem.GetSellingPriceByCode(customerCode, catalogCode);
            if (custSellingPrice != null)
            {
                txtHargaJual.Text = Utilities.FormatToMoney(custSellingPrice.Price);
            }
            else
            {
                txtHargaJual.Text = Utilities.FormatToMoney(0);
            }
        }
    }
}
