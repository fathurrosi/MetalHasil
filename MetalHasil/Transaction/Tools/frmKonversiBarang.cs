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

namespace MetalHasil.v2.Transaction.Tools
{
    public partial class frmKonversiBarang : MasterPage, ITransButton
    {
        public int ConvertionID { get; set; }
        public frmKonversiBarang()
        {
            InitializeComponent();


            this.txtStokTujuan.KeyUp += new KeyEventHandler(tb_KeyUp);
            this.txtStokTujuan.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
            this.txtMenjadi.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
            this.txtStokTujuan.Leave += new System.EventHandler(this.tb_Leave);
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
            //TextBox tb = (TextBox)sender;
            //if (tb != null)
            //{
            //    tb.Text = Utilities.CorrectFormat(tb.Text, "N2");
            //    tb.SelectionStart = tb.Text.Length;
            //    tb.SelectionLength = 0;
            //}

            Calculate();
        }



        void tb_Leave(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb != null)
            {
                tb.Text = Utilities.CorrectFormat(tb.Text, "N2");
            }
            Calculate();
        }



        void Calculate()
        {

            decimal _stock = Utilities.ToDecimal(txtStok.Text);
            decimal _stockTujuan = Utilities.ToDecimal(txtStokTujuan.Text);
            if (_stockTujuan <= 0)
            {
                txtStokTujuan.Text = "0";
                txtMenjadi.Text = "0";
                txtStokSisa.Text = Utilities.ToString(_stock, "N2");
                return;
            }
            if (_stock <= 0)
            {
                txtStokTujuan.Text = "0";
                txtMenjadi.Text = "0";
                txtStokSisa.Text = Utilities.ToString(_stock, "N2");
                return;
            }

            decimal _stockSisa = _stock - _stockTujuan;
            txtStokSisa.Text = Utilities.ToString(_stockSisa, "N2");
            txtMenjadi.Text = txtStokTujuan.Text;
        }

        public override void _Save()
        {
            if (IsValid()) Save();
            base._Save();
        }
        public bool IsValid()
        {
            if (string.Format("{0}", cboCatalog.SelectedValue).Length == 0)
            {
                Utilities.ShowValidation("Silahkan pilih barang yang akan di konversi");
                cboCatalog.Focus();
                return false;
            }

            if (string.Format("{0}", cboCatalogTujuan.SelectedValue).Length == 0)
            {
                Utilities.ShowValidation("Silahkan pilih barang tujuan");
                cboCatalogTujuan.Focus();
                return false;
            }

            decimal _stock = Utilities.ToDecimal(txtStok.Text);
            decimal _stockTujuan = Utilities.ToDecimal(txtStokTujuan.Text);
            if (_stockTujuan <= 0)
            {
                Utilities.ShowValidation("Stok pengurang tidak boleh nol");
                txtStokTujuan.Focus();
                return false;
            }
            if (_stock <= 0)
            {
                Utilities.ShowValidation("Barang tidak mempunyai stok");
                return false;
            }

            return true;
        }

