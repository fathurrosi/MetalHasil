using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using System.IO;
using Microsoft.Reporting.WinForms;
using Newtonsoft.Json;
using MetalHasil.Logic;
using MetalHasil.Dta;
using MetalHasil.Dto;

namespace MetalHasil.v2.Transaction.Store
{
    public partial class frmPurchase : MasterPage, ITransButton
    {
        public bool IsView { get; set; }
        public frmPurchase()
        {
            InitializeComponent();
            txtUsername.ReadOnly = true;
            grid.AutoGenerateColumns = false;
            bool is_view = IsView;

            txtSupplierARAmount.TextAlign = HorizontalAlignment.Right;
            txtSupplierAPInstallment.TextAlign = HorizontalAlignment.Right;
            txtSupplierAP.TextAlign = HorizontalAlignment.Right;
            this.btnTambah.Image = global::MetalHasil.v2.Properties.Resources.add;
            this.btnEdit.Image = global::MetalHasil.v2.Properties.Resources.pencil;
            this.btnHapus.Image = global::MetalHasil.v2.Properties.Resources.delete;
            //this.KeyPreview = true; this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);

            txtMaxRp.KeyUp += new KeyEventHandler(tb_KeyUp);
            txtMaxQty.KeyUp += new KeyEventHandler(tb_KeyUp);
            txtMinQty.KeyUp += new KeyEventHandler(tb_KeyUp);
            txtMinRp.KeyUp += new KeyEventHandler(tb_KeyUp);

            txtMaxRp.KeyPress += new KeyPressEventHandler(tb_KeyPress);
            txtMaxQty.KeyPress += new KeyPressEventHandler(tb_KeyPress);
            txtMinQty.KeyPress += new KeyPressEventHandler(tb_KeyPress);
            txtMinRp.KeyPress += new KeyPressEventHandler(tb_KeyPress);

        }


        public string PurchaseNo { get; set; }

        private void frmPurchase_Load(object sender, EventArgs e)
        {

            List<Supplier> list = SupplierItem.GetAll();
            list.Insert(0, new Supplier());
            cboSupplier.DataSource = list.OrderBy(t => t.Name).ToList();
            cboSupplier.DisplayMember = "Name";
            cboSupplier.ValueMember = "Code";

            txtUsername.Text = Utilities.CurrentUser.Fullname;
            Purchase item = PurchaseItem.GetByCode(PurchaseNo);
            if (item != null)
            {
                txtTransDate.Value = item.PurchaseDate;
                cboSupplier.SelectedValue = item.Supplier;
                LoadDetail(item.Details);
            }

            if (IsView)
            {
                this.ctlTransButton1.CancelButtonText = "Close";
                this.ctlTransButton1.SaveButtonEnabled = false;
                cboSupplier.Enabled = false;
                txtTransDate.Enabled = false;
                toolStrip1.Enabled = false;
                chkMaxTambah.Enabled = false;
                chkMinPotong.Enabled = false;
            }

            cboSupplier.Focus();
        }

        void LoadDetail(List<PurchaseDetail> list)
        {


            decimal total = 0;
            if (list != null )
            {
                for (int i = 0; i < list.Count; i++)
                {
                    //decimal _PricePerUnit = Utilities.GetBuyPricePerClass(list[i].Item, txtClass.Text);
                    //decimal _Qty = list[i].Qty;
                    //if (list[i].IsMin)
                    //{
                    //    _PricePerUnit = _Qty <= list[i].MinQty ? _PricePerUnit - list[i].MinAmount : _PricePerUnit;
                    //}
                    //if (list[i].IsMax)
                    //{
                    //    _PricePerUnit = _Qty >= list[i].MaxQty ? _PricePerUnit + list[i].MaxAmount : _PricePerUnit;
                    //}
                    //decimal _TotalPrice = _Qty * _PricePerUnit;
                    //list[i].PricePerUnit = _PricePerUnit;
                    //list[i].TotalPrice = _TotalPrice;
                    total += list[i].TotalPrice;
                }
            }
            txtGrandTotal.Text = Utilities.FormatToMoney(total);
            grid.DataSource = null;
            grid.DataSource = list;
        }

