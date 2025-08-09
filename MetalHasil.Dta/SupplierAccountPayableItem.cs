
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using DataAccessLayer;
using MetalHasil.Dto;

namespace MetalHasil.Dta
{
    /// <summary>
    /// Dta Class of TABLE SupplierAccountPayable
    /// </summary>    
    public partial class SupplierAccountPayableItem
    {

        #region Data Access

        /// <summary>
        /// Execute Update to TABLE SupplierAccountPayable
        /// </summary>        
        public static SupplierAccountPayable Save(SupplierAccountPayable obj, string username)
        {
            bool existing = IsExisting(obj.Supplier);
            IDBHelper context = new DBHelper();
            string sqlQuery = string.Empty;

            if (!existing)
            {
                sqlQuery = @"

INSERT INTO SupplierAccountPayable( CreatedBy, Created, Amount, Supplier, Installment, Total) 
                            Values( @CreatedBy, @Created, @Amount, @Supplier,@Installment ,@Total)

";
                context.AddParameter("@CreatedBy", username);
                context.AddParameter("@Created", DateTime.Now);
            }
            else
            {
                sqlQuery = @"

UPDATE      SupplierAccountPayable
SET         Amount = @Amount,          
            Installment = @Installment,
            Total = @Total,UpdatedBy =@UpdatedBy, Updated=@Updated
WHERE       Supplier = @Supplier;

";
                context.AddParameter("@UpdatedBy", username);
                context.AddParameter("@Updated", DateTime.Now);
            }

            
            context.AddParameter("@Amount", obj.Amount);
            context.AddParameter("@Supplier", obj.Supplier);
            context.AddParameter("@Installment", obj.Installment);

            obj.Total = obj.Installment + obj.Amount;
            context.AddParameter("@Total", obj.Total);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            DBUtil.ExecuteNonQuery(context);

            return GetBySupplierCode(obj.Supplier);
        }

        /// <summary>
        /// Execute Delete to TABLE SupplierAccountPayable
        /// </summary>        
        public static int Delete(string supplier)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"
DELETE FROM SupplierAccountPayable 
WHERE   Supplier  = @Supplier";
            context.AddParameter("@Supplier", supplier);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteNonQuery(context);

        }

        /// <summary>
        /// Get All records from TABLE SupplierAccountPayable
        /// </summary>        
        public static List<SupplierAccountPayable> GetAll()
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
s.Name AS SupplierName, s.Address FROM SupplierAccountPayable sap 
LEFT JOIN Supplier s ON s.code = sap.Supplier

            ";
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<SupplierAccountPayable>(context, new SupplierAccountPayable());
        }

        /// <summary>
        /// Get All records from TABLE SupplierAccountPayable
        /// </summary>        
        public static List<SupplierAccountPayable> GetPaging(string text, int offset, int pageSize)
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
s.Name AS SupplierName, s.Address FROM SupplierAccountPayable sap 
LEFT JOIN Supplier s ON s.code = sap.Supplier

WHERE  s.Name LIKE concat ('%', @text ,'%') 
LIMIT  @pageSize OFFSET @offset ";

            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);

            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<SupplierAccountPayable>(context, new SupplierAccountPayable());
        }

        /// <summary>
        /// Get Total records from SupplierAccountPayable
        /// </summary>        
        public static int GetRecordCount(string Search)
        {
            int result = -1;
            IDBHelper context = new DBHelper();
            string sqlQuery = @" 
SELECT Count(1) as total FROM Supplier s
LEFT JOIN SupplierAccountPayable sap ON s.code = sap.Supplier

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
        /// Get a single record of TABLE SupplierAccountPayable by Primary Key
        /// </summary>        
        public static SupplierAccountPayable GetBySupplierCode(string code)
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
s.Name AS SupplierName, s.Address FROM SupplierAccountPayable sap 
LEFT JOIN Supplier s ON s.code = sap.Supplier

            WHERE s.Code = @Code";
            context.AddParameter("@Code", code);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<SupplierAccountPayable>(context, new SupplierAccountPayable()).FirstOrDefault();
        }
        public static bool IsExisting(string code)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @" 
  SELECT count(1) FROM SupplierAccountPayable
            WHERE Supplier = @Code";
            context.AddParameter("@Code", code);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            int result = 0;
            int.TryParse(obj.ToString(), out result);
            return result > 0;
        }




        /// <summary>
        /// Get a single record of TABLE SupplierAccountPayable by Primary Key
        /// </summary>        
        public static SupplierAccountPayable GetExisting(string code)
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
s.Name AS SupplierName, s.Address FROM SupplierAccountPayable sap 
LEFT JOIN Supplier s ON s.code = sap.Supplier

            WHERE s.code = @Code";
            context.AddParameter("@Code", code);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<SupplierAccountPayable>(context, new SupplierAccountPayable()).FirstOrDefault();
        }

        #endregion

    }
}