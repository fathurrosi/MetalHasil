using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using MetalHasil.Dto;

namespace MetalHasil.Dta
{
    public class CatalogItem
    {
        public static List<Catalog> GetAllStockedCatalog()
        {
            string query = @"
SELECT c.*, ca.Name as CategoryName, u.name as UnitName
  FROM Catalog c
Inner Join Unit u on c.Unit = u.Code
INNER JOIN Category ca ON ca.code = c.Category
INNER JOIN categoryparent pca ON pca.code  = ca.Parent AND pca.selected =1
where isdeleted =0
  ORDER BY c.Name
  ";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog());
        }

        public static List<Catalog> GetAll()
        {
            string query = @"
SELECT c.*, ca.Name as CategoryName, u.name as UnitName
  FROM Catalog c
Inner Join Unit u on c.Unit = u.Code
INNER JOIN Category ca ON ca.code = c.Category
INNER JOIN categoryparent pca ON pca.code  = ca.Parent AND pca.selected =1
where isdeleted =0
  ORDER BY c.Name
  ";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog());
        }



        public static List<Catalog> GetByCategory(string categoriCode)
        {
            string query = @"
SELECT c.*, ca.Name as CategoryName, u.name as UnitName
  FROM Catalog c
Inner Join Unit u on c.Unit = u.Code
Inner Join Category ca on ca.code = c.Category
INNER JOIN categoryparent pca ON pca.code  = ca.Parent AND pca.selected =1
WHERE CatalogType ='Item' and isdeleted =0
AND ca.code  = @CategoryCode
  ORDER BY c.Name
  ";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@CategoryCode", categoriCode);
            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog());
        }

        public static List<Catalog> GetItems()
        {
            string query = @"
SELECT c.*, ca.Name as CategoryName, u.name as UnitName
  FROM Catalog c
Inner Join Unit u on c.Unit = u.Code
INNER JOIN Category ca ON ca.code = c.Category
INNER JOIN categoryparent pca ON pca.code  = ca.Parent AND pca.selected =1
WHERE CatalogType ='Item' and isdeleted =0
  ORDER BY c.Name
  ";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog());
        }


        public static List<Catalog> GetPaging(string text, int offset, int pageSize, string category)
        {
            string query = @"
SELECT c.*, ca.Name as CategoryName, u.name as UnitName
  FROM Catalog c
Inner Join Unit u on c.Unit = u.Code
INNER JOIN Category ca ON ca.code = c.Category
INNER JOIN categoryparent pca ON pca.code  = ca.Parent AND pca.selected =1
WHERE c.NAME LIKE concat ('%', @text ,'%') and isdeleted =0
AND ca.Code = @Category
order by c.name
LIMIT  @pageSize OFFSET @offset
";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@Category", category);

            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            List<Catalog> list = DBUtil.ExecuteMapper<Catalog>(context, new Catalog());

            return list;

        }

        public static DataTable GetPagingTableStock(string text, int offset, int pageSize, string category)
        {
            string query = @"
CREATE TEMPORARY TABLE tBeli ENGINE=MEMORY 
AS (


SELECT pd.catalog CatalogCode, c.name CatalogName, SUM( qty) TotalStock, SUM(totalPrice) TotalRupiah, 'Pembelian' TransType FROM purchasedetail pd
LEFT JOIN Catalog c ON c.Code =pd.catalog
INNER JOIN Category ca ON ca.code = c.Category
INNER JOIN categoryparent pca ON pca.code  = ca.Parent AND pca.selected =1
GROUP BY pd.catalog

 );

CREATE TEMPORARY TABLE tJual ENGINE=MEMORY 
AS (
SELECT sd.catalog CatalogCode, c.name CatalogName, SUM( qty) TotalStock, SUM(sd.totalPrice) TotalRupiah ,'Penjualan' TransType FROM saledetail sd
LEFT JOIN Catalog c ON c.Code =sd.catalog
INNER JOIN Category ca ON ca.code = c.Category
INNER JOIN categoryparent pca ON pca.code  = ca.Parent AND pca.selected =1
GROUP BY sd.Catalog 

 );


SELECT c.Code, c.Name, CASE WHEN  c.stock IS NULL THEN 0 ELSE c.stock END  Stock
, CASE WHEN  c.bp_1  IS NULL THEN 0 ELSE c.bp_1  END bp_1 
, CASE WHEN  c.bp_2  IS NULL THEN 0 ELSE c.bp_2  END bp_2
, CASE WHEN  c.bp_3  IS NULL THEN 0 ELSE c.bp_3  END bp_3
, CASE WHEN  c.bp_4  IS NULL THEN 0 ELSE c.bp_4  END bp_4
, CASE WHEN  c.bp_5  IS NULL THEN 0 ELSE c.bp_5  END bp_5
, ca.Name AS CategoryName
, u.name AS UnitName
, c.stock * c.bp_4 AS TotalRupiah_Harga3
, tb.TotalStock TotalStock_Beli
, tb.TotalRupiah TotalRupiah_Beli
, tj.TotalStock TotalStock_Jual
, tj.TotalRupiah TotalRupiah_Jual
, ( (CASE WHEN  c.stock IS NULL THEN 0 ELSE c.stock END) - 
    (CASE WHEN tb.TotalStock IS NULL THEN 0  ELSE tb.TotalStock END - CASE WHEN tj.TotalStock IS NULL THEN 0 ELSE  tj.TotalStock END) 
  ) Stok_Awal
, c.stock_remark
FROM Catalog c
LEFT JOIN Unit u ON c.Unit = u.Code
LEFT JOIN Category ca ON ca.code = c.Category
INNER JOIN categoryparent pca ON pca.code  = ca.Parent AND pca.selected =1

LEFT JOIN tBeli tb ON tb.CatalogCode = c.Code 
LEFT JOIN tJual tj ON tj.CatalogCode = c.Code

WHERE c.NAME LIKE concat ('%', @text ,'%') and c.isdeleted =0

order by c.name
LIMIT  @pageSize OFFSET @offset;

DROP TABLE tJual;
DROP TABLE tBeli;

";

            if (!string.IsNullOrEmpty(category))
            {
                query = @"
CREATE TEMPORARY TABLE tBeli ENGINE=MEMORY 
AS (


SELECT pd.catalog CatalogCode, c.name CatalogName, SUM( qty) TotalStock, SUM(totalPrice) TotalRupiah, 'Pembelian' TransType FROM purchasedetail pd
LEFT JOIN Catalog c ON c.Code =pd.catalog
INNER JOIN Category ca ON ca.code = c.Category
INNER JOIN categoryparent pca ON pca.code  = ca.Parent AND pca.selected =1
GROUP BY pd.catalog

 );

CREATE TEMPORARY TABLE tJual ENGINE=MEMORY 
AS (
SELECT sd.catalog CatalogCode, c.name CatalogName, SUM( qty) TotalStock, SUM(sd.totalPrice) TotalRupiah ,'Penjualan' TransType FROM saledetail sd
LEFT JOIN Catalog c ON c.Code =sd.catalog
INNER JOIN Category ca ON ca.code = c.Category
INNER JOIN categoryparent pca ON pca.code  = ca.Parent AND pca.selected =1

GROUP BY sd.Catalog 

 );


SELECT c.Code, c.Name, CASE WHEN  c.stock IS NULL THEN 0 ELSE c.stock END  Stock
, CASE WHEN  c.bp_1  IS NULL THEN 0 ELSE c.bp_1  END bp_1 
, CASE WHEN  c.bp_2  IS NULL THEN 0 ELSE c.bp_2  END bp_2
, CASE WHEN  c.bp_3  IS NULL THEN 0 ELSE c.bp_3  END bp_3
, CASE WHEN  c.bp_4  IS NULL THEN 0 ELSE c.bp_4  END bp_4
, CASE WHEN  c.bp_5  IS NULL THEN 0 ELSE c.bp_5  END bp_5
, ca.Name AS CategoryName
, u.name AS UnitName
, c.stock * c.bp_4 AS TotalRupiah_Harga3
, tb.TotalStock TotalStock_Beli
, tb.TotalRupiah TotalRupiah_Beli
, tj.TotalStock TotalStock_Jual
, tj.TotalRupiah TotalRupiah_Jual
, ( (CASE WHEN  c.stock IS NULL THEN 0 ELSE c.stock END) - 
    (CASE WHEN tb.TotalStock IS NULL THEN 0  ELSE tb.TotalStock END - CASE WHEN tj.TotalStock IS NULL THEN 0 ELSE  tj.TotalStock END) 
  ) Stok_Awal
, c.stock_remark
FROM Catalog c
LEFT JOIN Unit u ON c.Unit = u.Code
LEFT JOIN Category ca ON ca.code = c.Category
INNER JOIN categoryparent pca ON pca.code  = ca.Parent AND pca.selected =1

LEFT JOIN tBeli tb ON tb.CatalogCode = c.Code 
LEFT JOIN tJual tj ON tj.CatalogCode = c.Code


WHERE c.NAME LIKE concat ('%', @text ,'%') and c.isdeleted =0
AND ca.Code = @Category
order by c.name
LIMIT  @pageSize OFFSET @offset;


DROP TABLE tJual;
DROP TABLE tBeli;
";
            }
            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@Category", category);

            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            DataSet ds = DBUtil.ExecuteDataSet(context);
            if (ds != null && ds.Tables.Count > 0)
            {
                return ds.Tables[0];
            }

            return null;
        }

        public static DataTable GetPagingTable(string text, int offset, int pageSize, string category)
        {
            string query = @"
SELECT c.*, ca.Name as CategoryName, u.name as UnitName , c.stock * c.bp_3 AS total 
FROM Catalog c
Inner Join Unit u on c.Unit = u.Code
Inner Join Category ca on ca.code = c.Category
inner join categoryparent pca on pca.code  = ca.Parent and pca.selected =1

WHERE c.NAME LIKE concat ('%', @text ,'%') and isdeleted =0
AND ca.Code = @Category
order by c.name
LIMIT  @pageSize OFFSET @offset
";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@Category", category);

            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            //List<Catalog> list = DBUtil.ExecuteMapper<Catalog>(context, new Catalog());

            //return list;

            //return list;
            DataSet ds = DBUtil.ExecuteDataSet(context);
            if (ds != null && ds.Tables.Count > 0)
            {
                return ds.Tables[0];
            }

            return null;
        }

        public static List<Catalog> GetPaging(string text, int offset, int pageSize)
        {
            string query = @"
SELECT c.*, ca.Name as CategoryName, u.name as UnitName
  FROM Catalog c
Inner Join Unit u on c.Unit = u.Code
Inner Join Category ca on ca.code = c.Category

WHERE (c.NAME LIKE concat ('%', @text ,'%') 
OR ca.NAME LIKE concat ('%', @text ,'%') ) and isdeleted =0
order by c.name
LIMIT  @pageSize OFFSET @offset
";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            List<Catalog> list = DBUtil.ExecuteMapper<Catalog>(context, new Catalog());

            return list;
        }

        public static DataTable GetPagingTable(string text, int offset, int pageSize)
        {
            string query = @"
SELECT c.*, ca.Name as CategoryName, u.name as UnitName, c.stock * c.bp_3 AS total
  FROM Catalog c
Inner Join Unit u on c.Unit = u.Code
Inner Join Category ca on ca.code = c.Category
INNER JOIN categoryparent pca ON pca.code  = ca.Parent AND pca.selected =1

WHERE (c.NAME LIKE concat ('%', @text ,'%') 
OR ca.NAME LIKE concat ('%', @text ,'%') ) and isdeleted =0
order by c.name
LIMIT  @pageSize OFFSET @offset
";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            //List<Catalog> list = DBUtil.ExecuteMapper<Catalog>(context, new Catalog());

            //return list;
            DataSet ds = DBUtil.ExecuteDataSet(context);
            if (ds != null && ds.Tables.Count > 0)
            {
                return ds.Tables[0];
            }

            return null;
        }
        public static List<Catalog> SeachByName(string text)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @" 
