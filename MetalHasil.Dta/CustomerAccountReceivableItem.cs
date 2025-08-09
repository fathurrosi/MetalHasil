
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using DataAccessLayer;
using MetalHasil.Dto;

namespace MetalHasil.Dta
{
    /// <summary>
    /// Dta Class of TABLE [CustomerAccountReceivable]
    /// </summary>    
    public partial class CustomerAccountReceivableItem
    {

        #region Data Access

        public static bool IsExisting(string code)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @" 
  SELECT count(1) FROM CustomerAccountReceivable
            WHERE  Customer =@Code";
            context.AddParameter("@Code", code);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj == null) return false;
            int result = 0;
            int.TryParse(obj.ToString(), out result);
            return result > 0;
        }


        /// <summary>
        /// Execute Update to TABLE CustomerAccountReceivable
        /// </summary>        
        public static CustomerAccountReceivable Save(CustomerAccountReceivable obj, string username)
        {
            bool exist = IsExisting(obj.Customer);
            //CustomerAccountReceivable existing = GetByCustomerCode(obj.Customer);
            IDBHelper context = new DBHelper();
            string sqlQuery = @"";

            if (!exist)
            {
                sqlQuery = @"

INSERT INTO CustomerAccountReceivable( CreatedBy, Created, Amount, Customer, Installment, Total) 
VALUES      (@CreatedBy, @Created, @Amount, @Customer, @Installment, @Total);

";

                context.AddParameter("@CreatedBy", username);
                context.AddParameter("@Created", DateTime.Now);
            }
            else
            {

                sqlQuery = @"

UPDATE      CustomerAccountReceivable
SET         Amount = @Amount,          
            Installment = @Installment,
            Total = @Total,UpdatedBy =@UpdatedBy, Updated=@Updated
WHERE       Customer = @Customer;
";


                context.AddParameter("@UpdatedBy", username);
                context.AddParameter("@Updated", DateTime.Now);
            }
            obj.Total = obj.Installment + obj.Amount;
            context.AddParameter("@Amount", obj.Amount);
            context.AddParameter("@Customer", obj.Customer);
            context.AddParameter("@Installment", obj.Installment);
            context.AddParameter("@Total", obj.Total);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            DBUtil.ExecuteNonQuery(context);

            return GetByCustomerCode(obj.Customer);
        }

        /// <summary>
        /// Execute Delete to TABLE CustomerAccountReceivable
        /// </summary>        
        public static int Delete(string Customer)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"
DELETE FROM CustomerAccountReceivable 
WHERE   Customer  = @Customer";
            context.AddParameter("@Customer", Customer);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteNonQuery(context);

        }

        /// <summary>
        /// Get All records from TABLE CustomerAccountReceivable
        /// </summary>        
        public static List<CustomerAccountReceivable> GetAll()
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"

SELECT 
s.Code AS Customer, 
sap.createdBy, 
sap.created, 
sap.amount, 
sap.installment, 
sap.total,	
s.Name AS CustomerName, s.Address FROM CustomerAccountReceivable sap
LEFT JOIN Customer s ON s.code = sap.Customer

            ";
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<CustomerAccountReceivable>(context, new CustomerAccountReceivable());
        }

        /// <summary>
        /// Get All records from TABLE CustomerAccountReceivable
        /// </summary>        
        public static List<CustomerAccountReceivable> GetPaging(string text, int offset, int pageSize)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"
         
SELECT 
s.Code AS Customer, 
sap.createdBy, 
sap.created, 
sap.amount, 
sap.installment, 
sap.total,	
s.Name AS CustomerName, s.Address FROM CustomerAccountReceivable sap
LEFT JOIN Customer s ON s.code = sap.Customer

WHERE  s.Name LIKE concat ('%', @text ,'%') 
LIMIT  @pageSize OFFSET @offset ";

            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);

            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<CustomerAccountReceivable>(context, new CustomerAccountReceivable());
        }

        /// <summary>
        /// Get Total records from CustomerAccountReceivable
        /// </summary>        
        public static int GetRecordCount(string Search)
        {
            int result = -1;
            IDBHelper context = new DBHelper();
            string sqlQuery = @" 
SELECT Count(1) as total FROM CustomerAccountReceivable sap
LEFT JOIN Customer s ON s.code = sap.Customer

WHERE  s.Name LIKE concat ('%', @Search ,'%') ";

            context.CommandText = sqlQuery;
            context.AddParameter("@Search", Search);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;

        }

        #endregion


        public static CustomerAccountReceivable GetByCustomerCode(string code)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @" 
SELECT 
s.Code AS Customer, 
sap.createdBy, 
sap.created, 
sap.amount, 
sap.installment, 
sap.total,	
s.Name AS CustomerName, s.Address FROM CustomerAccountReceivable sap
LEFT JOIN Customer s ON s.code = sap.Customer
WHERE s.Code= @Code
";
            context.AddParameter("@Code", code);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<CustomerAccountReceivable>(context, new CustomerAccountReceivable()).FirstOrDefault();

        }
    }
}