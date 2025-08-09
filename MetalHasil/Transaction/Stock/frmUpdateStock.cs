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

namespace MetalHasil.v2.Transaction.Stock
{
    public partial class frmUpdateStock : MasterPage, ITransButton
    {
        public frmUpdateStock()
        {
            InitializeComponent();
        }
        public string Code { get; set; }

        public bool IsValid()
        {
            if (string.Format("{0}", cboCatalog.SelectedValue).Length == 0)
            {
                Utilities.ShowValidation("Nama barang tidak boleh kosong");
                cboCatalog.Focus();
                return false;
            }

            return true;
        }

        public override void _Save()
        {
            if (IsValid()) Save();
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

            stock = Utilities.ToDecimal(txtStok.Text);


            Catalog result = null;
            if (!string.IsNullOrEmpty(Code))
            {
                result = CatalogItem.UpdateStokHarga(Code, txtDesc.Text, Utilities.Username,
                    bp_1,
                    bp_2,
                    bp_3,
                    bp_4,
                    bp_5, sp_1, sp_2, sp_3, sp_4, sp_5,
                    stock);
            }

            if (result != null)
            {
                Log.Update(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(result)));
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }

        }

        public void Cancel()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        void LoadCatalog(string code)
        {
            Catalog prd = CatalogItem.GetByCode(code);
            if (prd != null)
            {

                cboCatalog.SelectedValue = prd.Code;
                cboCatalog.Enabled = false;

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

                txtDesc.Text = prd.stock_remark;
                txtStok.Text = Utilities.ToString(prd.Stock);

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

        private void frmUpdateStock_Load(object sender, EventArgs e)
        {
            List<Catalog> catalogList = CatalogItem.GetAll();
            catalogList.Insert(0, new Catalog());
            cboCatalog.DataSource = catalogList.OrderBy(t => t.Name).ToList();
            cboCatalog.DisplayMember = "Name";
            cboCatalog.ValueMember = "Code";

            LoadCatalog(Code);
        }

        private void cboCatalog_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cbo = (ComboBox)sender;
            if (cbo != null)
            {
                LoadCatalog(string.Format("{0}", cbo.SelectedValue));
            }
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
