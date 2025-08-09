using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MetalHasil.Dto;
using DataAccessLayer;
using System.Data;

namespace MetalHasil.Dta
{
    public class SaleReturnDetailItem
    {
        internal static List<SaleReturnDetail> GetByReturnNo(string ReturnNo)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"	
SELECT 
	sd.ID, 
	sd.ReturnNo, 
	sd.Catalog, 
	sd.Price, 
	sd.Discount, 
	sd.Qty, 
	sd.TotalPrice, 
	sd.Sequence, 
	c.Unit, u.name UnitName, 
	sd.Created, 
	sd.CreatedBy, c.Name AS CatalogName FROM s_return_detail sd
LEFT JOIN Catalog c ON c.code = sd.Catalog
LEFT JOIN Unit u ON u.code = c.unit

WHERE sd.ReturnNo = @ReturnNo  
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@ReturnNo", ReturnNo);
            return DBUtil.ExecuteMapper<SaleReturnDetail>(context, new SaleReturnDetail());

        }
    }
}
