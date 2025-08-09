
using System;
//using Thunder.Village.DataAccess;
using DataAccessLayer;
namespace MetalHasil.Dto 
{
    public partial class CustomerAccountReceivable : IDataMapper<CustomerAccountReceivable>
    {
        public CustomerAccountReceivable() {
            this.Total = 0;
            this.Installment = 0;
            this.Amount = 0;
        }
        #region CustomerAccountReceivable Properties
        public long ID { get; set; }
        public DateTime? Created { get; set; }
        public string CreatedBy { get; set; }
        public decimal? Amount { get; set; }
        public string Customer { get; set; }
        public decimal? Installment { get; set; }
        public decimal? Total { get; set; }
        #endregion
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public CustomerAccountReceivable Map(System.Data.IDataReader reader)
        {
            CustomerAccountReceivable obj = new CustomerAccountReceivable();
            //obj.ID = Convert.ToInt64(reader["ID"]);
            obj.Created = reader["Created"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["Created"]);
            obj.CreatedBy = reader["CreatedBy"] == DBNull.Value ? null : reader["CreatedBy"].ToString();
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