
using System;
//using Thunder.Village.DataAccess;
using DataAccessLayer;
namespace MetalHasil.Dto
{
    public class settings : IDataMapper<settings>
    {
        #region settings Properties
        public Int32 id { get; set; }
        public Int32 ukuran_struk { get; set; }
        public string disk_id { get; set; }
        public string base_id { get; set; }


        #endregion
        public settings Map(System.Data.IDataReader reader)
        {
            settings obj = new settings();
            obj.id = Convert.ToInt32(reader["id"]);
            obj.ukuran_struk = reader["ukuran_struk"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ukuran_struk"]);
            obj.disk_id = string.Format("{0}", reader["disk_id"]);
            obj.base_id = string.Format("{0}", reader["base_id"]);
            return obj;
        }
    }
}