        public void Save()
        {
            bool isitOk = false;
            try
            {
                string username = Utilities.Username;
                string stock_remark = txtDescTujuan.Text;
                decimal _stockSisa = Utilities.ToDecimal(txtStokSisa.Text);
                decimal _stockPengurang = Utilities.ToDecimal(txtStokTujuan.Text);
                decimal _stockTujuan = Utilities.ToDecimal(txtMenjadi.Text);
                Catalog p1 = CatalogItem.GetByCode(string.Format("{0}", cboCatalog.SelectedValue));
                Catalog p2 = CatalogItem.GetByCode(string.Format("{0}", cboCatalogTujuan.SelectedValue));

                CatalogConvertion item = CatalogConvertionItem.GetByID(ConvertionID);
                if (item != null)
                {
                    Catalog _p1 = CatalogItem.GetByCode(item.catalog_from);
                    Catalog _p2 = CatalogItem.GetByCode(item.catalog_to);

                    int result = CatalogConvertionItem.Delete(item.id);
                    if (result > 0)
                    {
                        CatalogItem.UpdateStock(_p1.Code, _p1.Stock + item.dec_stock);

                        //tambah stik baru
                        CatalogItem.UpdateStock(_p2.Code, _p2.Stock - item.inc_stock);

                    }

                    result = CatalogConvertionItem.Insert(username
                     , p1.Code, p2.Code
                     , p1.Stock, _stockSisa
                     , p2.Stock, p2.Stock + _stockTujuan
                     , stock_remark
                     , _stockPengurang, _stockTujuan);
                    if (result > 0)
                    {
                        // kurangi stok asli
                        CatalogItem.UpdateStock(p1.Code, _stockSisa, stock_remark);

                        //tambah stik baru
                        CatalogItem.UpdateStock(p2.Code, p2.Stock + _stockTujuan, stock_remark);
                        isitOk = true;

                    }
                    else
                    {
                        isitOk = false;
                        Utilities.ShowInformation("Ups, Konversi gagal dilakukan");
                    }
                }
                else
                {

                    int result = CatalogConvertionItem.Insert(username
                        , p1.Code, p2.Code
                        , p1.Stock, _stockSisa
                        , p2.Stock, p2.Stock + _stockTujuan
                        , stock_remark
                        , _stockPengurang, _stockTujuan);
                    if (result > 0)
                    {
                        // kurangi stok asli
                        CatalogItem.UpdateStock(p1.Code, _stockSisa, stock_remark);

                        //tambah stik baru
                        CatalogItem.UpdateStock(p2.Code, p2.Stock + _stockTujuan, stock_remark);
                        isitOk = true;

                    }
                    else
                    {
                        isitOk = false;
                        Utilities.ShowInformation("Ups, Konversi gagal dilakukan");
                    }
                }
            }
            catch (Exception ex)
            {
                isitOk = false;
                Log.Error(ex.ToString());
            }

            if (isitOk) this.DialogResult = System.Windows.Forms.DialogResult.Yes;
        }


        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void frmKonversiBarang_Load(object sender, EventArgs e)
        {
            List<Catalog> catalogList = CatalogItem.GetAll();
            catalogList.Insert(0, new Catalog());
            cboCatalog.DataSource = catalogList.OrderBy(t => t.Name).ToList();
            cboCatalog.DisplayMember = "Name";
            cboCatalog.ValueMember = "Code";

            List<Unit> uList = UnitItem.GetAll();
            cboUnit.DisplayMember = "Name";
            cboUnit.ValueMember = "Code";
            cboUnit.DataSource = uList;

            cboUnitTujuan.DisplayMember = "Name";
            cboUnitTujuan.ValueMember = "Code";
            cboUnitTujuan.DataSource = new List<Unit>(uList);


            CatalogConvertion item = CatalogConvertionItem.GetByID(ConvertionID);
            if (item != null)
            {
                cboCatalog.SelectedValue = item.catalog_from;
                cboCatalogTujuan.SelectedValue = item.catalog_to;

                txtDescTujuan.Text = item.stock_remark;
                txtStokSisa.Text = Utilities.ToString(item.catalog_from_stock_after, "n2");
                txtStok.Text = Utilities.ToString(item.catalog_from_stock_before, "n2");

                txtStokTujuan.Text = Utilities.ToString(item.dec_stock, "n2");
                txtMenjadi.Text = Utilities.ToString(item.inc_stock, "n2");

                txtDescTujuan.Enabled = false;
                txtStokSisa.Enabled = false;
                txtStok.Enabled = false;

                txtStokTujuan.Enabled = false;
                txtMenjadi.Enabled = false;

                cboCatalog.Enabled = false;
                cboCatalogTujuan.Enabled = false;
                ctlTransButton1.SaveButtonVisible = false;
                ctlTransButton1.CancelButtonText = "Close";
            }
        }

        private void cboCatalog_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cbo = (ComboBox)sender;

            if (cbo != null && string.Format("{0}", cbo.SelectedValue).Length > 0)
            {
                List<Catalog> catalogList = CatalogItem.GetAll();
                catalogList.Insert(0, new Catalog());
                cboCatalogTujuan.DataSource = catalogList.Where(t => t.Code != string.Format("{0}", cbo.SelectedValue)).OrderBy(t => t.Name).ToList();
                cboCatalogTujuan.DisplayMember = "Name";
                cboCatalogTujuan.ValueMember = "Code";

                Catalog item = catalogList.Where(t => t.Code == string.Format("{0}", cbo.SelectedValue)).OrderBy(t => t.Name).FirstOrDefault();
                if (item != null)
                {
                    txtDesc.Text = item.stock_remark;
                    txtStok.Text = Utilities.ToString(item.Stock, "N2");
                    txtStok.TextAlign = HorizontalAlignment.Right;

                    txtStokSisa.Text = Utilities.ToString(item.Stock, "N2");
                    txtStokSisa.TextAlign = HorizontalAlignment.Right;

                    cboUnit.SelectedValue = item.Unit;

                }
            }
        }

        private void cboCatalogTujuan_SelectedIndexChanged(object sender, EventArgs e)
        {
            Catalog p1 = CatalogItem.GetByCode(string.Format("{0}", cboCatalog.SelectedValue));
            Catalog p2 = CatalogItem.GetByCode(string.Format("{0}", cboCatalogTujuan.SelectedValue));

            if (p2 != null) cboUnitTujuan.SelectedValue = p2.Unit;

            if (p1 == null || p2 == null)
            {
                txtMenjadi.BackColor = System.Drawing.SystemColors.Info;
                txtMenjadi.ReadOnly = true;
            }
            else if (p2 != null && p1 != null && p1.Unit == p2.Unit)
            {
                txtMenjadi.BackColor = System.Drawing.SystemColors.Info;
                txtMenjadi.ReadOnly = true;
            }
            else
            {
                txtMenjadi.Text = "0";
                txtMenjadi.BackColor = System.Drawing.SystemColors.Window;
                txtMenjadi.ReadOnly = false;
            }

        }

    }
}
