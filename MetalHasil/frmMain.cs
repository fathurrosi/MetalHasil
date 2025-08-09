using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetalHasil.Logic;
using System.Globalization;
using System.Threading;
using System.IO;
using MetalHasil.Dta;
using MetalHasil.Dto;
using MetalHasil.Logic.Helper;
using MetalHasil.v2.Master;
using MetalHasil.v2.Transaction;
using MetalHasil.v2.Report;
using MetalHasil.v2.Transaction.Tools;
using MetalHasil.v2.Setting;
namespace MetalHasil.v2
{
    public partial class frmMain : Form
    {
        //MetalHasil.Logic.Log log = MetalHasil.Logic.Log.CreateInstance();
        public frmMain()
        {
            InitializeComponent();
            Utilities.Clear();

            //toolStripStatusLabel.Text = "Ctrl + Enter =Tambah, F2=Edit, Delete=Hapus, Escape=Tutup, Ctl + S= Simpan, Ctrl + Shft + Enter=Bayar";
        }

        Form GetInstance(string formName)
        {
            Form activeForm = null;
            //MetalHasil.Logic.Log log = MetalHasil.Logic.Log.CreateInstance();
            CategoryParent cpItem = CategoryParentItem.GetDefault();
            switch (formName.ToLower().Trim())
            {
                case "logout":
                    Log.Info("Logout");
                    Application.Restart();
                    break;
                case "exit": ;
                    Log.Info("Close");
                    Application.Exit();
                    break;
                case "profile":
                    activeForm = new frmCompanyProfile();

                    break;
                case "convert": activeForm = new frmDaftarKonversi(); break;
                case "catalog_stock":
                    {
                        activeForm = new frmStock();
                        if (cpItem.Code == Config.GetApplicationCode())
                            activeForm = new MetalHasil.v2.Transaction.Store.frmStock();
                        break;
                    }
                case "update_harga": activeForm = new frmSellingPriceList(); break;
                case "supplier":
                    {
                        activeForm = new frmSupplierList();
                        if (cpItem.Code == Config.GetApplicationCode())
                            activeForm = new MetalHasil.v2.Master.Store.frmSupplierList();
                        break;
                    }
                case "menu": activeForm = new frmMenuList(); break;
                case "user": activeForm = new frmUserList(); break;
                case "role": activeForm = new frmRoleList(); break;
                case "privilege": activeForm = new frmPrivilege(); break;
                case "customer":
                    {
                        activeForm = new frmCustomerList();
                        if (cpItem.Code == Config.GetApplicationCode())
                            activeForm = new MetalHasil.v2.Master.Store.frmCustomerList();
                        break;
                    }
                case "category":
                    activeForm = new frmCategoryList();
                    if (cpItem.Code == Config.GetApplicationCode())
                        activeForm = new MetalHasil.v2.Master.Store.frmCategoryList();
                    break;
                case "catalog":
                    if (cpItem.Code == Config.GetApplicationCode())
                        activeForm = new MetalHasil.v2.Master.Store.frmCatalogList();
                    else activeForm = new frmCatalogList();
                    break;
                case "unit": activeForm = new frmUnitList(); break;
                case "t_purchase_list":
                    {
                        activeForm = new frmPurchaseList();
                        if (cpItem.Code == Config.GetApplicationCode())
                            activeForm = new MetalHasil.v2.Transaction.Store.frmPurchaseList();
                        break;
                    }
                case "t_purchase":
                    {
                        activeForm = new frmPurchase();
                        if (cpItem.Code == Config.GetApplicationCode())
                            activeForm = new MetalHasil.v2.Transaction.Store.frmPurchase();
                        break;
                    }
                case "t_sale":
                    activeForm = new MetalHasil.v2.Transaction.frmSale();
                    if (cpItem.Code == Config.GetApplicationCode())
                        activeForm = new MetalHasil.v2.Transaction.Store.frmSale();
                    break;
                case "t_sale_list":
                    if (cpItem.Code == Config.GetApplicationCode())
                        activeForm = new MetalHasil.v2.Transaction.Store.frmSaleList();
                    else
                        activeForm = new MetalHasil.v2.Transaction.frmSaleList();
                    break;
                case "supplier_account_payable": activeForm = new frmSupplierAccountPayableList(); break;
                case "supplier_account_receivable": activeForm = new frmSupplierAccountReceivableList(); break;
                case "customer_account_payable": activeForm = new frmCustomerAccountPayableList(); break;
                case "customer_account_receivable": activeForm = new frmCustomerAccountReceivableList(); break;
                case "sales_report": activeForm = new frmSalesReport(); break;
                case "purchase_report": activeForm = new frmPurchaseReport(); break;
                case "reprint": activeForm = new frmPrint(); break;
                case "reprint_b":
                    {
                        activeForm = new frmPrintReport();
                        if (cpItem.Code == Config.GetApplicationCode())
                            activeForm = new frmPrintPurchaseReport();
                        break;
                    }

                case "printer": activeForm = new frmTerminal(); break;
                case "driver": activeForm = new frmDriverList(); break;
                case "vehicle": activeForm = new frmVehicleList(); break;
                case "mandor": activeForm = new frmMandorList(); break;
                case "sales": activeForm = new frmSalesList(); break;
                case "return_s": activeForm = new frmSaleReturnList(); break;
                case "laba-rugi": activeForm = new frmRugiLaba(); break;
                case "laba-kotor": activeForm = new frmRugiLaba(); break;

                case "jurnal":
                    {
                        frmReportViewerWithRange frm = new frmReportViewerWithRange();
                        frm.RptType = ReportType.Jurnal;
                        frm.ReportPath = string.Format("{0}\\Report\\File\\rptJurnal.rdlc", Directory.GetCurrentDirectory());
                        activeForm = frm;
                        break;
                    }
                default:
                    break;
            }

            if (activeForm != null)
            {
                foreach (Form f in this.MdiChildren)
                {
                    if (f.Name == activeForm.Name)
                    {
                        activeForm = f;
                        break;
                    }
                }
            }

            return activeForm;
        }