SELECT c.*, ca.Name as CategoryName, u.name as UnitName
  FROM Catalog c
Inner Join Unit u on c.Unit = u.Code
Inner Join Category ca on ca.code = c.Category
inner join categoryparent pca on pca.code  = ca.Parent and pca.selected =1

WHERE ( c.NAME LIKE concat ('%', @text ,'%') ) and isdeleted =0
Order By c.Name
";
            context.AddParameter("@Text", text);
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog());
        }

        public static List<Catalog> GetByName(string text)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @" 
SELECT c.*, ca.Name as CategoryName, u.name as UnitName
  FROM Catalog c
Inner Join Unit u on c.Unit = u.Code
Inner Join Category ca on ca.code = c.Category
WHERE (c.NAME LIKE concat ('%', @text ,'%') 
OR ca.NAME LIKE concat ('%', @text ,'%') ) and isdeleted =0
Order By c.Name
";
            context.AddParameter("@Text", text);
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog());
        }

        public static int GetRecordCount(string text)
        {
            int result = 0;
            IDBHelper context = new DBHelper();
            context.CommandText = @" SELECT COUNT(1) 
  FROM Catalog c
Inner Join Unit u on c.Unit = u.Code
Inner Join Category ca on ca.code = c.Category
inner join categoryparent pca on pca.code  = ca.Parent and pca.selected =1
WHERE (c.NAME LIKE concat ('%', @text ,'%') 
OR ca.NAME LIKE concat ('%', @text ,'%') ) and isdeleted =0
            ";
            context.AddParameter("@Text", text);
            //context.AddParameter("@pageSize", pageSize);
            //context.AddParameter("@offset", offset);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;
        }

        public static Catalog GetByCode(string Code)
        {
            string query = @"
SELECT c.*, ca.Name as CategoryName, u.name as UnitName
  FROM Catalog c
Inner Join Unit u on c.Unit = u.Code
Inner Join Category ca on ca.code = c.Category
Where c.Code =@Code
and isdeleted =0
  ";

            IDBHelper context = new DBHelper();
            context.AddParameter("@Code", Code);
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog()).FirstOrDefault();
        }

        public static int Delete(string Code)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
