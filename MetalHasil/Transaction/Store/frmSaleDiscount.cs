using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Logic;

namespace MetalHasil.v2.Transaction.Store
{
    public partial class frmSaleDiscount : MasterPage
    {

        public decimal DiscountPerItem { get; set; }
        //public decimal Stock { get; set; }
        public decimal Item_Sp { get; set; }
        //public bool QtyValidation { get; set; }
        public frmSaleDiscount()
        {
            InitializeComponent();
            txtQty.Leave += new EventHandler(tb_Leave);
            txtQty.KeyPress += new KeyPressEventHandler(tb_KeyPress);
            txtQty.Enter += new EventHandler(tb_Enter);
        }

        void tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Utilities.IsValidNumberWithComma(sender, e.KeyChar))
            {
                e.Handled = true;
            }
        }

        void tb_KeyUp(object sender, KeyEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb != null)
            {
                decimal number = Utilities.ToDecimal(tb.Text);
                tb.Text = Utilities.CorrectFormat(tb.Text, "N2");
                if (number > 0 && tb.Text.Contains(Utilities.CommaSeparator))
                {
                    tb.SelectionStart = tb.Text.Length - 2;
                }
                else
                {
                    tb.SelectionStart = tb.Text.Length - 3;
                }
                tb.SelectionLength = 0;
            }


        }

        private void tb_Enter(object sender, EventArgs e)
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
                tb.Text = Utilities.CorrectFormat(tb.Text, "N2");
            }
        }


        public override void _OK()
        {
            btnOK_Click(null, null);
            base._OK();
        }


        private void btnOK_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            //try
            //{
                DiscountPerItem = Utilities.ToDecimal(txtQty.Text);
                //if (DiscountPerItem == 0)
                //{
                //    Utilities.ShowValidation("Tolong masukan jumlah barang yang benar!");
                //    txtQty.Text = "0";
                //    txtQty.Focus();
                //    isValid = false;
                //}
            //}
            //catch (Exception)
            //{
            //    Utilities.ShowValidation("Tolong masukan jumlah barang yang benar!");
            //    txtQty.Text = "0";
            //    txtQty.Focus();
            //    isValid = false;
            //}

            //if (QtyValidation)
            //{
                if (Item_Sp < DiscountPerItem)
                {
                    Utilities.ShowValidation("Tidak boleh melebihi Harga penjualan!");
                    isValid = false;
                }
            //}

            if (isValid)
                this.DialogResult = System.Windows.Forms.DialogResult.OK;

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DiscountPerItem = 0;
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void frmPurchaseQty_Load(object sender, EventArgs e)
        {
            if ( Item_Sp <= 0)
            {
                lblQty.Text = "Barang ini tidak tidak ada dalam struk penjualan.";
                txtQty.Enabled = false;
                btnOK.Enabled = false;
            }
        }
    }
}
