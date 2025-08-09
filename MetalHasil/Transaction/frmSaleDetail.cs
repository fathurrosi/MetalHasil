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

namespace MetalHasil.v2.Transaction
{
    public partial class frmSaleDetail : MasterPage, ITransButton
    {
        public frmSaleDetail()
        {
            InitializeComponent();
        }

        public override void _OK()
        {
            if (IsValid())
                Save();
            base._OK();
        }

        private SaleDetail _Detail;

        public SaleDetail Detail
        {
            get { return _Detail; }
            set { _Detail = value; }
        }

        public string CustomerAddress { get; set; }
        public string CustomerCode { get; set; }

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

            try
            {
                if (Detail == null)
                {
                    _Detail = new SaleDetail();
                    _Detail.UniqueID = Guid.NewGuid();
                }
                _Detail.CreatedBy = Utilities.Username;
                _Detail.CreatedDate = DateTime.Now;


                int Row = grid.CurrentRow.Index;
                string code = string.Format("{0}", grid[0, Row].Value);

                Catalog item = CatalogItem.GetByCode(code);
                if (item == null)
                {
                    Utilities.ShowValidation("Barang harus dipilih");
                    return;
                }

                Customer cust = CustomerItem.GetByCode(CustomerCode);
                if (item == null)
                {
                    Utilities.ShowValidation("Pelanggan harus dipilih");
                    return;
                }

                CustomerSellingPrice cspItem = CustomerSellingPriceItem.GetSellingPriceByCode(cust.Code, item.Code);
                if (cspItem == null)
                {
                    frmPrice fPrice = new frmPrice();
                    //fPrice.SellingPrice = cspItem;
                    if (fPrice.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        _Detail.Price = fPrice.Price;
                    }
                    else
                    {
                        Utilities.ShowValidation("Harga barang harus diisi");
                        return;
                    }
                }
                else
                {
                    frmPriceCustomerLookup fPrice = new frmPriceCustomerLookup();
                    fPrice.SellingPrice = cspItem;
                    if (fPrice.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        _Detail.Price = fPrice.Price;
                    }
                    else
                    {
                        Utilities.ShowValidation("Harga barang harus diisi");
                        return;
                    }
                }

                frmPurchaseQty frmQty = new frmPurchaseQty();
                frmQty.lblQty.Text = string.Format("Masukan Jumlah Untuk Produk Ini (Max - {0} {1}) :", Utilities.ToString(item.Stock), item.UnitName);
                frmQty.Stock = item.Stock;
                frmQty.StockValidation = true;
                if (frmQty.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    _Detail.Qty = frmQty.Quantity;
                    if (_Detail.Qty > item.Stock)
                    {
                        Utilities.ShowValidation("Stok barang tidak cukup");
                        return;
                    }
                }
                else
                {
                    return;
                }

                _Detail.Item = item;
                _Detail.TotalPrice = _Detail.Qty * _Detail.Price;
                if (item != null)
                {

                    _Detail.CatalogName = item.Name;
                    _Detail.Catalog = item.Code;
                    _Detail.Unit = item.Unit;
                }
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            }
        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void frmSaleDetail_Load(object sender, EventArgs e)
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
