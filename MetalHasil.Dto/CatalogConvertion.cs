using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccessLayer;

namespace MetalHasil.Dto
{
    public class CatalogConvertion : IDataMapper<CatalogConvertion>
    {
        public int id { get; set; }
        public string AsalBarang { get; set; }
        public string MenjadiBarang { get; set; }
        public DateTime created { get; set; }
        public string Created_by { get; set; }
        public string stock_remark { get; set; }

        public string catalog_from { get; set; }
        public string catalog_to { get; set; }
        public decimal catalog_from_stock_before { get; set; }
        public decimal catalog_from_stock_after { get; set; }
        public decimal catalog_to_stock_before { get; set; }
        public decimal catalog_to_stock_after { get; set; }
        public decimal dec_stock { get; set; }
        public decimal inc_stock { get; set; }
        public CatalogConvertion Map(System.Data.IDataReader reader)
        {
            CatalogConvertion obj = new CatalogConvertion();
            obj.id = (reader["id"] is System.DBNull) ? 0 : Convert.ToInt32(reader["id"]);
            obj.AsalBarang = string.Format("{0}", reader["AsalBarang"]);
            obj.MenjadiBarang = string.Format("{0}", reader["MenjadiBarang"]);
            obj.Created_by = string.Format("{0}", reader["Created_by"]);
            obj.stock_remark = string.Format("{0}", reader["stock_remark"]);

            obj.catalog_from = string.Format("{0}", reader["catalog_from"]);
            obj.catalog_to = string.Format("{0}", reader["catalog_to"]);

            obj.created = (reader["created"] is System.DBNull) ? new DateTime(1900, 1, 1) : Convert.ToDateTime(reader["created"]);
            obj.inc_stock = (reader["inc_stock"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["inc_stock"]);

            obj.catalog_from_stock_before = (reader["catalog_from_stock_before"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["catalog_from_stock_before"]);
            obj.catalog_from_stock_after = (reader["catalog_from_stock_after"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["catalog_from_stock_after"]);
            obj.catalog_to_stock_before = (reader["catalog_to_stock_before"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["catalog_to_stock_before"]);
            obj.catalog_to_stock_after = (reader["catalog_to_stock_after"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["catalog_to_stock_after"]);
            obj.dec_stock = (reader["dec_stock"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["dec_stock"]);
            return obj;
        }
    }
}
