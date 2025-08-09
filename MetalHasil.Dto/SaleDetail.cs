using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MetalHasil.Dto
{

    public class TotalSales : IDataMapper<TotalSales>
    {
        public int CatalogID { get; set; }
        public decimal Total { get; set; }

        public TotalSales Map(System.Data.IDataReader reader)
        {
            TotalSales obj = new TotalSales();
            obj.CatalogID = Convert.ToInt32(reader["CatalogID"]);
            obj.Total = (reader["TotalSale"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["TotalSale"]);
            return obj;
        }
    }

    public class SaleDetail : IDataMapper<SaleDetail>
    {
        public Guid UniqueID { get; set; }
        public int ID { get; set; }
        public string SaleNo { get; set; }
        public string CatalogName { get; set; }
        public string Catalog { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public decimal Qty { get; set; }
        public decimal TotalPrice { get; set; }
        public string Unit { get; set; }
        public string UnitName { get; set; }
        public int Sequence { get; set; }
        public bool IsMin { get; set; }
        public bool IsMax { get; set; }

        public decimal MinQty { get; set; }
        public decimal MaxQty { get; set; }
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public SaleDetail Map(System.Data.IDataReader reader)
        {
            SaleDetail obj = new SaleDetail();
            obj.ID = Convert.ToInt32(reader["ID"]);
            obj.CatalogName = reader["CatalogName"].ToString();
            obj.Unit = reader["Unit"].ToString();
            obj.UnitName = reader["UnitName"].ToString();
            obj.SaleNo = reader["SaleNo"].ToString();
            obj.Catalog = string.Format("{0}", reader["Catalog"]);
            obj.Price = (reader["Price"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["Price"]);
            obj.Discount = (reader["Discount"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["Discount"]);
            obj.Qty = (reader["Qty"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["Qty"]);
            obj.TotalPrice = (reader["TotalPrice"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["TotalPrice"]);
            obj.Sequence = (reader["Sequence"] is System.DBNull) ? 0 : Convert.ToInt32(reader["Sequence"]);           

            return obj;
        }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Dto.Catalog Item { get; set; }
    }

}
