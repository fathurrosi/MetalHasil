
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using MetalHasil.Logic;
using MetalHasil.Dto;
using MetalHasil.Dta;

namespace MetalHasil.v2.Master.Store
{
    public partial class frmCatalog : MasterPage, ITransButton
    {
        public frmCatalog()
        {
            InitializeComponent();


        }
        public string Code { get; set; }
        public string CategoryCode { get; set; }
        private byte[] _ProductImage;

        public bool IsValid()
        {
            string catCode = string.Format("{0}", cboCategory.SelectedValue);
            if (catCode.Length == 0)
            {
                Utilities.ShowValidation("Kategori tidak boleh kosong");
                txtName.Focus();
                return false;
            }

            string catalogName = txtName.Text;
            Catalog catalogItem = CatalogItem.GetCatalogByNameCategory(catalogName, catCode);

            if (catalogName.Length == 0)
            {
                Utilities.ShowValidation("Nama barang tidak boleh kosong");
                txtName.Focus();
                return false;
            }
            else if (catalogItem != null && string.IsNullOrEmpty(Code))
            {
                Utilities.ShowValidation("Nama barang sudah ada");
                txtName.Focus();
                return false;

            }
            else if (cboUnit.Text.Length == 0)
            {
                Utilities.ShowValidation("Satuan tidak boleh kosong");
                cboUnit.Focus();
                return false;
            }

            return true;
        }

