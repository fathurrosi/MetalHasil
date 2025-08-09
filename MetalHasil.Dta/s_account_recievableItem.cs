
using System;
using System.Linq;
using System.Collections.Generic;
using DataAccessLayer;
using MetalHasil.Dto;
using System.Data;

namespace MetalHasil.Dta
{
    /// <summary>
    /// Dta Class of TABLE s_account_recievable
    /// </summary>    
    public partial class s_account_recievableItem
    {

        #region Data Access

        /// <summary>
        /// Execute Insert to TABLE s_account_recievable
        /// </summary>        
        public static int Insert(s_account_recievable item)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"

INSERT INTO s_account_recievable(trans_no, trans_date, customer, installment, amount, created, created_by, trans_desc) 
VALUES      (@trans_no, @trans_date, @customer, @installment, @amount, @created, @created_by, @trans_desc)
";
            context.CommandType = CommandType.Text;
            context.CommandText = sqlQuery;

            context.AddParameter("@trans_no", item.trans_no);
            context.AddParameter("@trans_date", item.trans_date);
            context.AddParameter("@amount", item.amount);
            context.AddParameter("@installment", item.installment);
            context.AddParameter("@customer", item.customer);
            context.AddParameter("@created", item.created);
            context.AddParameter("@created_by", item.created_by);
            context.AddParameter("@trans_desc", item.trans_desc);
            return DBUtil.ExecuteNonQuery(context);

        }

        /// <summary>
        /// Execute Update to TABLE s_account_recievable
        /// </summary>        
        public static s_account_recievable Update(s_account_recievable obj)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"
SET NOCOUNT OFF

DECLARE @Err int

UPDATE      s_account_recievable
SET         trans_no = @trans_no,
            trans_date = @trans_date,
            customer = @customer,
            installment = @installment,
            amount = @amount,
            created = @created,
            created_by = @created_by,
            trans_desc = @trans_desc
WHERE       id  = @id

SET @Err = @@Error

SELECT  trans_no, trans_date, customer, installment, amount, created, created_by, id, trans_desc 
FROM    s_account_recievable
WHERE   id  = @id";
            return DBUtil.ExecuteMapper<s_account_recievable>(context, new s_account_recievable()).FirstOrDefault();
        }

        /// <summary>
        /// Execute Delete to TABLE s_account_recievable
        /// </summary>        
        public static int Delete(Int32 id)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"DELETE FROM s_account_recievable 
WHERE   id  = @id";
            return DBUtil.ExecuteNonQuery(context);
        }

        /// <summary>
        /// Get Total records from s_account_recievable
        /// </summary>        
        public static int GetTotalRecord()
        {
            int result = -1;
            IDBHelper context = new DBHelper();
            string sqlQuery = "SELECT Count(*) as Total FROM s_account_recievable";
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;

        }

        /// <summary>
        /// Get All records from TABLE s_account_recievable
        /// </summary>        
        public static List<s_account_recievable> GetAll()
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = "SELECT trans_no, trans_date, customer, installment, amount, created, created_by, id, trans_desc FROM s_account_recievable";
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<s_account_recievable>(context, new s_account_recievable());
        }

        /// <summary>
        /// Get All records from TABLE s_account_recievable
        /// </summary>        
        public static List<s_account_recievable> GetAll(int PageSize, int PageIndex)
        {
            IDBHelper context = new DBHelper();
            long FirstRow = ((long)PageIndex * (long)PageSize) + 1;
            long LastRow = ((long)PageIndex * (long)PageSize) + PageSize;
            string sqlQuery = @"
            WITH Paging_s_account_recievable AS
            (
                SELECT  ROW_NUMBER() OVER (ORDER BY s_account_recievable.id) AS PAGING_ROW_NUMBER,
                        s_account_recievable.*
                FROM    s_account_recievable
            )

            SELECT      Paging_s_account_recievable.*
            FROM        Paging_s_account_recievable
            WHERE		PAGING_ROW_NUMBER BETWEEN @FirstRow AND @LastRow";

            return DBUtil.ExecuteMapper<s_account_recievable>(context, new s_account_recievable()).ToList();
        }

        /// <summary>
        /// Get a single record of TABLE s_account_recievable by Primary Key
        /// </summary>        
        public static s_account_recievable GetByPK(Int32 id)
        {
            IDBHelper context = new DBHelper();
            context.CommandType = CommandType.StoredProcedure;
            string sqlQuery = @"SELECT trans_no, trans_date, customer, installment, amount, created, created_by, id, trans_desc FROM s_account_recievable
            WHERE id  = @id";
            return DBUtil.ExecuteMapper<s_account_recievable>(context, new s_account_recievable()).FirstOrDefault();
        }

        #endregion

    }
}