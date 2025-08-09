using DataAccessLayer;
//////using MetalHasil.Dto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using MetalHasil.Dto;

namespace MetalHasil.Dta
{
    public class CustomerItem
    {
        public static List<Customer> GetAll()
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"

SELECT c.*, cap.Amount AS Hutang, car.Amount PiutangJalan, car.Installment AS PiutangCicil  FROM Customer  c
LEFT JOIN customeraccountpayable cap ON cap.Customer=c.Code
LEFT JOIN customeraccountreceivable car ON car.Customer =c.Code 
";
            context.CommandType = CommandType.Text;

            return DBUtil.ExecuteMapper<Customer>(context, new Customer());
        }

        public static Customer Update(string Code, string name, string address, string phone, string Username, string klas)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
UPDATE customer 
	SET	
	Name = @Name ,  Address =@Address ,  Phone = @Phone ,ModifiedDate = Now() ,ModifiedBy = @ModifiedBy, Class =@class
	WHERE Code = @Code ;


SELECT c.*, cap.Amount AS Hutang, car.Amount PiutangJalan, car.Installment AS PiutangCicil  FROM Customer  c
LEFT JOIN customeraccountpayable cap ON cap.Customer=c.Code
LEFT JOIN customeraccountreceivable car ON car.Customer =c.Code 
Where c.Code = @Code;

";
            context.AddParameter("@Code", Code);
            context.AddParameter("@class", klas);
            context.AddParameter("@Name", name);
            context.AddParameter("@Address", address);
            context.AddParameter("@Phone", phone);
            context.AddParameter("@ModifiedBy", Username);
            context.CommandType = CommandType.Text;

            return DBUtil.ExecuteMapper<Customer>(context, new Customer()).FirstOrDefault();
        }

      
        public static Customer Insert(string name, string address, string phone, string Username, string klas)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"


INSERT INTO customer 
	(Code,
	Name, 
	Address, 
	Phone,
    CreatedDate,
    CreatedBy,
    cLASS
	)
	VALUES
	(@Code,
	@Name, 
	@Address, 
	@Phone, 
NOw(), 
@CreatedBy, @class
	);

SELECT c.*, cap.Amount AS Hutang, car.Amount PiutangJalan, car.Installment AS PiutangCicil  FROM Customer  c
LEFT JOIN customeraccountpayable cap ON cap.Customer=c.Code
LEFT JOIN customeraccountreceivable car ON car.Customer =c.Code 
Where c.Code = @Code;
";

            context.AddParameter("@Code", string.Format("Cust{0:yyyyMMddHHmmss}", DateTime.Now));
            context.AddParameter("@Name", name);
            context.AddParameter("@Address", address);
            context.AddParameter("@Phone", phone);
            context.AddParameter("@CreatedBy", Username);
            context.AddParameter("@class", klas);
            context.CommandType = CommandType.Text;

            return DBUtil.ExecuteMapper<Customer>(context, new Customer()).FirstOrDefault();
        }

       
        public static Customer GetByCode(string Code)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT c.*, cap.Amount AS Hutang, car.Amount PiutangJalan, car.Installment AS PiutangCicil  FROM Customer  c
LEFT JOIN customeraccountpayable cap ON cap.Customer=c.Code
LEFT JOIN customeraccountreceivable car ON car.Customer =c.Code
Where Code =@Code";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", Code);
            return DBUtil.ExecuteMapper<Customer>(context, new Customer()).FirstOrDefault();
        }


        public static List<Customer> GetByName(string Name)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT c.*, cap.Amount AS Hutang, car.Amount PiutangJalan, car.Installment AS PiutangCicil  FROM Customer  c
LEFT JOIN customeraccountpayable cap ON cap.Customer=c.Code
LEFT JOIN customeraccountreceivable car ON car.Customer =c.Code

Where c.Name=@Name";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Name", Name);
            return DBUtil.ExecuteMapper<Customer>(context, new Customer());
        }

        public static int Delete(string Code)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"Delete from Customer Where Code =@Code";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", Code);
            return DBUtil.ExecuteNonQuery(context);
        }


        public static List<Customer> GetPaging(string text, int offset, int pageSize)
        {

            string query = @"
SELECT c.*, cap.Amount AS Hutang, car.Amount PiutangJalan, car.Installment AS PiutangCicil  FROM Customer  c
LEFT JOIN customeraccountpayable cap ON cap.Customer=c.Code
LEFT JOIN customeraccountreceivable car ON car.Customer =c.Code

WHERE c.Name LIKE CONCAT ('%', @TEXT ,'%') 
OR c.Address LIKE CONCAT ('%', @TEXT ,'%') 
OR c.Phone LIKE CONCAT ('%', @TEXT ,'%') 
LIMIT  @pageSize OFFSET @offset
";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            List<Customer> list = DBUtil.ExecuteMapper<Customer>(context, new Customer());

            return list;
        }

        public static int GetRecordCount(string text)
        {
            int result = 0;
            IDBHelper context = new DBHelper();
            context.CommandText = @" SELECT COUNT(*) FROM Customer 
WHERE Name LIKE concat ('%', @text ,'%') 
OR Address LIKE concat ('%', @text ,'%') 
OR Phone LIKE concat ('%', @text ,'%') 

  
            ";
            context.AddParameter("@Text", text);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;
        }


        public static List<Customer> GetOnSales()
        {


            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT DISTINCT c.*, 0 AS Hutang, 0 AS PiutangJalan, 0 AS PiutangCicil FROM sale d
JOIN Customer c ON c.Code = d.Customer
";
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Customer>(context, new Customer());
        }
    }
}