        public bool IsValid()
        {
            try
            {
                List<PurchaseDetail> details = (List<PurchaseDetail>)grid.DataSource;
                if (details == null || details.Count == 0)
                {
                    Utilities.ShowValidation("Silahkan pilih produk yang akan di beli");
                    return false;
                }
                else if (Utilities.ToDecimal(txtGrandTotal.Text) <= 0)
                {
                    Utilities.ShowValidation("Tidak ada yang harus perlu dibayar!");
                    return false;
                }
                else if (cboSupplier.Text.Length == 0)
                {
                    Utilities.ShowValidation("Anda harus menentukan pemasok terlebih dahulu");
                    cboSupplier.Focus();
                    return false;
                }
                else if (txtTransDate.Value.Year <= 1900)
                {
                    Utilities.ShowValidation("Maaf, Tanggal tidak valid");
                    txtTransDate.Focus();
                    return false;
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                return false;
            }

            return true;
        }

        public void Cancel()
        {
            if (Modal) this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            else this.Close();
        }

        public void Add()
        {
            if (cboSupplier.SelectedIndex <= 0)
            {
                Utilities.ShowValidation("Anda harus menentukan pemasok terlebih dahulu");
                return;
            }
            List<PurchaseDetail> list = (List<PurchaseDetail>)grid.DataSource;
            frmPurchaseDetail fb = new frmPurchaseDetail();
            fb.SupplierClass = txtClass.Text;
            if (fb.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (list == null) list = new List<PurchaseDetail>();
                fb.Detail.MinQty = Utilities.ToDecimal(txtMinQty.Text);
                fb.Detail.MaxQty = Utilities.ToDecimal(txtMaxQty.Text);
                fb.Detail.MinAmount = Utilities.ToDecimal(txtMinRp.Text);
                fb.Detail.MaxAmount = Utilities.ToDecimal(txtMaxRp.Text);
                fb.Detail.IsMax = chkMaxTambah.Checked;
                fb.Detail.IsMin = chkMinPotong.Checked;
                list.Add(fb.Detail);
            }

            LoadDetail(list);
        }

        public void Edit()
        {
            if (grid.CurrentRow == null) return;
            int Row = grid.CurrentRow.Index;

            string uniqueID = string.Format("{0}", grid["colUniqueID", Row].Value);
            List<PurchaseDetail> list = (List<PurchaseDetail>)grid.DataSource;
            PurchaseDetail selected = list.Where(t => string.Format("{0}", t.UniqueID) == uniqueID).FirstOrDefault();
            frmPurchaseDetail fb = new frmPurchaseDetail();
            fb.Detail = selected;
            if (fb.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (list != null)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (string.Format("{0}", list[i].UniqueID) == uniqueID)
                        {
                            fb.Detail.MinQty = Utilities.ToDecimal(txtMinQty.Text);
                            fb.Detail.MaxQty = Utilities.ToDecimal(txtMaxQty.Text);
                            fb.Detail.MinAmount = Utilities.ToDecimal(txtMinRp.Text);
                            fb.Detail.MaxAmount = Utilities.ToDecimal(txtMaxRp.Text);
                            fb.Detail.IsMax = chkMaxTambah.Checked;
                            fb.Detail.IsMin = chkMinPotong.Checked;
                            list[i] = fb.Detail;
                        }
                    }
                }
            }
            LoadDetail(list);
        }

        public void Delete()
        {
            if (grid.CurrentRow == null) return;
            int Row = grid.CurrentRow.Index;
            DialogResult dialogResult = MessageBox.Show("Apakah anda yakin ingin menghapus data ini??", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == System.Windows.Forms.DialogResult.Yes)
            {
                string code = string.Format("{0}", grid["colUniqueID", Row].Value);
                List<PurchaseDetail> list = (List<PurchaseDetail>)grid.DataSource;
                if (list == null) list = new List<PurchaseDetail>();
                else
                {
                    PurchaseDetail selected = list.Where(t => string.Format("{0}", t.UniqueID) == code).FirstOrDefault();
                    if (selected != null)
                    {
                        list.Remove(selected);
                    }
                }

                LoadDetail(list);
            }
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

        void tb_KeyUp(object sender, KeyEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb != null)
            {
                tb.Text = Utilities.CorrectFormat(tb.Text);
                tb.SelectionStart = tb.Text.Length;
                tb.SelectionLength = 0;
            }

            ReCalculate();
        }

        public void Print()
        {
            throw new NotImplementedException();
        }

