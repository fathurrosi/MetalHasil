using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using MetalHasil.Logic;
using System.IO;
using MetalHasil.Dto;
using MetalHasil.Dta;


namespace MetalHasil.v2.Report
{
    public partial class frmPrintPurchaseReport : Form
    {
        public frmPrintPurchaseReport()
        {
            InitializeComponent();
            txtDP.Leave += new EventHandler(tb_Leave);
            txtDP.KeyPress += new KeyPressEventHandler(tb_KeyPress);
            txtDP.Enter += new EventHandler(tb_Enter);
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
                tb.Text = Utilities.CorrectFormat(tb.Text, "N0");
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
                tb.Text = Utilities.CorrectFormat(tb.Text, "N0");
            }
        }


        public string NomorStruk { get; set; }
        private void btnApply_Click(object sender, EventArgs e)
        {
            if (!IsValid()) return;
            if (cboFilter.Text == "Penjualan")
            {
                if (!string.IsNullOrEmpty(txtNo.Text))
                {
                    // txtNo.Text = NomorStruk;
                    int counter = 0;
                    if (Int32.TryParse(txtNo.Text, out counter))
                    {
                        Sale sItem = SaleItem.GetByCounter(counter);
                        txtNo.Enabled = false;
                        if (sItem == null)
                        {
                            Utilities.ShowInformation(string.Format("struk dengan nomor {0} tidak ditemukan", counter));
                            return;
                        }
                    }

                    ReloadSale();
                }
            }
            else if (cboFilter.Text == "Pembelian")
            {
                if (!string.IsNullOrEmpty(txtNo.Text))
                {
                    // txtNo.Text = NomorStruk;
                    int counter = 0;
                    if (Int32.TryParse(txtNo.Text, out counter))
                    {
                        Purchase sItem = PurchaseItem.GetByCounter(counter);
                        txtNo.Enabled = false;
                        if (sItem == null)
                        {
                            Utilities.ShowInformation(string.Format("struk dengan nomor {0} tidak ditemukan", counter));
                            return;
                        }
                    }
                    ReloadPurchase();
                }
            }
        }

        private void frmPrintReport_Load(object sender, EventArgs e)
        {

            List<personel> list = personelItem.GetAll();
            List<personel> mandors = list.Where(t => t.pType == personelType.MANDOR).ToList();
            List<personel> supirs = list.Where(t => t.pType == personelType.DRIVER).ToList();
            List<personel> drivers = list.Where(t => t.pType == personelType.SALES).ToList();

            mandors.Insert(0, new personel() { id = 0, name = "" });
            supirs.Insert(0, new personel() { id = 0, name = "" });
            drivers.Insert(0, new personel() { id = 0, name = "" });

            cboMandor.DisplayMember = "name";
            cboMandor.ValueMember = "id";
            cboMandor.DataSource = mandors;


            cboSupir.DisplayMember = "name";
            cboSupir.ValueMember = "id";
            cboSupir.DataSource = supirs;


            cboSales.DisplayMember = "name";
            cboSales.ValueMember = "id";
            cboSales.DataSource = drivers;


            List<vehicle> vehicles = vehicleItem.GetAll();
            vehicles.Insert(0, new vehicle() { id = 0, Jenis = "" });
            cboPlatnomor.DisplayMember = "PlatDisplay";
            cboPlatnomor.ValueMember = "Platnomor";
            cboPlatnomor.DataSource = vehicles;

            //NomorStruk = "14";
            txtNo.Enabled = true;
            if (cboFilter.Text == "Penjualan")
            {
                cboFilter.Enabled = false;
                if (!string.IsNullOrEmpty(NomorStruk))
                {
                    txtNo.Text = NomorStruk;
                    int counter = 0;
                    if (Int32.TryParse(txtNo.Text, out counter))
                    {
                        Sale sItem = SaleItem.GetByCounter(counter);
                        txtNo.Enabled = false;
                        if (sItem == null)
                        {
                            Utilities.ShowInformation(string.Format("struk dengan nomor {0} tidak ditemukan", counter));
                            return;
                        }
                    }

                    ReloadSale();
                }
            }
            else if (cboFilter.Text == "Pembelian")
            {
                cboFilter.Enabled = false;
                if (!string.IsNullOrEmpty(NomorStruk))
                {
                    txtNo.Text = NomorStruk;
                    int counter = 0;
                    if (Int32.TryParse(txtNo.Text, out counter))
                    {
                        Purchase sItem = PurchaseItem.GetByCounter(counter);
                        txtNo.Enabled = false;
                        if (sItem == null)
                        {
                            Utilities.ShowInformation(string.Format("struk dengan nomor {0} tidak ditemukan", counter));
                            return;
                        }
                    }
                    ReloadPurchase();
                }
            }


        }

