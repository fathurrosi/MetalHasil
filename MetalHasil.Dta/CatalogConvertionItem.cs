using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccessLayer;
using System.Data;
using MetalHasil.Dto;

namespace MetalHasil.Dta
{
    public class CatalogConvertionItem
    {
        public static int Insert(
            string created_by,
            string catalog_code_from,
            string catalog_code_to,
            decimal catalog_from_stock_before,
            decimal catalog_from_stock_after,

            decimal catalog_to_stock_before,
            decimal catalog_to_stock_after,
            string stock_remark, decimal dec_Stock,
            decimal inc_Stock)
        {
            string sql = @"

INSERT INTO catalog_convertion 
	(
	created, 
	created_by, 
	catalog_from, 
	catalog_to, 
	catalog_from_stock_before, 
	catalog_from_stock_after, 
	catalog_to_stock_before, 
	catalog_to_stock_after, 
	stock_remark, 
	dec_stock, inc_Stock, deleted
	)
	VALUES
	(
	    @created, 
	    @created_by, 
	    @catalog_from, 
	    @catalog_to, 
	    @catalog_from_stock_before, 
	    @catalog_from_stock_after, 
	    @catalog_to_stock_before, 
	    @catalog_to_stock_after, 
	    @stock_remark, 
	    @dec_stock, @inc_Stock,0
	);
";
            IDBHelper context = new DBHelper();
            context.CommandText = sql;
            context.CommandType = CommandType.Text;
            context.AddParameter("@created", DateTime.Now);
            context.AddParameter("@created_by", created_by);
            context.AddParameter("@catalog_from", catalog_code_from);
            context.AddParameter("@catalog_to", catalog_code_to);
            context.AddParameter("@catalog_from_stock_before", catalog_from_stock_before);
            context.AddParameter("@catalog_from_stock_after", catalog_from_stock_after);
            context.AddParameter("@catalog_to_stock_before", catalog_to_stock_before);
            context.AddParameter("@catalog_to_stock_after", catalog_to_stock_after);
            context.AddParameter("@stock_remark", stock_remark);
            context.AddParameter("@dec_stock", dec_Stock);
            context.AddParameter("@inc_Stock", inc_Stock);

            return DBUtil.ExecuteNonQuery(context);
        }

        public static CatalogConvertion GetByID(int id)
        {
            string query = @"
SELECT cc.id, cf.name AsalBarang, ct.name MenjadiBarang, cc.created, cc.Created_by ,cc.stock_remark,
	catalog_from, 
	catalog_to, 
	catalog_from_stock_before, 
	catalog_from_stock_after, 
	catalog_to_stock_before, 
	catalog_to_stock_after,	
	dec_stock, 
	inc_stock
FROM catalog_convertion cc
LEFT JOIN Catalog cf ON cf.code =cc.catalog_from
LEFT JOIN Catalog ct ON ct.code =cc.catalog_to


WHERE cc.id=@ID
";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@ID", id);
            return DBUtil.ExecuteMapper<CatalogConvertion>(context, new CatalogConvertion()).FirstOrDefault();
        }

        public static List<CatalogConvertion> GetPaging(string text, int offset, int pageSize)
        {
            string query = @"
SELECT cc.id, cf.name AsalBarang, ct.name MenjadiBarang, cc.created, cc.Created_by ,cc.stock_remark,
	catalog_from, 
	catalog_to, 
	catalog_from_stock_before, 
	catalog_from_stock_after, 
	catalog_to_stock_before, 
	catalog_to_stock_after,	
	dec_stock, 
	inc_stock
FROM catalog_convertion cc
LEFT JOIN Catalog cf ON cf.code =cc.catalog_from
LEFT JOIN Catalog ct ON ct.code =cc.catalog_to


WHERE IFNULL(deleted ,0) <> 1 and 
( 
cf.NAME LIKE concat ('%', @text ,'%') 
OR ct.Name LIKE concat ('%', @text ,'%') 
)
LIMIT  @pageSize OFFSET @offset
";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            List<CatalogConvertion> list = DBUtil.ExecuteMapper<CatalogConvertion>(context, new CatalogConvertion());

            return list;
        }


        public static int GetRecordCount(string text)
        {
            int result = 0;
            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT  count(*) Total
FROM catalog_convertion cc
LEFT JOIN Catalog cf ON cf.code =cc.catalog_from
LEFT JOIN Catalog ct ON ct.code =cc.catalog_to


WHERE IFNULL(deleted ,0)  <> 1 and 
( cf.NAME LIKE concat ('%', @text ,'%') 
OR ct.Name LIKE concat ('%', @text ,'%') )
  
            ";
            context.AddParameter("@Text", text);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;
        }


        public static int Delete(int id)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
update catalog_convertion set deleted=1
WHERE id=@id
              ";
            context.AddParameter("@id", id);
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteNonQuery(context);
        }
    }
}

