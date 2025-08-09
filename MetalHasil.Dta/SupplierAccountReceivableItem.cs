
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using DataAccessLayer;
using MetalHasil.Dto;

namespace MetalHasil.Dta
{
    /// <summary>
    /// Dta Class of TABLE [SupplierAccountReceivable]
    /// </summary>    
    public partial class SupplierAccountReceivableItem
    {

        #region Data Access

        /// <summary>
        /// Execute Update to TABLE SupplierAccountReceivable
        /// </summary>        
        public static SupplierAccountReceivable Save(SupplierAccountReceivable obj, string username)
        {
            SupplierAccountReceivable existing = GetExisting(obj.Supplier);
            IDBHelper context = new DBHelper();
            string sqlQuery = string.Empty;

            if (existing == null)
            {
                sqlQuery = @"

INSERT INTO SupplierAccountReceivable( CreatedBy, Created, Amount, Supplier, Installment, Total) 
VALUES      (@CreatedBy, @Created, @Amount, @Supplier, @Installment, @Total);

";              
                context.AddParameter("@CreatedBy", username);
                context.AddParameter("@Created", DateTime.Now);
            }
            else
            {
                sqlQuery = @"
UPDATE      SupplierAccountReceivable
SET         Amount = @Amount,          
            Installment = @Installment,
            Total = @Total, Updated=@Updated, UpdatedBy=@UpdatedBy
WHERE       Supplier = @Supplier;

";
                context.AddParameter("@UpdatedBy", username);
                context.AddParameter("@Updated", DateTime.Now);

            }

            obj.Total = obj.Installment + obj.Amount;
            context.AddParameter("@Amount", obj.Amount);
            context.AddParameter("@Supplier", obj.Supplier);
            context.AddParameter("@Installment", obj.Installment);

            context.AddParameter("@Total", obj.Total);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            DBUtil.ExecuteNonQuery(context);

            return GetBySupplierCode(obj.Supplier);
        }

        /// <summary>
        /// Execute Delete to TABLE SupplierAccountReceivable
        /// </summary>        
        public static int Delete(string supplier)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"
DELETE FROM SupplierAccountReceivable 
WHERE   Supplier  = @Supplier";
            context.AddParameter("@Supplier", supplier);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteNonQuery(context);

        }

        /// <summary>
        /// Get All records from TABLE SupplierAccountReceivable
        /// </summary>        
        public static List<SupplierAccountReceivable> GetAll()
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"

SELECT 
s.Code AS supplier, 
sap.createdBy, 
sap.created, 
sap.amount, 
sap.installment, 
sap.total,	
s.Name AS SupplierName, s.Address FROM SupplierAccountReceivable sap
LEFT JOIN Supplier s ON s.code = sap.Supplier

            ";
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<SupplierAccountReceivable>(context, new SupplierAccountReceivable());
        }

        /// <summary>
        /// Get All records from TABLE SupplierAccountReceivable
        /// </summary>        
        public static List<SupplierAccountReceivable> GetPaging(string text, int offset, int pageSize)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"
         
SELECT 
s.Code AS supplier, 
sap.createdBy, 
sap.created, 
sap.amount, 
sap.installment, 
sap.total,	
s.Name AS SupplierName, s.Address FROM SupplierAccountReceivable sap
LEFT JOIN Supplier s ON s.code = sap.Supplier

WHERE  s.Name LIKE concat ('%', @text ,'%') 
LIMIT  @pageSize OFFSET @offset ";

            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);

            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<SupplierAccountReceivable>(context, new SupplierAccountReceivable());
        }

        /// <summary>
        /// Get Total records from SupplierAccountReceivable
        /// </summary>        
        public static int GetRecordCount(string Search)
        {
            int result = -1;
            IDBHelper context = new DBHelper();
            string sqlQuery = @" 
SELECT COUNT(1) AS TOTAL FROM Supplier s
LEFT JOIN SupplierAccountReceivable sap ON s.code = sap.Supplier

WHERE  s.Name LIKE concat ('%', @Search ,'%') ";

            context.CommandText = sqlQuery;
            context.AddParameter("@Search", Search);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;

        }

        /// <summary>
        /// Get a single record of TABLE SupplierAccountReceivable by Primary Key
        /// </summary>        
        public static SupplierAccountReceivable GetBySupplierCode(string code)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @" 
SELECT 
s.Code AS supplier, 
sap.createdBy, 
sap.created, 
sap.amount, 
sap.installment, 
sap.total,	
s.Name AS SupplierName, s.Address FROM SupplierAccountReceivable sap
LEFT JOIN Supplier s ON s.code = sap.Supplier

            WHERE s.Code = @Code";
            context.AddParameter("@Code", code);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<SupplierAccountReceivable>(context, new SupplierAccountReceivable()).FirstOrDefault();
        }


        /// <summary>
        /// Get a single record of TABLE SupplierAccountReceivable by Primary Key
        /// </summary>        
        public static SupplierAccountReceivable GetExisting(string code)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @" 
SELECT 
s.Code AS supplier, 
sap.createdBy, 
sap.created, 
sap.amount, 
sap.installment, 
sap.total,	
s.Name AS SupplierName, s.Address FROM SupplierAccountReceivable sap
LEFT JOIN Supplier s ON s.code = sap.Supplier

            WHERE sap.Supplier= @Code";
            context.AddParameter("@Code", code);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<SupplierAccountReceivable>(context, new SupplierAccountReceivable()).FirstOrDefault();
        }

        #endregion

    }
}