using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MetalHasil.Dto;
using DataAccessLayer;
using System.Data;

namespace MetalHasil.Dta
{
    public class CustomerSellingPriceItem
    {
        public static CustomerSellingPrice UpdateHarga(string customerCode, string catalogCode, decimal price, string Username)
        {

            IDBHelper context = new DBHelper();
            context.CommandText = @"

INSERT INTO sellingprice 
	(
	Price, 
	Created, 
	CreatedBy, 
	CustomerCode, 
	CatalogCode
	)
	VALUES
	(
	@Price, 
	@Created, 
	@CreatedBy, 
	@CustomerCode, 
	@CatalogCode
	);


SELECT p.* , c.Name CustomerName, ct.Name CatalogName FROM sellingprice  p

INNER JOIN Customer c ON c.Code = p.CustomerCode
INNER JOIN Catalog ct ON ct.Code = p.CatalogCode

Where CustomerCode =@customerCode and CatalogCode =@CatalogCode
order by id desc
limit 1

";
            context.AddParameter("@CustomerCode", customerCode);
            context.AddParameter("@CatalogCode", catalogCode);
            context.AddParameter("@Price", price);
            context.AddParameter("@CreatedBy", Username);
            context.AddParameter("@Created", DateTime.Now);
            context.CommandType = CommandType.Text;

            return DBUtil.ExecuteMapper<CustomerSellingPrice>(context, new CustomerSellingPrice()).FirstOrDefault();

        }


        public static CustomerSellingPrice GetSellingPriceByCode(string customerCode, string catalogCode)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT p.* , c.Name CustomerName, ct.Name CatalogName FROM sellingprice  p
INNER JOIN Customer c ON c.Code = p.CustomerCode
INNER JOIN Catalog ct ON ct.Code = p.CatalogCode

Where CustomerCode =@customerCode and CatalogCode =@CatalogCode
order by id desc
limit 1
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@customerCode", customerCode);
            context.AddParameter("@CatalogCode", catalogCode);
            return DBUtil.ExecuteMapper<CustomerSellingPrice>(context, new CustomerSellingPrice()).FirstOrDefault();
        }


        public static List<CustomerSellingPrice> GetPaging(string text, int offset, int pageSize)
        {

            string query = @"

SELECT p.*, c.Name CustomerName, ct.Name CatalogName FROM sellingprice p
INNER JOIN Customer c ON c.Code = p.CustomerCode
INNER JOIN Catalog ct ON ct.Code = p.CatalogCode
INNER JOIN (

SELECT CustomerCode, CatalogCode, MAX( id ) Max_ID FROM sellingprice  c
GROUP BY CustomerCode, CatalogCode ) t ON t.Max_ID = p.id

WHERE c.Name LIKE CONCAT ('%', @text ,'%') 
OR ct.Name LIKE CONCAT ('%', @text ,'%') 
LIMIT  @pageSize OFFSET @offset
";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            List<CustomerSellingPrice> list = DBUtil.ExecuteMapper<CustomerSellingPrice>(context, new CustomerSellingPrice());

            return list;
        }

        public static int GetRecordCount(string text)
        {
            int result = 0;
            IDBHelper context = new DBHelper();
            context.CommandText = @" SELECT COUNT(*) 


SELECT Count(1) total FROM sellingprice p
INNER JOIN Customer c ON c.Code = p.CustomerCode
INNER JOIN Catalog ct ON ct.Code = p.CatalogCode
INNER JOIN (

SELECT CustomerCode, CatalogCode, MAX( id ) Max_ID FROM sellingprice  c
GROUP BY CustomerCode, CatalogCode ) t ON t.Max_ID = p.id

WHERE c.Name LIKE CONCAT ('%', @text ,'%') 
OR ct.Name LIKE CONCAT ('%', @text ,'%') 
  
            ";
            context.AddParameter("@Text", text);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;
        }


    }
}
