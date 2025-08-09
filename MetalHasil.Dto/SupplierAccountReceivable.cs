
using System;
//using Thunder.Village.DataAccess;
using DataAccessLayer;
namespace MetalHasil.Dto
{
    public partial class SupplierAccountReceivable : IDataMapper<SupplierAccountReceivable>
    {
        public SupplierAccountReceivable()
        {
            this.Amount = 0;
            this.Installment = 0;
            this.Total = 0;
        }
        #region SupplierAccountReceivable Properties
        public long ID { get; set; }
        public DateTime? Created { get; set; }
        public string CreatedBy { get; set; }
        public decimal? Amount { get; set; }
        public string Supplier { get; set; }
        public decimal? Installment { get; set; }
        public decimal? Total { get; set; }
        #endregion
        public string SupplierName { get; set; }
        public string Address { get; set; }
        public SupplierAccountReceivable Map(System.Data.IDataReader reader)
        {
            SupplierAccountReceivable obj = new SupplierAccountReceivable();
            //obj.ID = Convert.ToInt64(reader["ID"]);
            obj.Created = reader["Created"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["Created"]);
            obj.CreatedBy = reader["CreatedBy"] == DBNull.Value ? null : reader["CreatedBy"].ToString();
            obj.Amount = reader["Amount"] == DBNull.Value ? (decimal?)0 : Convert.ToDecimal(reader["Amount"]);
            obj.Supplier = reader["Supplier"] == DBNull.Value ? null : reader["Supplier"].ToString();

            obj.SupplierName = reader["SupplierName"] == DBNull.Value ? null : reader["SupplierName"].ToString();
            obj.Address = reader["Address"] == DBNull.Value ? null : reader["Address"].ToString();
            obj.Installment = reader["Installment"] == DBNull.Value ? (decimal?)0 : Convert.ToDecimal(reader["Installment"]);
            obj.Total = reader["Total"] == DBNull.Value ? (decimal?)0 : Convert.ToDecimal(reader["Total"]);
            return obj;
        }
    }
}