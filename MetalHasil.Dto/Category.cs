using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccessLayer;

namespace MetalHasil.Dto
{

    public class Category : IDataMapper<Category>
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }
        public string Parent { get; set; }
        public string Unit { get; set; }

        public Category Map(System.Data.IDataReader reader)
        {
            Category obj = new Category();
            obj.Code = reader["Code"].ToString();
            obj.Name = reader["Name"].ToString();
            obj.Parent = reader["Parent"].ToString();
            obj.Unit = reader["Unit"].ToString();
            obj.Description = reader["Description"].ToString();

            return obj;
        }
    }

}
