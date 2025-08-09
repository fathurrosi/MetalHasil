using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccessLayer;

namespace MetalHasil.Dto
{
    public class Language : IDataMapper<Language>
    {
        public string ID { get; set; }
        public string Label { get; set; }
        public string CCode { get; set; }
        public Language Map(System.Data.IDataReader reader)
        {
            Language obj = new Language();
            obj.ID= string.Format("{0}", reader["ID"]);
            obj.Label = reader["Label"].ToString();
            obj.CCode = reader["CCode"].ToString();


            return obj;
        }
    }
}