        bool IsValid()
        {
            int counter = 0;
            if (!Int32.TryParse(txtNo.Text, out counter))
            {
                Utilities.ShowInformation(string.Format("Silahkan isi no struk yang akan di print"));
                //this.reportViewer.RefreshReport();
                txtNo.Focus();
                return false;
            }

            if (cboFilter.Text == "Penjualan")
            {
                Sale sItem = SaleItem.GetByCounter(counter);
                if (sItem == null)
                {
                    Utilities.ShowInformation(string.Format("Tidak ada transaksi dengan no struk : {0}", txtNo.Text));
                    //this.reportViewer.RefreshReport();
                    return false;
                }
            }
            else if (cboFilter.Text == "Pembelian")
            {
                Purchase sItem = PurchaseItem.GetByCounter(counter);
                if (sItem == null)
                {
                    Utilities.ShowInformation(string.Format("Tidak ada transaksi dengan no struk : {0}", txtNo.Text));
                    //this.reportViewer.RefreshReport();
                    return false;
                }
            }

            int selectedSales = 0;
            int.TryParse(string.Format("{0}", cboSales.SelectedValue), out selectedSales);


            int selectedMandor = 0;
            int.TryParse(string.Format("{0}", cboMandor.SelectedValue), out selectedMandor);


            int selectedSupir = 0;
            int.TryParse(string.Format("{0}", cboSupir.SelectedValue), out selectedSupir);

            //if (selectedSales <= 0)
            //{
            //    Utilities.ShowInformation(string.Format("Sales tidak boleh kosong"));
            //    //this.reportViewer.RefreshReport();
            //    cboSales.Focus();
            //    return false;
            //}
            return true;
        }

