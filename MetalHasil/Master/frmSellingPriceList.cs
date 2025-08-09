using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetroFramework.Forms;
using MetalHasil.Logic;
using MetalHasil.Dto;
using MetalHasil.Dta;
using Newtonsoft.Json;
using MetalHasil.Logic.Helper;

namespace MetalHasil.v2.Master
{
    public partial class frmSellingPriceList : MasterPage, IMasterHeader, IMasterFooter
    {
        public frmSellingPriceList()
        {
            InitializeComponent();

            //this.KeyPreview = true; this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormKeyDown);
        }

        //private void FormKeyDown(object sender, KeyEventArgs e)
        //{
        //     if (e.Control && e.KeyCode == Keys.Enter)  Add();
        //    else if (e.Alt && e.KeyCode == Keys.Enter) Edit();
        //    else if (e.KeyCode == Keys.Delete) Delete();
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

        public void Search()
        {
            string textToSearch = ctlHeader1.TextToSearch;
            LoadData(textToSearch, ctlFooter1.Offset, ctlFooter1.PageSize);
        }

        void LoadData(string text, int offset, int pageSize)
        {
            grid.Columns.Clear();

            List<CustomerSellingPrice> list = CustomerSellingPriceItem.GetPaging(text, offset, pageSize);

            grid.DataSource = null;

            Construct(list);

            //grid.DataSource = tbl;
            ctlFooter1.TotalRows = CustomerItem.GetRecordCount(text);

        }
        const string dot = "_dot_";
        private void Construct(List<CustomerSellingPrice> list)
        {
            List<string> catalogList = list.Select(t => t.CatalogCode).Distinct().ToList();
            List<string> customerList = list.Select(t => t.CustomerCode).Distinct().ToList();

            grid.ColumnCount = catalogList.Count + 2;

            DataTable dt = new DataTable();
            dt.Columns.Add("CustomerCode");
            dt.Columns.Add("CustomerName");

            int index = 0;
            grid.Columns[index].Name = "colCustomerCode";
            grid.Columns[index].DataPropertyName = "CustomerCode";
            grid.Columns[index].Visible = false;
            index++;

            grid.Columns[index].Name = "colCustomerName";
            grid.Columns[index].DataPropertyName = "CustomerName";
            grid.Columns[index].HeaderText = "Pelanggan";
            grid.Columns[index].Width = 200;


            //create dinamic column
            for (int i = 0; i < catalogList.Count; i++)
            {
                index++;
                string columnName = string.Format("column_____{0}", catalogList[i]).Replace(" ", "_").Replace(".", dot);
                DataColumn column = new DataColumn(columnName);
                column.DataType = System.Type.GetType("System.Decimal");

                //System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
                //this.colAmount.DataPropertyName = "Amount";
                //dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
                //dataGridViewCellStyle3.Format = "n2";
                //this.colAmount.DefaultCellStyle = dataGridViewCellStyle3;
                //this.colAmount.HeaderText = "Hutang Jalan";
                //this.colAmount.Name = "colAmount";
                //this.colAmount.ReadOnly = true;


                dt.Columns.Add(column);

                CustomerSellingPrice catalog = list.Where(t => t.CatalogCode == catalogList[i]).FirstOrDefault();
                grid.Columns[index].Name = columnName;
                grid.Columns[index].DataPropertyName = columnName;
                grid.Columns[index].HeaderText = catalog.CatalogName;
            }

            #region Prepare_Data
            for (int i = 0; i < customerList.Count; i++)
            {
                CustomerSellingPrice customer = list.Where(t => t.CustomerCode == customerList[i]).FirstOrDefault();
                List<CustomerSellingPrice> catalogPerCustomer = list.Where(t => t.CustomerCode == customerList[i]).ToList();
                DataRow row = dt.NewRow();
                row["CustomerCode"] = customer.CustomerCode;
                row["CustomerName"] = customer.CustomerName;

                for (int j = 0; j < catalogList.Count; j++)
                {
                    string catalogCode = string.Format("{0}", catalogList[j]);
                    CustomerSellingPrice catalog = catalogPerCustomer.Where(t => t.CatalogCode == catalogCode).FirstOrDefault();

                    string columnName = string.Format("column_____{0}", catalogList[j]).Replace(" ", "_").Replace(".", dot);

                    row[columnName] = (catalog == null) ? 0 : catalog.Price;
                }

                dt.Rows.Add(row);
            }
            #endregion
            grid.DataSource = dt;
        }

