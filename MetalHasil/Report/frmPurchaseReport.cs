using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using MetalHasil.Dto;
using MetalHasil.Dta;
using MetalHasil.Logic;
using System.IO;

namespace MetalHasil.v2.Report
{
    public partial class frmPurchaseReport : MasterPage
    {
        public frmPurchaseReport()
        {
            InitializeComponent();
            cboFilter.Text = "Semua";
            dtStart.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            Params = new List<ReportParameter>();
            decimal totalQty = 0;
            decimal totalPrice = 0;
            List<CstmPurchase> item = PurchaseItem.GetAllPurchases(dtStart.Value, dtEnd.Value, cboFilter.Text, string.Format("{0}", cboFilterValue.SelectedValue));
            if (item.Count > 0)
            {
                totalQty = item.Sum(t => t.TotalQty);
                totalPrice = item.Sum(t => t.TotalPrice);
                List<ReportParameter> parameters = new List<ReportParameter>();
                Profile profile = ProfileItem.GetProfile();

                parameters.Add(new ReportParameter("pNamaPerusahaan", string.Format("{0}", profile == null ? "" : profile.Nama), false));
                parameters.Add(new ReportParameter("pBidangPerusahaan", string.Format("{0}", profile == null ? "" : profile.Keterangan), false));
                parameters.Add(new ReportParameter("pPhone", profile == null ? "" : string.Format("Telp. {0} / {1}", profile.Telp1, profile.Telp2), false));

                parameters.Add(new ReportParameter("pTotalQty", Utilities.ToString(totalQty), false));
                parameters.Add(new ReportParameter("pTotalPrice", Utilities.ToString(totalPrice), false));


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

                Params.AddRange(parameters);
                ReportName = "DataSet1";
                ReportPath = string.Format("{0}\\Report\\File\\rptPurchase.rdlc", Directory.GetCurrentDirectory());
                DataSource = item;

                // Set Processing Mode.
                reportViewer.ProcessingMode = ProcessingMode.Local;

                // Set RDL file.
                reportViewer.LocalReport.ReportPath = ReportPath;
                BindingSource bindingSource = new BindingSource();
                bindingSource.DataSource = DataSource;
                ReportDataSource rptSource = new ReportDataSource(ReportName, bindingSource);
                if (Params != null)
                {
                    reportViewer.LocalReport.SetParameters(Params);
                }
                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.DataSources.Add(rptSource);
                reportViewer.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(LocalReport_SubreportProcessing);


                this.reportViewer.RefreshReport();

            }
            else
            {
                Utilities.ShowInformation("data tidak ditemukan");
                List<ReportParameter> parameters = new List<ReportParameter>();
                Profile profile = ProfileItem.GetProfile();

                parameters.Add(new ReportParameter("pNamaPerusahaan", string.Format("{0}", profile == null ? "" : profile.Nama), false));
                parameters.Add(new ReportParameter("pBidangPerusahaan", string.Format("{0}", profile == null ? "" : profile.Keterangan), false));
                parameters.Add(new ReportParameter("pPhone", profile == null ? "" : string.Format("Telp. {0} / {1}", profile.Telp1, profile.Telp2), false));

                parameters.Add(new ReportParameter("pTotalQty", Utilities.ToString(0), false));
                parameters.Add(new ReportParameter("pTotalPrice", Utilities.ToString(0), false));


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


                Params.AddRange(parameters);
                ReportName = "DataSet1";
                ReportPath = string.Format("{0}\\Report\\File\\rptPurchase.rdlc", Directory.GetCurrentDirectory());
                DataSource = item;

                // Set Processing Mode.
                reportViewer.ProcessingMode = ProcessingMode.Local;

                // Set RDL file.
                reportViewer.LocalReport.ReportPath = ReportPath;
                BindingSource bindingSource = new BindingSource();
                bindingSource.DataSource = DataSource;
                ReportDataSource rptSource = new ReportDataSource(ReportName, bindingSource);
                if (Params != null)
                {
                    reportViewer.LocalReport.SetParameters(Params);
                }
                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.DataSources.Add(rptSource);
                reportViewer.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(LocalReport_SubreportProcessing);


                this.reportViewer.RefreshReport();
            }
        }


        public object DataSource { get; set; }
        public string ReportPath { get; set; }
        public string ReportName { get; set; }
        public List<ReportParameter> Params { get; set; }

        public string ReportText { get; set; }
        private void _Load(object sender, EventArgs e)
        {
            ReportText = "Laporan Penjualan";
            this.Text = string.Format("{0}", ReportText).Length > 0 ? ReportText : ReportName;
            btnApply_Click(null, null);
        }

        void LocalReport_SubreportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            e.DataSources.Clear();
            string value = string.Format("{0}", e.Parameters["pPurchaseDate"].Values[0]);
            DateTime date;
            DateTime.TryParse(value, out date);
            List<CstmPurchase> list = (List<CstmPurchase>)DataSource;
            CstmPurchase item = list.Where(t => t.PurchaseDate.Date == date.Date).FirstOrDefault();
            ReportDataSource ds = new ReportDataSource("DataSet1", item == null ? null : item.Details);
            e.DataSources.Add(ds);
        }

        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cbo = (ComboBox)sender;
            if (cbo != null)
            {
                cboFilterValue.SelectedValue = string.Empty;
                cboFilterValue.Enabled = !(cbo.Text.ToLower() == "semua");

                if (cbo.Text.ToLower() == "semua")
                {
                    cboFilterValue.DataSource = null;
                }
                else if (cbo.Text.ToLower() == "per orang")
                {

                    List<Supplier> list = SupplierItem.GetOnPurchases();
                    list.Insert(0, new Supplier() { Code = "", Name = "" });
                    cboFilterValue.DataSource = list;
                    cboFilterValue.DisplayMember = "Name";
                    cboFilterValue.ValueMember = "Code";

                }
                else if (cbo.Text.ToLower() == "per item")
                {
                    List<Catalog> list = CatalogItem.GetOnPurchases();
                    list.Insert(0, new Catalog() { Code = "", Name = "" });
                    cboFilterValue.DataSource = list;
                    cboFilterValue.DisplayMember = "Name";
                    cboFilterValue.ValueMember = "Code";
                }
            }
        }

    }
}
