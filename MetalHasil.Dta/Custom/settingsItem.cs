using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MetalHasil.Dto;
using DataAccessLayer;

namespace MetalHasil.Dta
{
    public partial class settingsItem
    {
        public static settings GetByTerminal(string base_id, string disk_id)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"SELECT * FROM settings
            WHERE base_id  = @base_id and disk_id=@disk_id ";
            context.AddParameter("@base_id", base_id);
            context.AddParameter("@disk_id", disk_id);
            context.CommandText = sqlQuery;
            context.CommandType = System.Data.CommandType.Text;
            return DBUtil.ExecuteMapper<settings>(context, new settings()).FirstOrDefault();
        }

        /// <summary>
        /// Execute Insert to TABLE settings
        /// </summary>        
        public static settings Insert(settings obj)
        {
            IDBHelper context = new DBHelper();
            string sqlQuery = @"

INSERT INTO settings(ukuran_struk, base_id, disk_id) 
VALUES      (@ukuran_struk, @base_id,@disk_id);

select * from settings where id=LAST_INSERT_ID();

";
            context.AddParameter("@ukuran_struk", obj.ukuran_struk);
            context.AddParameter("@base_id", obj.base_id);
            context.AddParameter("@disk_id", obj.disk_id);
            context.CommandText = sqlQuery;
            context.CommandType = System.Data.CommandType.Text;
            return DBUtil.ExecuteMapper<settings>(context, new settings()).FirstOrDefault();
        }

    }
}
