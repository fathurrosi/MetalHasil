using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using MetalHasil.Dta;
using MetalHasil.Dto;

namespace MetalHasil.v2.Transaction
{
    public partial class frmGenJurnal : Form
    {



        public frmGenJurnal()
        {
            InitializeComponent();

            InitializeBackgroundWorker();
        }

        // Set up the BackgroundWorker object by 
        // attaching event handlers. 
        private void InitializeBackgroundWorker()
        {
            backgroundWorker.WorkerReportsProgress = true;
            backgroundWorker.WorkerSupportsCancellation = true;

            backgroundWorker.DoWork += new DoWorkEventHandler(DoWork);
            backgroundWorker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(RunWorkerCompleted);
            backgroundWorker.ProgressChanged += new ProgressChangedEventHandler(ProgressChanged);
        }

        private void btnGen_Click(System.Object sender, System.EventArgs e)
        {
            // Reset the text in the result label.
            lblProgress.Text = String.Empty;

            // Disable the UpDown control until 
            // the asynchronous operation is done.
            //            this.numericUpDown1.Enabled = false;

            // Disable the Start button until 
            // the asynchronous operation is done.
            this.btnGen.Enabled = false;

            // Enable the Cancel button while 
            // the asynchronous operation runs.
            this.btnCancel.Enabled = true;

            List<object> dataList = new List<object>();
            List<p_account_payable> papList = p_account_payableItem.GetAll();
            dataList.Add(papList);
            List<p_account_recievable> parList = p_account_recievableItem.GetAll();
            dataList.Add(parList);

            // Start the asynchronous operation.
            backgroundWorker.RunWorkerAsync(dataList);
        }

        private void btnCancel_Click(System.Object sender, System.EventArgs e)
        {
            // Cancel the asynchronous operation.
            this.backgroundWorker.CancelAsync();

            // Disable the Cancel button.
            btnCancel.Enabled = false;
        }

        // This event handler is where the actual,
        // potentially time-consuming work is done.
        private void DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            long result = 0;


            e.Result = result;
            if (worker.CancellationPending)
            {
                e.Cancel = true;
            }
            else
            {
                int max = 100;

                List<object> dataList = (List<object>)e.Argument;
                for (int i = 1; i <= max; i++)
                {
                    Thread.Sleep(300);
                    result = i;

                    worker.ReportProgress(i);
                    e.Result = result;
                }
            }


        }

        // This event handler deals with the results of the
        // background operation.
        private void RunWorkerCompleted(
            object sender, RunWorkerCompletedEventArgs e)
        {
            // First, handle the case where an exception was thrown.
            if (e.Error != null)
            {
                MessageBox.Show(e.Error.Message);
            }
            else if (e.Cancelled)
            {
                // Next, handle the case where the user canceled 
                // the operation.
                // Note that due to a race condition in 
                // the DoWork event handler, the Cancelled
                // flag may not have been set, even though
                // CancelAsync was called.
                lblProgress.Text = "Canceled";
            }
            else
            {
                // Finally, handle the case where the operation 
                // succeeded.
                lblProgress.Text = e.Result.ToString();
            }

            // Enable the UpDown control.
            //this.numericUpDown1.Enabled = true;

            // Enable the Start button.
            btnGen.Enabled = true;

            // Disable the Cancel button.
            btnCancel.Enabled = false;
        }

        // This event handler updates the progress bar.
        private void ProgressChanged(object sender,
            ProgressChangedEventArgs e)
        {
            this.progressBar.Value = e.ProgressPercentage;
        }



    }
}