        void ReloadSale()
        {
            List<ReportParameter> parameters = new List<ReportParameter>();
            this.reportViewer.Reset();
            this.reportViewer.LocalReport.DataSources.Clear();

            int counter = 0;
            if (!Int32.TryParse(txtNo.Text, out counter))
            {
                //Utilities.ShowInformation(string.Format("Tidak ada transaksi dengan no struk : {0}", txtNo.Text));
                this.reportViewer.RefreshReport();
                return;
            }


            Sale sItem = SaleItem.GetByCounter(counter);
            if (sItem == null)
            {
                //Utilities.ShowInformation(string.Format("Tidak ada transaksi dengan no struk : {0}", txtNo.Text));
                this.reportViewer.RefreshReport();
                return;
            }
            //txtNoFaktur.Text = string.Format("S{0:000000}", counter);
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

            parameters.Add(new ReportParameter("pNamaPerusahaan", string.Format("{0}", profile == null ? " " : profile.Nama), false));
            parameters.Add(new ReportParameter("pBidangPerusahaan", string.Format("{0}", profile == null ? " " : profile.Keterangan), false));
            parameters.Add(new ReportParameter("pPhone", telp, false));

            parameters.Add(new ReportParameter("pTanggal", Utilities.ToIndonesiaFormatStrukBesar(sItem.SaleDate), false));
            parameters.Add(new ReportParameter("pPembeli", string.Format("Nama : {0}", sItem.CustomerName), false));
            parameters.Add(new ReportParameter("pKasir", sItem.CreatedBy, false));
            parameters.Add(new ReportParameter("pTotal", Utilities.ToString(sItem.TotalPrice, "N0"), false));
            parameters.Add(new ReportParameter("pTonase", Utilities.ToString(sItem.TotalQty, "N1"), false));
            parameters.Add(new ReportParameter("pPiutangCicil", Utilities.ToString(sItem.InstallmentAccountRecievable), false));
            parameters.Add(new ReportParameter("pPiutangJalan", Utilities.ToString(sItem.AccountRecievable), false));

            parameters.Add(new ReportParameter("pHutang", sItem.PaymentNotes, false));
            parameters.Add(new ReportParameter("pTotalPenerimaan", Utilities.ToString(sItem.TotalPayment), false));
            parameters.Add(new ReportParameter("pNo", sItem.SaleNo, false));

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

            parameters.Add(new ReportParameter("pSales", cboSales.Text.Length == 0 ? " " : cboSales.Text));
            parameters.Add(new ReportParameter("pMandor", cboMandor.Text.Length == 0 ? " " : cboMandor.Text));
            parameters.Add(new ReportParameter("pDriver", cboSupir.Text.Length == 0 ? " " : cboSupir.Text));
            parameters.Add(new ReportParameter("pPlatnomor", cboPlatnomor.Text.Length == 0 ? " " : cboPlatnomor.Text));
            parameters.Add(new ReportParameter("pNoFaktur", string.Format("S{0:000000}", counter)));

            Customer customerItem = CustomerItem.GetByCode(sItem.Customer);
            parameters.Add(new ReportParameter("pNama", customerItem == null ? " " : string.Format("{0} ",customerItem.Name)));
            parameters.Add(new ReportParameter("pAlamat", customerItem == null ? " " : string.Format("{0} ",customerItem.Address)));
            parameters.Add(new ReportParameter("pNoHP", customerItem == null ? " " : string.Format("{0} ",customerItem.Phone)));

            string reportPath = Directory.GetCurrentDirectory();

            this.Text = "Cetak Struk Penjualan";

            // Set Processing Mode.
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.LocalReport.ReportPath = string.Format("{0}\\Report\\File\\rptPrintSaleBesarStore.rdlc", reportPath);
            BindingSource bindingSource = new BindingSource();

            int index = 1;
            List<SaleDetail> list = sItem.Details.GroupBy(l => new { l.Catalog, l.Price })
      .Select(cl => new SaleDetail
      {
          ID = index++,
          Catalog = cl.First().Catalog,
          CatalogName = cl.First().CatalogName,
          Price = cl.Where(c => c.Catalog == cl.First().Catalog).First().Price,
          Qty = cl.Sum(c => c.Qty),
          TotalPrice = cl.Sum(c => c.TotalPrice),

      }).ToList();

            bindingSource.DataSource = list;
            ReportDataSource rptSource = new ReportDataSource("DataSet1", bindingSource);
            reportViewer.LocalReport.SetParameters(parameters);
            reportViewer.LocalReport.DataSources.Add(rptSource);
            this.reportViewer.RefreshReport();
        }


