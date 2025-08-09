using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Text;

namespace MetalHasil.Dto
{
    public class CustomerSellingPrice : IDataMapper<CustomerSellingPrice>
    {

        public string CustomerCode { get; set; }
        public string CatalogCode { get; set; }

        public string CustomerName { get; set; }
        public string CatalogName { get; set; }

        public DateTime Created { get; set; }
        public string CreatedBy { get; set; }

        public decimal Price { get; set; }

        public CustomerSellingPrice Map(System.Data.IDataReader reader)
        {
            CustomerSellingPrice obj = new CustomerSellingPrice();
            obj.CustomerCode = string.Format("{0}", reader["CustomerCode"]);
            obj.CatalogCode = string.Format("{0}", reader["CatalogCode"]);


            obj.CustomerName = string.Format("{0}", reader["CustomerName"]);
            obj.CatalogName = string.Format("{0}", reader["CatalogName"]);

            obj.Created = (reader["Created"] is System.DBNull) ? new DateTime(1900, 1, 1) : Convert.ToDateTime(reader["Created"]);
            obj.CreatedBy = reader["CreatedBy"].ToString();
            obj.Price = (reader["Price"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["Price"]);

            return obj;
        }
    }

    public class Customer : IDataMapper<Customer>
    {
        public Customer() { }
        public Customer(string code, string fullname)
        {
            this.Code = code;
            this.Name = fullname;
        }

        public string Class { get; set; }
        public string Code { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string Phone { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }

        public decimal Hutang { get; set; }
        public decimal PiutangJalan { get; set; }
        public decimal PiutangCicil { get; set; }

        public Customer Map(System.Data.IDataReader reader)
        {
            Customer obj = new Customer();
            obj.Code = reader["Code"].ToString();
            obj.Name = reader["Name"].ToString();
            obj.Address = reader["Address"].ToString();
            obj.Phone = reader["Phone"].ToString();
            obj.CreatedDate = Convert.ToDateTime(reader["CreatedDate"]);
            obj.CreatedBy = reader["CreatedBy"].ToString();
            obj.ModifiedDate = (reader["ModifiedDate"] is System.DBNull) ? (DateTime?)null : Convert.ToDateTime(reader["ModifiedDate"]);
            obj.ModifiedBy = reader["ModifiedBy"].ToString();
            obj.Class = reader["Class"].ToString();

            obj.Hutang = (reader["Hutang"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["Hutang"]);
            obj.PiutangJalan = (reader["PiutangJalan"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["PiutangJalan"]);
            obj.PiutangCicil = (reader["PiutangCicil"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["PiutangCicil"]);
            return obj;
        }
    }

}
