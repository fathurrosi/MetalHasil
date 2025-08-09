using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccessLayer;

namespace MetalHasil.Dto
{

    public class Jurnal : IDataMapper<Jurnal>
    {
        public int No { get; set; }
        public DateTime TransDate { get; set; }
        public string Tanggal { get; set; }
        public string Keterangan { get; set; }
        public decimal Pengeluaran { get; set; }
        public decimal Pemasukan { get; set; }
        public decimal SaldoAwal { get; set; }
        public decimal SaldoSekarang { get; set; }

        public Jurnal Map(System.Data.IDataReader reader)
        {
            Jurnal obj = new Jurnal();
            obj.No = Convert.ToInt32(reader["Nomor"]);
            obj.TransDate = Convert.ToDateTime(reader["TransDate"]);
            obj.Tanggal = string.Format("{0}", reader["Tanggal"]);
            obj.Keterangan = string.Format("{0}", reader["Keterangan"]);
            obj.Pengeluaran = (reader["Pengeluaran"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["Pengeluaran"]);
            obj.Pemasukan = (reader["Pemasukan"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["Pemasukan"]);
            obj.SaldoAwal = (reader["SaldoAwal"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["SaldoAwal"]);
            obj.SaldoSekarang = (reader["SaldoSekarang"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["SaldoSekarang"]);
            return obj;
        }
    }

    public class CstmPurchase
    {
        public CstmPurchase()
        {
        }
        public CstmPurchase(DateTime date, List<CstmPurchaseDetail> detail)
        {
            this.PurchaseDate = date;
            this.Details = detail;
            this.TotalQty = detail.Sum(t => t.Qty);
            this.TotalPrice = detail.Sum(t => t.Price);
            this.TotalPurchase = detail.Sum(t => t.Qty * t.Price);
        }

        public decimal TotalQty { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalPurchase { get; set; }
        public DateTime PurchaseDate { get; set; }
        public List<CstmPurchaseDetail> Details { get; set; }
    }


    public class CstmPurchaseDetail : IDataMapper<CstmPurchaseDetail>
    {

        public DateTime PurchaseDate { get; set; }
        public DateTime PurchaseTime { get; set; }
        public string PurchaseNo { get; set; }
        public string CustomerName { get; set; }
        public string Notes { get; set; }
        public string CatalogName { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal Qty { get; set; }
        public decimal TotalPrice { get { return Qty * Price; } }
        public CstmPurchaseDetail Map(System.Data.IDataReader reader)
        {
            CstmPurchaseDetail obj = new CstmPurchaseDetail();
            obj.PurchaseDate = Convert.ToDateTime(reader["DATEONLY"]);
            obj.PurchaseTime = Convert.ToDateTime(reader["TIMEONLY"]);
            obj.PurchaseNo = string.Format("{0}", reader["PurchaseNo"]);
            obj.CustomerName = string.Format("{0}", reader["CustomerName"]);
            obj.CatalogName = string.Format("{0}", reader["CatalogName"]);
            obj.Price = (reader["Price"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["Price"]);
            obj.Qty = (reader["Qty"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["Qty"]);
            return obj;
        }
    }


    public class CstmSale
    {
        public CstmSale()
        {
        }
        public CstmSale(DateTime date, List<CstmSaleDetail> detail)
        {
            this.SaleDate = date;
            this.Details = detail;
            this.TotalQty = detail.Sum(t => t.Qty);
            this.TotalPrice = detail.Sum(t => t.Price);
            this.TotalSale = detail.Sum(t => t.Qty * t.Price);
        }
        public decimal TotalSale { get; set; }
        public decimal TotalQty { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime SaleDate { get; set; }
        public List<CstmSaleDetail> Details { get; set; }
    }
    public class CstmSaleDetail : IDataMapper<CstmSaleDetail>
    {

        public DateTime SaleDate { get; set; }
        public DateTime SaleTime { get; set; }
        public string SaleNo { get; set; }
        public string CustomerName { get; set; }
        public string Notes { get; set; }
        public string CatalogName { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal Qty { get; set; }
        public decimal TotalPrice { get { return Qty * Price; } }
        public CstmSaleDetail Map(System.Data.IDataReader reader)
        {
            CstmSaleDetail obj = new CstmSaleDetail();
            obj.SaleDate = Convert.ToDateTime(reader["DATEONLY"]);
            obj.SaleTime = Convert.ToDateTime(reader["TIMEONLY"]);
            obj.SaleNo = string.Format("{0}", reader["SaleNo"]);
            obj.CustomerName = string.Format("{0}", reader["CustomerName"]);
            obj.CatalogName = string.Format("{0}", reader["CatalogName"]);
            obj.Price = (reader["Price"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["Price"]);
            obj.Qty = (reader["Qty"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["Qty"]);
            return obj;
        }
    }
}
