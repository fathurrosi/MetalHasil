using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Logic;
using MetalHasil.Dta;
using MetalHasil.Dto;
using Newtonsoft.Json;
using System.IO;
using MetalHasil.v2.Report;
using Microsoft.Reporting.WinForms;

namespace MetalHasil.v2.Transaction
{
    public partial class frmPurchasePayment : MasterPage, ITransButton
    {
        public frmPurchasePayment()
        {
            InitializeComponent();
        }

        public Purchase Item { get; set; }

        public decimal GrandTotal { get; set; }
        public decimal HutangCicil { get; set; }
        public decimal PiutangJalan { get; set; }
        public decimal Hutang { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal TotalReturn { get; set; }
        public string SupplierName { get; set; }
        public bool StrukBesar { get; set; }
        private void frmPurchasePayment_Load(object sender, EventArgs e)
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
            cboPaymentType.DataSource = VariableItem.GetValiable("PaymentType");
            cboPaymentType.DisplayMember = "Display";
            cboPaymentType.ValueMember = "Value";

            cboPaymentType.SelectedIndex = -1;
            cboPaymentType.SelectedIndex = 0;

            //chkHutang.CheckedChanged += new EventHandler(CheckedChanged);
            //chkHutangCicil.CheckedChanged += new EventHandler(CheckedChanged);
            //chkPiutang.CheckedChanged += new EventHandler(CheckedChanged);

            txtGrandTotal.BackColor = System.Drawing.SystemColors.MenuHighlight;
            txtGrandTotal.ForeColor = System.Drawing.SystemColors.Window;
            txtTotalYangHarusdibayar.BackColor = System.Drawing.SystemColors.MenuHighlight;
            txtTotalYangHarusdibayar.ForeColor = System.Drawing.SystemColors.Window;

            this.txtTotalBayar.KeyUp += new KeyEventHandler(tb_KeyUp);
            this.txtTotalBayar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
            this.txtTotalBayar.Leave += new System.EventHandler(this.tb_Leave);

            txtSupplierAP.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
            txtSupplierAP.Leave += new System.EventHandler(this.tb_Leave);

            txtSupplierAPInstallment.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
            txtSupplierAPInstallment.Leave += new System.EventHandler(this.tb_Leave);

            txtSupplierARAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_KeyPress);
            txtSupplierARAmount.Leave += new System.EventHandler(this.tb_Leave);

            gbSupplier.Text = string.Format("Hutang-Piutang Terpakai Pemasok : {0} ", SupplierName);
            gpSisa.Text = string.Format("Sisa Hutang-Piutang Pemasok : {0} ", SupplierName);

            //this.KeyPreview = true; this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);

            Calculate(string.Format("{0}", cboPaymentType.SelectedValue), true);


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

        public override void _OK()
        {
            if (IsValid())
                Save();
            base._OK();
        }

        void LoadCheckBoxes()
        {
            txtSupplierAP.BackColor = chkHutang.Checked ? System.Drawing.SystemColors.Window : System.Drawing.SystemColors.MenuHighlight;
            txtSupplierARAmount.BackColor = chkPiutang.Checked ? System.Drawing.SystemColors.Window : System.Drawing.SystemColors.MenuHighlight;
            txtSupplierAPInstallment.BackColor = chkHutangCicil.Checked ? System.Drawing.SystemColors.Window : System.Drawing.SystemColors.MenuHighlight;

            txtSupplierAP.ForeColor = chkHutang.Checked ? System.Drawing.SystemColors.WindowText : System.Drawing.SystemColors.Window;
            txtSupplierARAmount.ForeColor = chkPiutang.Checked ? System.Drawing.SystemColors.WindowText : System.Drawing.SystemColors.Window;
            txtSupplierAPInstallment.ForeColor = chkHutangCicil.Checked ? System.Drawing.SystemColors.WindowText : System.Drawing.SystemColors.Window;

            txtSupplierARAmount.TextAlign = HorizontalAlignment.Right;
            txtSupplierAPInstallment.TextAlign = HorizontalAlignment.Right;
            txtSupplierAP.TextAlign = HorizontalAlignment.Right;
        }