        void OnClick(object sender, EventArgs e)
        {
            try
            {
                ToolStripDropDownItem item = (ToolStripDropDownItem)sender;
                Form[] forms = this.MdiChildren;
                foreach (Form _form in forms)
                {
                    _form.Close();
                }
                Form form = GetInstance(item.Name);
                if (form == null)
                {
                    string reportPath = Directory.GetCurrentDirectory();
                    Report.frmReportViewer rptViewer = null;
                    Report.frmReportViewerWithRange rptViewerRange = null;
                    switch (item.Name.ToLower().Trim())
                    {

                        case "salesreport":
                            var report = new frmSalesReport();
                            report.Show();
                            break;

                        default:
                            rptViewer = null;
                            break;
                    }

                    if (rptViewer != null)
                    {
                        Log.Info(string.Format("{0} opened {1} report", Utilities.Username, rptViewer.ReportName));
                    }
                    else if (rptViewerRange != null)
                    {
                        Log.Info(string.Format("{0} opened {1} report", Utilities.Username, rptViewerRange.ReportName));
                    }
                }
                else
                {
                    Log.Info(string.Format("{0} opened {1} form", Utilities.Username, item.Text));
                    if (item.Name.ToLower() == "profile" || item.Name.ToLower() == "printer")
                    //if (item.Name.ToLower() == "profile")
                    {
                        form.Text = item.Text.Trim();
                        form.Tag = item.Tag;
                        form.ShowDialog();
                    }
                    else
                    {
                        form.Text = item.Text.Trim();
                        form.MdiParent = this;
                        form.Tag = item.Tag;
                        form.WindowState = FormWindowState.Maximized;
                        form.Show();
                    }
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                Utilities.ShowInformation(ex.ToString());
            }
        }

        private Keys GetTheKey(bool isCtrl, bool isShift, bool isAlt, string parameter)
        {
            Keys key = (Keys)Enum.Parse(typeof(Keys), parameter, true);
            Keys result = Keys.None;

            if (isCtrl)
            {
                result = Keys.Control;
            }

            if (isAlt)
            {
                result = (result != Keys.None) ? result | Keys.Alt : Keys.Alt;
            }

            if (isShift)
            {
                result = (result != Keys.None) ? result | Keys.Shift : Keys.Shift;
            }

            if (result != Keys.None && !string.IsNullOrEmpty(parameter))
            {
                result = (result != Keys.None) ? result | key : key;
            }
            //else
            //{
            //    result = key;
            //}
            return result;
        }
        string AddSpace(string text)
        {
            int length = 50;
            int count = length - text.Length;
            for (int i = 0; i < count; i++)
            {
                text += " ";
            }
            return text;
        }


        private Image GetImage(string code)
        {
            Image image = null;
            switch (code.ToLower())
            {
                case "profile": image = global::MetalHasil.v2.Properties.Resources.logo; break;

                case "report": image = global::MetalHasil.v2.Properties.Resources.laporan; break;
                case "purchase_report": image = global::MetalHasil.v2.Properties.Resources.rpt; break;
                case "sales_report": image = global::MetalHasil.v2.Properties.Resources.report2; break;
                case "jurnal": image = global::MetalHasil.v2.Properties.Resources.report3; break;
                case "supplier_account_payable": image = global::MetalHasil.v2.Properties.Resources.hutang; break;
                case "customer_account_receivable": image = global::MetalHasil.v2.Properties.Resources.piutang; break;
                case "customer_account_payable": image = global::MetalHasil.v2.Properties.Resources.hutang; break;
                case "supplier_account_receivable": image = global::MetalHasil.v2.Properties.Resources.piutang; break;

                case "t_purchase_parent": image = global::MetalHasil.v2.Properties.Resources.pembelian; break;
                case "t_purchase": image = global::MetalHasil.v2.Properties.Resources.pembelian1; break;
                case "t_purchase_list": image = global::MetalHasil.v2.Properties.Resources.pembelian2; break;
                case "t_sale_parent": image = global::MetalHasil.v2.Properties.Resources.penjualan; break;
                case "update_harga": image = global::MetalHasil.v2.Properties.Resources.uang; break;
                case "tools": image = global::MetalHasil.v2.Properties.Resources.trans; break;

                case "um": image = global::MetalHasil.v2.Properties.Resources.users1; break;
                case "unit": image = global::MetalHasil.v2.Properties.Resources.unit; break;
                case "user": image = global::MetalHasil.v2.Properties.Resources.singleuser; break;
                case "menu": image = global::MetalHasil.v2.Properties.Resources.menu; break;
                case "role": image = global::MetalHasil.v2.Properties.Resources.role; break;
                case "privilege": image = global::MetalHasil.v2.Properties.Resources.privilege; break;
                case "transaction": image = global::MetalHasil.v2.Properties.Resources.transaction; break;
                case "generate_hpp": image = global::MetalHasil.v2.Properties.Resources.hpp; break;
                case "t_sale": image = global::MetalHasil.v2.Properties.Resources.sale; break;
                case "t_sale_list": image = global::MetalHasil.v2.Properties.Resources.salelist; break;
                case "convert": image = global::MetalHasil.v2.Properties.Resources.reconcile; break;
                case "catalog_stock": image = global::MetalHasil.v2.Properties.Resources.stock; break;
                case "stock_list_per_supplier": image = global::MetalHasil.v2.Properties.Resources.supplierlist; break;
                case "input_stock": image = global::MetalHasil.v2.Properties.Resources.input; break;
                case "stock_detail_update": image = global::MetalHasil.v2.Properties.Resources.edit; break;
                //case "catalog": image =  global::MetalHasil.v2.Properties.Resources.catalog; break;
                case "customer": image = global::MetalHasil.v2.Properties.Resources.customers; break;
                case "supplier": image = global::MetalHasil.v2.Properties.Resources.supplier; break;

                case "customer_parent": image = global::MetalHasil.v2.Properties.Resources.customers; break;
                case "supplier_parent": image = global::MetalHasil.v2.Properties.Resources.supplier; break;
                case "master": image = global::MetalHasil.v2.Properties.Resources.master; break;
                case "logout": image = global::MetalHasil.v2.Properties.Resources.logout; break;
                case "exit": image = global::MetalHasil.v2.Properties.Resources.exit; break;
                case "file": image = global::MetalHasil.v2.Properties.Resources.file; break;
                case "catalog": image = global::MetalHasil.v2.Properties.Resources.catalog; break;
                case "reprint": image = global::MetalHasil.v2.Properties.Resources.printer1; break;
                case "reprint_b": image = global::MetalHasil.v2.Properties.Resources.printer1; break;
                case "category": image = global::MetalHasil.v2.Properties.Resources.barang; break;
                case "settings": image = global::MetalHasil.v2.Properties.Resources.gear; break;
                case "printer": image = global::MetalHasil.v2.Properties.Resources.report_setting; break;
                case "vehicle": image = global::MetalHasil.v2.Properties.Resources.vehicle; break;
                case "driver": image = global::MetalHasil.v2.Properties.Resources.driverList; break;
                case "sales": image = global::MetalHasil.v2.Properties.Resources.supplierlist; break;
                case "mandor": image = global::MetalHasil.v2.Properties.Resources.mandor; break;
                case "personel": image = global::MetalHasil.v2.Properties.Resources.personel; break;
                default: image = global::MetalHasil.v2.Properties.Resources.graphic_report; break;


            }
            return image;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            menuStrip.Items.Clear();
            try
            {
                List<MetalHasil.Dto.Menu> list = MetalHasil.Dta.MenuItem.GetMenus();
                Utilities.PrivilegeList = PrivilegeItem.GetByUsername(Utilities.Username);
                for (int i = 0; i < list.Count; i++)
                {
                    Privilege prev = Utilities.PrivilegeList.Where(t => t.MenuID == list[i].ID).FirstOrDefault();
                    list[i].Enabled = prev == null ? false : prev.AllowRead;
                }

                List<MetalHasil.Dto.Menu> parentList = list.Where(t => t.ParentID == 0).OrderBy(t => t.Sequence).ToList();
                parentList.ForEach(t =>
                {
                    ToolStripMenuItem parent = new ToolStripMenuItem();
                    //MessageBox.Show(t.Name);
                    parent.Name = t.Code;
                    parent.Text = t.Name;
                    parent.Image = GetImage(t.Code);
                    parent.Enabled = t.Enabled;
                    parent.ToolTipText = t.Description;
                    parent.Tag = t;

                    if (list.Where(t1 => t1.ParentID == t.ID).Count() > 0)
                        LoadMenu(parent, list, t.ID);
                    else
                        parent.Click += new EventHandler(OnClick);

                    menuStrip.Items.Add(parent);
                });

            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
            }
        }

        void LoadMenu(ToolStripMenuItem tMenuItem, List<MetalHasil.Dto.Menu> list, int parentID)
        {
            list.Where(t => t.ParentID == parentID).OrderBy(t => t.Sequence).ToList().ForEach(t =>
            {
                try
                {
                    string shortcut = t.Shortcut.Trim().ToUpper();
                    string ShortcutKeyDisplayString = string.Empty;
                    ShortcutKeyDisplayString += t.Ctrl ? "Ctrl+" : "";
                    ShortcutKeyDisplayString += t.Alt ? "Alt+" : "";
                    ShortcutKeyDisplayString += t.Shift ? "Shift+" : "";
                    if (!string.IsNullOrEmpty(shortcut)) ShortcutKeyDisplayString += shortcut;
                    else if (!string.IsNullOrEmpty(ShortcutKeyDisplayString)) ShortcutKeyDisplayString = ShortcutKeyDisplayString.Substring(0, ShortcutKeyDisplayString.Length - 2);
                    
                    ToolStripMenuItem child = new ToolStripMenuItem();
                    child.Name = t.Code;
                    child.Text = AddSpace(t.Name);
                    child.ToolTipText = t.Description;
                    child.Image = GetImage(t.Code);
                    child.Enabled = t.Enabled;
                    child.Tag = t;
                    if (list.Where(t1 => t1.ParentID == t.ID).Count() > 0) LoadMenu(child, list, t.ID);
                    else
                    {
                        child.Click += new EventHandler(OnClick);
                        if (ShortcutKeyDisplayString.Length > 0)
                        {
                            //child.ShortcutKeyDisplayString = ShortcutKeyDisplayString;
                            child.ShowShortcutKeys = true;
                            child.ShortcutKeys = GetTheKey(t.Ctrl, t.Shift, t.Alt, shortcut);
                        }
                    }
                    tMenuItem.DropDownItems.Add(child);

                }
                catch (Exception ex)
                {
                    Log.Error(ex.ToString());
                }
            });
        }
        //private void frmMain_KeyDown(object sender, KeyEventArgs e)
        //{
        //    string test = ((char)e.KeyValue).ToString();
        //    if (e.Alt == true && e.Control && e.Shift && e.KeyCode == Keys.F1)
        //    {
        //        MessageBox.Show(e.KeyCode.ToString());
        //    }
        //}

    }
}
