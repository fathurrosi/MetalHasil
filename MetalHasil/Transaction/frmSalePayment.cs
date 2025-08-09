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
using MetalHasil.v2.Report;
using System.IO;
using Microsoft.Reporting.WinForms;

namespace MetalHasil.v2.Transaction
{
    public partial class frmSalePayment : MasterPage, ITransButton
    {
        public frmSalePayment()
        {
            InitializeComponent();
        }

        public Dto.Sale Item { get; set; }

        public string SaleNo { get; set; }

        public decimal GrandTotal { get; set; }
        public decimal Hutang { get; set; }
        public decimal PiutangJalan { get; set; }
        public decimal PiutangCicil { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal TotalReturn { get; set; }
        public string CustomerName { get; set; }
        public bool StrukBesar { get; set; }

        private void frmSalePayment_Load(object sender, EventArgs e)
        {

            StrukBesar = false;
            terminal term = terminalItem.GetByPK(Utilities.BaseID, Utilities.DiskID);
            if (term != null)
            {
                settings setting = settingsItem.GetByTerminal(term.base_id, term.disk_id);
                if (setting != null && setting.ukuran_struk == (int)UkuranStuk.Besar)
                {
                    StrukBesar = true;
                }
            }


            cboPaymentType.SelectedIndexChanged += new EventHandler(SelectedIndexChanged);

            if (!StrukBesar)
            {
                cboPaymentType.DataSource = VariableItem.GetValiable("PaymentType");
                cboPaymentType.DisplayMember = "Display";
                cboPaymentType.ValueMember = "Value";

                cboPaymentType.SelectedIndex = -1;
                cboPaymentType.SelectedIndex = 0;
            }
            else
            {
                cboPaymentType.DataSource = VariableItem.GetValiable("PaymentType").Where(t => t.Value == "cash_fu").ToList();
                cboPaymentType.DisplayMember = "Display";
                cboPaymentType.ValueMember = "Value";

                cboPaymentType.SelectedIndex = -1;
                cboPaymentType.SelectedIndex = 0;
            }


            this.txtTotalBayar.KeyUp += new KeyEventHandler(tb_KeyUp);
            this.txtTotalBayar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
            this.txtTotalBayar.Leave += new System.EventHandler(this.tb_Leave);

            txtGrandTotal.BackColor = System.Drawing.SystemColors.MenuHighlight;
            txtGrandTotal.ForeColor = System.Drawing.SystemColors.Window;
            txtTotalYangHarusdibayar.BackColor = System.Drawing.SystemColors.MenuHighlight;
            txtTotalYangHarusdibayar.ForeColor = System.Drawing.SystemColors.Window;

            gbCustomer.Text = string.Format("Hutang-Piutang Terpakai Pelanggan : {0} ", CustomerName);
            gpSisa.Text = string.Format("Sisa Hutang-Piutang Pelanggan : {0} ", CustomerName);

            //this.KeyPreview = true; this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
        }

        private void SelectedIndexChanged(object sender, EventArgs e)
        {

            ComboBox cbo = sender as ComboBox;
            string selectedValue = cbo == null ? "" : string.Format("{0}", cbo.SelectedValue);
            Calculate(selectedValue, true);
        }

        public override void _OK()
        {
            if (IsValid())
                Save();
            base._OK();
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


        void LoadCheckBoxes()
        {
            txtCustomerAPAmount.ReadOnly = !chkHutang.Checked;
            txtCustomerARAmount.ReadOnly = !chkPiutangJalan.Checked;
            txtCustomerARInstallment.ReadOnly = !chkPiutangCicil.Checked;

            txtCustomerAPAmount.BackColor = chkHutang.Checked ? System.Drawing.SystemColors.Window : System.Drawing.SystemColors.MenuHighlight;
            txtCustomerARAmount.BackColor = chkPiutangJalan.Checked ? System.Drawing.SystemColors.Window : System.Drawing.SystemColors.MenuHighlight;
            txtCustomerARInstallment.BackColor = chkPiutangCicil.Checked ? System.Drawing.SystemColors.Window : System.Drawing.SystemColors.MenuHighlight;

            txtCustomerAPAmount.ForeColor = chkHutang.Checked ? System.Drawing.SystemColors.WindowText : System.Drawing.SystemColors.Window;
            txtCustomerARAmount.ForeColor = chkPiutangJalan.Checked ? System.Drawing.SystemColors.WindowText : System.Drawing.SystemColors.Window;
            txtCustomerARInstallment.ForeColor = chkPiutangCicil.Checked ? System.Drawing.SystemColors.WindowText : System.Drawing.SystemColors.Window;
        }

        public bool IsValid()
        {
            decimal jumlahYangHarusDibayar = Utilities.ToDecimal(txtTotalYangHarusdibayar.Text);
            TotalReturn = 0;// Utilities.ToDecimal(txtSisa.Text);
            TotalPayment = Utilities.ToDecimal(txtTotalBayar.Text);
            if (cboPaymentType.SelectedValue == null)
            {
                Utilities.ShowValidation("Tentukan tipe pembayarannya.!");
                return false;
            }
            return true;
        }

        void UpdateCustomerAR(Sale item, decimal piutangTerpakai, decimal piutangCicilTerpakai)
        {
            decimal __amount = piutangTerpakai;
            decimal __installment = piutangCicilTerpakai;

            string trans_desc = "";
            if (__amount > 0 && __installment > 0)
                trans_desc = string.Format("Pembayaran HJ + HC kepada {0}", item.CustomerName);
            else if (__amount == 0 && __installment > 0)
                trans_desc = string.Format("Pembayaran HC kepada {0}", item.CustomerName);
            else if (__amount > 0 && __installment == 0)
                trans_desc = string.Format("Pembayaran HJ kepada {0}", item.CustomerName);

            if (!string.IsNullOrEmpty(trans_desc))
            {
                s_account_recievable s_ar = new s_account_recievable();
                s_ar.amount = __amount;
                s_ar.installment = __installment;
                s_ar.created = item.SaleDate;
                s_ar.created_by = Utilities.Username;
                s_ar.customer = item.Customer;
                s_ar.trans_no = item.SaleNo;
                s_ar.trans_date = DateTime.Now;
                s_ar.trans_desc = trans_desc;
                s_account_recievableItem.Insert(s_ar);
            }

        }


        public void Save()
        {
            //decimal jumlahYangHarusDibayar = Utilities.ToDecimal(txtTotalYangHarusdibayar.Text);
            TotalReturn = 0;// Utilities.ToDecimal(txtSisa.Text);
            TotalPayment = Utilities.ToDecimal(txtTotalYangHarusdibayar.Text);

            decimal piutangJalanTerpakai = Utilities.ToDecimal(txtCustomerARAmount.Text);
            decimal piutangCicilTerpakai = Utilities.ToDecimal(txtCustomerARInstallment.Text);
            decimal hutangTerpakai = Utilities.ToDecimal(txtCustomerAPAmount.Text);


            Item.TotalPayment = TotalPayment;
            Item.PaymentReturn = TotalReturn;
            Item.InstallmentAccountRecievable = piutangCicilTerpakai;
            Item.AccountRecievable = piutangJalanTerpakai;
            Item.AccountPayable = hutangTerpakai;

            Item.PaymentType = string.Format("{0}", cboPaymentType.SelectedValue);


            Item.trans_desc = string.Format("Penjualan {0} kepada {1}", string.Join(", ", Item.Details.Select(t => t.CatalogName).ToArray()), Item.CustomerName);


            Sale result = SaleItem.Insert(Item);
            if (result == null) { Utilities.ShowInformation("Transaksi gagal."); return; }
            Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(result)));



            if (result.PaymentType == "cash_bh")
            {
                decimal _amount = (-1) * Utilities.ToDecimal(txtTotalBayar.Text);
                if (_amount < 0)
                {
                    s_account_payable s_ap = new s_account_payable();
                    s_ap.amount = _amount;
                    s_ap.created = DateTime.Now;
                    s_ap.created_by = Utilities.Username;
                    s_ap.customer = result.Customer;
                    s_ap.trans_no = result.SaleNo;
                    s_ap.trans_date = result.SaleDate;
                    s_ap.trans_desc = string.Format("Pembayaran hutang dari {0}", result.CustomerName);
                    s_account_payableItem.Insert(s_ap);
                }
            }
            else if (result.PaymentType == "cash_hu")
            {
                decimal _amount = Utilities.ToDecimal(txtTotalBayar.Text);
                if (_amount > 0)
                {
                    s_account_payable s_ap = new s_account_payable();
                    s_ap.amount = _amount;
                    s_ap.created = DateTime.Now;
                    s_ap.created_by = Utilities.Username;
                    s_ap.customer = result.Customer;
                    s_ap.trans_no = result.SaleNo;
                    s_ap.trans_date = result.SaleDate;
                    s_ap.trans_desc = string.Format("Pemberian hutang kepada {0}", result.CustomerName);
                    s_account_payableItem.Insert(s_ap);

                    if ((piutangJalanTerpakai + piutangCicilTerpakai) > 0)
                    {
                        UpdateCustomerAR(result, piutangJalanTerpakai, piutangCicilTerpakai);
                    }
                }
            }
            else if (result.PaymentType == "cash_pc")
            {

                decimal _amount = piutangJalanTerpakai + piutangCicilTerpakai;
                if (_amount > 0)
                {
                    UpdateCustomerAR(result, piutangJalanTerpakai, piutangCicilTerpakai);
                }
            }




            CustomerAccountReceivable custAR = new CustomerAccountReceivable();
            CustomerAccountPayable custAP = new CustomerAccountPayable();
            if (result != null)
            {

                //&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&
                #region UPDATE PIUTANG

                decimal _piutangCicil = Utilities.ToDecimal(txtPiutangCicil.Text);
                decimal _piutangJalan = Utilities.ToDecimal(txtPiutangJalan.Text);

                custAR.Customer = result.Customer;
                custAR.Amount = _piutangJalan;
                custAR.Installment = _piutangCicil;
                custAR.Total = custAR.Installment + custAR.Amount;

                custAR = CustomerAccountReceivableItem.Save(custAR, Utilities.Username);
                Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(custAR)));
                #endregion
                //&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&

