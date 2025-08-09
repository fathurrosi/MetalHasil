
using System;
//using Thunder.Village.DataAccess;
using DataAccessLayer;
namespace MetalHasil.Dto
{
    public class p_account_payable : IDataMapper<p_account_payable>
    {
        #region p_account_payable Properties
        public string trans_no { get; set; }
        public DateTime? trans_date { get; set; }
        public string supplier { get; set; }
        public decimal? installment { get; set; }
        public decimal? amount { get; set; }
        public string created_by { get; set; }
        public DateTime? created { get; set; }
        public Int32 id { get; set; }
        public string trans_desc { get; set; }
        #endregion    
        public p_account_payable Map(System.Data.IDataReader reader)
        {
            p_account_payable obj = new p_account_payable();   
            obj.trans_no = reader["trans_no"] == DBNull.Value ? null : reader["trans_no"].ToString();
            obj.trans_date = reader["trans_date"] == DBNull.Value ? (DateTime?) null : Convert.ToDateTime(reader["trans_date"]);
            obj.supplier = reader["supplier"] == DBNull.Value ? null : reader["supplier"].ToString();
            obj.installment = reader["installment"] == DBNull.Value ? (decimal?) null : Convert.ToDecimal(reader["installment"]);
            obj.amount = reader["amount"] == DBNull.Value ? (decimal?) null : Convert.ToDecimal(reader["amount"]);
            obj.created_by = reader["created_by"] == DBNull.Value ? null : reader["created_by"].ToString();
            obj.created = reader["created"] == DBNull.Value ? (DateTime?) null : Convert.ToDateTime(reader["created"]);
            obj.id = Convert.ToInt32(reader["id"]);
            obj.trans_desc = reader["trans_desc"] == DBNull.Value ? null : reader["trans_desc"].ToString();
            return obj;
        }
    }
}