        void ReloadPurchase()
        {
            List<ReportParameter> parameters = new List<ReportParameter>();
            this.reportViewer.Reset();
            this.reportViewer.LocalReport.DataSources.Clear();

            int counter = 0;
            if (!Int32.TryParse(txtNo.Text, out counter))
            {
                //Utilities.ShowInformation(string.Format("Tidak ada transaksi dengan no struk : {0}", txtNo.Text));
                this.reportViewer.RefreshReport();
                return;
            }

            decimal DP;
            decimal.TryParse(txtDP.Text, out DP);

            Purchase sItem = PurchaseItem.GetByCounter(counter);
            if (sItem == null)
            {
                //Utilities.ShowInformation(string.Format("Tidak ada transaksi dengan no struk : {0}", txtNo.Text));
                this.reportViewer.RefreshReport();
                return;
            }
            //txtNoFaktur.Text = string.Format("S{0:000000}", counter);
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

            parameters.Add(new ReportParameter("pNamaPerusahaan", string.Format("{0}", profile == null ? " " : profile.Nama), false));
            parameters.Add(new ReportParameter("pBidangPerusahaan", string.Format("{0}", profile == null ? " " : profile.Keterangan), false));
            parameters.Add(new ReportParameter("pPhone", telp, false));

            parameters.Add(new ReportParameter("pTanggal", Utilities.ToIndonesiaFormatStrukBesar(sItem.PurchaseDate), false));
            parameters.Add(new ReportParameter("pPenjual", string.Format("Nama : {0}", sItem.SupplierName), false));
            parameters.Add(new ReportParameter("pKasir", sItem.CreatedBy, false));
            parameters.Add(new ReportParameter("pTotal", Utilities.ToString(sItem.TotalPrice, "N0"), false));
            parameters.Add(new ReportParameter("pTonase", Utilities.ToString(sItem.TotalQty, "N1"), false));
            parameters.Add(new ReportParameter("pPiutangCicil", Utilities.ToString(sItem.InstallmentAccountPayable), false));
            parameters.Add(new ReportParameter("pPiutangJalan", Utilities.ToString(sItem.AccountPayable), false));

            parameters.Add(new ReportParameter("pHutang", sItem.PaymentNotes, false));
            parameters.Add(new ReportParameter("pTotalPenerimaan", Utilities.ToString(sItem.TotalPayment), false));
            parameters.Add(new ReportParameter("pNo", sItem.PurchaseNo, false));

            parameters.Add(new ReportParameter("pDP", DP.ToString(), false));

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

            parameters.Add(new ReportParameter("pSales", cboSales.Text.Length == 0 ? " " : cboSales.Text));
            parameters.Add(new ReportParameter("pMandor", cboMandor.Text.Length == 0 ? " " : cboMandor.Text));
            parameters.Add(new ReportParameter("pDriver", cboSupir.Text.Length == 0 ? " " : cboSupir.Text));
            parameters.Add(new ReportParameter("pPlatnomor", cboPlatnomor.Text.Length == 0 ? " " : cboPlatnomor.Text));
            parameters.Add(new ReportParameter("pNoFaktur", string.Format("P{0:000000}", counter)));

            Supplier supplierItem = SupplierItem.GetByCode(sItem.Supplier);
            
            parameters.Add(new ReportParameter("pNama", supplierItem == null ? " " :string.Format("{0} ", supplierItem.Name)));
            parameters.Add(new ReportParameter("pAlamat", supplierItem == null ? " " : string.Format("{0} ",supplierItem.Address)));
            parameters.Add(new ReportParameter("pNoHP", supplierItem == null ? " " :string.Format("{0} ", supplierItem.Phone)));

            string reportPath = Directory.GetCurrentDirectory();

            this.Text = "Cetak Struk Pembelian";

            // Set Processing Mode.
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.LocalReport.ReportPath = string.Format("{0}\\Report\\File\\rptPrintPurchaseBesarStore.rdlc", reportPath);
            BindingSource bindingSource = new BindingSource();

            int index = 1;
            List<PurchaseDetail> list = sItem.Details.GroupBy(l => new { l.Catalog, l.PricePerUnit })
      .Select(cl => new PurchaseDetail
      {
          ID = index++,
          Catalog = cl.First().Catalog,
          CatalogName = cl.First().CatalogName,
          PricePerUnit = cl.Where(c => c.Catalog == cl.First().Catalog).First().PricePerUnit,
          Qty = cl.Sum(c => c.Qty),
          TotalPrice = cl.Sum(c => c.TotalPrice),

      }).ToList();

            bindingSource.DataSource = list;
            ReportDataSource rptSource = new ReportDataSource("DataSet1", bindingSource);
            reportViewer.LocalReport.SetParameters(parameters);
            reportViewer.LocalReport.DataSources.Add(rptSource);
            this.reportViewer.RefreshReport();
        }

        private void cbo_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Reload();
        }

        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cbo = sender as ComboBox;
            if (cbo.Text == "Pembelian")
            {
                txtDP.Enabled = true;
                txtDP.Text = "";
            }
            else
            {
                txtDP.Enabled = false;
                txtDP.Text = "";
            }
        }

    }
}
