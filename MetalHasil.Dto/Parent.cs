using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccessLayer;

namespace MetalHasil.Dto
{

    public class CategoryParent : IDataMapper<CategoryParent>
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }
        public string Parent { get; set; }
        public string Unit { get; set; }
        public int Selected { get; set; }
        public CategoryParent Map(System.Data.IDataReader reader)
        {
            CategoryParent obj = new CategoryParent();
            obj.Code = reader["Code"].ToString();
            obj.Name = reader["Name"].ToString();
            obj.Description = reader["Desc"].ToString();
            obj.Selected = reader["selected"] is DBNull ? 0 : Convert.ToInt32(reader["selected"]);
            return obj;
        }
    }
    class Parent
    {
    }
}
