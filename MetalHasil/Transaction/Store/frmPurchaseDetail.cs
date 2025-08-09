using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using System.Globalization;
using MetalHasil.Logic;
using MetalHasil.Dto;
using MetalHasil.Dta;

namespace MetalHasil.v2.Transaction.Store
{
    public partial class frmPurchaseDetail : MasterPage, ITransButton
    {
        public frmPurchaseDetail()
        {
            InitializeComponent();
            //this.KeyPreview = true; this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
        }

        public override void _OK()
        {
            Save();
        }

        //private void FormKeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter) Save();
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


        //public string SupplierCode { get; set; }
        public string SupplierClass { get; set; }
        private PurchaseDetail _Detail;

        public PurchaseDetail Detail
        {
            get { return _Detail; }
            set { _Detail = value; }
        }

        public bool IsValid()
        {
            try
            {
                if (grid.CurrentRow == null)
                {
                    Utilities.ShowValidation("Barang harus dipilih");
                    txtSearch.Focus();
                }
                int Row = grid.CurrentRow.Index;

                //f.Code = string.Format("{0}", grid[0, Row].Value);

                //if (cboCatalog.SelectedItem == null)
                //{
                //    Utilities.ShowValidation("Barang tidak boleh kosong");
                //    cboCatalog.Focus();
                //    return false;
                //}
                //else if (string.IsNullOrEmpty(cboCatalog.Text))
                //{
                //    Utilities.ShowValidation("Barang tidak boleh kosong");
                //    cboCatalog.Focus();
                //    return false;
                //}

                //else if (txtQty.Text.Length == 0)
                //{
                //    Utilities.ShowValidation("Quantity tidak boleh kosong");
                //    txtQty.Focus();
                //    return false;
                //}
                //else if (txtPricePerUnit.Text.Length == 0)
                //{
                //    Utilities.ShowValidation("Harga per unit tidak boleh kosong");
                //    txtPricePerUnit.Focus();
                //    return false;
                //}
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                return false;
            }

            return true;
        }

        public void Save()
        {
            if (!IsValid()) return;
            try
            {
                if (Detail == null)
                {
                    _Detail = new PurchaseDetail();
                    _Detail.UniqueID = Guid.NewGuid();
                }
                _Detail.CreatedBy = Utilities.Username;
                _Detail.CreatedDate = DateTime.Now;

                int Row = grid.CurrentRow.Index;
                string code = string.Format("{0}", grid[0, Row].Value);

                Catalog item = CatalogItem.GetByCode(code);
                _Detail.Item = item;
                frmPurchaseQty frmQty = new frmPurchaseQty();
                if (frmQty.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    _Detail.Qty = frmQty.Quantity;
                }
                else
                {
                    return;
                }

                frmPrice fP = new frmPrice();
                if (fP.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    _Detail.PricePerUnit = fP.Price;
                }
                else
                {
                    return;
                }


                _Detail.TotalPrice = _Detail.Qty * _Detail.PricePerUnit;
                if (item != null)
                {
                    Unit unit = UnitItem.GetByCode(item.Unit);
                    //decimal price = Utilities.GetBuyPricePerClass(item, SupplierClass);
                    //_Detail.PricePerUnit = price;
                    _Detail.CatalogName = item.Name;
                    _Detail.Catalog = item.Code;
                    _Detail.Unit = unit.Name;
                }
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                this.DialogResult = System.Windows.Forms.DialogResult.Ignore;
            }
        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void frmPurchaseDetail_Load(object sender, EventArgs e)
        {
            LoadGrid(txtSearch.Text);
            txtSearch.Focus();
        }
        void LoadGrid(string text)
        {
            List<Catalog> list = CatalogItem.SeachByName(text);
            grid.DataSource = (from t in list
                               select new { t.Code, t.Stock, t.Name, t.CategoryName, t.bp_1, t.bp_2, t.bp_3, t.bp_4, t.bp_5 }).ToList();
        }
        void tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Utilities.IsValidNumberWithComma(sender, e.KeyChar))
            {
                e.Handled = true;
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

        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                this.ActiveControl = grid;
            }
            else
            {
                LoadGrid(txtSearch.Text);
            }
        }

    }
}
