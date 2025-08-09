
using System;
using System.Linq;
using System.Collections.Generic;
using DataAccessLayer;
using MetalHasil.Dto;
using System.Data;

namespace MetalHasil.Dta
{
    /// <summary>
    /// Dta Class of TABLE s_account_payable
    /// </summary>    
    public partial class s_account_payableItem
    {

        #region Data Access

        /// <summary>
        /// Execute Insert to TABLE s_account_payable
        /// </summary>        
        public static int Insert(s_account_payable item)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"

INSERT INTO s_account_payable(trans_no, trans_date, customer, amount, created, created_by, trans_desc) 
VALUES      (@trans_no, @trans_date, @customer, @amount, @created, @created_by,  @trans_desc)

";
            context.AddParameter("@trans_no", item.trans_no);
            context.AddParameter("@trans_date", item.trans_date);
            context.AddParameter("@amount", item.amount);
            //context.AddParameter("@installment", item.installment);
            context.AddParameter("@customer", item.customer);
            context.AddParameter("@created", DateTime.Now);
            context.AddParameter("@created_by", item.created_by);
            context.AddParameter("@trans_desc", item.trans_desc);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteNonQuery(context);
        }

        /// <summary>
        /// Execute Delete to TABLE s_account_payable
        /// </summary>        
        public static int Delete(Int32 id)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"DELETE FROM s_account_payable 
WHERE   id  = @id";

            context.CommandText = sqlQuery;
            context.AddParameter("@id", id);
            return DBUtil.ExecuteNonQuery(context);
        }

        /// <summary>
        /// Get Total records from s_account_payable
        /// </summary>        
        public static int GetTotalRecord()
        {
            int result = -1;
            IDBHelper context = new DBHelper();
            string sqlQuery = "SELECT Count(*) as Total FROM s_account_payable";
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;

        }

        /// <summary>
        /// Get All records from TABLE s_account_payable
        /// </summary>        
        public static List<s_account_payable> GetAll()
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = "SELECT trans_no, trans_date, customer, amount, created, created_by, id, trans_desc FROM s_account_payable";
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.StoredProcedure;
            return DBUtil.ExecuteMapper<s_account_payable>(context, new s_account_payable());
        }


        /// <summary>
        /// Get a single record of TABLE s_account_payable by Primary Key
        /// </summary>        
        public static s_account_payable GetByPK(Int32 id)
        {
            IDBHelper context = new DBHelper();
            context.CommandType = CommandType.StoredProcedure;
            string sqlQuery = @"SELECT trans_no, trans_date, customer, amount, created, created_by, id, trans_desc FROM s_account_payable
            WHERE id  = @id";
            return DBUtil.ExecuteMapper<s_account_payable>(context, new s_account_payable()).FirstOrDefault();
        }

        #endregion

    }
}