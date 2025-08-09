using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using MetalHasil.Dto;

namespace MetalHasil.Dta
{
    public class SaleDetailItem
    {
        public static List<CstmSalesPerCustomerMonthly> GetTotalSalesPerCustomerMonthly(int customerID, DateTime month)
        {
            string sql = @"
SELECT c.Name AS Item ,SUM(sd.Quantity) AS Quantity,  SUM( sd.TotalPrice) AS TotalSalesAmount FROM SaleDetail sd
INNER JOIN Sale s ON s.SaleNo=sd.SaleNo
INNER JOIN Catalog c ON c.Code= sd.Catalog
WHERE s.Customer =@CustomerID
AND  DATE_FORMAT(s.SaleDate, '%m%Y') = DATE_FORMAT(@currentDate,'%m%Y')
GROUP BY c.Name ASC ";

            IDBHelper context = new DBHelper();
            context.CommandText = sql;
            context.AddParameter("@CustomerID", customerID);

            context.AddParameter("@currentDate", month);
            context.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<CstmSalesPerCustomerMonthly>(context, new CstmSalesPerCustomerMonthly());

        }
        public static DataTable GetPerCustomerPerYear(string customer, string catalog, DateTime year)
        {
            /*
SET @currentDate ='2017-12-18 00:00:00';
SET @CustomerID = 26;
SET @Catalog =1;
             */
            string sql = @"

SELECT c.Name AS CatalogName, c.ID AS Catalog,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')  AND DATE_FORMAT(s.SaleDate, '%m' ) = '01') AS Januari,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')  AND DATE_FORMAT(s.SaleDate, '%m' ) = '02') AS Februari,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')  AND DATE_FORMAT(s.SaleDate, '%m' ) = '03') AS Maret,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')  AND DATE_FORMAT(s.SaleDate, '%m' ) = '04') AS April,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')  AND DATE_FORMAT(s.SaleDate, '%m' ) = '05') AS Mei,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')  AND DATE_FORMAT(s.SaleDate, '%m' ) = '06') AS Juni,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')  AND DATE_FORMAT(s.SaleDate, '%m' ) = '07') AS Juli,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')  AND DATE_FORMAT(s.SaleDate, '%m' ) = '08') AS Agustus,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')  AND DATE_FORMAT(s.SaleDate, '%m' ) = '09') AS September,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')  AND DATE_FORMAT(s.SaleDate, '%m' ) = '10') AS Oktober,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')  AND DATE_FORMAT(s.SaleDate, '%m' ) = '11') AS November,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')  AND DATE_FORMAT(s.SaleDate, '%m' ) = '12') AS Desember

