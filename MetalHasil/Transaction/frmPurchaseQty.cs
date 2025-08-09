using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Logic;

namespace MetalHasil.v2.Transaction
{
    public partial class frmPurchaseQty : MasterPage
    {
        public decimal Stock { get; set; }
        public bool StockValidation { get; set; }
        public frmPurchaseQty()
        {
            InitializeComponent();
            //this.KeyPreview = true; this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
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


        public decimal Quantity { get; set; }
        //private void FormKeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter) btnOK_Click(null, null);
        //    else if (e.KeyCode == Keys.Escape)
        //    {
        //        if (this.Modal) DialogResult = System.Windows.Forms.DialogResult.Cancel;
        //        else
        //        {
        //            if (MessageBox.Show("Anda yakin ingin menutup halaman ini?", "Confirmation", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
        //            {
        //                this.Close();
        //            }
        //        }
        //    }
        //}

        public override void _OK()
        {
            btnOK_Click(null, null);
            base._OK();
        }


        private void btnOK_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            try
            {
                Quantity = Utilities.ToDecimal(txtQty.Text);
                if (Quantity == 0)
                {
                    Utilities.ShowValidation("Tolong masukan jumlah barang yang benar!");
                    txtQty.Text = "0";
                    txtQty.Focus();
                    isValid = false;
                }
            }
            catch (Exception)
            {
                Utilities.ShowValidation("Tolong masukan jumlah barang yang benar!");
                txtQty.Text = "0";
                txtQty.Focus();
                isValid = false;
            }

            if (StockValidation)
            {
                if (Stock < Quantity)
                {
                    Utilities.ShowValidation("Stok barang tidak mencukupi!");
                    isValid = false;
                }
            }

            if (isValid)
                this.DialogResult = System.Windows.Forms.DialogResult.OK;

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Quantity = 0;
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void frmPurchaseQty_Load(object sender, EventArgs e)
        {
            if (StockValidation && Stock<=0)
            {
                lblQty.Text = "Barang ini tidak mempunyai stok yang mencukupi.";
                txtQty.Enabled = false;
                btnOK.Enabled = false;
            }
        }
    }
}