        public bool IsValid()
        {
            if (cboPaymentType.SelectedValue == null)
            {
                Utilities.ShowValidation("Tentukan tipe pembayarannya.!");
                return false;
            }

            return true;
        }

        void UpdateSupplierAP(Purchase item, decimal hutangTerpakai, decimal hutangCicilTerpakai)
        {
            decimal __amount = (-1) * hutangTerpakai;
            decimal __installment = (-1) * hutangCicilTerpakai;

            string trans_desc = "";
            if (__amount < 0 && __installment < 0)
                trans_desc = string.Format("Pembayaran PJ + PC dari {0}", item.SupplierName);
            else if (__amount == 0 && __installment < 0)
                trans_desc = string.Format("Pembayaran PC dari {0}", item.SupplierName);
            else if (__amount < 0 && __installment == 0)
                trans_desc = string.Format("Pembayaran PJ dari {0}", item.SupplierName);

            if (!string.IsNullOrEmpty(trans_desc))
            {
                p_account_payable p_ap = new p_account_payable();
                p_ap.amount = __amount;
                p_ap.installment = __installment;
                p_ap.created = item.PurchaseDate;
                p_ap.created_by = Utilities.Username;
                p_ap.supplier = item.Supplier;
                p_ap.trans_no = item.PurchaseNo;
                p_ap.trans_date = DateTime.Now;
                p_ap.trans_desc = trans_desc;
                p_account_payableItem.Insert(p_ap);
            }

        }

        public void Save()
        {

            //decimal jumlahYangHarusDibayar = Utilities.ToDecimal(txtTotalYangHarusdibayar.Text);
            TotalReturn = 0;// Utilities.ToDecimal(txtSisa.Text);
            TotalPayment = Utilities.ToDecimal(txtTotalYangHarusdibayar.Text);

            decimal piutangJalanTerpakai = Utilities.ToDecimal(txtSupplierARAmount.Text);

            // hutang
            decimal hutangCicilTerpakai = Utilities.ToDecimal(txtSupplierAPInstallment.Text);
            decimal hutangTerpakai = Utilities.ToDecimal(txtSupplierAP.Text);

            Item.TotalPayment = TotalPayment;
            Item.PaymentReturn = TotalReturn;
            // hutang pemasok terpakai
            Item.InstallmentAccountPayable = hutangCicilTerpakai;
            Item.AccountPayable = hutangTerpakai;

            // piutang pemasok terpakai
            Item.AccountRecievable = piutangJalanTerpakai;
            Item.PaymentType = string.Format("{0}", cboPaymentType.SelectedValue);

            int index = PurchaseItem.GetTotalPurchase(Item.PurchaseDate);
            string purchaseNo = string.Format("{0}-{1}", Item.PurchaseDate.ToString(Utilities.FORMAT_DateTime_Flat), index);
            Item.PurchaseNo = purchaseNo;

            Item.trans_desc = string.Format("Pembelian {0} kepada {1}", string.Join(", ", Item.Details.Select(t => t.CatalogName).ToArray()), Item.SupplierName);

            Purchase result = PurchaseItem.Insert(Item);
            if (result == null) { Utilities.ShowInformation("Transaksi gagal."); return; }
            Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(result)));


