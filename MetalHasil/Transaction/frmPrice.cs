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

namespace MetalHasil.v2.Transaction
{
    public partial class frmPrice : MasterPage
    {
        public CustomerSellingPrice SellingPrice { get; set; }
        public frmPrice()
        {
            InitializeComponent();
            //this.KeyPreview = true; this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
            txtQty.Leave += new EventHandler(tb_Leave);
            txtQty.KeyPress += new KeyPressEventHandler(tb_KeyPress);
            txtQty.Enter += new EventHandler(tb_Enter);
            btnOK.Click += new EventHandler(btnOK_Click);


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


        public decimal Price { get; set; }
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
        }

        //public override void _()
        //{
        //  
        //}

        private void btnOK_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            try
            {
                Price = Utilities.ToDecimal(txtQty.Text);
                if (Price == 0)
                {
                    Utilities.ShowValidation("Tolong masukan harga barang yang benar!");
                    txtQty.Focus();
                    isValid = false;
                }
            }
            catch (Exception)
            {
                Utilities.ShowValidation("Tolong masukan harga barang yang benar!");
                txtQty.Focus();
                isValid = false;
            }

            if (isValid)
                this.DialogResult = System.Windows.Forms.DialogResult.OK;

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Price = 0;
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void frmPrice_Load(object sender, EventArgs e)
        {
            if (SellingPrice != null)
            {
                txtQty.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtQty.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtQty.AutoCompleteCustomSource.Add(Utilities.FormatToMoney(SellingPrice.Price));
            }
        }
    }
}
