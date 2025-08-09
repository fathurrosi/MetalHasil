
using System;
//using Thunder.Village.DataAccess;
using DataAccessLayer;
namespace MetalHasil.Dto 
{
    public partial class CustomerAccountPayable : IDataMapper<CustomerAccountPayable>
    {
        public CustomerAccountPayable()
        {
            this.Installment = 0;
            this.Total = 0;
            this.Amount = 0;
        }
        #region CustomerAccountPayable Properties
        public Int32 ID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? Created { get; set; }
        public decimal? Amount { get; set; }
        public string Customer { get; set; }
        public decimal? Installment { get; set; }
        public decimal? Total { get; set; }
        #endregion
        public string CustomerName { get; set; }
        public string Address { get; set; }
        
        public CustomerAccountPayable Map(System.Data.IDataReader reader)
        {
            CustomerAccountPayable obj = new CustomerAccountPayable();
            //obj.ID = reader["ID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ID"]);
            obj.CreatedBy = reader["CreatedBy"] == DBNull.Value ? null : reader["CreatedBy"].ToString();
            obj.Created = reader["Created"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["Created"]);
            obj.Amount = reader["Amount"] == DBNull.Value ? (decimal?)0 : Convert.ToDecimal(reader["Amount"]);
            obj.Customer = reader["Customer"] == DBNull.Value ? null : reader["Customer"].ToString();
            obj.CustomerName = reader["CustomerName"] == DBNull.Value ? null : reader["CustomerName"].ToString();
            obj.Address = reader["Address"] == DBNull.Value ? null : reader["Address"].ToString();
            obj.Installment = reader["Installment"] == DBNull.Value ? (decimal?)0 : Convert.ToDecimal(reader["Installment"]);
            obj.Total = reader["Total"] == DBNull.Value ? (decimal?)0 : Convert.ToDecimal(reader["Total"]);
            return obj;
        }
    }
}