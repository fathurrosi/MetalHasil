
using System;
//using Thunder.Village.DataAccess;
using DataAccessLayer;
namespace MetalHasil.Dto
{
    public partial class SupplierAccountPayable : IDataMapper<SupplierAccountPayable>
    {
        public SupplierAccountPayable()
        {
            this.Amount = 0;
            this.Installment = 0;
            this.Total = 0;
        }
        #region SupplierAccountPayable Properties
        public Int32 ID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? Created { get; set; }
        public decimal? Amount { get; set; }
        public string Supplier { get; set; }
        public decimal? Installment { get; set; }
        public decimal? Total { get; set; }
        #endregion
        public string SupplierName { get; set; }
        public string Address { get; set; }
        public SupplierAccountPayable Map(System.Data.IDataReader reader)
        {
            SupplierAccountPayable obj = new SupplierAccountPayable();
            //obj.ID = reader["ID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ID"]);
            obj.CreatedBy = reader["CreatedBy"] == DBNull.Value ? null : reader["CreatedBy"].ToString();
            obj.Created = reader["Created"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["Created"]);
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