        public override void _Save()
        {
            if (IsValid()) Save();
            base._Save();
        }
        public void Save()
        {
            decimal stock = 0;
            decimal bp_1 = 0;
            decimal bp_2 = 0;
            decimal bp_3 = 0;
            decimal bp_4 = 0;
            decimal bp_5 = 0;
            decimal sp_1 = 0;
            decimal sp_2 = 0;
            decimal sp_3 = 0;
            decimal sp_4 = 0;
            decimal sp_5 = 0;
            bp_1 = Utilities.ToDecimal(txtbp1.Text);
            bp_2 = Utilities.ToDecimal(txtbp2.Text);
            bp_3 = Utilities.ToDecimal(txtbp3.Text);
            bp_4 = Utilities.ToDecimal(txtbp4.Text);
            bp_5 = Utilities.ToDecimal(txtbp5.Text);

            sp_1 = Utilities.ToDecimal(txtsp1.Text);
            sp_2 = Utilities.ToDecimal(txtsp2.Text);
            sp_3 = Utilities.ToDecimal(txtsp3.Text);
            sp_4 = Utilities.ToDecimal(txtsp4.Text);
            sp_5 = Utilities.ToDecimal(txtsp5.Text);

            int qty_1 = (int)txtQty1.Value;
            int qty_2 = (int)txtQty2.Value;
            int qty_3 = (int)txtQty3.Value;
            int qty_4 = (int)txtQty4.Value;
            int qty_5 = (int)txtQty5.Value;
            stock = Utilities.ToDecimal(txtStok.Text);


            Catalog result = null;
            //string type = cboType.Text.Length == 0 ? "Item" : cboType.Text;
            string type = "Item";
            if (!string.IsNullOrEmpty(Code))
            {
                result = CatalogItem.Update(Code,
                    txtName.Text,
                    string.Format("{0}", cboUnit.SelectedValue),
                    txtDesc.Text,
                    _ProductImage,
                    Utilities.Username,
                    type,
                    string.Format("{0}", cboCategory.SelectedValue),
                    bp_1,
                    bp_2,
                    bp_3,
                    bp_4,
                    bp_5,
                    sp_1,
                    sp_2,
                    sp_3,
                    sp_4,
                    sp_5,

                    qty_1,
                    qty_2,
                    qty_3,
                    qty_4,
                    qty_5,
                    stock);
            }
            else
            {
                result = CatalogItem.Insert(txtName.Text,
                    string.Format("{0}", cboUnit.SelectedValue),
                    txtDesc.Text,
                    _ProductImage,
                    Utilities.Username,
                    type,
                    string.Format("{0}", cboCategory.SelectedValue),
                    bp_1,
                    bp_2,
                    bp_3,
                    bp_4,
                    bp_5,
                    sp_1,
                    sp_2,
                    sp_3,
                    sp_4,
                    sp_5,
                    qty_1,
                    qty_2,
                    qty_3,
                    qty_4,
                    qty_5,
                    stock);
            }
            if (result != null)
            {
                if (!string.IsNullOrEmpty(Code))
                    Log.Update(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(result)));
                else Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(new Catalog() { Code = Code, Name = txtName.Text, Unit = cboUnit.Text })));
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }

        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void frmCatalog_Load(object sender, EventArgs e)
        {
            List<Unit> uList = UnitItem.GetAll();
            List<Category> cList = CategoryItem.GetAll();
            cboUnit.DisplayMember = "Name";
            cboUnit.ValueMember = "Code";
            cboUnit.DataSource = uList;

            cboUnit1.DisplayMember = "Name";
            cboUnit1.ValueMember = "Code";
            cboUnit1.DataSource = uList;

            cboUnit2.DisplayMember = "Name";
            cboUnit2.ValueMember = "Code";
            cboUnit2.DataSource = uList;

            cboUnit3.DisplayMember = "Name";
            cboUnit3.ValueMember = "Code";
            cboUnit3.DataSource = uList;

            cboUnit4.DisplayMember = "Name";
            cboUnit4.ValueMember = "Code";
            cboUnit4.DataSource = uList;

            cboUnit5.DisplayMember = "Name";
            cboUnit5.ValueMember = "Code";
            cboUnit5.DataSource = uList;

            cboCategory.DisplayMember = "Name";
            cboCategory.ValueMember = "Code";
            cboCategory.DataSource = cList;
            Category catSelected = null;

            if (!string.IsNullOrEmpty(CategoryCode))
            {
                catSelected = cList.FirstOrDefault(t => t.Code == CategoryCode);
                cboCategory.SelectedValue = CategoryCode;
                cboCategory.Enabled = false;
            }

            Catalog prd = CatalogItem.GetByCode(Code);
            if (prd != null)
            {
                txtDesc.Text = prd.Description;
                txtName.Text = prd.Name;

                cboUnit.SelectedValue = prd.Unit;
                cboUnit1.SelectedValue = prd.Unit;
                cboUnit2.SelectedValue = prd.Unit;
                cboUnit3.SelectedValue = prd.Unit;
                cboUnit4.SelectedValue = prd.Unit;
                cboUnit5.SelectedValue = prd.Unit;

                //cboType.Text = prd.CatalogType;
                cboCategory.SelectedValue = prd.Category;

                txtbp1.Text = Utilities.ToString(prd.bp_1);
                txtbp2.Text = Utilities.ToString(prd.bp_2);
                txtbp3.Text = Utilities.ToString(prd.bp_3);
                txtbp4.Text = Utilities.ToString(prd.bp_4);
                txtbp5.Text = Utilities.ToString(prd.bp_5);

                txtsp1.Text = Utilities.ToString(prd.sp_1);
                txtsp2.Text = Utilities.ToString(prd.sp_2);
                txtsp3.Text = Utilities.ToString(prd.sp_3);
                txtsp4.Text = Utilities.ToString(prd.sp_4);
                txtsp5.Text = Utilities.ToString(prd.sp_5);

                txtQty1.Text = Utilities.ToString(prd.qty_1);
                txtQty2.Text = Utilities.ToString(prd.qty_2);
                txtQty3.Text = Utilities.ToString(prd.qty_3);
                txtQty4.Text = Utilities.ToString(prd.qty_4);
                txtQty5.Text = Utilities.ToString(prd.qty_5);


                txtStok.Text = Utilities.ToString(prd.Stock);
                //if (prd.Photo != null)
                //{
                //    _ProductImage = prd.Photo;
                //    //ProductImage.Image = Utilities.Resize(prd.Photo, new Size(ProductImage.Width, ProductImage.Height));
                //}
            }
            else if (catSelected != null)
            {
                cboUnit.SelectedValue = catSelected.Unit;
            }

        }


        private void ProductImage_DoubleClick(object sender, EventArgs e)
        {
            fileDialog.DefaultExt = ".jpeg";
            fileDialog.InitialDirectory = "c:\\";
            fileDialog.Filter = "Image files (*.jpg, *.jpeg, *.jpe, *.jfif, *.png) | *.jpg; *.jpeg; *.jpe; *.jfif; *.png";
            fileDialog.FilterIndex = 2;
            fileDialog.RestoreDirectory = true;

            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Stream stream = fileDialog.OpenFile();
                    if (stream != null)
                    {
                        _ProductImage = Utilities.StreamToBytes(stream);
                        //ProductImage.Image = Utilities.Resize(stream, ProductImage.Width, ProductImage.Height);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: Could not read file from disk. Original error: " + ex.Message);
                    //Log log = Log.CreateInstance();
                    Log.Error(ex.ToString());
                }
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            decimal temp = txtUpAndDown.Value;
            decimal bp_1 = 0;
            decimal bp_2 = 0;
            decimal bp_3 = 0;
            decimal bp_4 = 0;
            decimal bp_5 = 0;


            decimal.TryParse(txtbp1.Text, out bp_1);
            decimal.TryParse(txtbp2.Text, out bp_2);
            decimal.TryParse(txtbp3.Text, out bp_3);
            decimal.TryParse(txtbp4.Text, out bp_4);
            decimal.TryParse(txtbp5.Text, out bp_5);

            bp_1 = temp + bp_1;
            bp_2 = temp + bp_2;
            bp_3 = temp + bp_3;
            bp_4 = temp + bp_4;
            bp_5 = temp + bp_5;

            txtbp1.Text = Utilities.ToString(bp_1);
            txtbp2.Text = Utilities.ToString(bp_2);
            txtbp3.Text = Utilities.ToString(bp_3);
            txtbp4.Text = Utilities.ToString(bp_4);
            txtbp5.Text = Utilities.ToString(bp_5);

        }

        private void gbPrice_Enter(object sender, EventArgs e)
        {

        }

        private void btnApplySP_Click(object sender, EventArgs e)
        {
            decimal temp = txtUpAndDownSP.Value;
            decimal sp_1 = 0;
            decimal sp_2 = 0;
            decimal sp_3 = 0;
            decimal sp_4 = 0;
            decimal sp_5 = 0;


            decimal.TryParse(txtsp1.Text, out sp_1);
            decimal.TryParse(txtsp2.Text, out sp_2);
            decimal.TryParse(txtsp3.Text, out sp_3);
            decimal.TryParse(txtsp4.Text, out sp_4);
            decimal.TryParse(txtsp5.Text, out sp_5);

            sp_1 = temp + sp_1;
            sp_2 = temp + sp_2;
            sp_3 = temp + sp_3;
            sp_4 = temp + sp_4;
            sp_5 = temp + sp_5;

            txtsp1.Text = Utilities.ToString(sp_1);
            txtsp2.Text = Utilities.ToString(sp_2);
            txtsp3.Text = Utilities.ToString(sp_3);
            txtsp4.Text = Utilities.ToString(sp_4);
            txtsp5.Text = Utilities.ToString(sp_5);
        }

    }
}
