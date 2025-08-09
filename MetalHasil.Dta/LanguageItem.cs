using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MetalHasil.Dto;
using DataAccessLayer;
using System.Data;

namespace MetalHasil.Dta
{
    public class LanguageItem
    {
        public static List<Language> GetAll()
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @" SELECT * FROM Language";
            context.CommandType = CommandType.Text;

            return DBUtil.ExecuteMapper<Language>(context, new Language());
        }
    }
}
