
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using DataAccessLayer;
using MetalHasil.Dto;

namespace MetalHasil.Dta
{
    /// <summary>
    /// Dta Class of TABLE [CustomerAccountPayable]
    /// </summary>    
    public partial class CustomerAccountPayableItem
    {
        public static bool IsExisting(string code)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @" 
  SELECT count(1) FROM CustomerAccountPayable
            WHERE  Customer = @Code";
            context.AddParameter("@Code", code);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            int result = 0;
            int.TryParse(obj.ToString(), out result);
            return result > 0;
        }


        #region Data Access

        /// <summary>
        /// Execute Update to TABLE CustomerAccountPayable
        /// </summary>        
        public static CustomerAccountPayable Save(CustomerAccountPayable obj, string username)
        {
            bool existing = IsExisting(obj.Customer);
            IDBHelper context = new DBHelper();

            string sqlQuery = "";

            if (existing)
            {
                sqlQuery = @"

UPDATE      CustomerAccountPayable
SET         Amount = @Amount,          
            Installment = @Installment,
            Total = @Total,UpdatedBy =@UpdatedBy, Updated=@Updated
WHERE       Customer = @Customer;

";

                context.AddParameter("@UpdatedBy", username);
                context.AddParameter("@Updated", DateTime.Now);
            }
            else
            {
                sqlQuery = @"

INSERT INTO CustomerAccountPayable( CreatedBy, Created, Amount, Customer, Installment, Total) 
VALUES      (@CreatedBy,@Created, @Amount, @Customer, @Installment, @Total);

";


                context.AddParameter("@CreatedBy", username);
                context.AddParameter("@Created", DateTime.Now);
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
        /// Execute Delete to TABLE CustomerAccountPayable
        /// </summary>        
        public static int Delete(string Customer)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"
DELETE FROM CustomerAccountPayable 
WHERE   Customer  = @Customer";
            context.AddParameter("@Customer", Customer);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteNonQuery(context);

        }

        /// <summary>
        /// Get All records from TABLE CustomerAccountPayable
        /// </summary>        
        public static List<CustomerAccountPayable> GetAll()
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
s.Name AS CustomerName, s.Address FROM Customer s
LEFT JOIN CustomerAccountPayable sap ON s.code = sap.Customer

            ";
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<CustomerAccountPayable>(context, new CustomerAccountPayable());
        }

        /// <summary>
        /// Get All records from TABLE CustomerAccountPayable
        /// </summary>        
        public static List<CustomerAccountPayable> GetPaging(string text, int offset, int pageSize)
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
s.Name AS CustomerName, s.Address FROM CustomerAccountPayable sap
LEFT JOIN Customer s ON s.code = sap.Customer

WHERE  s.Name LIKE concat ('%', @text ,'%') 
LIMIT  @pageSize OFFSET @offset ";

            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);

            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<CustomerAccountPayable>(context, new CustomerAccountPayable());
        }

        /// <summary>
        /// Get Total records from CustomerAccountPayable
        /// </summary>        
        public static int GetRecordCount(string Search)
        {
            int result = -1;
            IDBHelper context = new DBHelper();
            string sqlQuery = @" 
SELECT Count(1) as total FROM Customer s
LEFT JOIN CustomerAccountPayable sap ON s.code = sap.Customer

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


        public static CustomerAccountPayable GetByCustomerCode(string code)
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
s.Name AS CustomerName, s.Address FROM CustomerAccountPayable sap
LEFT JOIN  Customer s ON s.code = sap.Customer

            WHERE s.Code = @Code";
            context.AddParameter("@Code", code);
            context.CommandText = sqlQuery;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<CustomerAccountPayable>(context, new CustomerAccountPayable()).FirstOrDefault();

        }
    }
}