Update Catalog set isdeleted =1
      Where Code=@Code
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", Code);

            return DBUtil.ExecuteNonQuery(context);
        }


        public static Catalog UpdateStokHarga(string Code
            , string remark
            , string Username
            , decimal bp_1
            , decimal bp_2
            , decimal bp_3
            , decimal bp_4
            , decimal bp_5
             , decimal sp_1
            , decimal sp_2
            , decimal sp_3
            , decimal sp_4
            , decimal sp_5  

            , decimal stock)
        {

            IDBHelper context = new DBHelper();
            context.CommandText = @"
UPDATE Catalog
SET ModifiedDate = Now()
, ModifiedBy = @ModifiedBy

, stock_remark =@stock_remark
, bp_1 = @bp_1 
, bp_2 = @bp_2 
, bp_3 = @bp_3 
, bp_4 = @bp_4 
, bp_5 = @bp_5 
, sp_1 = @sp_1
, sp_2 = @sp_2
, sp_3 = @sp_3
, sp_4 = @sp_4
, sp_5 = @sp_5
, stock = @stock
 WHERE Code=@Code ;

select * from Catalog
WHERE Code=@Code 
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", Code);
            context.AddParameter("@stock_remark", remark);
            context.AddParameter("@ModifiedBy", Username);
            context.AddParameter("@bp_1", bp_1);
            context.AddParameter("@bp_2", bp_2);
            context.AddParameter("@bp_3", bp_3);
            context.AddParameter("@bp_4", bp_4);
            context.AddParameter("@bp_5", bp_5);
            context.AddParameter("@sp_1", sp_1);
            context.AddParameter("@sp_2", sp_2);
            context.AddParameter("@sp_3", sp_3);
            context.AddParameter("@sp_4", sp_4);
            context.AddParameter("@sp_5", sp_5);

            //context.AddParameter("@qty_1", qty_1);
            //context.AddParameter("@qty_2", qty_2);
            //context.AddParameter("@qty_3", qty_3);
            //context.AddParameter("@qty_4", qty_4);
            //context.AddParameter("@qty_5", qty_5);
            context.AddParameter("@stock", stock);

            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog()).FirstOrDefault();
        }



