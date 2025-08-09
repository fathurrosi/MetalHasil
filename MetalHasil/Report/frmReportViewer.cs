using MetalHasil.Dta;
//using LogicLayer;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Dto;
using MetalHasil.Logic;

namespace MetalHasil.v2.Report
{
    public partial class frmReportViewer : MasterPage
    {
        public frmReportViewer()
        {
            InitializeComponent();
            Params = new List<ReportParameter>();
        }

        public object DataSource { get; set; }
        public string ReportPath { get; set; }
        public string ReportName { get; set; }
        public List<ReportParameter> Params { get; set; }

        public string ReportText { get; set; }
        private void frmReportViewer_Load(object sender, EventArgs e)
        {
            this.Text = string.Format("{0}", ReportText).Length > 0 ? ReportText : ReportName;
            this.ClientSize = new System.Drawing.Size(950, 600);

            // Set Processing Mode.
            reportViewer.ProcessingMode = ProcessingMode.Local;

            // Set RDL file.
            reportViewer.LocalReport.ReportPath = ReportPath;
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = DataSource;
            ReportDataSource rptSource = new ReportDataSource(ReportName, bindingSource);
            if (Params != null)
                reportViewer.LocalReport.SetParameters(Params);
            reportViewer.LocalReport.DataSources.Add(rptSource);
            reportViewer.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(LocalReport_SubreportProcessing);


            this.reportViewer.RefreshReport();
        }

        void LocalReport_SubreportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            string value = string.Format("{0}", e.Parameters["pSaleDate"].Values[0]);
            DateTime date;
            DateTime.TryParse(value, out date);
            List<CstmSale> list = (List<CstmSale>)DataSource;
            CstmSale item = list.Where(t => t.SaleDate.Date == date.Date).FirstOrDefault();
            ReportDataSource ds = new ReportDataSource("DataSet1", item.Details);
            e.DataSources.Add(ds);
        }


    }
}
