using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Dto;
using MetalHasil.Dta;
using MetalHasil.Logic;
using System.Threading;

namespace MetalHasil.v2.Report
{
    public partial class frmRugiLaba : Form
    {
        public frmRugiLaba()
        {
            InitializeComponent();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(string.Format("Apakah anda yakin ingin membuat laporan laba kotor dimulai dari tanggal {0:dd-MMM-yyyy} hingga tanggal {1:dd-MMM-yyyy}?", dtStart.Value.Date, dtEnd.Value.Date), "Result Information", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (result == System.Windows.Forms.DialogResult.Yes)
            {
                txtProgress.Text = "Please waiiiittt...!!";
                progressStatus.UseWaitCursor = true;

                bgWorker.WorkerSupportsCancellation = true;
                bgWorker.WorkerReportsProgress = true;

                int totalDays = (dtEnd.Value.Date - dtStart.Value.Date).Days;
                DataToProgress obj = new DataToProgress();
                obj.TotalDataToProccess = totalDays;

                bgWorker.RunWorkerAsync(obj);
            }

        }

        private void frmRugiLaba_Load(object sender, EventArgs e)
        {
            dtStart.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtEnd.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            List<Catalog> catalogList = CatalogItem.GetAll();
            catalogList.Insert(0, new Catalog());
            cboCatalog.DataSource = catalogList.OrderBy(t => t.Name).ToList();
            cboCatalog.DisplayMember = "Name";
            cboCatalog.ValueMember = "Code";
        }


        private void bgWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            DataToProgress obj = (DataToProgress)e.Argument;
            int total = obj.TotalDataToProccess;

            for (int i = 0; i < total; i++)
            {
                decimal progress = (((decimal)(i + 1)) / total) * 100;
                worker.ReportProgress((int)progress, string.Format("testing progress {0} ", i));
                Thread.Sleep(1000);
            }

        }

        private void bgWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            txtProgress.Text = string.Format("{0}% - {1}", e.ProgressPercentage, e.UserState.ToString());
            progressStatus.Value = e.ProgressPercentage;
        }

        private void bgWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            progressStatus.UseWaitCursor = false;
            btnGenerate.Enabled = false;
            if (e.Error != null)
            {
                btnGenerate.Enabled = true;
                MessageBox.Show("Error: " + e.Error.Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (e.Cancelled)
            {
                btnGenerate.Enabled = true;
                MessageBox.Show("Word counting canceled.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                btnGenerate.Enabled = true;
                MessageBox.Show("Finished", "Result Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            progressStatus.UseWaitCursor = false;
            txtProgress.Text = "Finished!";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            bgWorker.CancelAsync();
        }
    }
}
