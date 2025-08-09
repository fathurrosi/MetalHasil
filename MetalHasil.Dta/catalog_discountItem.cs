using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccessLayer;
using System.Data;
using MetalHasil.Dto.Enums;

namespace MetalHasil.Dta
{
    public class catalog_discountItem
    {

        public static int Insert(string catalog_code, decimal discount, DiscountType discount_type = DiscountType.DiscountQty)
        {
            string sql = @"
INSERT INTO catalog_discount 
	(catalog_code, 
	discount, 
	discount_type
	)
	VALUES
	(
	@catalog_code, 
	@discount, 
	@discount_type
	);

";
            IDBHelper context = new DBHelper();
            context.CommandText = sql;
            context.CommandType = CommandType.Text;
            context.AddParameter("@catalog_code", catalog_code);
            context.AddParameter("@discount", discount);
            context.AddParameter("@discount_type", (int)discount_type);

            return DBUtil.ExecuteNonQuery(context);
        }

    }
}
