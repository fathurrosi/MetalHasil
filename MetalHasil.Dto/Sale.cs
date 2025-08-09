using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MetalHasil.Dto
{

    public class Sale : IDataMapper<Sale>
    {
        public string Counter { get; set; }
        public string SaleNo { get; set; }

        public decimal TotalPrice { get; set; }

        public decimal TotalQty { get; set; }

        public DateTime SaleDate { get; set; }


        public DateTime Created { get; set; }
        public string CreatedBy { get; set; }

        public DateTime? Updated { get; set; }
        public string UpdatedBy { get; set; }

        public string Customer { get; set; }
        public string CustomerName { get; set; }

        public decimal? Tax { get; set; }

        public string Terminal { get; set; }

        public decimal TotalPayment { get; set; }


        public decimal PaymentReturn { get; set; }

        public string Notes { get; set; }

        public string PaymentType { get; set; }

        public List<SaleDetail> Details { get; set; }
        public DateTime? ExpiredDate { get; set; }

        public DateTime TransDate { get { return SaleDate.Date; } }
        public DateTime TransTime { get { return new DateTime(1900, 1, 1, SaleDate.Hour, SaleDate.Minute, SaleDate.Second); } }
        public string PaymentNotes { get; set; }

        public string PaymentTypeDesc { get; set; }
        public string trans_desc { get; set; }

        public Sale Map(System.Data.IDataReader reader)
        {
            Sale obj = new Sale();
            obj.Counter = string.Format("{0}", reader["Counter"]);
            obj.SaleNo = reader["SaleNo"].ToString();
            obj.PaymentNotes = reader["PaymentNotes"].ToString();
            obj.TotalPrice = Convert.ToDecimal(reader["TotalPrice"]);
            obj.TotalQty = Convert.ToDecimal(reader["TotalQty"]);
            obj.SaleDate = Convert.ToDateTime(reader["SaleDate"]);
            obj.Created = Convert.ToDateTime(reader["Created"]);
            obj.CreatedBy = string.Format("{0}", reader["CreatedBy"]);

            obj.Updated = (reader["Updated"] is System.DBNull) ? (DateTime?)null : Convert.ToDateTime(reader["Updated"]);
            obj.UpdatedBy = string.Format("{0}", reader["UpdatedBy"]);

            obj.Customer = string.Format("{0}", reader["Customer"]);
            obj.CustomerName = string.Format("{0}", reader["CustomerName"]);
            obj.Terminal = string.Format("{0}", reader["Terminal"]);
            obj.TotalPayment = Convert.ToDecimal(reader["TotalPayment"]);
            obj.PaymentReturn = (reader["PaymentReturn"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["PaymentReturn"]);

            obj.Notes = string.Format("{0}", reader["Notes"]);
            obj.PaymentTypeDesc = string.Format("{0}", reader["PaymentTypeDesc"]);
            obj.trans_desc = string.Format("{0}", reader["trans_desc"]);
            
            obj.PaymentType =  string.Format("{0}",reader["PaymentType"]);
            obj.AccountPayable = (reader["AccountPayable"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["AccountPayable"]);
            obj.InstallmentAccountRecievable = (reader["InstallmentAccountRecievable"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["InstallmentAccountRecievable"]);
            obj.AccountRecievable = (reader["AccountRecievable"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["AccountRecievable"]);

            return obj;
        }



        public decimal AccountRecievable { get; set; }

        public decimal InstallmentAccountRecievable { get; set; }

        public decimal AccountPayable { get; set; }
    }

}
