using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MetalHasil.Dto;
using DataAccessLayer;
using System.Data;

namespace MetalHasil.Dta
{
    public class UnitItem
    {
        public static List<Unit> GetAll()
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"SELECT * FROM Unit";
            context.CommandType = CommandType.Text;

            return DBUtil.ExecuteMapper<Unit>(context, new Unit());
        }

        public static List<Unit> GetPaging(string text, int offset, int pageSize)
        {
            string query = @"
SELECT *
  FROM Unit 

WHERE NAME LIKE concat ('%', @text ,'%') 
OR Description LIKE concat ('%', @text ,'%') 
LIMIT  @pageSize OFFSET @offset
";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            List<Unit> list = DBUtil.ExecuteMapper<Unit>(context, new Unit());

            return list;
        }


        public static int GetRecordCount(string text)
        {
            int result = 0;
            IDBHelper context = new DBHelper();
            context.CommandText = @" SELECT count(*)
  FROM Unit 

WHERE NAME LIKE concat ('%', @text ,'%') 
OR Description LIKE concat ('%', @text ,'%') 
  
            ";
            context.AddParameter("@Text", text);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;
        }


        public static Unit Save(Unit item)
        {
            string query = @"
INSERT INTO Unit 
	(CODE, 
	NAME, 
	Description, created, createdBy
	)
	VALUES
	(@Code, 
	@Name, 
	@Description, @created, @createdBy
	);

  ";
            Unit existing = GetByCode(item.Code);
            IDBHelper context = new DBHelper();
            if (existing != null)
            {
                query = @"

UPDATE Unit 
	SET	
	NAME = @Name , 
	Description = @Description	, Edited=@Edited, EditedBy=@EditedBy
	WHERE
	CODE = @Code ;
";
                context.AddParameter("@Edited", item.Edited);
                context.AddParameter("@EditedBy", item.EditedBy);

            }
            else
            {
                context.AddParameter("@created", item.Created);
                context.AddParameter("@createdBy", item.CreatedBy);

            }


            context.AddParameter("@Code", item.Code);
            context.AddParameter("@Name", item.Name);
            context.AddParameter("@Description", item.Description);
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            DBUtil.ExecuteNonQuery(context);

            return GetByCode(item.Code);
        }

        public static Unit GetByCode(string Code)
        {
            string query = @"
SELECT *
  FROM Unit
Where Code =@Code
  ";

            IDBHelper context = new DBHelper();
            context.AddParameter("@Code", Code);
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Unit>(context, new Unit()).FirstOrDefault();
        }

        public static int Delete(string Code)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
DELETE FROM Unit
      Where Code=@Code
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", Code);

            return DBUtil.ExecuteNonQuery(context);
        }

    }
}
