using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;

namespace MetalHasil.Dta
{

//    public class SellingPriceItem
//    {
//        public static DataTable GetPagingTable(string text, int offset, int pageSize)
//        {
//            string query = @"
//SELECT c.*, ca.Name as CategoryName, u.name as UnitName
//  FROM Catalog c
//Inner Join Unit u on c.Unit = u.Code
//Inner Join Category ca on ca.code = c.Category
//
//WHERE (c.NAME LIKE concat ('%', @text ,'%') 
//OR ca.NAME LIKE concat ('%', @text ,'%') ) and isdeleted =0
//order by c.name
//LIMIT  @pageSize OFFSET @offset
//";

//            IDBHelper context = new DBHelper();
//            context.CommandText = query;
//            context.CommandType = CommandType.Text;
//            context.AddParameter("@text", text);
//            context.AddParameter("@pageSize", pageSize);
//            context.AddParameter("@offset", offset);

//            DataSet ds = DBUtil.ExecuteDataSet(context);
//            if (ds != null && ds.Tables.Count > 0)
//            {
//                return ds.Tables[0];
//            }

//            return null;
//        }

//        public static int GetRecordCount(string text)
//        {
//            int result = 0;
//            IDBHelper context = new DBHelper();
//            context.CommandText = @" SELECT COUNT(1) 
//  FROM Catalog c
//Inner Join Unit u on c.Unit = u.Code
//Inner Join Category ca on ca.code = c.Category
//WHERE (c.NAME LIKE concat ('%', @text ,'%') 
//OR ca.NAME LIKE concat ('%', @text ,'%') ) and isdeleted =0
//            ";
//            context.AddParameter("@Text", text);
//            //context.AddParameter("@pageSize", pageSize);
//            //context.AddParameter("@offset", offset);
//            context.CommandType = CommandType.Text;
//            object obj = DBUtil.ExecuteScalar(context);
//            if (obj != null)
//                int.TryParse(obj.ToString(), out result);
//            return result;
//        }
//    }


}
