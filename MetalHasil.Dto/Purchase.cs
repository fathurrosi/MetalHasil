using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MetalHasil.Dto
{

    public class Purchase : IDataMapper<Purchase>
    {
        public string Counter { get; set; }
        public string PurchaseNo { get; set; }

        public DateTime PurchaseDate { get; set; }

        public string Notes { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public string Supplier { get; set; }
        public string SupplierName { get; set; }

        public decimal TotalQty { get; set; }

        public decimal TotalPrice { get; set; }

        public decimal AccountPayable { get; set; }
        public decimal InstallmentAccountPayable { get; set; }
        public decimal AccountRecievable { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal PaymentReturn { get; set; }
        public string Terminal { get; set; }
        public string PaymentNotes { get; set; }
        public string PaymentType { get; set; }


        public string trans_desc { get; set; }


        public Purchase Map(System.Data.IDataReader reader)
        {
            Purchase obj = new Purchase();
            obj.Counter = reader["Counter"].ToString();
            obj.PurchaseNo = reader["PurchaseNo"].ToString();
            obj.PaymentNotes = reader["PaymentNotes"].ToString();
            obj.Terminal = reader["Terminal"].ToString();
            obj.PurchaseDate = Convert.ToDateTime(reader["PurchaseDate"]);
            obj.Notes = reader["Notes"].ToString();
            obj.CreatedDate = (reader["CreatedDate"] is System.DBNull) ? (DateTime?)null : Convert.ToDateTime(reader["CreatedDate"]);
            obj.CreatedBy = reader["CreatedBy"].ToString();
            obj.Supplier = reader["Supplier"].ToString();
            obj.SupplierName = reader["SupplierName"].ToString();
            obj.PaymentType = reader["PaymentType"].ToString();
            obj.TotalQty = (reader["TotalQty"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["TotalQty"]);
            obj.TotalPrice = (reader["TotalPrice"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["TotalPrice"]);

            obj.AccountPayable = (reader["AccountPayable"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["AccountPayable"]);
            obj.InstallmentAccountPayable = (reader["InstallmentAccountPayable"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["InstallmentAccountPayable"]);
            obj.AccountRecievable = (reader["AccountRecievable"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["AccountRecievable"]);
            obj.TotalPayment = (reader["TotalPayment"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["TotalPayment"]);
            obj.PaymentReturn = (reader["PaymentReturn"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["PaymentReturn"]);


            //obj.MaxQty = (reader["MaxQty"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["MaxQty"]);
            //obj.MaxAmount = (reader["MaxAmount"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["MaxAmount"]);
            //obj.MinQty = (reader["MinQty"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["MinQty"]);
            //obj.MinAmount = (reader["MinAmount"] is System.DBNull) ? 0 : Convert.ToDecimal(reader["MinAmount"]);

            //obj.IsMax = (reader["IsMax"] is System.DBNull) ? false : Convert.ToBoolean(reader["IsMax"]);
            //obj.IsMin = (reader["IsMin"] is System.DBNull) ? false : Convert.ToBoolean(reader["IsMin"]);

            return obj;
        }

        //public bool IsMax { get; set; }
        //public bool IsMin { get; set; }
        //public decimal MaxQty { get; set; }
        //public decimal MaxAmount { get; set; }
        //public decimal MinQty { get; set; }
        //public decimal MinAmount { get; set; }
        public List<PurchaseDetail> Details { get; set; }
    }

}
