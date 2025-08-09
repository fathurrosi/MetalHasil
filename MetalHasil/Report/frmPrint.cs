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
    public partial class frmPrint : MasterPage
    {
        public frmPrint()
        {
            InitializeComponent();
        }


        private void btnApply_Click(object sender, EventArgs e)
        {
            if (txtNo.Text.Trim().Length == 0) return;
            List<ReportParameter> parameters = new List<ReportParameter>();
            this.reportViewer.Reset();
            this.reportViewer.LocalReport.DataSources.Clear();
            if (cboFilter.Text == "Penjualan")
            {
                int counter = 0;
                if (!Int32.TryParse(txtNo.Text, out counter))
                {
                    Utilities.ShowInformation(string.Format("Tidak ada transaksi dengan no struk : {0}", txtNo.Text));
                    this.reportViewer.RefreshReport();
                    return;
                }


                Sale sItem = SaleItem.GetByCounter(counter);
                if (sItem == null)
                {
                    Utilities.ShowInformation(string.Format("Tidak ada transaksi dengan no struk : {0}", txtNo.Text));
                    this.reportViewer.RefreshReport();
                    return;
                }

                Profile profile = ProfileItem.GetProfile();

                parameters.Add(new ReportParameter("pNamaPerusahaan", string.Format("{0}", profile == null ? "" : profile.Nama), false));
                parameters.Add(new ReportParameter("pBidangPerusahaan", string.Format("{0}", profile == null ? "" : profile.Keterangan), false));
                parameters.Add(new ReportParameter("pPhone", profile == null ? "" : string.Format("Telp. {0} / {1}", profile.Telp1, profile.Telp2), false));

                parameters.Add(new ReportParameter("pTanggal", Utilities.ToIndonesiaFormat(sItem.SaleDate), false));
                parameters.Add(new ReportParameter("pPembeli", string.Format("{0} ", sItem.CustomerName), false));
                parameters.Add(new ReportParameter("pKasir", sItem.CreatedBy, false));
                parameters.Add(new ReportParameter("pTotal", Utilities.ToString(sItem.TotalPrice, "N0"), false));
                parameters.Add(new ReportParameter("pTonase", Utilities.ToString(sItem.TotalQty, "N1"), false));
                parameters.Add(new ReportParameter("pPiutangCicil", Utilities.ToString(sItem.InstallmentAccountRecievable), false));
                parameters.Add(new ReportParameter("pPiutangJalan", Utilities.ToString(sItem.AccountRecievable), false));
                //                parameters.Add(new ReportParameter("pHutang", string.IsNullOrEmpty(sItem.PaymentNotes) ? "0" : sItem.PaymentNotes, false));
                parameters.Add(new ReportParameter("pHutang", sItem.PaymentNotes, false));
                parameters.Add(new ReportParameter("pTotalPenerimaan", Utilities.ToString(sItem.TotalPayment), false));
                parameters.Add(new ReportParameter("pNo", sItem.Counter, false));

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

                this.Text = "Cetak Struk Penjualan";

                // Set Processing Mode.
                CategoryParent cpItem = CategoryParentItem.GetDefault();
                reportViewer.ProcessingMode = ProcessingMode.Local;
                //reportViewer.LocalReport.ReportPath = string.Format("{0}\\Report\\File\\rptPrintSale.rdlc", reportPath);
                if (cpItem.Code == Config.GetApplicationCode())
                {
                    reportViewer.LocalReport.ReportPath = string.Format("{0}\\Report\\File\\rptPrint.rdlc", reportPath);
                }
                else
                {
                    reportViewer.LocalReport.ReportPath = string.Format("{0}\\Report\\File\\rptPrintSale.rdlc", reportPath);
                }

                BindingSource bindingSource = new BindingSource();

                List<SaleDetail> list = sItem.Details.GroupBy(l => new { l.Catalog, l.Price })
          .Select(cl => new SaleDetail
          {
              Catalog = cl.First().Catalog,
              CatalogName = cl.First().CatalogName,
              Discount = cl.Where(c => c.Catalog == cl.First().Catalog).First().Discount,
              Price = cl.Where(c => c.Catalog == cl.First().Catalog).First().Price,
              Qty = cl.Sum(c => c.Qty),
              TotalPrice = cl.Sum(c => c.TotalPrice)
          }).ToList();

                bindingSource.DataSource = list;
                ReportDataSource rptSource = new ReportDataSource("DataSet1", bindingSource);
                reportViewer.LocalReport.SetParameters(parameters);
                reportViewer.LocalReport.DataSources.Add(rptSource);
                this.reportViewer.RefreshReport();


            }
            else if (cboFilter.Text == "Pembelian")
            {
                int counter = 0;
                if (!Int32.TryParse(txtNo.Text, out counter))
                {
                    Utilities.ShowInformation(string.Format("Tidak ada transaksi dengan no struk : {0}", txtNo.Text));
                    this.reportViewer.RefreshReport();
                    return;
                }

                Purchase pItem = PurchaseItem.GetByCounter(counter);
                if (pItem == null)
                {
                    Utilities.ShowInformation(string.Format("Tidak ada transaksi dengan no struk : {0}", txtNo.Text));
                    this.reportViewer.RefreshReport();
                    return;
                }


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

                //Utilities.ToIndonesiaFormat(result.PurchaseDate)
                parameters.Add(new ReportParameter("pTanggal", Utilities.ToIndonesiaFormat(pItem.PurchaseDate), false));
                parameters.Add(new ReportParameter("pPenjual", string.Format("{0} ", pItem.SupplierName), false));
                parameters.Add(new ReportParameter("pKasir", pItem.CreatedBy, false));
                //parameters.Add(new ReportParameter("pTotal", Utilities.ToString(pItem.TotalPrice), false));
                //parameters.Add(new ReportParameter("pTonase", Utilities.ToString(pItem.TotalQty,"N1"), false));
                parameters.Add(new ReportParameter("pTotal", Utilities.ToString(pItem.TotalPrice, "N0"), false));
                parameters.Add(new ReportParameter("pTonase", Utilities.ToString(pItem.TotalQty, "N1")));

                parameters.Add(new ReportParameter("pPiutangCicil", Utilities.ToString(pItem.InstallmentAccountPayable), false));
                parameters.Add(new ReportParameter("pPiutangJalan", Utilities.ToString(pItem.AccountRecievable), false));
                //parameters.Add(new ReportParameter("pHutang", string.IsNullOrEmpty(pItem.PaymentNotes) ? "0" : pItem.PaymentNotes, false));
                parameters.Add(new ReportParameter("pHutang", pItem.PaymentNotes, false));
                parameters.Add(new ReportParameter("pTotalPembayaran", Utilities.ToString(pItem.TotalPayment), false));
                parameters.Add(new ReportParameter("pNo", pItem.Counter, false));

                Image imge = global ::MetalHasil.v2.Properties.Resources.image;
                string base64 = Utilities.ImageToBase64(imge, System.Drawing.Imaging.ImageFormat.Png);
                string mimeType = "image/png";
                if (profile != null && profile.Logo != null)
                {
                    imge = Utilities.BytesToImage(profile.Logo);
                    if (imge != null)
                    {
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
                }
                parameters.Add(new ReportParameter("pImage", base64));
                parameters.Add(new ReportParameter("pMimeType", mimeType));


                string reportPath = Directory.GetCurrentDirectory();

                this.Text = "Cetak Struk Pembelian";

                // Set Processing Mode.
                reportViewer.ProcessingMode = ProcessingMode.Local;
                reportViewer.LocalReport.ReportPath = string.Format("{0}\\Report\\File\\rptPrintPurchase.rdlc", reportPath);
                BindingSource bindingSource = new BindingSource();

                List<PurchaseDetail> list = pItem.Details.GroupBy(l => new { l.Catalog, l.PricePerUnit })
.Select(cl => new PurchaseDetail
{
    Catalog = cl.First().Catalog,
    CatalogName = cl.First().CatalogName,
    //PricePerUnit = cl.Sum(c => c.PricePerUnit),
    PricePerUnit = cl.Where(c => c.Catalog == cl.First().Catalog).First().PricePerUnit,
    Qty = cl.Sum(c => c.Qty),
    TotalPrice = cl.Sum(c => c.TotalPrice)
}).ToList();

                bindingSource.DataSource = list;
                ReportDataSource rptSource = new ReportDataSource("DataSet1", bindingSource);
                reportViewer.LocalReport.SetParameters(parameters);
                reportViewer.LocalReport.DataSources.Add(rptSource);
                this.reportViewer.RefreshReport();
            }
        }
    }
}

