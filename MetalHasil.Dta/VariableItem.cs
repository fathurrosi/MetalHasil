using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccessLayer;
using MetalHasil.Dto;
using System.Data;

namespace MetalHasil.Dta
{
    public class VariableItem
    {
        public static List<Variable> GetValiable(string name)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"SELECT * FROM Variable Where Name=@Name ORDER By Sequence asc";
            context.CommandType = CommandType.Text;
            context.AddParameter("@Name", name);

            return DBUtil.ExecuteMapper<Variable>(context, new Variable());
        }

    }
}
