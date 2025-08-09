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

namespace MetalHasil.v2.Master
{
    public partial class frmCategoryUpdate : MasterPage, ITransButton
    {

        public frmCategoryUpdate()
        {
            InitializeComponent();
            //this.KeyPreview = true; this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
            txtMinus.KeyPress += new KeyPressEventHandler(tb_KeyPress);
            txtMinus.Enter += new EventHandler(tb_Enter);
            txtMinus.Leave += new EventHandler(tb_Leave);

            txtPlus.KeyPress += new KeyPressEventHandler(tb_KeyPress);
            txtPlus.Enter += new EventHandler(tb_Enter);
            txtPlus.Leave += new EventHandler(tb_Leave);

            txtMinus.Enabled = false;
            txtPlus.Enabled = false;
            txtMinus.Text = "0";
            txtPlus.Text = "0";

            rbPlus.Checked = true;

        }
        //private void FormKeyDown(object sender, KeyEventArgs e)
        //{
        //    //if (e.Modifiers == Keys.Control && e.KeyCode == Keys.Enter) Add();
        //    ////else 
        //    if (e.KeyCode == Keys.Enter) Save();
        //    //else if (e.Alt && e.KeyCode == Keys.Enter) Edit();
        //    //else if (e.KeyCode == Keys.Delete) Delete();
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
        void tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Utilities.IsValidNumberWithComma(sender, e.KeyChar))
            {
                e.Handled = true;
            }
        }

        void tb_Enter(object sender, EventArgs e)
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
                tb.Text = Utilities.CorrectFormat(tb.Text);
            }
        }

        public bool IsValid()
        {
            return true;
        }

        public override void _Save()
        {
            Save();
        }

        public void Save()
        {
            try
            {


                decimal plus = Utilities.ToDecimal(txtPlus.Text);
                decimal minus = Utilities.ToDecimal(txtMinus.Text);

                if (plus == 0 && minus == 0)
                {
                    Utilities.ShowValidation("Masukan harga yang benar");
                    return;
                }

                if (UpdateAll)
                {
                    ctlTransButton1.SaveButtonEnabled = false;
                    //txtInfo.Text = "Proses dimulai..";
                    Category cat = CategoryItem.GetByCode(Code);
                    if (cat == null)
                    {
                        Utilities.ShowValidation("Produk tidak ditemukan");
                        return;
                    }
                    List<Catalog> items = CatalogItem.GetByCategory(Code);
                    if (items.Count == 0)
                    {
                        Utilities.ShowValidation("Produk tidak ditemukan");
                        return;
                    }
                    foreach (Catalog item in items)
                    {
                        item.bp_1 += plus;
                        item.bp_2 += plus;
                        item.bp_3 += plus;
                        item.bp_4 += plus;
                        item.bp_5 += plus;

                        item.bp_1 -= minus;
                        item.bp_2 -= minus;
                        item.bp_3 -= minus;
                        item.bp_4 -= minus;
                        item.bp_5 -= minus;
                        item.ModifiedBy = Utilities.Username;
                        //txtInfo.Text = string.Format("{0} sedang di update..", item.CategoryName);
                        CatalogItem.Update(item);
                    }


                    if (plus > 0) cat.Description = string.Format("Tambah harga barang {0:N2} berhasil.", plus);
                    else if (minus > 0) cat.Description = string.Format("Kurangi harga barang {0:N2} berhasil", minus);
                    CategoryItem.Save(cat);
                    //txtInfo.Text = "Selesai";
                    Utilities.ShowValidation("Update harga berhasil");
                }
                else
                {
                    Catalog item = CatalogItem.GetByCode(Code);
                    if (item == null)
                    {
                        Utilities.ShowValidation("Produk tidak ditemukan");
                        return;
                    }
                    item.bp_1 += plus;
                    item.bp_2 += plus;
                    item.bp_3 += plus;
                    item.bp_4 += plus;
                    item.bp_5 += plus;

                    item.bp_1 -= minus;
                    item.bp_2 -= minus;
                    item.bp_3 -= minus;
                    item.bp_4 -= minus;
                    item.bp_5 -= minus;
                    item.ModifiedBy = Utilities.Username;
                    CatalogItem.Update(item);
                    Utilities.ShowValidation("Update harga berhasil");
                }
                DialogResult = System.Windows.Forms.DialogResult.OK;
            }
            catch (Exception)
            {
                Utilities.ShowValidation("Update harga gagal");
            }
            finally
            {
                ctlTransButton1.SaveButtonEnabled = true;
            }
        }

        public void Cancel()
        {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void rb_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb.Text == "+")
            {
                txtMinus.Enabled = !rb.Checked;
                txtMinus.Text = "0";
                txtPlus.Enabled = rb.Checked;
            }
            else
            {
                txtMinus.Enabled = rb.Checked;
                txtPlus.Enabled = !rb.Checked;
                txtPlus.Text = "0";
            }
        }



        public string Code { get; set; }
        public bool UpdateAll { get; set; }

        private void frmCategoryUpdate_Load(object sender, EventArgs e)
        {
            if (UpdateAll)
            {
                Category cat = CategoryItem.GetByCode(Code);
                if (cat != null)
                {
                    txtKode.Text = cat.Code;
                    txtKode.Enabled = false;
                    txtName.Text = cat.Name;
                    txtName.Enabled = false;
                }
            }
            else
            {
                Catalog item = CatalogItem.GetByCode(Code);
                if (item != null)
                {
                    txtKode.Text = item.Code;
                    txtKode.Enabled = false;
                    txtName.Text = item.Name;
                    txtName.Enabled = false;
                }
            }
        }
    }
}
