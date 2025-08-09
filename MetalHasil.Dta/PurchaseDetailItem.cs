using DataAccessLayer;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using MetalHasil.Dto;

namespace MetalHasil.Dta
{
    public class PurchaseDetailItem
    {
        public static List<CstmPurchasesPerSupplierMonthly> GetTotalPurchasesMonthly(DateTime month)
        {
            string sql = @"
SELECT c.Name AS Item ,SUM(sd.Qty) AS Quantity, SUM(sd.TotalPrice) AS TotalPurchasesAmount 
FROM purchasedetail sd
INNER JOIN purchase s ON s.PurchaseNo=sd.PurchaseNo
INNER JOIN Catalog c ON c.Code = sd.Catalog
WHERE DATE_FORMAT(s.PurchaseDate, '%m%Y') = DATE_FORMAT(@currentDate,'%m%Y') and c.TYPE ='item'
GROUP BY c.Name ASC 
";


            IDBHelper context = new DBHelper();
            context.CommandText = sql;

            context.AddParameter("@currentDate", month);
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<CstmPurchasesPerSupplierMonthly>(context, new CstmPurchasesPerSupplierMonthly());
        }


        public static List<CstmPurchasesPerSupplierMonthly> GetTotalPurchasesPerSupplierMonthly(string supplierCode, DateTime month)
        {
            string sql = @"
SELECT c.Name AS Item ,SUM(sd.Qty) AS Quantity, SUM(sd.TotalPrice) AS TotalPurchasesAmount 
FROM purchasedetail sd
INNER JOIN purchase s ON s.PurchaseNo=sd.PurchaseNo
INNER JOIN Catalog c ON c.Code = sd.Catalog
WHERE s.SupplierCode =@SupplierCode
AND  DATE_FORMAT(s.PurchaseDate, '%m%Y') = DATE_FORMAT(@currentDate,'%m%Y')
GROUP BY c.Name ASC 
";


            IDBHelper context = new DBHelper();
            context.CommandText = sql;
            context.AddParameter("@SupplierCode", supplierCode);
            context.AddParameter("@currentDate", month);
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<CstmPurchasesPerSupplierMonthly>(context, new CstmPurchasesPerSupplierMonthly());
        }

        public static List<PurchaseDetail> GetByPurchaseNo(string purchaseNo)
        {
            IDBHelper ictx = new DBHelper();
            ictx.CommandText = @"
SELECT d.*, c.Name AS CatalogName FROM PurchaseDetail d
INNER JOIN catalog c ON c.Code = d.Catalog

  where PurchaseNo =@PurchaseNo
";
            ictx.CommandType = CommandType.Text;
            ictx.AddParameter("@PurchaseNo", purchaseNo);

            List<PurchaseDetail> results = DBUtil.ExecuteMapper<PurchaseDetail>(ictx, new PurchaseDetail());

            results.ForEach(t => {
                t.Item = CatalogItem.GetByCode(t.Catalog);
            });

            return results;
        }

        public static List<PurchaseDetail> GetAll()
        {
            IDBHelper ictx = new DBHelper();
            ictx.CommandText = @"
SELECT d.*, c.Name AS CatalogName FROM PurchaseDetail d
INNER JOIN catalog c ON c.Code = d.Catalog
";
            ictx.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<PurchaseDetail>(ictx, new PurchaseDetail());
        }
    }
}
