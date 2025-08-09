//using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccessLayer;

namespace MetalHasil.Dto
{
    public class Menu : IDataMapper<Menu>
    {
        private bool _Enabled = false;

        public bool Enabled
        {
            get { return _Enabled; }
            set { _Enabled = value; }
        }


        public int ID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }

        public int ParentID { get; set; }

        public int? Sequence { get; set; }
        public string Shortcut { get; set; }

        public bool Ctrl { get; set; }
        public bool Shift { get; set; }
        public bool Alt { get; set; }

        public Menu Map(System.Data.IDataReader reader)
        {
            Menu obj = new Menu();
            obj.ID = reader["ID"] is DBNull ? 0 : Convert.ToInt32(reader["ID"]);
            obj.Code = string.Format("{0}", reader["Code"]);
            obj.Name = string.Format("{0}", reader["Name"]);
         
            obj.Description = reader["Description"].ToString();
            obj.ParentID = reader["ParentID"] is DBNull ? 0 : Convert.ToInt32(reader["ParentID"]);
            obj.Sequence = (reader["Sequence"] is System.DBNull) ? 0 : Convert.ToInt32(reader["Sequence"]);
            obj.Shortcut = reader["Shortcut"].ToString();
            obj.Ctrl = reader["Ctrl"] is DBNull ? false : Convert.ToBoolean(reader["Ctrl"]);
            obj.Shift = reader["Shift"] is DBNull ? false : Convert.ToBoolean(reader["Shift"]);
            obj.Alt = reader["Alt"] is DBNull ? false : Convert.ToBoolean(reader["Alt"]);

            return obj;
        }
    }

}
