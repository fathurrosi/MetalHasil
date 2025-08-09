using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MetalHasil.Dto;
using DataAccessLayer;
using System.Data;

namespace MetalHasil.Dta
{
    public class CategoryParentItem
    {
        public static CategoryParent GetDefault()
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"SELECT * FROM CategoryParent Where Selected =1";
            context.CommandType = CommandType.Text;

            return DBUtil.ExecuteMapper<CategoryParent>(context, new CategoryParent()).FirstOrDefault();
        }
        public static List<CategoryParent> GetAll()
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"SELECT * FROM CategoryParent";
            context.CommandType = CommandType.Text;

            return DBUtil.ExecuteMapper<CategoryParent>(context, new CategoryParent());
        }

        public static List<CategoryParent> GetPaging(string text, int offset, int pageSize)
        {
            string query = @"
SELECT *
  FROM CategoryParent 

WHERE NAME LIKE concat ('%', @text ,'%') 
OR desc LIKE concat ('%', @text ,'%') 
LIMIT  @pageSize OFFSET @offset
";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            List<CategoryParent> list = DBUtil.ExecuteMapper<CategoryParent>(context, new CategoryParent());

            return list;
        }


        public static int GetRecordCount(string text)
        {
            int result = 0;
            IDBHelper context = new DBHelper();
            context.CommandText = @" SELECT count(*)
  FROM CategoryParent 

WHERE NAME LIKE concat ('%', @text ,'%') 
OR desc LIKE concat ('%', @text ,'%') 
  
            ";
            context.AddParameter("@Text", text);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;
        }


        public static CategoryParent Save(CategoryParent item)
        {
            string query = @"
INSERT INTO CategoryParent 
	(CODE, 
	NAME, 
	desc
	)
	VALUES
	(@Code, 
	@Name, 
	@desc
	);

  ";
            CategoryParent existing = GetByCode(item.Code);
            if (existing != null)
            {
                query = @"

UPDATE CategoryParent 
	SET	
	NAME = @Name , 
	desc = @desc	
	WHERE
	CODE = @Code ;
";

            }
            else
            {
                item.Code = string.Format("cat{0:yyyyMMddHHmmss}", DateTime.Now);
            }

            IDBHelper context = new DBHelper();
            context.AddParameter("@Code", item.Code);
            context.AddParameter("@Name", item.Name);


            context.AddParameter("@desc", item.Description);
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            DBUtil.ExecuteNonQuery(context);

            return GetByCode(item.Code);
        }

        public static CategoryParent GetByCode(string Code)
        {
            string query = @"
SELECT *
  FROM CategoryParent
Where Code =@Code
  ";

            IDBHelper context = new DBHelper();
            context.AddParameter("@Code", Code);
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<CategoryParent>(context, new CategoryParent()).FirstOrDefault();
        }

        public static int Delete(string Code)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
DELETE FROM CategoryParent
      Where Code=@Code
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", Code);

            return DBUtil.ExecuteNonQuery(context);
        }

    }
}