            if (result.PaymentType == "cash_bh")
            {
                decimal _amount = (-1) * Utilities.ToDecimal(txtTotalBayar.Text);
                if (_amount < 0)
                {
                    p_account_recievable p_ar = new p_account_recievable();
                    p_ar.amount = _amount;
                    p_ar.created = DateTime.Now;
                    p_ar.created_by = Utilities.Username;
                    p_ar.supplier = result.Supplier;
                    p_ar.trans_no = result.PurchaseNo;
                    p_ar.trans_date = result.PurchaseDate;
                    p_ar.trans_desc = string.Format("Bayar hutang ke {0}", result.SupplierName);
                    p_account_recievableItem.Insert(p_ar);
                }
            }
            else if (result.PaymentType == "cash_hu")
            {
                decimal _amount = Utilities.ToDecimal(txtTotalBayar.Text);
                if (_amount > 0)
                {
                    p_account_recievable p_ar = new p_account_recievable();
                    p_ar.amount = _amount;
                    p_ar.created = DateTime.Now;
                    p_ar.created_by = Utilities.Username;
                    p_ar.supplier = result.Supplier;
                    p_ar.trans_no = result.PurchaseNo;
                    p_ar.trans_date = result.PurchaseDate;
                    p_ar.trans_desc = string.Format("Berhutang ke {0}", result.SupplierName);
                    p_account_recievableItem.Insert(p_ar);


                    if ((hutangTerpakai + hutangCicilTerpakai) > 0)
                    {
                        UpdateSupplierAP(result, hutangTerpakai, hutangCicilTerpakai);
                    }
                }
            }
            else if (result.PaymentType == "cash_pc")
            {

                decimal _amount = hutangTerpakai + hutangCicilTerpakai;
                if (_amount > 0)
                {
                    UpdateSupplierAP(result, hutangTerpakai, hutangCicilTerpakai);
                }
            }