        public override void _Add()
        {
            Add();
        }
        public void Add()
        {
            frmSellingPrice f = new frmSellingPrice();
            f.Text = this.Text;
            f.IsEdit = false;
            if (f.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Search();
            }
        }

        public override void _Edit()
        {
            Edit();
        }
        public void Edit()
        {
            DataGridViewRow vRow = grid.CurrentRow;
            if (vRow == null) return;
            frmSellingPrice f = new frmSellingPrice();
            f.Text = this.Text;

            int Row = grid.CurrentRow.Index;
            int Column = grid.CurrentCell.ColumnIndex;

            string columnName = string.Format("{0}", grid.Columns[Column].DataPropertyName);
            string catalogCode = columnName.Replace("column_____", "").Replace(dot, ".").Replace("_", " ");

            if (Column == 1)
            {
                Utilities.ShowValidation("Harga barang belom dipilih. klik angka dibawah kolom 'Nama Barang' untuk memilih lalu edit))");
                return;
            }

            decimal price = Convert.ToDecimal(grid[Column, Row].Value);
            f.CustomerCode = string.Format("{0}", grid[0, Row].Value);
            f.CatalogCode = catalogCode;
            f.SelectedPrice = price;
            f.IsEdit = true;
            if (f.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Search();
            }
        }

        public override void _Delete()
        {
            Delete();
        }
        public void Delete()
        {
            DataGridViewRow vRow = grid.CurrentRow;
            if (vRow == null) return;
            frmSellingPrice f = new frmSellingPrice();
            f.Text = this.Text;

            int Row = grid.CurrentRow.Index;
            int Column = grid.CurrentCell.ColumnIndex;

            if (Column == 1)
            {
                Utilities.ShowValidation("Harga barang belom dipilih. klik angka dibawah kolom 'Nama Barang' untuk memilih lalu delete))");
                return;
            }

            string columnName = string.Format("{0}", grid.Columns[Column].DataPropertyName);
            string catalogCode = columnName.Replace("column_____", "").Replace(dot, ".").Replace("_", " ");

            decimal price = Convert.ToDecimal(grid[Column, Row].Value);
            string customerCode = string.Format("{0}", grid[0, Row].Value);

            DialogResult dialogResult = MessageBox.Show(string.Format("Anda yakin ingin menghapus ini?"), "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == System.Windows.Forms.DialogResult.Yes)
            {
                CustomerSellingPrice result = CustomerSellingPriceItem.UpdateHarga(customerCode, catalogCode, 0, Utilities.Username);
                if (result != null)
                {
                    Log.Delete(string.Format("{0}-{1}", this.Text, JsonConvert.SerializeObject(result)));
                    Search();
                }
                else
                {
                    Log.Error(string.Format("gagal hapus {0}-{1}", this.Text, JsonConvert.SerializeObject(result)));
                    Utilities.ShowInformation("Ups. Maaf data ini tidak berhasil dihapus.");
                }
            }
        }
        public void Print()
        {
            Excel.GenerateExcelFile(string.Format("Update Harga {0:dd-MMM-yyyy HH-mm-ss}.xls", DateTime.Now).ToUpper()
                 , "HARGA BARANG SELASA PAGI 16-NOV-2021"
                , grid);
        }

        private void frmSellingPriceList_Load(object sender, EventArgs e)
        {
            Search();
        }
    }
}
