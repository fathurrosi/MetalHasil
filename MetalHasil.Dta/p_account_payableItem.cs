
using System;
using System.Linq;
using System.Collections.Generic;
using DataAccessLayer;
using MetalHasil.Dto;
using System.Data;

namespace MetalHasil.Dta
{
    /// <summary>
    /// Dta Class of TABLE p_account_payable
    /// </summary>    
    public partial class p_account_payableItem
    {

        #region Data Access

        /// <summary>
        /// Execute Insert to TABLE p_account_payable
        /// </summary>        
        public static int Insert(p_account_payable item)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"

INSERT INTO p_account_payable(trans_no, trans_date, supplier, installment, amount, created_by, created, trans_desc) 
VALUES      (@trans_no, @trans_date, @supplier, @installment, @amount, @created_by, @created,  @trans_desc);
";
            context.CommandType = CommandType.Text;
            context.CommandText = sqlQuery;

            context.AddParameter("@trans_no", item.trans_no);
            context.AddParameter("@trans_date", item.trans_date);
            context.AddParameter("@amount", item.amount);
            context.AddParameter("@installment", item.installment);
            context.AddParameter("@supplier", item.supplier);
            context.AddParameter("@created", DateTime.Now);
            context.AddParameter("@created_by", item.created_by);
            context.AddParameter("@trans_desc", item.trans_desc);
            return DBUtil.ExecuteNonQuery(context);
            //return DBUtil.ExecuteMapper<p_account_payable>(context, new p_account_payable()).FirstOrDefault();
        }

        /// <summary>
        /// Execute Update to TABLE p_account_payable
        /// </summary>        
        public static p_account_payable Update(p_account_payable obj)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"


UPDATE      p_account_payable
SET         trans_no = @trans_no,
            trans_date = @trans_date,
            supplier = @supplier,
            installment = @installment,
            amount = @amount,
            created_by = @created_by,
            created = @created,
            trans_desc = @trans_desc
WHERE       id  = @id



SELECT  trans_no, trans_date, supplier, installment, amount, created_by, created, id, trans_desc 
FROM    p_account_payable
WHERE   id  = @id";
            return DBUtil.ExecuteMapper<p_account_payable>(context, new p_account_payable()).FirstOrDefault();
        }

        /// <summary>
        /// Execute Delete to TABLE p_account_payable
        /// </summary>        
        public static int Delete(Int32 id)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"DELETE FROM p_account_payable 
WHERE   id  = @id";

            ;
            context.CommandText = sqlQuery;
            context.AddParameter("@id", id);
            return DBUtil.ExecuteNonQuery(context);
        }

        /// <summary>
        /// Get Total records from p_account_payable
        /// </summary>        
        public static int GetTotalRecord()
        {
            int result = -1;
            IDBHelper context = new DBHelper();
            string sqlQuery = "SELECT Count(*) as Total FROM p_account_payable";
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;

        }

        /// <summary>
        /// Get All records from TABLE p_account_payable
        /// </summary>        
        public static List<p_account_payable> GetAll()
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = "SELECT trans_no, trans_date, supplier, installment, amount, created_by, created, id, trans_desc FROM p_account_payable";
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.StoredProcedure;
            return DBUtil.ExecuteMapper<p_account_payable>(context, new p_account_payable());
        }



        /// <summary>
        /// Get a single record of TABLE p_account_payable by Primary Key
        /// </summary>        
        public static p_account_payable GetByPK(Int32 id)
        {
            IDBHelper context = new DBHelper();
            context.CommandType = CommandType.Text;
            context.AddParameter("@id", id);
            context.CommandText = @"SELECT trans_no, trans_date, supplier, installment, amount, created_by, created, id, trans_desc FROM p_account_payable
            WHERE id  = @id";
            return DBUtil.ExecuteMapper<p_account_payable>(context, new p_account_payable()).FirstOrDefault();
        }

        #endregion

    }
}