                //%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%
                #region UPDATE HUTANG

                decimal _hutang = Utilities.ToDecimal(txtHutang.Text);
                custAP.Customer = result.Customer;
                custAP.Amount = _hutang;
                custAP = CustomerAccountPayableItem.Save(custAP, Utilities.Username);
                Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(custAP)));
                #endregion
                //%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%

            }

            string sisaHutang = (custAR.Total.Value > 0) ? string.Format("Sisa hutang pada {0} Rp. {1}", result.CustomerName, Utilities.ToString(custAR.Total.Value)) : " ";
            SaleItem.UpdatePaymentNotes(result.SaleNo, sisaHutang);
            //if (Utilities.ShowInformation("Data sudah tersimpan.\nApakah anda ingin mencetak struk?") == System.Windows.Forms.DialogResult.OK)
            //{


            if (!StrukBesar)
            {
                Print(result, sisaHutang);
            }
            else
            {
                //frmPrintReport fp = new frmPrintReport();
                //fp.NomorStruk = string.Format("{0}", result.Counter);
                //fp.cboFilter.Text = "Penjualan";
                //fp.ShowDialog();

                CategoryParent cpItem = CategoryParentItem.GetDefault();
                if (cpItem.Code == Config.GetApplicationCode())
                {
                    frmPrintPurchaseReport fp = new frmPrintPurchaseReport();
                    fp.NomorStruk = string.Format("{0}", result.Counter);
                    fp.cboFilter.Text = "Penjualan";
                    fp.ShowDialog();
                }
                else
                {
                    frmPrintReport fp = new frmPrintReport();
                    fp.NomorStruk = string.Format("{0}", result.Counter);
                    fp.cboFilter.Text = "Penjualan";
                    fp.ShowDialog();
                }
            }
            //}

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        public void Cancel()
        {
            if (Modal) this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            else this.Close();
        }

        void Print(Sale result, string sisaHutang)
        {
            Profile profile = ProfileItem.GetProfile();

            string telp = " ";
            if (profile != null)
            {
                if (!string.IsNullOrEmpty(profile.Telp1) && !string.IsNullOrEmpty(profile.Telp2))
                {
                    telp = string.Format("Telp. {0} / {1}", profile.Telp1, profile.Telp2);
                }
                else if (string.IsNullOrEmpty(profile.Telp1) && !string.IsNullOrEmpty(profile.Telp2))
                {
                    telp = string.Format("Telp. {0}", profile.Telp2);
                }
                else if (!string.IsNullOrEmpty(profile.Telp1) && string.IsNullOrEmpty(profile.Telp2))
                {
                    telp = string.Format("Telp. {0}", profile.Telp1);
                }
            }

            List<ReportParameter> parameters = new List<ReportParameter>();
            parameters.Add(new ReportParameter("pNamaPerusahaan", string.Format("{0}", profile == null ? "" : profile.Nama), false));
            parameters.Add(new ReportParameter("pBidangPerusahaan", string.Format("{0}", profile == null ? "" : profile.Keterangan), false));
            parameters.Add(new ReportParameter("pPhone", telp, false));

            parameters.Add(new ReportParameter("pTanggal", Utilities.ToIndonesiaFormat(result.SaleDate), false));
            parameters.Add(new ReportParameter("pPembeli", result.CustomerName, false));
            parameters.Add(new ReportParameter("pKasir", result.CreatedBy, false));
            parameters.Add(new ReportParameter("pTotal", Utilities.ToString(result.TotalPrice, "N0"), false));
            parameters.Add(new ReportParameter("pTonase", Utilities.ToString(result.TotalQty, "N1"), false));
            parameters.Add(new ReportParameter("pPiutangCicil", Utilities.ToString(result.InstallmentAccountRecievable), false));
            parameters.Add(new ReportParameter("pPiutangJalan", Utilities.ToString(result.AccountRecievable), false));
            parameters.Add(new ReportParameter("pHutang", sisaHutang, false));
            parameters.Add(new ReportParameter("pTotalPenerimaan", Utilities.ToString(result.TotalPayment), false));
            parameters.Add(new ReportParameter("pNo", result.Counter, false));

            Image imge = global ::MetalHasil.v2.Properties.Resources.image;
            string base64 = Utilities.ImageToBase64(imge, System.Drawing.Imaging.ImageFormat.Png);
            string mimeType = "image/png";
            if (profile != null && profile.Logo != null)
            {
                imge = Utilities.BytesToImage(profile.Logo);
                switch (profile.LogoExtension)
                {
                    case ".jpg":
                    case ".jpeg":
                        mimeType = "image/jpeg";
                        base64 = Utilities.ImageToBase64(imge, System.Drawing.Imaging.ImageFormat.Jpeg);
                        break;
                    default:
                        base64 = Utilities.ImageToBase64(imge, System.Drawing.Imaging.ImageFormat.Png);
                        mimeType = "image/png";
                        break;
                }

            }
            parameters.Add(new ReportParameter("pImage", base64));
            parameters.Add(new ReportParameter("pMimeType", mimeType));


            CategoryParent cpItem = CategoryParentItem.GetDefault();
            string reportPath = Directory.GetCurrentDirectory();
            frmReportViewer rptViewer = new frmReportViewer();

            if (cpItem.Code == Config.GetApplicationCode())
            {
                rptViewer.Params.AddRange(parameters);
                rptViewer.ReportName = "DataSet1";
                rptViewer.ReportPath = string.Format("{0}\\Report\\File\\rptPrint.rdlc", reportPath);
            }
            else
            {
                rptViewer.Params.AddRange(parameters);
                rptViewer.ReportName = "DataSet1";
                rptViewer.ReportPath = string.Format("{0}\\Report\\File\\rptPrintSale.rdlc", reportPath);
            }
            List<SaleDetail> list = result.Details.GroupBy(l => new { l.Catalog, l.Price })
.Select(cl => new SaleDetail
{
    Catalog = cl.First().Catalog,
    CatalogName = cl.First().CatalogName,
    //Price = cl.Sum(c => c.Price),
    Discount = cl.Where(c => c.Catalog == cl.First().Catalog).First().Discount,
    Price = cl.Where(c => c.Catalog == cl.First().Catalog).First().Price,
    Qty = cl.Sum(c => c.Qty),
    TotalPrice = cl.Sum(c => c.TotalPrice)
}).ToList();


            rptViewer.DataSource = list;
            rptViewer.ReportText = "Cetak Struk Penjualan";
            rptViewer.ShowDialog();
        }

        //private void CheckedChanged(object sender, EventArgs e)
        //{
        //    //CheckBox cb = (CheckBox)sender;
        //    //if (!cb.Checked)
        //    //{
        //    //    if (cb.Name == "chkHutang")
        //    //        txtCustomerARInstallment.Text = Utilities.FormatToMoney(PiutangCicil);

        //    //    if (cb.Name == "chkPiutangCicil")
        //    //        txtCustomerAPAmount.Text = Utilities.FormatToMoney(Hutang);

        //    //    if (cb.Name == "chkPiutangJalan")
        //    //        txtCustomerARAmount.Text = Utilities.FormatToMoney(PiutangJalan);
        //    //}

        //    LoadCheckBoxes();
        //}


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
                tb.Text = Utilities.CorrectFormat(tb.Text);
                tb.SelectionStart = tb.Text.Length;
                tb.SelectionLength = 0;
            }

            Calculate(string.Format("{0}", cboPaymentType.SelectedValue));
        }



        void tb_Leave(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb != null)
            {
                tb.Text = Utilities.CorrectFormat(tb.Text);
            }
            Calculate(string.Format("{0}", cboPaymentType.SelectedValue));
        }


        //void Calculate(string paymentType, bool _default = false)
        //{
        //    decimal TotalPenjualan = 0;
        //    decimal piutangCicil = 0;
        //    decimal piutangJalan = 0;
        //    decimal hutang = 0;
        //    decimal TotalBayar = 0;
        //    decimal TotalYangHarusDibayar = 0;

        //    TotalPenjualan = Utilities.ToDecimal(txtGrandTotal.Text);
        //    hutang = chkHutang.Checked ? Utilities.ToDecimal(txtCustomerAPAmount.Text) : 0;

        //    piutangCicil = chkPiutangCicil.Checked ? Utilities.ToDecimal(txtCustomerARInstallment.Text) : 0;
        //    piutangJalan = chkPiutangJalan.Checked ? Utilities.ToDecimal(txtCustomerARAmount.Text) : 0;

        //    TotalBayar = Utilities.ToDecimal(txtTotalBayar.Text);

        //    TotalYangHarusDibayar = (TotalPenjualan + hutang) - (piutangCicil + piutangJalan);

        //    txtTotalYangHarusdibayar.Text = TotalYangHarusDibayar < 0 ? "0" : Utilities.FormatToMoney(TotalYangHarusDibayar);

        //    decimal sisa = TotalBayar - TotalYangHarusDibayar;
        //    //txtSisa.Text = sisa < 0 ? "0" : Utilities.FormatToMoney(sisa);
        //}


        void Calculate(string paymentType, bool _default = false)
        {
            decimal _totalBayar = 0;
            decimal _totalYangHarusDibayar = 0;

            txtGrandTotal.Text = Utilities.FormatToMoney(GrandTotal);
            if (paymentType == "cash_fu")
            {
                #region "FULL CASH"
                txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(GrandTotal);
                txtTotalBayar.Text = Utilities.FormatToMoney(GrandTotal);
                txtTotalBayar.Enabled = false;
                lblJumlahBayar.Text = string.Format("Jumlah uang yang harus diterima dari {0} ", CustomerName);

                chkHutang.Checked = false;
                chkPiutangJalan.Checked = false;
                chkPiutangCicil.Checked = false;

                txtPiutangJalan.Text = Utilities.FormatToMoney(PiutangJalan);
                txtCustomerARAmount.Text = Utilities.FormatToMoney(0);

                txtPiutangCicil.Text = Utilities.FormatToMoney(PiutangCicil);
                txtCustomerARInstallment.Text = Utilities.FormatToMoney(0);

                txtHutang.Text = Utilities.FormatToMoney(Hutang);
                txtCustomerAPAmount.Text = Utilities.FormatToMoney(0);


                #endregion

            }
            else if (paymentType == "cash_pc")
            {

                #region "PIUTANG CICIL"
                txtCustomerARAmount.Text = Utilities.FormatToMoney(PiutangJalan);
                txtPiutangJalan.Text = Utilities.FormatToMoney(0);

                txtCustomerARInstallment.Text = Utilities.FormatToMoney(0);
                txtPiutangCicil.Text = Utilities.FormatToMoney(PiutangCicil);

                txtCustomerAPAmount.Text = Utilities.FormatToMoney(0);
                txtHutang.Text = Utilities.FormatToMoney(Hutang);

                txtTotalBayar.Enabled = true;
                chkHutang.Checked = false;
                chkPiutangJalan.Checked = PiutangJalan > 0;
                if (!_default)
                {
                    if (GrandTotal > PiutangJalan && GrandTotal <= PiutangCicil + PiutangJalan)
                    {
                        _totalBayar = Utilities.ToDecimal(txtTotalBayar.Text);
                        txtPiutangJalan.Text = Utilities.FormatToMoney(0);

                        chkPiutangCicil.Checked = _totalBayar > 0;
                        decimal PiutangCicilSisa = (PiutangJalan + PiutangCicil) - GrandTotal;
                        decimal PiutangCicilTerpakai = PiutangCicil - PiutangCicilSisa;
                        if (_totalBayar > PiutangCicilTerpakai)
                        {
                            txtTotalBayar.Text = Utilities.FormatToMoney(PiutangCicilTerpakai);
                            _totalBayar = PiutangCicilTerpakai;
                        }

                        decimal _PiutangCicilSisa = PiutangCicil - _totalBayar;

                        txtPiutangCicil.Text = Utilities.FormatToMoney(_PiutangCicilSisa);
                        txtCustomerARInstallment.Text = Utilities.FormatToMoney(_totalBayar);


                        _totalYangHarusDibayar = GrandTotal - (_totalBayar + PiutangJalan);
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);

                        lblJumlahBayar.Text = string.Format("Masukan PIUTANG CICIL {0} Max : Rp.{1}", CustomerName, Utilities.FormatToMoney(PiutangCicilTerpakai));
                        if (PiutangCicil == 0)
                        {
                            lblJumlahBayar.Text = string.Format("{0} tidak punya PIUTANG CICIL", CustomerName);
                            txtTotalBayar.Enabled = false;
                        }

                    }
                    else if (GrandTotal > PiutangCicil + PiutangJalan)
                    {
                        _totalBayar = Utilities.ToDecimal(txtTotalBayar.Text);
                        txtPiutangJalan.Text = Utilities.FormatToMoney(0);

                        chkPiutangCicil.Checked = _totalBayar > 0;
                        decimal PiutangCicilSisa = (PiutangJalan + PiutangCicil) - GrandTotal;

                        if (_totalBayar > PiutangCicil)
                        {
                            txtTotalBayar.Text = Utilities.FormatToMoney(PiutangCicil);
                            _totalBayar = PiutangCicil;
                        }

                        txtPiutangCicil.Text = Utilities.FormatToMoney(PiutangCicil - _totalBayar);
                        txtCustomerARInstallment.Text = Utilities.FormatToMoney(_totalBayar);

                        _totalYangHarusDibayar = GrandTotal - (_totalBayar + PiutangJalan);
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);

                        lblJumlahBayar.Text = string.Format("Masukan PIUTANG CICIL {0} Max : Rp.{1}", CustomerName, Utilities.FormatToMoney(PiutangCicil));
                        if (PiutangCicil == 0)
                        {
                            lblJumlahBayar.Text = string.Format("{0} tidak punya PIUTANG CICIL", CustomerName);
                            txtTotalBayar.Enabled = false;
                        }
                    }
                }
                else
                {
                    // set default jika utang + cicilan kurang dari total pembelian barang
                    if (GrandTotal > PiutangCicil + PiutangJalan)
                    {
                        _totalYangHarusDibayar = GrandTotal - (PiutangCicil + PiutangJalan);
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);


                        chkPiutangCicil.Checked = PiutangCicil > 0;

                        txtCustomerARAmount.Text = Utilities.FormatToMoney(PiutangJalan);
                        txtPiutangJalan.Text = Utilities.FormatToMoney(0);

                        txtPiutangCicil.Text = Utilities.FormatToMoney(0);
                        txtCustomerARInstallment.Text = Utilities.FormatToMoney(PiutangCicil);

                        lblJumlahBayar.Text = string.Format("Masukan PIUTANG CICIL {0} Max : Rp.{1}", CustomerName, Utilities.FormatToMoney(PiutangCicil));

                        txtTotalBayar.Text = Utilities.FormatToMoney(PiutangCicil);
                        txtTotalBayar.Enabled = true;
                        if (PiutangCicil == 0)
                        {
                            lblJumlahBayar.Text = string.Format("{0} tidak punya PIUTANG CICIL", CustomerName);
                            txtTotalBayar.Enabled = false;
                        }
                    }
                    else if (GrandTotal <= PiutangJalan)
                    {
                        _totalYangHarusDibayar = 0;
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);

                        chkPiutangCicil.Checked = false;

                        decimal sisaPiutangJalan = PiutangJalan - GrandTotal;
                        decimal hutangDigunakan = GrandTotal;
                        txtPiutangJalan.Text = Utilities.FormatToMoney(sisaPiutangJalan);
                        txtCustomerARAmount.Text = Utilities.FormatToMoney(hutangDigunakan);

                        lblJumlahBayar.Text = string.Format("Pemotongan PIUTANG JALAN {0}", CustomerName);

                        txtTotalBayar.Text = Utilities.FormatToMoney(0);
                        txtTotalBayar.Enabled = false;
                    }
                    else if (GrandTotal > PiutangJalan && GrandTotal <= PiutangCicil + PiutangJalan)
                    {

                        decimal PiutangCicilSisa = (PiutangJalan + PiutangCicil) - GrandTotal;
                        decimal PiutangCicilTerpakai = PiutangCicil - PiutangCicilSisa;

                        if (PiutangCicilSisa > 0)
                        {
                            txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(0);
                        }
                        chkPiutangCicil.Checked = true;

                        txtPiutangJalan.Text = Utilities.FormatToMoney(0);
                        txtPiutangCicil.Text = Utilities.FormatToMoney(PiutangCicilSisa);
                        txtCustomerARInstallment.Text = Utilities.FormatToMoney(PiutangCicilTerpakai);
                        txtTotalBayar.Text = Utilities.FormatToMoney(PiutangCicilTerpakai);
                        txtTotalBayar.Enabled = true;
                        lblJumlahBayar.Text = string.Format("Masukan PIUTANG CICIL {0} Max : Rp.{1}", CustomerName, Utilities.FormatToMoney(PiutangCicilTerpakai));
                        if (PiutangCicil == 0)
                        {
                            lblJumlahBayar.Text = string.Format("{0} tidak punya PIUTANG CICIL", CustomerName);
                            txtTotalBayar.Enabled = false;
                        }

                    }
                }
                #endregion
            }
            else if (paymentType == "cash_hu")
            {
                txtTotalBayar.Enabled = true;

                chkPiutangCicil.Checked = false;
                chkHutang.Checked = false;

                txtCustomerARInstallment.Text = Utilities.FormatToMoney(0);
                txtPiutangCicil.Text = Utilities.FormatToMoney(PiutangCicil);

                txtCustomerAPAmount.Text = Utilities.FormatToMoney(0);
                txtHutang.Text = Utilities.FormatToMoney(Hutang);

                if (!_default)
                {
                    _totalBayar = Utilities.ToDecimal(txtTotalBayar.Text);
                    if (GrandTotal > PiutangJalan)
                    {
                        if ((GrandTotal - PiutangJalan) < _totalBayar)
                        {
                            _totalBayar = GrandTotal - PiutangJalan;
                            txtTotalBayar.Text = Utilities.FormatToMoney(_totalBayar);
                        }

                        _totalYangHarusDibayar = GrandTotal - PiutangJalan - _totalBayar;
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);
                        txtCustomerARAmount.Text = Utilities.FormatToMoney(PiutangJalan);
                        txtPiutangJalan.Text = Utilities.FormatToMoney(0);

                        txtHutang.Text = Utilities.FormatToMoney(Hutang + _totalBayar);
                    }

                }
                else
                {
                    chkPiutangJalan.Checked = PiutangJalan > 0;
                    if (GrandTotal <= PiutangJalan)
                    {

                        _totalYangHarusDibayar = 0;
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);
                        decimal hutangSisa = PiutangJalan - GrandTotal;
                        txtCustomerARAmount.Text = Utilities.FormatToMoney(GrandTotal);
                        txtPiutangJalan.Text = Utilities.FormatToMoney(hutangSisa);
                        lblJumlahBayar.Text = string.Format("Pemotongan PIUTANG JALAN {0} sebesar Rp.{1}", CustomerName, Utilities.FormatToMoney(GrandTotal));
                        txtTotalBayar.Text = Utilities.FormatToMoney(0);
                        txtTotalBayar.Enabled = false;
                    }
                    else if (GrandTotal > PiutangJalan)
                    {
                        _totalYangHarusDibayar = GrandTotal - PiutangJalan;
                        lblJumlahBayar.Text = string.Format("Mau memberi hutang berapa kepada {0} ?  Max : Rp.{1}", CustomerName, Utilities.FormatToMoney(GrandTotal - PiutangJalan));
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);
                        txtCustomerARAmount.Text = Utilities.FormatToMoney(PiutangJalan);
                        txtPiutangJalan.Text = Utilities.FormatToMoney(0);

                        txtTotalBayar.Text = Utilities.FormatToMoney(0);
                        txtTotalBayar.Enabled = true;
                    }
                }


            }
            else if (paymentType == "cash_bh")
            {
                #region "CASH PlUS BAYAR HUTANG JALAN"
                txtTotalBayar.Enabled = true;
                txtCustomerARAmount.Text = Utilities.FormatToMoney(0);
                txtPiutangJalan.Text = Utilities.FormatToMoney(PiutangJalan);

                txtCustomerARInstallment.Text = Utilities.FormatToMoney(0);
                txtPiutangCicil.Text = Utilities.FormatToMoney(PiutangCicil);

                txtCustomerAPAmount.Text = Utilities.FormatToMoney(Hutang);
                txtHutang.Text = Utilities.FormatToMoney(0);

                lblJumlahBayar.Text = string.Format("Masukan jumlah HUTANG yang ingin dilunasi oleh {0}. Max : Rp.{1} ", CustomerName, Utilities.FormatToMoney(Hutang));
                chkPiutangCicil.Checked = false;
                chkPiutangJalan.Checked = false;

                if (!_default)
                {
                    _totalBayar = Utilities.ToDecimal(txtTotalBayar.Text);
                    if (Hutang < _totalBayar)
                    {
                        txtTotalBayar.Text = Utilities.FormatToMoney(Hutang);
                        _totalBayar = Hutang;
                    }

                    txtCustomerAPAmount.Text = Utilities.FormatToMoney(_totalBayar);
                    txtHutang.Text = Utilities.FormatToMoney(Hutang - _totalBayar);

                    _totalYangHarusDibayar = GrandTotal + _totalBayar;
                    txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);
                    chkHutang.Checked = _totalBayar > 0;
                }
                else
                {
                    _totalYangHarusDibayar = GrandTotal + Hutang;
                    txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);

                    txtTotalBayar.Text = Utilities.FormatToMoney(Hutang);
                    chkHutang.Checked = Hutang > 0;
                    txtCustomerAPAmount.Text = Utilities.FormatToMoney(Hutang);
                }

                #endregion
            }

            LoadCheckBoxes();
        }

        //private void txtCustomerAPAmount_TextChanged(object sender, EventArgs e)
        //{

        //}

        //private void _TextChanged(object sender, EventArgs e)
        //{
        //    Calculate();
        //}

        //private void txtTotalBayar_TextChanged(object sender, EventArgs e)
        //{

        //}

    }
}