        private void btn_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            frmSupplierLookup fLookup = new frmSupplierLookup();
            //fLookup.TextToSearch = cboSupplier.Text;
            if (fLookup.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                cboSupplier.SelectedValue = fLookup.SelectedValue;
                //txtClass.Text = fLookup.SelectedValue;
                //string code = fLookup.SelectedValue;
                //LoadSupplierInfo(code);
            }
        }

        private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cbo = (ComboBox)sender;
            if (cbo != null)
            {
                if (cbo.SelectedValue != null && cbo.SelectedValue.GetType() == typeof(string))
                {
                    string code = cbo.SelectedValue.ToString();
                    LoadSupplierInfo(code);
                }
            }
        }

        void LoadSupplierInfo(string code)
        {

            Supplier supp = SupplierItem.GetByCode(code);
            txtClass.Text = (supp != null) ? supp.Class : "";

            SupplierAccountReceivable ar = SupplierAccountReceivableItem.GetBySupplierCode(code);
            txtSupplierARAmount.Text = ar == null ? "0" : Utilities.FormatToMoney(ar.Total);


            SupplierAccountPayable ap = SupplierAccountPayableItem.GetBySupplierCode(code);
            txtSupplierAP.Text = ap == null ? "0" : Utilities.FormatToMoney(ap.Amount);
            txtSupplierAPInstallment.Text = ap == null ? "0" : Utilities.FormatToMoney(ap.Installment);

            List<PurchaseDetail> list = (List<PurchaseDetail>)grid.DataSource;
            LoadDetail(list);
        }
        public void Search()
        {
            // do nothing
        }



        public void Save()
        {
            if (!IsValid()) return;

            List<PurchaseDetail> details = (List<PurchaseDetail>)grid.DataSource;

            string supplierCode = string.Format("{0}", cboSupplier.SelectedValue);
            decimal totalQty = 0;
            decimal totalPrice = 0;

            Purchase item = PurchaseItem.GetByCode(PurchaseNo);
            if (item == null)
            {
                item = new Purchase();
                item.SupplierName = cboSupplier.Text;
                item.CreatedBy = Utilities.Username;
                item.CreatedDate = DateTime.Now;
                item.PurchaseDate = txtTransDate.Value;
                item.Supplier = supplierCode;
                item.Terminal = Utilities.GetIpAddress();
            }
            else
            {
                item.SupplierName = cboSupplier.Text;
                item.PurchaseDate = txtTransDate.Value;
                item.Supplier = supplierCode;
                item.Terminal = Utilities.GetIpAddress();
            }

            //decimal _minQty = Utilities.ToDecimal(txtMinQty.Text);
            //decimal _maxQty = Utilities.ToDecimal(txtMaxQty.Text);
            //decimal _minAmount = Utilities.ToDecimal(txtMinRp.Text);
            //decimal _maxAmount = Utilities.ToDecimal(txtMaxRp.Text);

            //item.IsMax = chkMaxTambah.Checked;
            //item.IsMin = chkMinPotong.Checked;
            //if (item.IsMax)
            //{
            //    item.MaxQty = _maxQty;
            //    item.MaxAmount = _maxAmount;
            //}

            //if (item.IsMin)
            //{
            //    item.MinQty = _minQty;
            //    item.MinAmount = _minAmount;
            //}

            item.Details = details;
            foreach (PurchaseDetail detail in item.Details)
            {
                totalPrice += detail.TotalPrice;
                totalQty += detail.Qty;
            }
            item.TotalPrice = totalPrice;
            item.TotalQty = totalQty;

            List<string> unitList = details.Select(t => t.Unit).Distinct().ToList();
            item.Notes = string.Empty;
            foreach (string unit in unitList)
            {
                decimal? unitQuantity = details.Where(t => t.Unit == unit).Sum(t => t.Qty);
                if (unit == unitList.Last())
                    item.Notes += unitQuantity.HasValue ? string.Format("{0:N2}({1})", unitQuantity.Value, unit) : string.Empty;
                else
                    item.Notes += unitQuantity.HasValue ? string.Format("{0:N2}({1}),", unitQuantity.Value, unit) : string.Empty;
            }

            frmPurchasePayment fpp = new frmPurchasePayment();
            fpp.Item = item;
            fpp.HutangCicil = Utilities.ToDecimal(txtSupplierAPInstallment.Text);
            fpp.PiutangJalan = Utilities.ToDecimal(txtSupplierARAmount.Text);
            fpp.Hutang = Utilities.ToDecimal(txtSupplierAP.Text);
            fpp.GrandTotal = Utilities.ToDecimal(txtGrandTotal.Text);


            fpp.SupplierName = cboSupplier.Text;

            fpp.PurchaseNo = PurchaseNo;
            if (fpp.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                this.Close();
            }
        }

        private void cboSupplier_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cboSupplier_SelectedIndexChanged(sender, e);
            }
        }

        public override void _Bayar()
        {
            Save();
        }

        public override void _Add()
        {
            Add();
        }

        public override void _Edit()
        {
            Edit();
        }

        public override void _Delete()
        {
            Delete();
        }

        //private void FormKeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.Control && e.Shift && e.KeyCode == Keys.Enter) Save();
        //    else if (e.Control && e.KeyCode == Keys.Enter) Add();
        //    //else if (e.Alt && e.KeyCode == Keys.Enter) Edit();
        //    else if (e.Alt && e.KeyCode == Keys.Enter) Edit();
        //    else if (e.KeyCode == Keys.Delete) Delete();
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

        private void btnTambah_Click(object sender, EventArgs e)
        {
            Add();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Edit();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            Delete();
        }

        private void ReCalculate()
        {
            if (grid.DataSource != null)
            {
                List<PurchaseDetail> list = (List<PurchaseDetail>)grid.DataSource;
                if (list.Count > 0)
                {
                    LoadDetail(list);
                }
            }
        }


        private void chkMaxTambah_CheckedChanged(object sender, EventArgs e)
        {
            txtMaxQty.Enabled = chkMaxTambah.Checked;
            txtMaxRp.Enabled = chkMaxTambah.Checked;
            ReCalculate();
        }

        private void chkMinPotong_CheckedChanged(object sender, EventArgs e)
        {
            txtMinQty.Enabled = chkMinPotong.Checked;
            txtMinRp.Enabled = chkMinPotong.Checked;
            ReCalculate();
        }

        private void frmPurchase_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }


    }
}
