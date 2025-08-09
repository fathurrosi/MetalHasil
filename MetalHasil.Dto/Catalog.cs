using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace MetalHasil.Dto
{

    public class Catalog : IDataMapper<Catalog>
    {
        public Catalog() { }
        public override string ToString()
        {
            return Name;
        }
        public string Code { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
        public string Unit { get; set; }
        public string CatalogType { get; set; }
        public string Description { get; set; }
        public string stock_remark { get; set; }
        public string Category { get; set; }
        public decimal bp_1 { get; set; }
        public decimal bp_2 { get; set; }
        public decimal bp_3 { get; set; }
        public decimal bp_4 { get; set; }
        public decimal bp_5 { get; set; }
        public decimal sp_1 { get; set; }
        public decimal sp_2 { get; set; }
        public decimal sp_3 { get; set; }
        public decimal sp_4 { get; set; }
        public decimal sp_5 { get; set; }


        public int qty_1 { get; set; }
        public int qty_2 { get; set; }
        public int qty_3 { get; set; }
        public int qty_4 { get; set; }
        public int qty_5 { get; set; }





        public string CategoryName { get; set; }
        public string UnitName { get; set; }
        public decimal Stock { get; set; }
        public bool IsDeleted { get; set; }
        public Catalog Map(System.Data.IDataReader reader)
        {
            Catalog obj = new Catalog();
            obj.Code = reader["Code"].ToString();
            obj.Name = reader["Name"].ToString();
            obj.Description = reader["Description"].ToString();
            obj.Unit = reader["Unit"].ToString();
            obj.Category = reader["Category"].ToString();
            try
            {

                obj.stock_remark = reader["stock_remark"].ToString();
                obj.CategoryName = reader["CategoryName"].ToString();
                obj.UnitName = reader["UnitName"].ToString();
            }
            catch (Exception)
            {
            }

            obj.CatalogType = string.Format("{0}", reader["CatalogType"]);
            obj.CreatedDate = (reader["CreatedDate"] is System.DBNull) ? new DateTime(1900, 1, 1) : Convert.ToDateTime(reader["CreatedDate"]);
            obj.CreatedBy = reader["CreatedBy"].ToString();
            obj.ModifiedDate = (reader["ModifiedDate"] is System.DBNull) ? (DateTime?)null : Convert.ToDateTime(reader["ModifiedDate"]);
            obj.ModifiedBy = reader["ModifiedBy"].ToString();
            obj.bp_1 = Convert.ToDecimal(reader["bp_1"]);
            obj.bp_2 = Convert.ToDecimal(reader["bp_2"]);
            obj.bp_3 = Convert.ToDecimal(reader["bp_3"]);
            obj.bp_4 = Convert.ToDecimal(reader["bp_4"]);
            obj.bp_5 = Convert.ToDecimal(reader["bp_5"]);
            obj.sp_1 = (reader["sp_1"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["sp_1"]);
            obj.sp_2 = (reader["sp_2"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["sp_2"]);
            obj.sp_3 = (reader["sp_3"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["sp_3"]);
            obj.sp_4 = (reader["sp_4"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["sp_4"]);
            obj.sp_5 = (reader["sp_5"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["sp_5"]);
            obj.Stock = Convert.ToDecimal(reader["Stock"]);

            obj.qty_1 = (reader["qty_1"] is System.DBNull) ? 0 : Convert.ToInt32(reader["qty_1"]);
            obj.qty_2 = (reader["qty_2"] is System.DBNull) ? 0 : Convert.ToInt32(reader["qty_2"]);
            obj.qty_3 = (reader["qty_3"] is System.DBNull) ? 0 : Convert.ToInt32(reader["qty_3"]);
            obj.qty_4 = (reader["qty_4"] is System.DBNull) ? 0 : Convert.ToInt32(reader["qty_4"]);
            obj.qty_5 = (reader["qty_5"] is System.DBNull) ? 0 : Convert.ToInt32(reader["qty_5"]);
            
            obj.IsDeleted = Convert.ToBoolean(reader["IsDeleted"]);
            return obj;
        }
    }

}
