using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccessLayer;

namespace MetalHasil.Dto
{
    public class Unit : IDataMapper<Unit>
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public string EditedBy { get; set; }

        public DateTime? Created { get; set; }
        public DateTime? Edited { get; set; }

        public Unit Map(System.Data.IDataReader reader)
        {
            Unit obj = new Unit();
            obj.Code = reader["Code"].ToString();
            obj.Name = reader["Name"].ToString();
            obj.Description = reader["Description"].ToString();
            obj.CreatedBy = reader["CreatedBy"].ToString();
            obj.EditedBy = reader["EditedBy"].ToString();


            obj.Created = (reader["Created"] is System.DBNull) ? (DateTime?)null : Convert.ToDateTime(reader["Created"]);

            obj.Edited = (reader["Edited"] is System.DBNull) ? (DateTime?)null : Convert.ToDateTime(reader["Edited"]);



            return obj;
        }
    }

}