FROM Catalog c
WHERE ID =@Catalog
";
            IDBHelper context = new DBHelper();
            context.CommandText = sql;
            context.AddParameter("@CustomerID", customer);
            context.AddParameter("@Catalog", catalog);
            context.AddParameter("@currentDate", year);
            context.CommandType = CommandType.Text;
            DataSet ds = DBUtil.ExecuteDataSet(context);
            if (ds != null && ds.Tables.Count > 0)
                return ds.Tables[0];

            return null;

        }



        public static DataTable GetPerCustomerPerMonth(int customerID, DateTime month, int Catalog)
        {
            /*
SET @currentDate ='2017-12-18 00:00:00';
SET @CustomerID = 26;
SET @Catalog =1;
             */
            string sql = @"

SELECT c.Name AS CatalogName, c.ID as Catalog,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '01') AS Col01,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '02') AS Col02,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '03') AS Col03,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '04') AS Col04,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '05') AS Col05,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '06') AS Col06,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '07') AS Col07,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '08') AS Col08,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '09') AS Col09,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '10') AS Col10,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '11') AS Col11,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '12') AS Col12,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '13') AS Col13,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '14') AS Col14,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '15') AS Col15,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '16') AS Col16,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '17') AS Col17,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '18') AS Col18,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '19') AS Col19,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '20') AS Col20,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '21') AS Col21,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '22') AS Col22,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '23') AS Col23,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '24') AS Col24,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '25') AS Col25,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '26') AS Col26,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '27') AS Col27,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '28') AS Col28,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '29') AS Col29,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '30') AS Col30,
(SELECT SUM(sd.Quantity) AS Qty FROM saledetail sd INNER JOIN sale s ON s.SaleNo=sd.SaleNo WHERE sd.Catalog=@Catalog AND s.Customer =@CustomerID  AND DATE_FORMAT(s.SaleDate, '%m/%Y') = DATE_FORMAT(@currentDate,'%m/%Y')  AND DATE_FORMAT(s.SaleDate, '%d' ) = '31') AS Col31
FROM Catalog c
WHERE ID =@Catalog
";
            IDBHelper context = new DBHelper();
            context.CommandText = sql;
            context.AddParameter("@CustomerID", customerID);
            context.AddParameter("@Catalog", Catalog);
            context.AddParameter("@currentDate", month);
            context.CommandType = CommandType.Text;
            DataSet ds = DBUtil.ExecuteDataSet(context);
            if (ds != null && ds.Tables.Count > 0)
                return ds.Tables[0];

            return null;

        }

        public static List<CstmSalesPercustomerPerYear> GetTotalSalesPerCustomer(int customerID, DateTime year)
        {
            string sql = @"

SELECT SUM(sd.Quantity) AS TotalQty, sd.Catalog, c.Name AS CatalogName, DATE_FORMAT(s.SaleDate, '%Y/%m/1')  AS Bulan  FROM SaleDetail sd
INNER JOIN Sale s ON sd.SaleNo = s.SaleNo 
INNER JOIN Catalog c ON c.Code= sd.Catalog
WHERE Customer =@CustomerID
AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')

GROUP BY  DATE_FORMAT(s.SaleDate, '%m') ASC, sd.Catalog 

";
            IDBHelper context = new DBHelper();
            context.CommandText = sql;
            context.CommandType = CommandType.Text;
            context.AddParameter("@currentDate", year);
            context.AddParameter("@CustomerID", customerID);
            return DBUtil.ExecuteMapper<CstmSalesPercustomerPerYear>(context, new CstmSalesPercustomerPerYear());
        }

        public static List<Catalog> GetCatalog(int customerID, DateTime year)
        {
            string sql = @"
SELECT DISTINCT c.*, sd.Catalog FROM SaleDetail sd
inner join Sale s on s.SaleNo= sd.SaleNo
INNER JOIN Catalog c ON c.id=sd.Catalog
WHERE s.Customer =@CustomerID
AND DATE_FORMAT(s.SaleDate, '%Y') = DATE_FORMAT(@currentDate,'%Y')
ORDER BY c.id ";

            IDBHelper context = new DBHelper();
            context.CommandText = sql;
            context.CommandType = CommandType.Text;
            context.AddParameter("@CustomerID", customerID);
            context.AddParameter("@currentDate", year);
            return DBUtil.ExecuteMapper<Catalog>(context, new Catalog());

        }

        public static List<TotalSales> GetTotalSales()
        {
            string sql = @"
SELECT SUM(sd.Quantity) AS TotalSale, sd.Catalog FROM SaleDetail sd
INNER JOIN Sale s ON sd.SaleNo = s.SaleNo 
GROUP BY  sd.Catalog ";

            IDBHelper context = new DBHelper();
            context.CommandText = sql;
            context.CommandType = CommandType.Text;

            return DBUtil.ExecuteMapper<TotalSales>(context, new TotalSales());

        }

        internal static List<SaleDetail> GetBySaleNo(string SaleNo)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"	
SELECT 
	sd.ID, 
	sd.SaleNo, 
	sd.Catalog, 
	sd.Price, 
	sd.Discount, 
	sd.Qty, 
	sd.TotalPrice, 
	sd.Sequence, 
	c.Unit, u.name UnitName, 
	sd.Created, 
	sd.CreatedBy, c.Name AS CatalogName FROM SaleDetail sd
LEFT JOIN Catalog c ON c.code = sd.Catalog
LEFT JOIN Unit u ON u.code = c.unit

WHERE sd.SaleNo = @SaleNo 
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@SaleNo", SaleNo);
            return DBUtil.ExecuteMapper<SaleDetail>(context, new SaleDetail());

        }
    }
}
