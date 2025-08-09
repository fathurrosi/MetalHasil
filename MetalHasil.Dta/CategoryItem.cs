using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccessLayer;
using MetalHasil.Dto;
using System.Data;

namespace MetalHasil.Dta
{
    public class CategoryItem
    {
        public static List<Category> GetAll()
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT c.code,c.Name,c.Description, p.Name AS Parent,u.Name AS Unit  FROM Category c
LEFT JOIN Unit u ON u.code = c.Unit
inner join categoryparent p on p.code  = c.Parent and p.selected =1
";
            context.CommandType = CommandType.Text;

            return DBUtil.ExecuteMapper<Category>(context, new Category());
        }

        public static List<Category> GetPaging(string text, int offset, int pageSize)
        {
            string query = @"
SELECT c.code,c.Name,c.Description, p.Name AS Parent,u.Name AS Unit  
FROM Category c
LEFT JOIN Unit u ON u.code = c.Unit
inner join categoryparent p on p.code  = c.Parent and p.selected =1

WHERE c.NAME LIKE concat ('%', @text ,'%') 
OR c.Description LIKE concat ('%', @text ,'%') 
LIMIT  @pageSize OFFSET @offset
";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            List<Category> list = DBUtil.ExecuteMapper<Category>(context, new Category());

            return list;
        }


        public static int GetRecordCount(string text)
        {
            int result = 0;
            IDBHelper context = new DBHelper();
            context.CommandText = @" 
SELECT count(*) Total FROM Category c
inner join categoryparent p on p.code  = c.Parent and p.selected =1
WHERE c.NAME LIKE concat ('%', @text ,'%') 
OR c.Description LIKE concat ('%', @text ,'%') 
  
            ";
            context.AddParameter("@Text", text);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;
        }


        public static Category Save(Category item)
        {
            string query = @"
INSERT INTO category 
	(CODE, 
	NAME, 
	Description, Unit, Parent
	)
	VALUES
	(@Code, 
	@Name, 
	@Description,  @Unit, @Parent
	);

  ";
            Category existing = GetByCode(item.Code);
            if (existing != null)
            {
                query = @"

UPDATE category 
	SET	
	NAME = @Name , 
	Description = @Description	,Unit = @Unit, Parent =@Parent
	WHERE
	CODE = @Code ;
";

            }
            //else
            //{
            //    item.Code = string.Format("cat{0:yyyyMMddHHmmss}", DateTime.Now);
            //}

            IDBHelper context = new DBHelper();
            context.AddParameter("@Code", item.Code);
            context.AddParameter("@Name", item.Name);

            context.AddParameter("@Unit", item.Unit);
            context.AddParameter("@Parent", item.Parent);

            context.AddParameter("@Description", item.Description);
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            DBUtil.ExecuteNonQuery(context);

            return GetByCode(item.Code);
        }

        public static Category GetByCode(string Code)
        {
            string query = @"
SELECT c.* FROM Category c

WHERE Code =@Code
  ";

            IDBHelper context = new DBHelper();
            context.AddParameter("@Code", Code);
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Category>(context, new Category()).FirstOrDefault();
        }

        public static int Delete(string Code)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
DELETE FROM Catalog
WHERE Category=@Code;

DELETE FROM Category
      Where Code=@Code;
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", Code);

            return DBUtil.ExecuteNonQuery(context);
        }

    }
}

