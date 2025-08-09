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
    public class SupplierItem
    {
        public static List<Supplier> GetPaging(string text, int offset, int pageSize)
        {
            string query = @"
SELECT * FROM Supplier 

WHERE NAME LIKE concat ('%', @text ,'%') 
OR Address LIKE concat ('%', @text ,'%') 
OR Phone LIKE concat ('%', @text ,'%') 
OR Description LIKE concat ('%', @text ,'%') 
OR Class LIKE concat ('%', @text ,'%') 
LIMIT  @pageSize OFFSET @offset
";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            List<Supplier> list = DBUtil.ExecuteMapper<Supplier>(context, new Supplier());

            return list;
        }


        public static int GetRecordCount(string text)
        {
            int result = 0;
            IDBHelper context = new DBHelper();
            context.CommandText = @" SELECT count(*)
  FROM Supplier 


WHERE NAME LIKE concat ('%', @text ,'%') 
OR Address LIKE concat ('%', @text ,'%') 
OR Phone LIKE concat ('%', @text ,'%') 
OR Description LIKE concat ('%', @text ,'%') 
OR Class LIKE concat ('%', @text ,'%') 
  
            ";
            context.AddParameter("@Text", text);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;
        }

        public static Supplier GetByCode(string Code)
        {
            string query = @"
SELECT *
  FROM Supplier
Where Code =@Code
  ";

            IDBHelper context = new DBHelper();
            context.AddParameter("@Code", Code);
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Supplier>(context, new Supplier()).FirstOrDefault();
        }

        public static int Delete(string Code)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
DELETE FROM Supplier
      Where Code=@Code
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", Code);

            return DBUtil.ExecuteNonQuery(context);
        }

        public static Supplier Insert(Supplier supp, string Username)
        {

            IDBHelper context = new DBHelper();
            context.CommandText = @"

INSERT INTO Supplier
           (Code,Name
           ,Address
           ,Phone
           ,Class, Description
           ,CreatedDate
           ,CreatedBy)
     VALUES
           (@Code,@Name
           ,@Address
           ,@Phone
           ,@Class,@Description
           , NOW()
           ,@CreatedBy)";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Name", supp.Name);
            context.AddParameter("@Code", supp.Code);
            context.AddParameter("@Address", supp.Address);
            context.AddParameter("@Phone", supp.Phone);
            context.AddParameter("@Description", supp.Description);
            context.AddParameter("@Class", supp.Class);
            context.AddParameter("@CreatedBy", Username);
            DBUtil.ExecuteNonQuery(context);


            return GetByCode(supp.Code);
        }


//        public static Supplier Insert(string code, string name, string desc, string level, string Username)
//        {

//            IDBHelper context = new DBHelper();
//            context.CommandText = @"
//INSERT INTO Supplier
//           (Code,Name,Class, Description, CreatedDate,CreatedBy)
//     VALUES
//           (@Code,@Name,@Class, @Description, NOW(),@CreatedBy) ;
//
//Select * from Supplier where Code = @Code;
//";
//            context.CommandType = CommandType.Text;
//            context.AddParameter("@Name", name);
//            context.AddParameter("@Code", code);
//            context.AddParameter("@Class", level);
//            context.AddParameter("@Description", desc);

//            context.AddParameter("@CreatedBy", Username);


//            return DBUtil.ExecuteMapper<Supplier>(context, new Supplier()).FirstOrDefault();
//        }

        public static Supplier Update(Supplier supp, string Username)
        {


            IDBHelper context = new DBHelper();
            context.CommandText = @"

UPDATE Supplier
   SET Name = @Name
      ,Address = @Address
      ,Phone= @Phone
      ,Class= @Class
    , Description = @Description
      ,ModifiedDate = Now()
      ,ModifiedBy = @ModifiedBy
 WHERE Code=@Code ;

select * from Supplier 
WHERE Code=@Code
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Code", supp.Code);
            context.AddParameter("@Name", supp.Name);
            context.AddParameter("@Address", supp.Address);
            context.AddParameter("@Phone", supp.Phone);
            context.AddParameter("@Description", supp.Description);
            context.AddParameter("@Class", supp.Class);
            context.AddParameter("@ModifiedBy", Username);
            return DBUtil.ExecuteMapper<Supplier>(context, new Supplier()).FirstOrDefault();
        }


        public static List<Supplier> GetAll()
        {
            string query = @"
SELECT *  FROM Supplier
  ";

            IDBHelper context = new DBHelper();
            context.CommandText = query;
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Supplier>(context, new Supplier());
        }


        public static List<Supplier> GetOnPurchases()
        {

            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT DISTINCT c.* FROM Purchase d
JOIN Supplier c ON c.Code = d.Supplier
";
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<Supplier>(context, new Supplier());
        }
    }
}
