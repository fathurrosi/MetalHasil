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
    public partial class frmSale : MasterPage, IMasterHeader, ITransButton
    {
        public override void _Bayar()
        {
            if (IsValid())
                Save();
            base._Bayar();
        }

        public override void _Add()
        {
            Add();
            base._Add();
        }
        public override void _Edit()
        {
            Edit();
            base._Edit();
        }

        public override void _Delete()
        {
            Delete();
            base._Delete();
        }
        //private void FormKeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.Control && e.Shift && e.KeyCode == Keys.Enter) Save();
        //    else if (e.Control && e.KeyCode == Keys.Enter) Add();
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



        public frmSale()
        {
            InitializeComponent();

            this.btnTambah.Image = global::MetalHasil.v2.Properties.Resources.add;
            this.btnEdit.Image = global::MetalHasil.v2.Properties.Resources.pencil;
            this.btnHapus.Image = global::MetalHasil.v2.Properties.Resources.delete;
            //this.KeyPreview = true; this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);

            txtUsername.ReadOnly = true;
            grid.AutoGenerateColumns = false;

            txtCustomerARAmount.TextAlign = HorizontalAlignment.Right;
            txtCustomerARInstallment.TextAlign = HorizontalAlignment.Right;
            txtCustomerAPAmount.TextAlign = HorizontalAlignment.Right;

        }

        public string SaleNo { get; set; }


        private void frmSale_Load(object sender, EventArgs e)
        {

            List<Customer> list = CustomerItem.GetAll();
            list.Insert(0, new Customer());
            cboCustomer.DataSource = list.OrderBy(t => t.Name).ToList();
            cboCustomer.DisplayMember = "Name";
            cboCustomer.ValueMember = "Code";

            txtUsername.Text = Utilities.CurrentUser.Fullname;
            Sale item = SaleItem.GetByCode(SaleNo);
            if (item != null)
            {
                txtTransDate.Value = item.SaleDate;
                cboCustomer.SelectedValue = item.Customer;
                LoadDetail(item.Details);
            }

            if (IsView)
            {
                btnSearch.Enabled = false;
                //this.pnlheader.Enabled = false;
                //this.ctlHeader1.Enabled = false;
                this.ctlTransButton1.SaveButtonEnabled = false;
                this.ctlTransButton1.CancelButtonText = "Close";

            }
        }

        void LoadDetail(List<SaleDetail> list)
        {
            decimal total = 0;
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    list[i].Price = list[i].Price;
                    list[i].TotalPrice = Convert.ToDecimal(list[i].Qty) * (list[i].Price);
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
                List<SaleDetail> details = (List<SaleDetail>)grid.DataSource;
                if (Utilities.ToDecimal(txtGrandTotal.Text) <= 0)
                {
                    Utilities.ShowValidation("Tidak ada yang harus perlu dibayar!");
                    return false;
                }
                else if (cboCustomer.Text.Length == 0)
                {
                    Utilities.ShowValidation("Maaf, Customer harus diisi");
                    cboCustomer.Focus();
                    return false;
                }
                else if (txtTransDate.Value.Year <= 1900)
                {
                    Utilities.ShowValidation("Maaf, Tanggal tidak valid");
                    txtTransDate.Focus();
                    return false;
                }
                else if (details == null || details.Count == 0)
                {
                    Utilities.ShowValidation("Maaf, silahkan input catalog yang akan diisikan ke dalam stock");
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
            if (cboCustomer.SelectedIndex <= 0)
            {
                Utilities.ShowValidation("Anda harus menentukan pemasok terlebih dahulu");
                return;
            }
            List<SaleDetail> list = (List<SaleDetail>)grid.DataSource;
            frmSaleDetail fb = new frmSaleDetail();
            fb.CustomerAddress = txtAddress.Text;
            fb.CustomerCode = string.Format("{0}", cboCustomer.SelectedValue);
            if (fb.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (list == null) list = new List<SaleDetail>();
                list.Add(fb.Detail);
            }

            LoadDetail(list);
        }

        public void Edit()
        {
            if (grid.CurrentRow == null) return;
            int Row = grid.CurrentRow.Index;

            string uniqueID = string.Format("{0}", grid["colUniqueID", Row].Value);
            List<SaleDetail> list = (List<SaleDetail>)grid.DataSource;
            SaleDetail selected = list.Where(t => string.Format("{0}", t.UniqueID) == uniqueID).FirstOrDefault();
            frmSaleDetail fb = new frmSaleDetail();
            fb.Detail = selected;
            if (fb.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (list != null)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (string.Format("{0}", list[i].UniqueID) == uniqueID)
                        {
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
                List<SaleDetail> list = (List<SaleDetail>)grid.DataSource;
                if (list == null) list = new List<SaleDetail>();
                else
                {
                    SaleDetail selected = list.Where(t => string.Format("{0}", t.UniqueID) == code).FirstOrDefault();
                    if (selected != null)
                    {
                        list.Remove(selected);
                    }
                }

                LoadDetail(list);
            }
        }

        //void tb_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (!Utilities.IsValidNumberWithComma(sender, e.KeyChar))
        //    {
        //        e.Handled = true;
        //    }
        //}

        //void tb_Enter(object sender, EventArgs e)
        //{
        //    TextBox tb = (TextBox)sender;
        //    if (tb != null)
        //    {
        //        tb.Text = Utilities.RawNumberFormat(tb.Text);
        //    }
        //}
        //void tb_Leave(object sender, EventArgs e)
        //{
        //    TextBox tb = (TextBox)sender;
        //    if (tb != null)
        //    {
        //        tb.Text = Utilities.CorrectFormat(tb.Text);
        //    }
        //}

        public void Print()
        {
            throw new NotImplementedException();
        }

        private void btn_Click(object sender, EventArgs e)
        {
            ToolStripButton btn = (ToolStripButton)sender;
            if (btn.Text.ToLower() == "edit") Edit();
            else if (btn.Text.ToLower() == "add") Add();
            else if (btn.Text.ToLower() == "delete") Delete();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            frmCustomerLookup fLookup = new frmCustomerLookup();
            fLookup.TextToSearch = cboCustomer.Text;
            if (fLookup.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                cboCustomer.SelectedValue = fLookup.SelectedValue;
                txtAddress.Text = fLookup.Address;
            }
        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cbo = (ComboBox)sender;
            if (cbo != null)
            {
                if (cbo.SelectedValue != null && cbo.SelectedValue.GetType() == typeof(string))
                {
                    string code = string.Format("{0}", cbo.SelectedValue);
                    LoadCustomer(code);
                }
            }
        }
        void LoadCustomer(string code)
        {
            Customer cust = CustomerItem.GetByCode(code);
            if (cust != null)
            {
                txtAddress.Text = cust.Address;

                CustomerAccountReceivable ar = CustomerAccountReceivableItem.GetByCustomerCode(code);
                txtCustomerARInstallment.Text = ar == null ? "0" : Utilities.FormatToMoney(ar.Installment);
                txtCustomerARAmount.Text = ar == null ? "0" : Utilities.FormatToMoney(ar.Amount);

                CustomerAccountPayable ap = CustomerAccountPayableItem.GetByCustomerCode(code);
                txtCustomerAPAmount.Text = ap == null ? "0" : Utilities.FormatToMoney(ap.Total);


                List<SaleDetail> list = (List<SaleDetail>)grid.DataSource;
                LoadDetail(list);
            }
        }
        public void Search()
        {
            // do nothing
        }



        public void Save()
        {
            List<SaleDetail> details = (List<SaleDetail>)grid.DataSource;

            string CustomerCode = string.Format("{0}", cboCustomer.SelectedValue);
            decimal totalQty = 0;
            decimal totalPrice = 0;

            Sale item = SaleItem.GetByCode(SaleNo);
            if (item == null)
            {
                item = new Sale();
                item.CreatedBy = Utilities.Username;
                //item.SaleDate = DateTime.Now;
                item.SaleDate = txtTransDate.Value;
                int index = SaleItem.GetTotalSale(item.SaleDate);
                SaleNo = string.Format("{0}-{1}", item.SaleDate.ToString(Utilities.FORMAT_DateTime_Flat), index);
                item.SaleNo = SaleNo;
                item.Customer = CustomerCode;
                item.Terminal = Utilities.GetIpAddress();
            }
            else
            {
                item.SaleDate = txtTransDate.Value;
                item.Customer = CustomerCode;
                item.Terminal = Utilities.GetIpAddress();
            }
            item.Details = details;
            foreach (SaleDetail detail in item.Details)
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

            frmSalePayment fpp = new frmSalePayment();
            fpp.Hutang = Utilities.ToDecimal(txtCustomerAPAmount.Text);
            fpp.PiutangJalan = Utilities.ToDecimal(txtCustomerARAmount.Text);
            fpp.PiutangCicil = Utilities.ToDecimal(txtCustomerARInstallment.Text);
            fpp.GrandTotal = Utilities.ToDecimal(txtGrandTotal.Text);
            fpp.CustomerName = cboCustomer.Text;
            item.CustomerName = cboCustomer.Text;
            fpp.Item = item;
            fpp.SaleNo = SaleNo;
            if (fpp.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                this.Close();
            }
        }

        public bool IsView { get; set; }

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

        private void frmSale_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }

    }
}
