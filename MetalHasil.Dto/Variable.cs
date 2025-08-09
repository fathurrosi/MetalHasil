using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccessLayer;

namespace MetalHasil.Dto
{
    public class Variable : IDataMapper<Variable>
    {
        public string Display { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public int ID { get; set; }
        public int Sequence { get; set; }

        public Variable Map(System.Data.IDataReader reader)
        {
            Variable obj = new Variable();
            obj.ID = Convert.ToInt32(reader["ID"]);
            obj.Display = reader["Display"].ToString();
            obj.Value = reader["Value"].ToString();
            obj.Name = reader["Name"].ToString();
            int seq = 0;
            int.TryParse(reader["Sequence"].ToString(), out seq);
            obj.Sequence = seq;

            return obj;
        }
    }
}