            SupplierAccountReceivable suppAR = new SupplierAccountReceivable();
            SupplierAccountPayable suppAP = new SupplierAccountPayable();
            if (result != null)
            {
                //hutangnya pelanggan
                //duit saya ada di pelanggan
                decimal _hutangCicil = Utilities.ToDecimal(txtHutangCicil.Text);
                decimal _hutangjalan = Utilities.ToDecimal(txtHutangJalan.Text);

                //&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&
                #region UPDATE HUTANG

                suppAP.Supplier = result.Supplier;
                suppAP.Amount = _hutangjalan;
                suppAP.Installment = _hutangCicil;
                suppAP.Total = suppAP.Amount + suppAP.Installment;

                suppAP = SupplierAccountPayableItem.Save(suppAP, Utilities.Username);
                Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(suppAP)));
                #endregion
                //&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&


                decimal _piutangJalan = Utilities.ToDecimal(txtPiutang.Text);
                //%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%
                #region UPDATE PIUTANG

                suppAR.Supplier = result.Supplier;
                suppAR.Installment = 0;
                suppAR.Amount = _piutangJalan;

                suppAR = SupplierAccountReceivableItem.Save(suppAR, Utilities.Username);
                Log.Insert(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(suppAR)));
                #endregion
                //%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%
            }

            string sisaHutang = (suppAP.Total.Value > 0) ? string.Format("Sisa hutang Rp. {0}", Utilities.ToString(suppAP.Total.Value, "N0")) : " ";
            PurchaseItem.UpdatePaymentNotes(result.PurchaseNo, sisaHutang);



            if (!StrukBesar)
            {
                Print(result, sisaHutang);
            }
            else
            {
                CategoryParent cpItem = CategoryParentItem.GetDefault();
                if (cpItem.Code == Config.GetApplicationCode())
                {
                    frmPrintPurchaseReport fp = new frmPrintPurchaseReport();
                    fp.NomorStruk = string.Format("{0}", result.Counter);
                    fp.cboFilter.Text = "Pembelian";
                    fp.ShowDialog();
                }
                else
                {
                    frmPrintReport fp = new frmPrintReport();
                    fp.NomorStruk = string.Format("{0}", result.Counter);
                    fp.cboFilter.Text = "Pembelian";
                    fp.ShowDialog();
                }
            }

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        void Print(Purchase result, string sisaHutang)
        {

            //if (Utilities.ShowInformation("Data sudah tersimpan.\nApakah anda ingin mencetak struk?") == System.Windows.Forms.DialogResult.OK)
            //{
            List<ReportParameter> parameters = new List<ReportParameter>();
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

            parameters.Add(new ReportParameter("pNamaPerusahaan", string.Format("{0}", profile == null ? "" : profile.Nama), false));
            parameters.Add(new ReportParameter("pBidangPerusahaan", string.Format("{0}", profile == null ? "" : profile.Keterangan), false));
            parameters.Add(new ReportParameter("pPhone", telp, false));


            parameters.Add(new ReportParameter("pTanggal", Utilities.ToIndonesiaFormat(result.PurchaseDate), false));
            parameters.Add(new ReportParameter("pPenjual", result.SupplierName, false));
            parameters.Add(new ReportParameter("pKasir", result.CreatedBy, false));
            parameters.Add(new ReportParameter("pTotal", Utilities.ToString(result.TotalPrice, "N0"), false));
            parameters.Add(new ReportParameter("pTonase", Utilities.ToString(result.TotalQty, "N1")));
            parameters.Add(new ReportParameter("pPiutangCicil", Utilities.ToString(result.InstallmentAccountPayable, "N0"), false));
            parameters.Add(new ReportParameter("pPiutangJalan", Utilities.ToString(result.AccountPayable, "N0"), false));
            parameters.Add(new ReportParameter("pHutang", sisaHutang, false));
            parameters.Add(new ReportParameter("pTotalPembayaran", Utilities.ToString(result.TotalPayment, "N0"), false));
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


            string reportPath = Directory.GetCurrentDirectory();
            frmReportViewer rptViewer = new frmReportViewer();

            List<PurchaseDetail> list = result.Details.GroupBy(l => new { l.Catalog, l.PricePerUnit })
    .Select(cl => new PurchaseDetail
    {
        Catalog = cl.First().Catalog,
        CatalogName = cl.First().CatalogName,
        //PricePerUnit = cl.Sum(c => c.PricePerUnit),
        PricePerUnit = cl.Where(c => c.Catalog == cl.First().Catalog).First().PricePerUnit,
        Qty = cl.Sum(c => c.Qty),
        TotalPrice = cl.Sum(c => c.TotalPrice)
    }).ToList();

            rptViewer.Params.AddRange(parameters);
            rptViewer.ReportName = "DataSet1";
            rptViewer.ReportPath = string.Format("{0}\\Report\\File\\rptPrintPurchase.rdlc", reportPath);
            rptViewer.DataSource = list;
            rptViewer.ReportText = "Cetak Struk Pembelian";

            rptViewer.ShowDialog();
            //}

        }
        public void Cancel()
        {
            if (Modal) this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            else this.Close();
        }

        //private void CheckedChanged(object sender, EventArgs e)
        //{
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
                lblJumlahBayar.Text = string.Format("Jumlah uang yang harus dibayarkan kepada : {0} ", SupplierName);

                chkHutang.Checked = false;
                chkPiutang.Checked = false;
                chkHutangCicil.Checked = false;

                txtHutangJalan.Text = Utilities.FormatToMoney(Hutang);
                txtSupplierAP.Text = Utilities.FormatToMoney(0);

                txtHutangCicil.Text = Utilities.FormatToMoney(HutangCicil);
                txtSupplierAPInstallment.Text = Utilities.FormatToMoney(0);

                txtPiutang.Text = Utilities.FormatToMoney(PiutangJalan);
                txtSupplierARAmount.Text = Utilities.FormatToMoney(0);


                #endregion

            }
            else if (paymentType == "cash_pc")
            {

                #region "PIUTANG CICIL"
                txtSupplierAP.Text = Utilities.FormatToMoney(Hutang);
                txtHutangJalan.Text = Utilities.FormatToMoney(0);

                txtSupplierAPInstallment.Text = Utilities.FormatToMoney(0);
                txtHutangCicil.Text = Utilities.FormatToMoney(HutangCicil);

                txtSupplierARAmount.Text = Utilities.FormatToMoney(0);
                txtPiutang.Text = Utilities.FormatToMoney(PiutangJalan);

                txtTotalBayar.Enabled = true;
                chkPiutang.Checked = false;
                if (!_default)
                {
                    if (GrandTotal > Hutang && GrandTotal <= HutangCicil + Hutang)
                    {
                        _totalBayar = Utilities.ToDecimal(txtTotalBayar.Text);
                        txtHutangJalan.Text = Utilities.FormatToMoney(0);
                        chkHutang.Checked = true;
                        chkHutangCicil.Checked = _totalBayar > 0;
                        decimal hutangCicilSisa = (Hutang + HutangCicil) - GrandTotal;
                        decimal hutangCicilTerpakai = HutangCicil - hutangCicilSisa;
                        if (_totalBayar > hutangCicilTerpakai)
                        {
                            txtTotalBayar.Text = Utilities.FormatToMoney(hutangCicilTerpakai);
                            _totalBayar = hutangCicilTerpakai;
                        }

                        decimal _hutangCicilSisa = HutangCicil - _totalBayar;

                        txtHutangCicil.Text = Utilities.FormatToMoney(_hutangCicilSisa);
                        txtSupplierAPInstallment.Text = Utilities.FormatToMoney(_totalBayar);


                        _totalYangHarusDibayar = GrandTotal - (_totalBayar + Hutang);
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);

                        lblJumlahBayar.Text = string.Format("Masukan HUTANG CICIL {0} Max : Rp.{1}", SupplierName, Utilities.FormatToMoney(hutangCicilTerpakai));
                        if (HutangCicil == 0)
                        {
                            lblJumlahBayar.Text = string.Format("{0} tidak punya HUTANG CICIL", SupplierName);
                            txtTotalBayar.Enabled = false;
                        }

                    }
                    else if (GrandTotal > HutangCicil + Hutang)
                    {
                        _totalBayar = Utilities.ToDecimal(txtTotalBayar.Text);
                        txtHutangJalan.Text = Utilities.FormatToMoney(0);
                        chkHutang.Checked = true;
                        chkHutangCicil.Checked = _totalBayar > 0;
                        decimal hutangCicilSisa = (Hutang + HutangCicil) - GrandTotal;

                        if (_totalBayar > HutangCicil)
                        {
                            txtTotalBayar.Text = Utilities.FormatToMoney(HutangCicil);
                            _totalBayar = HutangCicil;
                        }

                        txtHutangCicil.Text = Utilities.FormatToMoney(HutangCicil - _totalBayar);
                        txtSupplierAPInstallment.Text = Utilities.FormatToMoney(_totalBayar);

                        _totalYangHarusDibayar = GrandTotal - (_totalBayar + Hutang);
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);

                        lblJumlahBayar.Text = string.Format("Masukan HUTANG CICIL {0} Max : Rp.{1}", SupplierName, Utilities.FormatToMoney(HutangCicil));
                        if (HutangCicil == 0)
                        {
                            lblJumlahBayar.Text = string.Format("{0} tidak punya HUTANG CICIL", SupplierName);
                            txtTotalBayar.Enabled = false;
                        }
                    }
                }
                else
                {
                    // set default jika utang + cicilan kurang dari total pembelian barang
                    if (GrandTotal > HutangCicil + Hutang)
                    {
                        _totalYangHarusDibayar = GrandTotal - (HutangCicil + Hutang);
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);

                        chkHutang.Checked = true;
                        chkHutangCicil.Checked = HutangCicil > 0;

                        txtSupplierAP.Text = Utilities.FormatToMoney(Hutang);
                        txtHutangJalan.Text = Utilities.FormatToMoney(0);

                        txtHutangCicil.Text = Utilities.FormatToMoney(0);
                        txtSupplierAPInstallment.Text = Utilities.FormatToMoney(HutangCicil);

                        lblJumlahBayar.Text = string.Format("Masukan HUTANG CICIL {0} Max : Rp.{1}", SupplierName, Utilities.FormatToMoney(HutangCicil));

                        txtTotalBayar.Text = Utilities.FormatToMoney(HutangCicil);
                        txtTotalBayar.Enabled = true;
                        if (HutangCicil == 0)
                        {
                            lblJumlahBayar.Text = string.Format("{0} tidak punya HUTANG CICIL", SupplierName);
                            txtTotalBayar.Enabled = false;
                        }
                    }
                    else if (GrandTotal <= Hutang)
                    {
                        _totalYangHarusDibayar = 0;
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);

                        chkHutangCicil.Checked = false;
                        chkHutang.Checked = true;
                        decimal sisaHutang = Hutang - GrandTotal;
                        decimal hutangDigunakan = GrandTotal;
                        txtHutangJalan.Text = Utilities.FormatToMoney(sisaHutang);
                        txtSupplierAP.Text = Utilities.FormatToMoney(hutangDigunakan);

                        lblJumlahBayar.Text = string.Format("Pemotongan HUTANG JALAN {0}", SupplierName);

                        txtTotalBayar.Text = Utilities.FormatToMoney(0);
                        txtTotalBayar.Enabled = false;
                    }
                    else if (GrandTotal > Hutang && GrandTotal <= HutangCicil + Hutang)
                    {
                        decimal hutangCicilSisa = (Hutang + HutangCicil) - GrandTotal;
                        decimal hutangCicilTerpakai = HutangCicil - hutangCicilSisa;

                        chkHutang.Checked = true;
                        chkHutangCicil.Checked = true;

                        txtHutangJalan.Text = Utilities.FormatToMoney(0);
                        txtHutangCicil.Text = Utilities.FormatToMoney(hutangCicilSisa);
                        txtSupplierAPInstallment.Text = Utilities.FormatToMoney(hutangCicilTerpakai);
                        txtTotalBayar.Text = Utilities.FormatToMoney(hutangCicilTerpakai);
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(0);
                        txtTotalBayar.Enabled = true;
                        lblJumlahBayar.Text = string.Format("Masukan HUTANG JALAN {0} Max : Rp.{1}", SupplierName, Utilities.FormatToMoney(hutangCicilTerpakai));
                        if (HutangCicil == 0)
                        {
                            lblJumlahBayar.Text = string.Format("{0} tidak punya HUTANG CICIL", SupplierName);
                            txtTotalBayar.Enabled = false;
                        }

                    }
                }
                #endregion
            }
            else if (paymentType == "cash_hu")
            {
                txtTotalBayar.Enabled = true;

                chkHutangCicil.Checked = false;
                chkPiutang.Checked = false;

                txtSupplierAPInstallment.Text = Utilities.FormatToMoney(0);
                txtHutangCicil.Text = Utilities.FormatToMoney(HutangCicil);

                txtSupplierARAmount.Text = Utilities.FormatToMoney(0);
                txtPiutang.Text = Utilities.FormatToMoney(PiutangJalan);

                if (!_default)
                {
                    _totalBayar = Utilities.ToDecimal(txtTotalBayar.Text);
                    if (GrandTotal > Hutang)
                    {
                        if ((GrandTotal - Hutang) < _totalBayar)
                        {
                            _totalBayar = GrandTotal - Hutang;
                            txtTotalBayar.Text = Utilities.FormatToMoney(_totalBayar);
                        }

                        _totalYangHarusDibayar = GrandTotal - Hutang - _totalBayar;
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);
                        txtSupplierAP.Text = Utilities.FormatToMoney(Hutang);
                        txtHutangJalan.Text = Utilities.FormatToMoney(0);

                        txtPiutang.Text = Utilities.FormatToMoney(PiutangJalan + _totalBayar);
                    }

                }
                else
                {
                    chkHutang.Checked = Hutang > 0;
                    if (GrandTotal <= Hutang)
                    {

                        _totalYangHarusDibayar = 0;
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);
                        decimal hutangSisa = Hutang - GrandTotal;
                        txtSupplierAP.Text = Utilities.FormatToMoney(GrandTotal);
                        txtHutangJalan.Text = Utilities.FormatToMoney(hutangSisa);
                        lblJumlahBayar.Text = string.Format("Pemotongan HUTANG JALAN {0} sebesar Rp.{1}", SupplierName, Utilities.FormatToMoney(GrandTotal));
                        txtTotalBayar.Text = Utilities.FormatToMoney(0);
                        txtTotalBayar.Enabled = false;
                    }
                    else if (GrandTotal > Hutang)
                    {
                        _totalYangHarusDibayar = GrandTotal - Hutang;
                        lblJumlahBayar.Text = string.Format("Mau berhutang berapa kepada {0} ?  Max : Rp.{1}", SupplierName, Utilities.FormatToMoney(GrandTotal - Hutang));
                        txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);
                        txtSupplierAP.Text = Utilities.FormatToMoney(Hutang);
                        txtHutangJalan.Text = Utilities.FormatToMoney(0);

                        txtTotalBayar.Text = Utilities.FormatToMoney(0);
                        txtTotalBayar.Enabled = true;
                    }
                }


            }
            else if (paymentType == "cash_bh")
            {
                #region "CASH PlUS BAYAR HUTANG"
                txtTotalBayar.Enabled = true;
                txtSupplierAP.Text = Utilities.FormatToMoney(0);
                txtHutangJalan.Text = Utilities.FormatToMoney(Hutang);

                txtSupplierAPInstallment.Text = Utilities.FormatToMoney(0);
                txtHutangCicil.Text = Utilities.FormatToMoney(HutangCicil);

                txtSupplierARAmount.Text = Utilities.FormatToMoney(PiutangJalan);
                txtPiutang.Text = Utilities.FormatToMoney(0);

                lblJumlahBayar.Text = string.Format("Masukan jumlah hutang yang ingin dibayarkan kepada : {0}. Max : Rp.{1} ", SupplierName, Utilities.FormatToMoney(PiutangJalan));
                chkHutangCicil.Checked = false;
                chkHutang.Checked = false;
                if (PiutangJalan <= 0)
                {
                    Utilities.ShowValidation(string.Format("Anda tidak punya hutang kepada {0}", SupplierName));
                    cboPaymentType.SelectedValue = "cash_fu";
                    return;
                }

                if (!_default)
                {
                    _totalBayar = Utilities.ToDecimal(txtTotalBayar.Text);


                    if (PiutangJalan < _totalBayar)
                    {
                        txtTotalBayar.Text = Utilities.FormatToMoney(PiutangJalan);
                        _totalBayar = PiutangJalan;
                    }

                    txtSupplierARAmount.Text = Utilities.FormatToMoney(_totalBayar);
                    txtPiutang.Text = Utilities.FormatToMoney(PiutangJalan - _totalBayar);

                    _totalYangHarusDibayar = GrandTotal + _totalBayar;
                    txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);
                }
                else
                {
                    _totalYangHarusDibayar = GrandTotal + PiutangJalan;
                    txtTotalYangHarusdibayar.Text = Utilities.FormatToMoney(_totalYangHarusDibayar);

                    txtTotalBayar.Text = Utilities.FormatToMoney(PiutangJalan);
                    chkPiutang.Checked = PiutangJalan > 0;
                    txtSupplierARAmount.Text = Utilities.FormatToMoney(PiutangJalan);
                }

                #endregion
            }

            LoadCheckBoxes();
        }

        public string PurchaseNo { get; set; }

        private void SelectedIndexChanged(object sender, EventArgs e)
        {

            ComboBox cbo = sender as ComboBox;
            string selectedValue = string.Format("{0}", cbo.SelectedValue);
            Calculate(selectedValue, true);
        }



    }
}
