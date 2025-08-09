using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Logic;

namespace MetalHasil.v2.Control
{
    public partial class ctlTransButton : UserControl
    {
        private bool _SaveButtonEnabled = true;

        public bool SaveButtonEnabled
        {
            get { return _SaveButtonEnabled; }
            set
            {
                _SaveButtonEnabled = value;
                btnSave.Enabled = _SaveButtonEnabled;
            }
        }

        private bool _SaveButtonVisible = true;

        public bool SaveButtonVisible
        {
            get { return _SaveButtonVisible; }
            set
            {
                _SaveButtonVisible = value;
                btnSave.Visible = _SaveButtonVisible;
            }
        }


        private bool _CancelButtonEnabled = true;

        public bool CancelButtonEnabled
        {
            get { return _CancelButtonEnabled; }
            set
            {
                _CancelButtonEnabled = value;
                btnCancel.Enabled = _CancelButtonEnabled;
            }
        }


        public ctlTransButton()
        {
            InitializeComponent();
        }

        private Form GetActiveForm(System.Windows.Forms.Control ctl)
        {
            if (ctl is Form)
                return (Form)ctl;
            else
                return GetActiveForm(ctl.Parent);
        }

        private void btn_Click(object sender, EventArgs e)
        {

            Form form = GetActiveForm(this.Parent);
            ITransButton master = (ITransButton)form;
            if (master != null)
            {
                Button btn = (Button)sender;
                switch (btn.Name)
                {
                    case "btnSave":
                        if (master.IsValid())
                        {
                            master.Save();
                            btnCancel.Text = "Close";
                        }
                        break;
                    case "btnCancel":
                        master.Cancel();
                        break;
                    default:
                        break;
                }
            }
        }

        private void ctlTransButton_Load(object sender, EventArgs e)
        {
            btnSave.Text = SaveButtonText;
            btnCancel.Text = CancelButtonText;
        }

        private string _SaveButtonText = "Save";

        public string SaveButtonText
        {
            get { return _SaveButtonText == null ? "Save" : _SaveButtonText; }
            set { _SaveButtonText = value; }
        }

        private string _CancelButtonText = "Cancel";

        public string CancelButtonText
        {
            get { return _CancelButtonText == null ? "Cancel" : _CancelButtonText; }
            set { _CancelButtonText = value; }
        }
    }
}
