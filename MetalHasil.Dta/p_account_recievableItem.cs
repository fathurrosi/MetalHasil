
using System;
using System.Linq;
using System.Collections.Generic;
using DataAccessLayer;
using MetalHasil.Dto;
using System.Data;

namespace MetalHasil.Dta
{
    /// <summary>
    /// Dta Class of TABLE p_account_recievable
    /// </summary>    
    public partial class p_account_recievableItem
    {

        #region Data Access

        /// <summary>
        /// Execute Insert to TABLE p_account_recievable
        /// </summary>        
        public static int Insert(p_account_recievable item)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"


INSERT INTO p_account_recievable(trans_no, trans_date, amount, supplier, created, created_by, trans_desc) 
VALUES      (@trans_no, @trans_date, @amount, @supplier, @created, @created_by, @trans_desc)
";
            context.CommandType = CommandType.Text;
            context.CommandText = sqlQuery;

            context.AddParameter("@trans_no", item.trans_no);
            context.AddParameter("@trans_date", item.trans_date);
            context.AddParameter("@amount", item.amount);
            context.AddParameter("@supplier", item.supplier);
            context.AddParameter("@created", item.created);
            context.AddParameter("@created_by", item.created_by);
            context.AddParameter("@trans_desc", item.trans_desc);
            return DBUtil.ExecuteNonQuery(context);
            //return DBUtil.ExecuteMapper<p_account_recievable>(context, new p_account_recievable()).FirstOrDefault();
        }

        /// <summary>
        /// Execute Update to TABLE p_account_recievable
        /// </summary>        
        public static p_account_recievable Update(p_account_recievable obj)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"
SET NOCOUNT OFF

DECLARE @Err int

UPDATE      p_account_recievable
SET         trans_no = @trans_no,
            trans_date = @trans_date,
            amount = @amount,
            supplier = @supplier,
            created = @created,
            created_by = @created_by,
            trans_desc = @trans_desc
WHERE       id  = @id

SET @Err = @@Error

SELECT  trans_no, trans_date, amount, supplier, created, created_by, id, trans_desc 
FROM    p_account_recievable
WHERE   id  = @id";
            return DBUtil.ExecuteMapper<p_account_recievable>(context, new p_account_recievable()).FirstOrDefault();
        }

        /// <summary>
        /// Execute Delete to TABLE p_account_recievable
        /// </summary>        
        public static int Delete(Int32 id)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"DELETE FROM p_account_recievable 
WHERE   id  = @id";
            context.AddParameter("@id", id);
            return DBUtil.ExecuteNonQuery(context);
        }

        /// <summary>
        /// Get Total records from p_account_recievable
        /// </summary>        
        public static int GetTotalRecord()
        {
            int result = -1;
            IDBHelper context = new DBHelper();
            string sqlQuery = "SELECT Count(*) as Total FROM p_account_recievable";
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;

        }

        /// <summary>
        /// Get All records from TABLE p_account_recievable
        /// </summary>        
        public static List<p_account_recievable> GetAll()
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = "SELECT trans_no, trans_date, amount, supplier, created, created_by, id, trans_desc FROM p_account_recievable";
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<p_account_recievable>(context, new p_account_recievable());
        }

        /// <summary>
        /// Get a single record of TABLE p_account_recievable by Primary Key
        /// </summary>        
        public static p_account_recievable GetByPK(Int32 id)
        {
            IDBHelper context = new DBHelper();
            context.CommandType = CommandType.Text;
            context.CommandText = @"SELECT trans_no, trans_date, amount, supplier, created, created_by, id, trans_desc FROM p_account_recievable
            WHERE id  = @id";
            context.AddParameter("@id", id);
            return DBUtil.ExecuteMapper<p_account_recievable>(context, new p_account_recievable()).FirstOrDefault();
        }

        #endregion

    }
}