//        public static Catalog UpdateStokHarga(string Code
//            , string remark
//            , string Username
//            , decimal bp_1
//            , decimal bp_2
//            , decimal bp_3
//            , decimal bp_4
//            , decimal bp_5
//             , decimal sp_1
//            , decimal sp_2
//            , decimal sp_3

//            , decimal stock)
//        {


//            decimal sp_4 = 0;
//            decimal sp_5 = 0;
//            int qty_1 = 0;
//            int qty_2 = 0;
//            int qty_3 = 0;
//            int qty_4 = 0;
//            int qty_5 = 0;
//            IDBHelper context = new DBHelper();
//            context.CommandText = @"
//UPDATE Catalog
//SET ModifiedDate = Now()
//, ModifiedBy = @ModifiedBy
//
//, stock_remark =@stock_remark
//, bp_1 = @bp_1 
//, bp_2 = @bp_2 
//, bp_3 = @bp_3 
//, bp_4 = @bp_4 
//, bp_5 = @bp_5 
//, sp_1 = @sp_1
//, sp_2 = @sp_2
//, sp_3 = @sp_3
//, sp_4 = @sp_4
//, sp_5 = @sp_5
//, stock = @stock
// WHERE Code=@Code ;
//
//select * from Catalog
//WHERE Code=@Code 
//";
//            context.CommandType = CommandType.Text;
//            context.AddParameter("@Code", Code);
//            context.AddParameter("@stock_remark", remark);
//            context.AddParameter("@ModifiedBy", Username);
//            context.AddParameter("@bp_1", bp_1);
//            context.AddParameter("@bp_2", bp_2);
//            context.AddParameter("@bp_3", bp_3);
//            context.AddParameter("@bp_4", bp_4);
//            context.AddParameter("@bp_5", bp_5);
//            context.AddParameter("@sp_1", sp_1);
//            context.AddParameter("@sp_2", sp_2);
//            context.AddParameter("@sp_3", sp_3);
//            context.AddParameter("@sp_4", sp_4);
//            context.AddParameter("@sp_5", sp_5);

//            context.AddParameter("@qty_1", qty_1);
//            context.AddParameter("@qty_2", qty_2);
//            context.AddParameter("@qty_3", qty_3);
//            context.AddParameter("@qty_4", qty_4);
//            context.AddParameter("@qty_5", qty_5);
//            context.AddParameter("@stock", stock);

//            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog()).FirstOrDefault();
//        }

        public static Catalog Update(string Code, string name, string unit, string desc, byte[] productImage, string Username, string type, string category
, decimal bp_1
, decimal bp_2
, decimal bp_3
, decimal bp_4
, decimal bp_5
            , decimal sp_1
            , decimal sp_2
            , decimal sp_3
            , decimal sp_4
            , decimal sp_5

            , int qty_1
            , int qty_2
            , int qty_3
            , int qty_4
            , int qty_5
, decimal stock)
        {

            IDBHelper context = new DBHelper();
            context.CommandText = @"
UPDATE Catalog
SET Name = @Name
, Unit =@Unit, Category=@Category
, ModifiedDate = Now()
, ModifiedBy = @ModifiedBy
, CatalogType =@Type
, Category =@Category
, Description =@Description 
, bp_1 = @bp_1 
, bp_2 = @bp_2 
, bp_3 = @bp_3 
, bp_4 = @bp_4 
, bp_5 = @bp_5 
, sp_1 = @sp_1
, sp_2 = @sp_2
, sp_3 = @sp_3
, sp_4 = @sp_4
, sp_5 = @sp_5

, qty_1 = @qty_1
, qty_2 = @qty_2
, qty_3 = @qty_3
, qty_4 = @qty_4
, qty_5 = @qty_5

, stock = @stock
 WHERE Code=@Code ;

select * from Catalog
WHERE Code=@Code and isdeleted =0
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", Code);
            context.AddParameter("@Name", name);
            context.AddParameter("@Unit", unit);
            context.AddParameter("@Description", desc);
            context.AddParameter("@Category", category);
            context.AddParameter("@ModifiedBy", Username);
            context.AddParameter("@Type", type);
            context.AddParameter("@bp_1", bp_1);
            context.AddParameter("@bp_2", bp_2);
            context.AddParameter("@bp_3", bp_3);
            context.AddParameter("@bp_4", bp_4);
            context.AddParameter("@bp_5", bp_5);
            context.AddParameter("@sp_1", sp_1);
            context.AddParameter("@sp_2", sp_2);
            context.AddParameter("@sp_3", sp_3);
            context.AddParameter("@sp_4", sp_4);
            context.AddParameter("@sp_5", sp_5);

            context.AddParameter("@qty_1", qty_1);
            context.AddParameter("@qty_2", qty_2);
            context.AddParameter("@qty_3", qty_3);
            context.AddParameter("@qty_4", qty_4);
            context.AddParameter("@qty_5", qty_5);

            context.AddParameter("@stock", stock);

            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog()).FirstOrDefault();
        }



        public static Catalog Update(string Code, string name, string unit, string desc, byte[] productImage, string Username, string type, string category
, decimal bp_1
, decimal bp_2
, decimal bp_3
, decimal bp_4
, decimal bp_5
            , decimal sp_1
            , decimal sp_2
            , decimal sp_3
, decimal stock)
        {


            decimal sp_4 = 0;
            decimal sp_5 = 0;
            int qty_1 = 0;
            int qty_2 = 0;
            int qty_3 = 0;
            int qty_4 = 0;
            int qty_5 = 0;
            IDBHelper context = new DBHelper();
            context.CommandText = @"
UPDATE Catalog
SET Name = @Name
, Unit =@Unit, Category=@Category
, ModifiedDate = Now()
, ModifiedBy = @ModifiedBy
, CatalogType =@Type
, Category =@Category
, Description =@Description 
, bp_1 = @bp_1 
, bp_2 = @bp_2 
, bp_3 = @bp_3 
, bp_4 = @bp_4 
, bp_5 = @bp_5 
, sp_1 = @sp_1
, sp_2 = @sp_2
, sp_3 = @sp_3
, sp_4 = @sp_4
, sp_5 = @sp_5


, qty_1 = @qty_1
, qty_2 = @qty_2
, qty_3 = @qty_3
, qty_4 = @qty_4
, qty_5 = @qty_5

, stock = @stock
 WHERE Code=@Code ;

select * from Catalog
WHERE Code=@Code and isdeleted =0
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", Code);
            context.AddParameter("@Name", name);
            context.AddParameter("@Unit", unit);
            context.AddParameter("@Description", desc);
            context.AddParameter("@Category", category);
            context.AddParameter("@ModifiedBy", Username);
            context.AddParameter("@Type", type);
            context.AddParameter("@bp_1", bp_1);
            context.AddParameter("@bp_2", bp_2);
            context.AddParameter("@bp_3", bp_3);
            context.AddParameter("@bp_4", bp_4);
            context.AddParameter("@bp_5", bp_5);
            context.AddParameter("@sp_1", sp_1);
            context.AddParameter("@sp_2", sp_2);
            context.AddParameter("@sp_3", sp_3);
            context.AddParameter("@sp_4", sp_4);
            context.AddParameter("@sp_5", sp_5);

            context.AddParameter("@qty_1", qty_1);
            context.AddParameter("@qty_2", qty_2);
            context.AddParameter("@qty_3", qty_3);
            context.AddParameter("@qty_4", qty_4);
            context.AddParameter("@qty_5", qty_5);

            context.AddParameter("@stock", stock);

            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog()).FirstOrDefault();
        }



        //        public static Catalog Update(string Code, string name, string unit, string desc, byte[] productImage, string Username, string type, string category
        //, decimal bp_1
        //, decimal bp_2
        //, decimal bp_3
        //, decimal bp_4
        //, decimal bp_5
        //            , decimal sp_1
        //            , decimal sp_2
        //            , decimal sp_3
        //, decimal stock)
        //        {

        //            decimal sp_4 = 0;
        //            decimal sp_5 = 0;
        //            int qty_1 = 0;
        //            int qty_2 = 0;
        //            int qty_3 = 0;
        //            int qty_4 = 0;
        //            int qty_5 = 0;

        //            IDBHelper context = new DBHelper();
        //            context.CommandText = @"
        //UPDATE Catalog
        //SET Name = @Name
        //, Unit =@Unit, Category=@Category
        //, ModifiedDate = Now()
        //, ModifiedBy = @ModifiedBy
        //, CatalogType =@Type
        //, Category =@Category
        //, Description =@Description 
        //, bp_1 = @bp_1 
        //, bp_2 = @bp_2 
        //, bp_3 = @bp_3 
        //, bp_4 = @bp_4 
        //, bp_5 = @bp_5 
        //, sp_1 = @sp_1
        //, sp_2 = @sp_2
        //, sp_3 = @sp_3
        //, sp_4 = @sp_4
        //, sp_5 = @sp_5
        //, stock = @stock
        // WHERE Code=@Code ;
        //
        //select * from Catalog
        //WHERE Code=@Code and isdeleted =0
        //";
        //            context.CommandType = CommandType.Text;
        //            context.AddParameter("@Code", Code);
        //            context.AddParameter("@Name", name);
        //            context.AddParameter("@Unit", unit);
        //            context.AddParameter("@Description", desc);
        //            context.AddParameter("@Category", category);
        //            context.AddParameter("@ModifiedBy", Username);
        //            context.AddParameter("@Type", type);
        //            context.AddParameter("@bp_1", bp_1);
        //            context.AddParameter("@bp_2", bp_2);
        //            context.AddParameter("@bp_3", bp_3);
        //            context.AddParameter("@bp_4", bp_4);
        //            context.AddParameter("@bp_5", bp_5);
        //            context.AddParameter("@sp_1", sp_1);
        //            context.AddParameter("@sp_2", sp_2);
        //            context.AddParameter("@sp_3", sp_3);
        //            context.AddParameter("@sp_4", sp_4);
        //            context.AddParameter("@sp_5", sp_5);

        //            context.AddParameter("@qty_1", qty_1);
        //            context.AddParameter("@qty_2", qty_2);
        //            context.AddParameter("@qty_3", qty_3);
        //            context.AddParameter("@qty_4", qty_4);
        //            context.AddParameter("@qty_5", qty_5);

        //            context.AddParameter("@stock", stock);

        //            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog()).FirstOrDefault();
        //        }

        public static Catalog UpdateStock(string Code, decimal Stock, string stock_remark)
        {

            IDBHelper context = new DBHelper();
            context.CommandText = @"
UPDATE Catalog
SET  Stock =@Stock, stock_remark=@stock_remark
 WHERE Code=@Code;

select * from Catalog
WHERE Code=@Code 
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", Code);
            context.AddParameter("@stock_remark", stock_remark);
            context.AddParameter("@Stock", Stock);
            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog()).FirstOrDefault();
        }


        public static Catalog UpdateStock(string Code, decimal Stock)
        {

            IDBHelper context = new DBHelper();
            context.CommandText = @"
UPDATE Catalog
SET  Stock =@Stock
 WHERE Code=@Code;

select * from Catalog
WHERE Code=@Code 
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", Code);
            context.AddParameter("@Stock", Stock);
            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog()).FirstOrDefault();
        }

        public static Catalog Update(Catalog item)
        {

            IDBHelper context = new DBHelper();
            context.CommandText = @"
UPDATE Catalog
SET Name = @Name
, Unit =@Unit
, Category=@Category
, ModifiedDate = Now()
, ModifiedBy = @ModifiedBy
, CatalogType =@CatalogType
, Category =@Category
, Description =@Description 
, bp_1 = @bp_1 
, bp_2 = @bp_2 
, bp_3 = @bp_3 
, bp_4 = @bp_4 
, bp_5 = @bp_5 
, sp_1 = @sp_1
, sp_2 = @sp_2
, sp_3 = @sp_3
, Stock =@Stock
 WHERE Code=@Code ;

select * from Catalog
WHERE Code=@Code and isdeleted =0
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", item.Code);
            context.AddParameter("@Name", item.Name);
            context.AddParameter("@Unit", item.Unit);
            context.AddParameter("@Description", item.Description);
            context.AddParameter("@Category", item.Category);
            context.AddParameter("@ModifiedBy", item.ModifiedBy);
            context.AddParameter("@CatalogType", item.CatalogType);
            context.AddParameter("@bp_1", item.bp_1);
            context.AddParameter("@bp_2", item.bp_2);
            context.AddParameter("@bp_3", item.bp_3);
            context.AddParameter("@bp_4", item.bp_4);
            context.AddParameter("@bp_5", item.bp_5);
            context.AddParameter("@sp_1", item.sp_1);
            context.AddParameter("@sp_2", item.sp_2);
            context.AddParameter("@sp_3", item.sp_3);
            context.AddParameter("@sp_4", item.sp_4);
            context.AddParameter("@sp_5", item.sp_5);

            context.AddParameter("@qty_1", item.qty_1);
            context.AddParameter("@qty_2", item.qty_2);
            context.AddParameter("@qty_3", item.qty_3);
            context.AddParameter("@qty_4", item.qty_4);
            context.AddParameter("@qty_5", item.qty_5);

            context.AddParameter("@Stock", item.Stock);
            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog()).FirstOrDefault();
        }


        public static Catalog GetCatalogByNameCategory(string name, string category)
        {

            IDBHelper context = new DBHelper();
            context.CommandText = @"


SELECT c.*, ca.Name AS CategoryName, u.name AS UnitName
  FROM Catalog c
INNER JOIN Unit u ON c.Unit = u.Code
INNER JOIN Category ca ON ca.code = c.Category
INNER JOIN categoryparent pca ON pca.code  = ca.Parent AND pca.selected =1
WHERE  c.Category=@Category and c.Name =@CatalogName
           
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@CatalogName", name);
            context.AddParameter("@Category", category);

            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog()).FirstOrDefault();
        }


        public static Catalog GetCatalog(string name, string unit)
        {

            IDBHelper context = new DBHelper();
            context.CommandText = @"

SELECT * FROM Catalog
WHERE Name  =@Name
AND Unit = @Unit
AND isdeleted =0
           
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Name", name);


            context.AddParameter("@Unit", unit);

            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog()).FirstOrDefault();
        }

        public static Catalog Insert(string name, string unit, string desc, byte[] productImage, string Username, string type, string category
            , decimal bp_1
, decimal bp_2
, decimal bp_3
, decimal bp_4
, decimal bp_5
 , decimal sp_1
            , decimal sp_2
            , decimal sp_3
            , decimal sp_4
            , decimal sp_5

            , int qty_1
            , int qty_2
            , int qty_3
            , int qty_4
            , int qty_5
            , decimal stock)
        {
            string code = string.Format("Pro{0:yyyyMMddHHmmss}", DateTime.Now);
            IDBHelper context = new DBHelper();
            context.CommandText = @"

INSERT INTO Catalog
           ( Code
, Name
, Description
, CreatedDate
, CreatedBy
, Unit
, CatalogType
, Category
, bp_1 
, bp_2 
, bp_3 
, bp_4 
, bp_5 
, sp_1
, sp_2
, sp_3
, sp_4
, sp_5
, qty_1
, qty_2
, qty_3
, qty_4
, qty_5
, Stock )
     
VALUES ( @Code
, @Name
, @Description
, NOW()
, @CreatedBy
, @Unit
, @Type
, @Category
, @bp_1 
, @bp_2 
, @bp_3 
, @bp_4 
, @bp_5 
, @sp_1
, @sp_2
, @sp_3
, @sp_4
, @sp_5
 
, @qty_1
, @qty_2
, @qty_3
, @qty_4
, @qty_5
, @Stock);

SELECT * FROM Catalog WHERE Code = @Code and isdeleted =0;
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", code);
            context.AddParameter("@Name", name.Trim());
            context.AddParameter("@Description", desc);
            context.AddParameter("@Unit", unit.Trim());
            context.AddParameter("@CreatedBy", Username);
            context.AddParameter("@Category", category);
            context.AddParameter("@Type", type);
            context.AddParameter("@bp_1", bp_1);
            context.AddParameter("@bp_2", bp_2);
            context.AddParameter("@bp_3", bp_3);
            context.AddParameter("@bp_4", bp_4);
            context.AddParameter("@bp_5", bp_5);
            context.AddParameter("@sp_1", sp_1);
            context.AddParameter("@sp_2", sp_2);
            context.AddParameter("@sp_3", sp_3);
            context.AddParameter("@sp_4", sp_4);
            context.AddParameter("@sp_5", sp_5);

            context.AddParameter("@qty_1", qty_1);
            context.AddParameter("@qty_2", qty_2);
            context.AddParameter("@qty_3", qty_3);
            context.AddParameter("@qty_4", qty_4);
            context.AddParameter("@qty_5", qty_5);
            context.AddParameter("@Stock", stock);

            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog()).FirstOrDefault();
        }




        public static Catalog Insert(string name, string unit, string desc, byte[] productImage, string Username, string type, string category
            , decimal bp_1
, decimal bp_2
, decimal bp_3
, decimal bp_4
, decimal bp_5
 , decimal sp_1
            , decimal sp_2
            , decimal sp_3
            , decimal stock)
        {

            decimal sp_4 = 0;
            decimal sp_5 = 0;
            int qty_1 = 0;
            int qty_2 = 0;
            int qty_3 = 0;
            int qty_4 = 0;
            int qty_5 = 0;

            string code = string.Format("Pro{0:yyyyMMddHHmmss}", DateTime.Now);
            IDBHelper context = new DBHelper();
            context.CommandText = @"

INSERT INTO Catalog
           ( Code
, Name
, Description
, CreatedDate
, CreatedBy
, Unit
, CatalogType
, Category
, bp_1 
, bp_2 
, bp_3 
, bp_4 
, bp_5 
, sp_1
, sp_2
, sp_3
, sp_4
, sp_5
, qty_1
, qty_2
, qty_3
, qty_4
, qty_5
, Stock )
     
VALUES ( @Code
, @Name
, @Description
, NOW()
, @CreatedBy
, @Unit
, @Type
, @Category
, @bp_1 
, @bp_2 
, @bp_3 
, @bp_4 
, @bp_5 
, @sp_1
, @sp_2
, @sp_3
, @sp_4
, @sp_5
 
, @qty_1
, @qty_2
, @qty_3
, @qty_4
, @qty_5
, @Stock);

SELECT * FROM Catalog WHERE Code = @Code and isdeleted =0;
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", code);
            context.AddParameter("@Name", name.Trim());
            context.AddParameter("@Description", desc);
            context.AddParameter("@Unit", unit.Trim());
            context.AddParameter("@CreatedBy", Username);
            context.AddParameter("@Category", category);
            context.AddParameter("@Type", type);
            context.AddParameter("@bp_1", bp_1);
            context.AddParameter("@bp_2", bp_2);
            context.AddParameter("@bp_3", bp_3);
            context.AddParameter("@bp_4", bp_4);
            context.AddParameter("@bp_5", bp_5);
            context.AddParameter("@sp_1", sp_1);
            context.AddParameter("@sp_2", sp_2);
            context.AddParameter("@sp_3", sp_3);
            context.AddParameter("@sp_4", sp_4);
            context.AddParameter("@sp_5", sp_5);

            context.AddParameter("@qty_1", qty_1);
            context.AddParameter("@qty_2", qty_2);
            context.AddParameter("@qty_3", qty_3);
            context.AddParameter("@qty_4", qty_4);
            context.AddParameter("@qty_5", qty_5);
            context.AddParameter("@Stock", stock);

            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog()).FirstOrDefault();
        }

        public static void SubtractStock(string code, decimal stock, string subtrackedBy)
        {
            Catalog existing = GetByCode(code);
            if (existing != null)
            {
                decimal _stock = existing.Stock - stock;
                UpdateStock(existing.Code, _stock);
            }
        }
        public static void AddStock(string code, decimal stock, string addedBy)
        {
            Catalog existing = GetByCode(code);
            if (existing != null)
            {
                decimal _stock = existing.Stock + stock;
                UpdateStock(existing.Code, _stock);
            }
        }

        public static List<Catalog> GetOnPurchases()
        {
            string query = @"
SELECT DISTINCT c.* FROM Purchasedetail d
JOIN Catalog c ON c.Code = d.Catalog
  ";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog());
        }


        public static List<Catalog> GetOnSales()
        {
            string query = @"
SELECT DISTINCT c.* FROM saledetail d
JOIN Catalog c ON c.Code = d.Catalog
  ";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog());
        }

        public static List<Stocks> GetTransStockAll()
        {
            string query = @"
SELECT pd.catalog CatalogCode, c.name CatalogName, SUM( qty) TotalStock, SUM(totalPrice) TotalRupiah, 'Pembelian' TransType FROM purchasedetail pd
LEFT JOIN Catalog c ON c.Code =pd.catalog
GROUP BY pd.catalog

UNION ALL

SELECT sd.catalog CatalogCode, c.name CatalogName, SUM( qty) TotalStock, SUM(sd.totalPrice) TotalRupiah ,'Penjualan' TransType FROM saledetail sd
LEFT JOIN Catalog c ON c.Code =sd.catalog
GROUP BY sd.Catalog
  ";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Stocks>(context, new Stocks());
        }
    }
}
