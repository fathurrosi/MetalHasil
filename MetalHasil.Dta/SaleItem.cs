using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using MetalHasil.Dto;

namespace MetalHasil.Dta
{
    public class SaleItem
    {
        public static List<CstmSaleDetail> GetTotalSales(DateTime date)
        {
            //SET @CurrentDate ='2017/11/1';
            string query = @"

SELECT  DATE_FORMAT( s.SaleDate, '%m-%Y') AS Bulan,
sd.CatalogID, SUM( sd.Price * sd.Quantity) AS Sales FROM SaleDetail sd
INNER JOIN Sale s ON s.SaleNo = sd.SaleNo
INNER JOIN Catalog c ON c.ID = sd.CatalogID
WHERE  DATE_FORMAT( s.SaleDate, '%m-%Y') =  DATE_FORMAT( @CurrentDate, '%m-%Y')
AND c.Type ='Item'
GROUP BY DATE_FORMAT( s.SaleDate, '%m-%Y'),sd.CatalogID
";
            IDBHelper ictx = new DBHelper();
            ictx.CommandText = query;
            ictx.AddParameter("@CurrentDate", date);
            ictx.CommandType = CommandType.Text;
            return DBUtil.ExecuteMapper<CstmSaleDetail>(ictx, new CstmSaleDetail());
        }

        public static List<CstmTotalPurchase> GetAllPurchases()
        {
            string sql = @"
SELECT sd.totalprice AS TotalPrice,
sd.PricePerUnit,
sd.Qty AS Quantity,
CAST(s.PurchaseDate AS DATE) AS PurchaseDate,
c.name AS CatalogName, 
sd.CatalogID  AS CatalogID, c.Unit
FROM purchasedetail sd
INNER JOIN Purchase s ON s.PurchaseNo= sd.PurchaseNo
INNER JOIN Catalog c ON sd.CatalogID= c.ID                                                                  
WHERE  c.Type ='Item'
ORDER BY CAST(s.PurchaseDate AS DATE) ,sd.CatalogID
";
            List<CstmTotalPurchase> result = new List<CstmTotalPurchase>();

            try
            {
                IDBHelper ictx = new DBHelper();
                ictx.CommandText = sql;
                ictx.CommandType = CommandType.Text;
                result = DBUtil.ExecuteMapper<CstmTotalPurchase>(ictx, new CstmTotalPurchase());
            }
            catch (Exception ex)
            {
                string test = ex.Message;
            }
            return result.OrderBy(t => t.TotalPrice).ToList();
        }
        //public static List<cstmHPP> GetTotalHPH(DateTime start, DateTime end)
        //{
        //    List<cstmHPP> list = new List<cstmHPP>();

        //    List<CstmTotalPurchase> purchaseList = GetAllPurchases(start.AddDays(-1), end);
        //    DateTime _start = purchaseList.Select(t => t.PurchaseDate).Min();
        //    DateTime _end = purchaseList.Select(t => t.PurchaseDate).Max();
        //    for (; _start <= end; _start.AddDays(1))
        //    {
        //        DateTime counterDate = _start;
        //        List<int> catalogIdList = purchaseList.Where(t => t.PurchaseDate.Date == counterDate.Date).Select(t => t.CatalogID).Distinct().ToList();
        //        foreach (int catalogID in catalogIdList)
        //        {
        //            CstmTotalPurchase pNow = purchaseList.Where(t => t.PurchaseDate.Date == counterDate.Date && t.CatalogID == catalogID).FirstOrDefault();
        //            if (pNow != null)
        //            {
        //                CstmTotalPurchase pNext = purchaseList.Where(t => t.PurchaseDate.Date < counterDate.Date && t.CatalogID == catalogID).FirstOrDefault();
        //                if (pNext != null)
        //                {
        //                    //HPP --> harga pokok penjualan
        //                    // HPP = totalharga / totalpenjualan
        //                    decimal nowTotalQty = pNow.Quantity;
        //                    decimal nowTotalPrice = pNow.TotalPrice;
        //                    decimal prevTotalQty = pNext.Quantity;
        //                    decimal provTotalPrice = pNext.TotalPrice;
        //                    //C5 = stok hari ini
        //                    //C7 = stok kemarin
        //                    //E7 = stok kermain * (harga_rata2_kemarin atau hpp_kemarin)
        //                    //E5 = total harga hari ini
        //                    //HPP =(E7+E5)/(C5+C7)
        //                    //----------------------------
        //                    //(Qty kemarin)
        //                }
        //            }
        //        }
        //    }

        //    return list;
        //}
        //        public static List<Piutang> GetPiutang(DateTime start, DateTime end)
        //        {
        //            string sql = @"
        //SELECT cust.ID CustomerID, 
        //cust.Fullname AS CustomerName, 
        // s.SaleNo,
        //s.SaleDate AS SaleDate,
        //s.TotalPrice,
        //s.TotalPayment,
        //CASE WHEN (s.TotalPrice - s.TotalPayment) >0 THEN (s.TotalPrice - s.TotalPayment) ELSE 0 END AS Piutang,
        //s.ExpiredDate
        //FROM  Sale s 
        //LEFT JOIN Customer cust ON cust.ID =s.MemberID 
        //
        //WHERE s.SaleDate BETWEEN @startDate AND @endDate
        //and (s.TotalPrice - s.TotalPayment) > 0
        //";

        //            List<Piutang> result = new List<Piutang>();

        //            try
        //            {
        //                IDBHelper ictx = new DBHelper();
        //                ictx.CommandText = sql;
        //                ictx.CommandType = CommandType.Text;
        //                ictx.AddParameter("@startDate", start);
        //                ictx.AddParameter("@endDate", end);
        //                result = DBUtil.ExecuteMapper<Piutang>(ictx, new Piutang());
        //            }
        //            catch (Exception ex)
        //            {
        //                string test = ex.Message;
        //            }
        //            return result.OrderBy(t => t.SaleDate).ToList();

        //        }
        public static int Update(string SaleNo, DateTime ExpiredDate)
        {
            int result = -1;
            string sql = @"
UPDATE Sale
SET ExpiredDate =@ExpiredDate 
WHERE SaleNo =@SaleNo";

            try
            {
                IDBHelper ictx = new DBHelper();
                ictx.CommandText = sql;
                ictx.CommandType = CommandType.Text;
                ictx.AddParameter("@SaleNo", SaleNo);
                ictx.AddParameter("@ExpiredDate", ExpiredDate);
                result = DBUtil.ExecuteNonQuery(ictx);
            }
            catch (Exception)
            {
                result = -1;
            }
            return result;
        }

        //        public static Sale Update(Sale item)
        //        {
        //            Sale existingItem = SaleItem.GetByCode(item.SaleNo);
        //            if (existingItem == null)
        //            {
        //                return Insert(item);
        //            }
        //            else
        //            {

        //                List<SaleDetail> existingDetailList = SaleDetailItem.GetBySaleNo(item.SaleNo);

        //                string queryUpdateSale = @"
        //UPDATE sale 
        //	SET
        //	TotalPrice = @TotalPrice , 
        //	TotalQty = @TotalQty , 
        //	Terminal = @Terminal , 
        //	TotalPayment = @TotalPayment , 
        //	PaymentReturn = @PaymentReturn , 
        //	Notes = @Notes , 
        //	PaymentType = @PaymentType , 
        //	Updated = @Updated , 
        //	UpdatedBy = @UpdatedBy	
        //	WHERE
        //	SaleNo = @SaleNo ; ";

        //                int itemResult = 0;
        //                IDBHelper ictx = new DBHelper();
        //                try
        //                {
        //                    ictx.BeginTransaction();
        //                    ictx.CommandText = queryUpdateSale;
        //                    ictx.CommandType = CommandType.Text;
        //                    ictx.AddParameter("@SaleNo", item.SaleNo);
        //                    ictx.AddParameter("@TotalPrice", item.TotalPrice);
        //                    ictx.AddParameter("@TotalQty", item.TotalQty);
        //                    ictx.AddParameter("@UpdatedBy", item.CreatedBy);
        //                    ictx.AddParameter("@Terminal", item.Terminal);
        //                    ictx.AddParameter("@TotalPayment", item.TotalPayment);
        //                    ictx.AddParameter("@PaymentReturn", item.PaymentReturn);
        //                    ictx.AddParameter("@Notes", item.Notes);
        //                    ictx.AddParameter("@PaymentType", item.PaymentType);
        //                    ictx.AddParameter("@Updated", DateTime.Now);

        //                    itemResult = DBUtil.ExecuteNonQuery(ictx);
        //                    if (itemResult > 0)
        //                    {
        //                        foreach (SaleDetail detail in item.Details)
        //                        {
        //                            int result = -1;
        //                            SaleDetail existingDetail = existingDetailList.Where(t => t.ID == detail.ID).FirstOrDefault();
        //                            if (existingDetail != null)
        //                            {
        //                                //update
        //                                ictx.CommandText = @"
        //UPDATE saledetail 
        //	SET	
        //	CatalogID = @CatalogID , 
        //	Price = @Price , 
        //	Discount = @Discount , 
        //	Quantity = @Quantity , 
        //	TotalPrice = @TotalPrice , 
        //	Sequence = @Sequence	
        //	WHERE
        //	ID = @ID ;";

        //                                ictx.AddParameter("@CatalogID", detail.Catalog);
        //                                ictx.AddParameter("@Price", detail.Price);
        //                                ictx.AddParameter("@Discount", detail.Discount);
        //                                ictx.AddParameter("@Quantity", detail.Qty);
        //                                ictx.AddParameter("@TotalPrice", detail.TotalPrice);
        //                                ictx.AddParameter("@Sequence", detail.Sequence);
        //                                ictx.AddParameter("@ID", detail.ID);
        //                                result = DBUtil.ExecuteNonQuery(ictx);
        //                            }
        //                            else
        //                            {

        //                                ictx.CommandText = @"
        //INSERT INTO saledetail 
        //	( 
        //	    SaleNo, 
        //	    CatalogID, 
        //	    Price, 
        //	    Discount, 
        //	    Quantity, 
        //	    TotalPrice,Sequence
        //	)
        //	VALUES
        //	(
        //	@SaleNo, 
        //	@CatalogID, 
        //	@Price, 
        //	@Discount, 
        //	@Quantity, 
        //	@TotalPrice,@Sequence
        //	);
        //";
        //                                ictx.AddParameter("@SaleNo", item.SaleNo);
        //                                ictx.AddParameter("@CatalogID", detail.Catalog);
        //                                ictx.AddParameter("@Price", detail.Price);
        //                                ictx.AddParameter("@Discount", detail.Discount);
        //                                ictx.AddParameter("@Quantity", detail.Qty);
        //                                ictx.AddParameter("@TotalPrice", detail.TotalPrice);
        //                                ictx.AddParameter("@Sequence", detail.Sequence);

        //                                result = DBUtil.ExecuteNonQuery(ictx);
        //                            }

        //                            if (result == -1)
        //                            {
        //                                ictx.RollbackTransaction();
        //                            }
        //                            else
        //                            {
        //                                #region Update Current Stock
        //                                ictx.CommandText = @" 
        //
        //SELECT c.ID AS CatalogID, c.Name AS CatalogName, 
        //c.Unit, cs.Stock, cs.StockDate
        //FROM Catalog c 
        //LEFT JOIN CatalogStock cs ON cs.CatalogID = c.ID
        //AND IsActive = 1
        //where cs.CatalogID=@CatalogID
        //";
        //                                ictx.AddParameter("@CatalogID", detail.Catalog);
        //                                //CurrentStock realStock = DBUtil.ExecuteMapper<CurrentStock>(ictx, new CurrentStock()).FirstOrDefault();

        //                                #endregion

        //                                #region Update Catalog Stock
        //                                // update stock
        //                                ictx.CommandText = @" 
        //SELECT * FROM catalogstock WHERE CatalogID=@CatalogID AND StockDate=@StockDate
        //                            ";
        //                                ictx.AddParameter("@CatalogID", detail.Catalog);
        //                                ictx.AddParameter("@StockDate", DateTime.Today);
        //                                //                            CatalogStock stockItem = DBUtil.ExecuteMapper<CatalogStock>(ictx, new CatalogStock()).FirstOrDefault();
        //                                //                            if (stockItem != null)
        //                                //                            {
        //                                //                                ictx.CommandText = @"
        //                                //Update CatalogStock Set IsActive = 0
        //                                //where CatalogID =@CatalogID And IsActive = 1;
        //                                //         
        //                                //Update CatalogStock 
        //                                //Set Stock = @Stock,
        //                                //CreatedBy = @Username ,
        //                                //IsActive = 1
        //                                //Where CatalogID =@CatalogID and StockDate =@StockDate
        //                                //";
        //                                //                                ictx.AddParameter("@CatalogID", detail.CatalogID);
        //                                //                                ictx.AddParameter("@Username", item.Username);
        //                                //                                ictx.AddParameter("@StockDate", item.SaleDate.Date);
        //                                //                                ictx.AddParameter("@Stock", realStock != null ? realStock.Stock - detail.Quantity : 0 - detail.Quantity);
        //                                //                                DBUtil.ExecuteNonQuery(ictx);
        //                                //                            }
        //                                //                            else
        //                                //                            {
        //                                //                                ictx.CommandText = @" 
        //                                //
        //                                //Update CatalogStock Set IsActive = 0
        //                                //where CatalogID =@CatalogID And IsActive = 1;
        //                                //
        //                                //INSERT INTO catalogstock 
        //                                //	(CatalogID, 
        //                                //	Stock, 
        //                                //	StockDate, 
        //                                //	CreatedBy, 
        //                                //	IsActive
        //                                //	)
        //                                //	VALUES
        //                                //	(@CatalogID, 
        //                                //	@Stock, 
        //                                //	@StockDate, 
        //                                //	@CreatedBy, 
        //                                //	1 );
        //                                //";
        //                                //                                ictx.AddParameter("@CatalogID", detail.CatalogID);
        //                                //                                ictx.AddParameter("@Username", item.Username);
        //                                //                                ictx.AddParameter("@StockDate", item.SaleDate.Date);
        //                                //                                ictx.AddParameter("@Stock", realStock != null ? realStock.Stock - detail.Quantity : 0 - detail.Quantity);
        //                                //                                DBUtil.ExecuteNonQuery(ictx);
        //                                //                            }
        //                                #endregion

        //                            }
        //                        }

        //                        foreach (SaleDetail existing in existingDetailList)
        //                        {
        //                            if (item.Details.Where(t => t.ID == existing.ID).Count() == 0)
        //                            {
        //                                ictx.CommandText = " delete from saledetail where ID =@ID ";
        //                                ictx.AddParameter("@ID", existing.ID);
        //                                DBUtil.ExecuteNonQuery(ictx);
        //                            }
        //                        }

        //                        ictx.CommitTransaction();
        //                    }
        //                }
        //                catch (Exception) { itemResult = -1; ictx.RollbackTransaction(); }

        //                return GetByCode(item.SaleNo);
        //            }
        //        }


        private static int GetSaleRowIndex()
        {
            int result = 0;
            string query = @"
SELECT MAX(counter) LAST_INDEX FROM sale 
  
";

            IDBHelper ictx = new DBHelper();

            ictx.CommandText = query;
            ictx.CommandType = CommandType.Text;
            //ictx.AddParameter("@NOW", DateTime.Now);

            object obj = DBUtil.ExecuteScalar(ictx);
            if (obj == null) return 1;
            int.TryParse(obj.ToString(), out result);

            return result + 1;
        }

        public static int Update(string transID, DateTime Updated, string updatedBy)
        {

            IDBHelper ictx = new DBHelper();

            ictx.CommandText = "Update Sale Set Updated=@Updated, UpdatedBy=@UpdatedBy where SaleNo=@SaleNo ";
            ictx.CommandType = CommandType.Text;
            ictx.AddParameter("@SaleNo", transID);
            ictx.AddParameter("@Updated", Updated);
            ictx.AddParameter("@UpdatedBy", updatedBy);
            return DBUtil.ExecuteNonQuery(ictx);
        }

        public static Sale Insert(Sale item)
        {
            string itemQuery = @"

INSERT INTO Sale
	(SaleNo, 
	SaleDate, 
	TotalPrice, 
	TotalQty, 
	Customer, 
	Terminal, 
	TotalPayment, 
	PaymentReturn, 
	Notes, 
	PaymentType, 
	Created, 
	CreatedBy, 
	AccountPayable, 
	InstallmentAccountRecievable, 
	AccountRecievable, Counter,trans_desc
	)
	VALUES
	(   
@SaleNo, 
@SaleDate, 
@TotalPrice, 
@TotalQty, 
@Customer, 
@Terminal, 
@TotalPayment, 
@PaymentReturn, 
@Notes, 
@PaymentType, 
@Created, 
@CreatedBy, 
@AccountPayable, 
@InstallmentAccountRecievable, 
@AccountRecievable,@Counter,@trans_desc
	);

";

            string detailQuery = @"
INSERT INTO saledetail 
	(
	SaleNo, 
	Catalog, 
	Price, 
	Discount, 
	Qty, 
	TotalPrice, 
	Sequence, 
    Created,
    CreatedBy,
    MinQty, 
	MaxQty, 
	MinAmount, 
	MaxAmount, 
	IsMax, 
	IsMin
	)
	VALUES
	(
	@SaleNo, 
	@Catalog, 
	@Price, 
	@Discount, 
	@Qty, 
	@TotalPrice, 
	@Sequence,
    @Created,
    @CreatedBy,
    @MinQty, 
	@MaxQty, 
	@MinAmount, 
	@MaxAmount, 
	@IsMax, 
	@IsMin
	);

";

            int itemResult = 0;
            IDBHelper ictx = new DBHelper();
            try
            {
                ictx.BeginTransaction();
                ictx.CommandText = itemQuery;
                ictx.CommandType = CommandType.Text;
                ictx.AddParameter("@SaleNo", item.SaleNo);
                ictx.AddParameter("@SaleDate", item.SaleDate);
                ictx.AddParameter("@TotalPrice", item.TotalPrice);
                ictx.AddParameter("@TotalQty", item.TotalQty);
                ictx.AddParameter("@Customer", item.Customer);
                ictx.AddParameter("@Terminal", item.Terminal);
                ictx.AddParameter("@TotalPayment", item.TotalPayment);
                ictx.AddParameter("@PaymentReturn", item.PaymentReturn);
                ictx.AddParameter("@Notes", item.Notes);
                ictx.AddParameter("@PaymentType", item.PaymentType);
                ictx.AddParameter("@Created", DateTime.Now);
                ictx.AddParameter("@CreatedBy", item.CreatedBy);
                ictx.AddParameter("@AccountPayable", item.AccountPayable);
                ictx.AddParameter("@InstallmentAccountRecievable", item.InstallmentAccountRecievable);
                ictx.AddParameter("@AccountRecievable", item.AccountRecievable);
                ictx.AddParameter("@trans_desc", item.trans_desc);
                ictx.AddParameter("@Counter", GetSaleRowIndex());
  
                itemResult = DBUtil.ExecuteNonQuery(ictx);
                if (itemResult > 0)
                {

                    foreach (SaleDetail detail in item.Details)
                    {
                        ictx.CommandText = detailQuery;
                        ictx.AddParameter("@SaleNo", item.SaleNo);
                        ictx.AddParameter("@Catalog", detail.Catalog);
                        ictx.AddParameter("@Price", detail.Price);
                        ictx.AddParameter("@Discount", detail.Discount);
                        ictx.AddParameter("@Qty", detail.Qty);
                        if (detail.Qty > 0)
                        {
                            // update stok
                            CatalogItem.SubtractStock(detail.Catalog, detail.Qty, item.CreatedBy);
                        }


                        ictx.AddParameter("@TotalPrice", detail.TotalPrice);
                        ictx.AddParameter("@Sequence", detail.Sequence);
                        ictx.AddParameter("@Created", DateTime.Now);
                        ictx.AddParameter("@CreatedBy", item.CreatedBy);
                        ictx.AddParameter("@MinQty", detail.MinQty);
                        ictx.AddParameter("@MaxQty", detail.MaxQty);
                        ictx.AddParameter("@MinAmount", detail.MinAmount);
                        ictx.AddParameter("@MaxAmount", detail.MaxAmount);
                        ictx.AddParameter("@IsMax", (detail.IsMax) ? 1 : 0);
                        ictx.AddParameter("@IsMin", (detail.IsMin) ? 1 : 0);
                        int result = DBUtil.ExecuteNonQuery(ictx);
                    }
                    ictx.CommitTransaction();
                }
            }
            catch (Exception) { itemResult = -1; ictx.RollbackTransaction(); }

            return GetByCode(item.SaleNo);
        }

        public static int GetRecordCount(string text)
        {

            int result = 0;
            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT  count(1) from Sale s
LEFT JOIN customer c ON s.Customer = c.Code
WHERE ( s.SaleNo LIKE concat ('%', @text ,'%') 
OR s.Notes LIKE concat ('%', @text ,'%') 
OR c.Fullname like concat ('%', @text ,'%') )
AND s.SaleNo NOT IN( SELECT DISTINCT SaleNo FROM reconcile)
  
            ";
            context.AddParameter("@Text", text);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;
        }

        public static List<Sale> GetPaging(string text, int offset, int pageSize)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT s.* from Sale s
LEFT JOIN customer c ON s.Customer = c.Code
WHERE ( s.SaleNo LIKE concat ('%', @text ,'%') 
OR s.Notes LIKE concat ('%', @text ,'%') 
OR c.Fullname like concat ('%', @text ,'%') )
AND s.SaleNo NOT IN( SELECT DISTINCT SaleNo FROM reconcile)
Order By s.SaleDate desc
LIMIT  @pageSize OFFSET @offset
            ";
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            List<Sale> result = DBUtil.ExecuteMapper<Sale>(context, new Sale());
            result.ForEach(item =>
            {
                if (item != null)
                {
                    if (item.CreatedBy.ToLower() == "system")
                    {
                        item.CustomerName = "System";
                    }
                    else if (!string.IsNullOrEmpty(item.Customer))
                    {
                        Customer cust = CustomerItem.GetByCode(item.Customer);
                        item.CustomerName = cust == null ? string.Empty : cust.Name;
                    }
                    item.Details = SaleDetailItem.GetBySaleNo(item.SaleNo);
                }
            });
            return result;
        }

        //        public static int GetNewIndex(DateTime currentDate)
        //        {
        //            int result = -1;
        //            //            string sql = @"SELECT COUNT(1) FROM Sale
        //            //            WHERE DATE_FORMAT(SaleDate,'%d-%m-%Y') = DATE_FORMAT(@SaleDate,'%d-%m-%Y') ";
        //            string sql = @"
        //           SELECT SaleNo FROM Sale
        //  WHERE SaleNo NOT IN (SELECT DISTINCT SaleNo FROM reconcile )
        //  AND CAST(SaleDate AS DATE) = CAST(@SaleDate AS DATE)
        //  ORDER BY SaleDate DESC
        //  LIMIT 1
        //            ";
        //            IDBHelper context = new DBHelper();
        //            context.CommandText = sql;
        //            context.CommandType = CommandType.Text;
        //            context.AddParameter("@SaleDate", currentDate);
        //            object obj = DBUtil.ExecuteScalar(context);
        //            if (obj != null)
        //            {
        //                //24072017027
        //                string temp = obj.ToString();
        //                result = Convert.ToInt32(temp.Substring(8)) + 1;
        //                //Int32.TryParse(obj.ToString(), out result);
        //            }
        //            else
        //            {
        //                result = 1;
        //            }

        //            return result;

        //        }
        //        public static List<CstmMonthlyGrossProfit> GetMonthlyGrossProfit(DateTime start, DateTime end)
        //        {

        //            string sqlQuery = @"
        //
        //SELECT c.ID AS CatalogID, c.Name AS CatalogName,c.Unit, c.MONTH_YEAR , CASE WHEN tt.TotalSale IS NULL THEN 0 ELSE tt.TotalSale END AS TotalSale,CASE WHEN yy.TotalPurchase IS NULL THEN 0 ELSE yy.TotalPurchase END AS TotalPurchase ,
        //((CASE WHEN tt.TotalSale IS NULL THEN 0 ELSE tt.TotalSale END)-( CASE WHEN yy.TotalPurchase IS NULL THEN 0 ELSE yy.TotalPurchase END) ) AS MonthlyGrossProfit, TempMonth
        //FROM (
        //SELECT temp2.ID,temp2.Name,temp2.Unit, DATE_FORMAT(tempMonth,'%b %Y') AS MONTH_YEAR, TempMonth FROM (
        //SELECT DISTINCT TempMonth FROM 
        //(
        //SELECT  DATE_FORMAT(SaleDate, '%Y-%m-1') AS TempMonth FROM sale
        //WHERE SaleNo NOT IN (SELECT DISTINCT SaleNo FROM reconcile)
        //UNION ALL
        //SELECT DATE_FORMAT(PurchaseDate , '%Y-%m-1') AS TempMonth FROM Purchase
        //) dates
        //) temp1
        //JOIN  ( SELECT ID, NAME, Unit FROM Catalog ) temp2
        //) c
        //
        //LEFT JOIN(
        //SELECT SUM(sd.totalPrice) AS TotalSale, DATE_FORMAT(s.SaleDate,'%b %Y') AS MONTH_YEAR ,sd.CatalogID FROM saleDetail sd
        //INNER JOIN Sale s ON sd.SaleNo =s.SaleNo
        //WHERE s.SaleNo NOT IN (SELECT DISTINCT SaleNo FROM reconcile)
        //GROUP BY  DATE_FORMAT(s.SaleDate,'%b %Y'),  sd.CatalogID 
        //) tt ON tt.CatalogID = c.ID AND  tt.MONTH_YEAR = c.MONTH_YEAR
        //
        //
        //LEFT JOIN(
        //SELECT SUM(pd.totalPrice) AS TotalPurchase,  DATE_FORMAT(p.PurchaseDate,'%b %Y') AS MONTH_YEAR , pd.CatalogID FROM PurchaseDetail pd
        //INNER JOIN Purchase p ON pd.PurchaseNo =p.PurchaseNo 
        //WHERE pd.purchaseno NOT IN (SELECT DISTINCT purchaseno FROM reconcile)
        //GROUP BY  DATE_FORMAT(p.PurchaseDate,'%b %Y'),  pd.CatalogID
        //) yy ON yy.CatalogID =c.ID AND yy.MONTH_YEAR = c.MONTH_YEAR
        //
        //WHERE  (totalSale >0 OR totalpurchase >0)
        //AND TempMonth BETWEEN @startDate AND @endDate
        //
        //
        //";

        //            IDBHelper context = new DBHelper();
        //            context.CommandText = sqlQuery;

        //            context.AddParameter("@startDate", start);
        //            context.AddParameter("@endDate", end);
        //            context.CommandType = CommandType.Text;
        //            List<CstmMonthlyGrossProfit> result = DBUtil.ExecuteMapper<CstmMonthlyGrossProfit>(context, new CstmMonthlyGrossProfit());
        //            return result;
        //        }

        //        public static List<CstmDailySalesPerCatalog> GetDailySalesPerCatalog(DateTime start, DateTime end)
        //        {
        //            string sql = @"
        //SELECT SUM(sd.totalprice) AS TOTAL_SALE,
        //SUM(sd.Quantity) AS Quantity,
        //CAST(s.SaleDate AS DATE) AS YEAR_MONTH_DAY,
        //DATE_FORMAT(s.SaleDate,'%d %M %Y') AS MONTH_YEAR,
        //c.name AS CATALOG_NAME, 
        //sd.CatalogID  AS CATALOG_ID, c.Unit
        //FROM SaleDetail sd
        //INNER JOIN Sale s ON s.SaleNo = sd.SaleNo
        //INNER JOIN Catalog c ON sd.CatalogID= c.ID                                                                  
        //
        //
        //WHERE  s.SaleNo NOT IN (SELECT DISTINCT SaleNo FROM reconcile )
        //AND CAST(s.SaleDate  AS DATE) BETWEEN @startDate AND @endDate
        //GROUP BY CAST(s.SaleDate AS DATE) ,sd.CatalogID
        //
        //";
        //            IDBHelper context = new DBHelper();
        //            context.CommandText = sql;
        //            context.AddParameter("@startDate", start);
        //            context.AddParameter("@endDate", end);
        //            context.CommandType = CommandType.Text;
        //            List<CstmDailySalesPerCatalog> result = DBUtil.ExecuteMapper<CstmDailySalesPerCatalog>(context, new CstmDailySalesPerCatalog());
        //            return result.OrderByDescending(t => t.SaleDate).ToList();
        //        }


        //        public static List<CstmDailySale> GetTotalDailySales(DateTime start, DateTime end)
        //        {
        //            string sql = @"
        //
        //SELECT SUM(sd.totalprice) AS TOTAL_SALE,
        //CAST(s.SaleDate AS DATE) AS YEAR_MONTH_DAY,
        //DATE_FORMAT(s.SaleDate,'%d %M %Y') AS MONTH_YEAR,
        //c.Fullname AS CUSTOMER_NAME, 
        //sd.CatalogID  AS CATALOG_ID
        //FROM SaleDetail sd
        //INNER JOIN Sale s ON s.SaleNo = sd.SaleNo
        //INNER JOIN Customer c ON s.MemberID = c.ID
        //
        //WHERE CAST(s.SaleDate  AS DATE) BETWEEN @startDate AND @endDate
        //GROUP BY CAST(s.SaleDate AS DATE) ,s.MemberID
        //
        //";
        //            IDBHelper context = new DBHelper();
        //            context.CommandText = sql;
        //            context.AddParameter("@startDate", start);
        //            context.AddParameter("@endDate", end);
        //            context.CommandType = CommandType.Text;
        //            List<CstmDailySale> result = DBUtil.ExecuteMapper<CstmDailySale>(context, new CstmDailySale());
        //            return result.OrderByDescending(t => t.SaleDate).ToList();

        //        }

        //        public static List<CstmTotalSalePerMonth> GetTotalSalePerCatalog(DateTime start, DateTime end)
        //        {
        //            //            string sql = @"
        //            //SELECT SUM(sd.totalprice) AS TOTAL_SALE,
        //            //DATE_FORMAT(s.SaleDate,'%M %Y') AS MONTH_YEAR,
        //            // DATE_FORMAT(s.SaleDate,'%Y/%m/01') AS YEAR_MONTH_DAY,
        //            //c.Name AS CATALOG_NAME, 
        //            //sd.CatalogID  AS CATALOG_ID
        //            //FROM SaleDetail sd
        //            //INNER JOIN Sale s ON s.SaleNo = sd.SaleNo
        //            //INNER JOIN Catalog c ON sd.CatalogID = c.ID
        //            //where CAST(s.SaleDate  AS DATE) BETWEEN @startDate AND @endDate
        //            //GROUP BY (MONTH(s.SaleDate)),sd.CatalogID
        //            //";
        //            string sql = @"
        //
        //SELECT SUM(sd.totalprice) AS Sale,
        //SUM(sd.Quantity) as Quantity,
        //DATE_FORMAT(s.SaleDate,'%M %Y') AS MONTH_YEAR,
        // DATE_FORMAT(s.SaleDate,'%Y/%m/01') AS SaleDate,
        //c.Name AS Item, c.Unit,  sd.CatalogID  AS ItemID
        //FROM SaleDetail sd
        //INNER JOIN Sale s ON s.SaleNo = sd.SaleNo
        //INNER JOIN Catalog c ON sd.CatalogID = c.ID
        //WHERE s.SaleNo NOT IN (SELECT DISTINCT SaleNo FROM reconcile )
        //AND CAST(s.SaleDate  AS DATE) BETWEEN @startDate AND @endDate 
        //GROUP BY (MONTH(s.SaleDate)),sd.CatalogID
        //";
        //            IDBHelper context = new DBHelper();
        //            context.CommandText = sql;
        //            context.AddParameter("@startDate", start);
        //            context.AddParameter("@endDate", end);
        //            context.CommandType = CommandType.Text;
        //            List<CstmTotalSalePerMonth> result = DBUtil.ExecuteMapper<CstmTotalSalePerMonth>(context, new CstmTotalSalePerMonth());
        //            return result;

        //        }

        //        public static List<CstmPerformancePerMonth> GetPerformancePerMonth(DateTime start, DateTime end)
        //        {
        //            string sql = @"
        //
        //
        //SELECT SUM(sd.totalprice) AS TOTAL_SALE,
        //DATE_FORMAT(s.SaleDate,'%M %Y') AS MONTH_YEAR,
        // DATE_FORMAT(s.SaleDate,'%Y/%m/01') AS YEAR_MONTH_DAY
        //FROM SaleDetail sd
        //INNER JOIN Sale s ON s.SaleNo = sd.SaleNo
        //INNER JOIN Catalog c ON sd.CatalogID = c.ID
        //WHERE  s.SaleNo NOT IN (SELECT DISTINCT SaleNo FROM reconcile )
        //AND CAST(s.SaleDate  AS DATE) BETWEEN @startDate AND @endDate 
        //GROUP BY (MONTH(s.SaleDate))
        //";
        //            IDBHelper context = new DBHelper();
        //            context.CommandText = sql;
        //            context.AddParameter("@startDate", start);
        //            context.AddParameter("@endDate", end);
        //            context.CommandType = CommandType.Text;
        //            List<CstmPerformancePerMonth> result = DBUtil.ExecuteMapper<CstmPerformancePerMonth>(context, new CstmPerformancePerMonth());
        //            return result;

        //        }

        //        public static List<CstmTotalSalePerCustomer> GetTotalSalePerCustomer(DateTime start, DateTime end)
        //        {
        //            string sql = @"
        //SELECT SUM(sd.totalprice) AS TOTAL_SALE,
        //DATE_FORMAT(s.SaleDate,'%b %Y') AS MONTH_YEAR,
        //DATE_FORMAT(s.SaleDate,'%Y/%m/01') AS YEAR_MONTH_DAY,
        // 
        //
        //cust.FullName  AS CustomerName
        //FROM SaleDetail sd
        //INNER JOIN Sale s ON s.SaleNo = sd.SaleNo
        //INNER JOIN Customer cust ON cust.ID = s.MemberID
        //
        //
        //WHERE CAST(s.SaleDate  AS DATE) BETWEEN @startDate AND @endDate
        //
        //GROUP BY (MONTH(s.SaleDate)),s.MemberID
        //";
        //            IDBHelper context = new DBHelper();
        //            context.CommandText = sql;
        //            context.AddParameter("@startDate", start);
        //            context.AddParameter("@endDate", end);
        //            context.CommandType = CommandType.Text;
        //            List<CstmTotalSalePerCustomer> result = DBUtil.ExecuteMapper<CstmTotalSalePerCustomer>(context, new CstmTotalSalePerCustomer());
        //            return result;

        //        }



        //        public static List<CstmTotalSalePerDay> GetTotalSales(DateTime start, DateTime end)
        //        {
        //            string sql = @"
        //SELECT  SUM( sd.totalprice) AS TotalSales, SUM(sd.Quantity) AS Qty, c.name AS  CatalogName ,sd.CatalogID, CAST(s.SaleDate  AS DATE) AS SaleDate, c.Unit FROM saleDetail sd
        //INNER JOIN Sale s ON s.SaleNo =sd.SaleNo 
        //INNER JOIN Catalog c ON c.ID =sd.CatalogID
        //WHERE CAST(s.SaleDate  AS DATE) BETWEEN @startDate AND @endDate
        //AND s.SaleNo NOT IN (SELECT DISTINCT SaleNo FROM reconcile )
        //GROUP BY  CAST(s.SaleDate  AS DATE) , sd.CatalogID ";
        //            IDBHelper context = new DBHelper();
        //            context.CommandText = sql;
        //            context.AddParameter("@startDate", start.Date);
        //            context.AddParameter("@endDate", end.Date);
        //            context.CommandType = CommandType.Text;
        //            List<CstmTotalSalePerDay> result = DBUtil.ExecuteMapper<CstmTotalSalePerDay>(context, new CstmTotalSalePerDay());
        //            return result;
        //        }

        //public static List<CstmDailyGrossProfit> GetDailyGrossProfit(DateTime start, DateTime end)
        //{
        //    List<CstmDailyGrossProfit> list = new List<CstmDailyGrossProfit>();
        //    List<CstmTotalSalePerDay> penjualan = GetTotalSales(start, end);
        //    List<cstmHPP> hppList = HPPItem.GetHPP(start.Date, end.Date);

        //    foreach (CstmTotalSalePerDay item in penjualan)
        //    {
        //        DateTime lastSaleDate = item.SaleDate;


        //        CstmDailyGrossProfit dgp = new CstmDailyGrossProfit();
        //        dgp.SaleDate = item.SaleDate;
        //        dgp.TotalSales = item.TotalSales;
        //        dgp.Qty = item.Qty;
        //        dgp.Unit = item.Unit;
        //        dgp.CatalogID = item.CatalogID;
        //        dgp.CatalogName = item.CatalogName;


        //        List<CstmPurchasePriceRate> listx = PurchaseItem.GetHargaBeliRata(item.CatalogID.ToString(), item.SaleDate);
        //        decimal price = listx.Count > 0 ? listx.Sum(t => t.Price) / listx.Count : 0;

        //        dgp.HPP = hppList.Where(t => t.CatalogID == item.CatalogID && t.SaleDate.Date == item.SaleDate.Date).Select(t => t.HPP).Sum();
        //        dgp.DailyGrossProfit = dgp.TotalSales - (dgp.Qty * dgp.HPP.Value);
        //        list.Add(dgp);
        //    }


        //    return list;
        //}


        public static Sale Delete(string SaleNo, string deletedBy)
        {
            Sale item = GetByCode(SaleNo);
            int itemResult = 0;
            IDBHelper ictx = new DBHelper();
            try
            {
                ictx.BeginTransaction();
                foreach (var detail in item.Details)
                {
                    ictx.CommandText = " Delete from saledetail where ID=@ID ";
                    ictx.CommandType = CommandType.Text;
                    ictx.AddParameter("@ID", detail.ID);
                    if (detail.Qty > 0)
                    {
                        CatalogItem.AddStock(detail.Catalog, detail.Qty, deletedBy);
                    }
                    DBUtil.ExecuteNonQuery(ictx);
                }


                ictx.CommandText = " Delete from sale where SaleNo=@SaleNo ";
                ictx.CommandType = CommandType.Text;
                ictx.AddParameter("@SaleNo", SaleNo);
                itemResult = DBUtil.ExecuteNonQuery(ictx);
                if (itemResult > 0)
                {
                    ictx.CommitTransaction();
                    itemResult = 1;
                }

            }
            catch (Exception)
            {
                ictx.RollbackTransaction();
                item = null;
            }

            return item;
        }


        //        public static List<CstmSellPrice> GetSellPrices(DateTime start, DateTime end)
        //        {
        //            // total harga jual        
        //            string sql = @"
        //SELECT CatalogID,c.Name AS CatalogName, c.Unit, 
        //SUM( sd.TotalPrice ) TotalSellPrice, 
        //SUM(sd.Quantity) AS TotalQty, 
        //SUM(sd.Price) AS TotalPrice, 
        //SUM(sd.Price)/COUNT(1) AS SellPrice, 
        //CAST(s.SaleDate  AS DATE) AS SaleDate, COUNT(1) AS TotalItem FROM saleDetail sd
        //INNER JOIN Sale s ON s.SaleNo = sd.SaleNo 
        //INNER JOIN Catalog c ON c.ID = sd.CatalogID
        //
        //WHERE CAST(s.SaleDate  AS DATE) BETWEEN @startDate AND @endDate
        //AND s.SaleNo NOT IN (SELECT DISTINCT SaleNo FROM reconcile )
        //GROUP BY CatalogID, SaleDate ";

        //            //            sql = @"
        //            //SELECT c.FUllName AS CustomerName, cat.Unit, s.MemberID as CustomerID, cat.ID as CatalogID,
        //            //SUM( sd.TotalPrice ) TotalSellPrice, 
        //            //SUM(sd.Quantity) AS TotalQty, 
        //            //SUM(sd.Price) AS TotalPrice, 
        //            //SUM(sd.Price)/COUNT(1) AS SellPrice, 
        //            //CAST(s.SaleDate  AS DATE) AS SaleDate, COUNT(1) AS TotalItem FROM saleDetail sd
        //            //INNER JOIN Sale s ON s.SaleNo = sd.SaleNo 
        //            //INNER JOIN Customer c ON c.ID = s.MemberID
        //            //INNER JOIN Catalog cat ON Cat.ID = sd.CatalogID
        //            //
        //            //WHERE CAST(s.SaleDate  AS DATE) BETWEEN @startDate AND @endDate
        //            //AND s.SaleNo NOT IN (SELECT DISTINCT SaleNo FROM reconcile )
        //            //GROUP BY MemberID, SaleDate
        //            //
        //            //";

        //            IDBHelper context = new DBHelper();
        //            context.CommandText = sql;
        //            context.CommandType = CommandType.Text;
        //            context.AddParameter("@startDate", start);
        //            context.AddParameter("@endDate", end);
        //            List<CstmSellPrice> result = DBUtil.ExecuteMapper<CstmSellPrice>(context, new CstmSellPrice());
        //            return result;

        //        }

        //        public static CstmBuyPrice GetPrevBuyPrices(DateTime start, int catalogID)
        //        {// daftar harga beli       
        //            string sql = @"
        //SELECT CatalogID,c.Name AS CatalogName, c.Unit, 
        //SUM(pd.TotalPrice ) TotalBuyPrice, 
        //SUM(pd.Qty) AS TotalQty, 
        //SUM(pd.PricePerUnit) AS TotalPrice, 
        //SUM(pd.PricePerUnit)/COUNT(1) AS BuyPrice, 
        //CAST(p.PurchaseDate  AS DATE) AS SaleDate, COUNT(1) AS TotalItem FROM purchasedetail pd
        //INNER JOIN purchase p ON p.PurchaseNo= pd.PurchaseNo 
        //INNER JOIN Catalog c ON c.ID = pd.CatalogID
        //where 
        //p.PurchaseNo NOT IN (SELECT DISTINCT purchaseno FROM reconcile  )
        //AND CAST(p.PurchaseDate  AS DATE)  < CAST(@startDate  AS DATE)  and pd.CatalogID =@CatalogID
        //GROUP BY CatalogID, SaleDate  desc
        //";
        //            IDBHelper context = new DBHelper();
        //            context.CommandText = sql;
        //            context.CommandType = CommandType.Text;
        //            context.AddParameter("@startDate", start);
        //            context.AddParameter("@CatalogID", catalogID);

        //            List<CstmBuyPrice> result = DBUtil.ExecuteMapper<CstmBuyPrice>(context, new CstmBuyPrice());
        //            return result.FirstOrDefault();
        //        }


        //        public static List<CstmBuyPrice> GetBuyPrices(DateTime start, DateTime end)
        //        {// daftar harga beli  

        //            /*
        //SELECT CatalogID,c.Name AS CatalogName, c.Unit, 
        //SUM(pd.TotalPrice ) TotalBuyPrice, 
        //SUM(pd.Qty) AS TotalQty, 
        //SUM(pd.PricePerUnit) AS TotalPrice, 
        //SUM(pd.PricePerUnit)/COUNT(1) AS BuyPrice, 
        //CAST(p.PurchaseDate  AS DATE) AS SaleDate, COUNT(1) AS TotalItem FROM purchasedetail pd
        //INNER JOIN purchase p ON p.PurchaseNo= pd.PurchaseNo 
        //INNER JOIN Catalog c ON c.ID = pd.CatalogID
        //where CAST(p.PurchaseDate  AS DATE) BETWEEN @startDate AND @endDate
        //GROUP BY CatalogID, SaleDate
        //             */
        //            string sql = @"
        //
        //SELECT CatalogID,c.Name AS CatalogName, c.Unit, 
        //pd.TotalPrice AS TotalBuyPrice, 
        //pd.Qty AS TotalQty, 
        //pd.TotalPrice AS TotalPrice, 
        //pd.PricePerUnit  AS BuyPrice, 
        //p.CreatedBy,
        //CAST(p.PurchaseDate  AS DATE) AS SaleDate FROM purchasedetail pd
        //INNER JOIN purchase p ON p.PurchaseNo= pd.PurchaseNo 
        //INNER JOIN Catalog c ON c.ID = pd.CatalogID
        //WHERE CAST(p.PurchaseDate  AS DATE) BETWEEN @startDate AND @endDate 
        //
        //";
        //            IDBHelper context = new DBHelper();
        //            context.CommandText = sql;
        //            context.CommandType = CommandType.Text;
        //            context.AddParameter("@startDate", start);
        //            context.AddParameter("@endDate", end);
        //            List<CstmBuyPrice> result = DBUtil.ExecuteMapper<CstmBuyPrice>(context, new CstmBuyPrice());
        //            return result;
        //        }


        public static int GetCstmRecordCount(string text)
        {
            int result = 0;
            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT Count(1) 
FROM Sale s
LEFT JOIN customer c ON s.Customer = c.Code
WHERE ( s.SaleNo LIKE CONCAT ('%', @text ,'%') 
OR s.Notes LIKE CONCAT ('%', @text ,'%') 
OR c.Name LIKE CONCAT ('%', @text ,'%'))

  
            ";
            context.AddParameter("@Text", text);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;
        }

        public static List<Sale> GetCstmPaging(string text, int offset, int pageSize)
        {

            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT s.*, c.Name CustomerName, v.Display PaymentTypeDesc
FROM Sale s
LEFT JOIN customer c ON s.Customer = c.Code
LEFT JOIN variable v ON v.Name ='PaymentType' AND v.value =s.PaymentType
WHERE ( s.SaleNo LIKE CONCAT ('%', @text ,'%') 
OR s.Notes LIKE CONCAT ('%', @text ,'%') 
OR c.Name LIKE CONCAT ('%', @text ,'%'))
ORDER BY s.SaleDate DESC
LIMIT  @pageSize OFFSET @offset
            ";
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            List<Sale> result = DBUtil.ExecuteMapper<Sale>(context, new Sale());
            result.ForEach(item =>
            {
                if (item != null)
                {
                    item.Details = SaleDetailItem.GetBySaleNo(item.SaleNo);
                }
            });
            return result;
        }

        /*
      obj.ID = Convert.ToInt32(reader["ID"]);
            obj.Display = reader["Display"].ToString();
            obj.Value = reader["Value"].ToString();
            obj.Name = reader["Name"].ToString();
            int seq = 0;
            int.TryParse(reader["Sequence"].ToString(), out seq);
         */

        public static List<Variable> GetAllSalesCounter()
        {
            List<Variable> result = new List<Variable>();
            IDBHelper context = new DBHelper();
            string commandText = @" 
SELECT 0 AS ID, s.Counter AS Display,  s.Counter AS VALUE, s.SaleNo NAME, 0 Sequence
FROM sale  s
";

            IDBHelper ictx = new DBHelper();
            ictx.CommandText = commandText;
            ictx.CommandType = CommandType.Text;
            result = DBUtil.ExecuteMapper<Variable>(ictx, new Variable());

            return result;
        }

        public static List<CstmSale> GetAllSales(DateTime start, DateTime end, string filterName, string filterValue)
        {
            List<CstmSale> result = new List<CstmSale>();
            IDBHelper context = new DBHelper();
            string commandText = @" 
SELECT s.Counter as SaleNo, 
DATE_FORMAT(s.SaleDate, '%Y-%m-%d') DATEONLY, 
DATE_FORMAT(s.SaleDate,'1900-01-01 %H:%i:%s') TIMEONLY,       
c.Name CustomerName, cat.Name CatalogName, 
d.Qty, d.Price  FROM saledetail d
JOIN sale s ON s.SaleNo = d.SaleNo
LEFT JOIN customer c ON c.Code = s.Customer
LEFT JOIN Catalog cat ON cat.Code =d.Catalog
where s.SaleDate between @start and @end ";

            //Semua
            //Per Orang
            //Per Item
            context.AddParameter("@start", start);
            context.AddParameter("@end", end);
            if (filterName == "Per Orang")
            {
                context.AddParameter("@Customer", filterValue);
                commandText += " AND c.Code = @Customer ";
            }
            else if (filterName == "Per Item")
            {
                context.AddParameter("@Catalog", filterValue);
                commandText += " AND cat.Code  = @Catalog ";
            }

            context.CommandText = commandText;
            context.CommandType = CommandType.Text;

            List<CstmSaleDetail> details = DBUtil.ExecuteMapper<CstmSaleDetail>(context, new CstmSaleDetail());
            if (details.Count > 0)
            {
                List<DateTime> dateList = details.Select(t => t.SaleDate).Distinct().ToList();
                dateList.ForEach(t =>
                {
                    result.Add(new CstmSale(t, details.Where(d => d.SaleDate == t).ToList()));
                });
            }
            //result.ForEach(t =>
            //{
            //    t.Details = SaleDetailItem.GetBySaleNo(t.SaleNo);

            //});
            return result;
        }

        public static Sale GetByCode(string SaleNo)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @" 
SELECT s.*, c.Name CustomerName, v.Display PaymentTypeDesc
FROM Sale s
LEFT JOIN customer c ON s.Customer = c.Code
LEFT JOIN variable v ON v.Name ='PaymentType' AND v.value =s.PaymentType
WHERE SaleNo= @SaleNo ";
            context.CommandType = CommandType.Text;
            context.AddParameter("@SaleNo", SaleNo);
            List<Sale> result = DBUtil.ExecuteMapper<Sale>(context, new Sale());
            Sale sale = result.FirstOrDefault();
            if (sale != null)
            {
                sale.Details = SaleDetailItem.GetBySaleNo(sale.SaleNo);
            }
            return sale;
        }

        public static Sale GetByCounter(int counter)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @" 
SELECT s.*, c.Name CustomerName, v.Display PaymentTypeDesc
FROM Sale s
LEFT JOIN customer c ON s.Customer = c.Code
LEFT JOIN variable v ON v.Name ='PaymentType' AND v.value =s.PaymentType

WHERE Counter= @counter 
limit 1
";
            context.CommandType = CommandType.Text;
            context.AddParameter("@counter", counter);
            List<Sale> result = DBUtil.ExecuteMapper<Sale>(context, new Sale());
            Sale sale = result.FirstOrDefault();
            if (sale != null)
            {
                sale.Details = SaleDetailItem.GetBySaleNo(sale.SaleNo);
            }
            return sale;
        }

        public static int GetTotalSale(DateTime SaleDate)
        {
            IDBHelper ictx = new DBHelper();
            ictx.CommandText = @"


SELECT COUNT(1) LAST_INDEX FROM Sale 
WHERE DATE_FORMAT(SaleDate,'%Y-%m-%d') =  DATE_FORMAT(@NOW,'%Y-%m-%d')
  
";
            ictx.CommandType = CommandType.Text;
            ictx.AddParameter("@NOW", SaleDate);
            int lastIndex = 1;
            object item = DBUtil.ExecuteScalar(ictx);
            if (item != null)
            {
                int.TryParse(item.ToString(), out lastIndex);
                return lastIndex + 1;
            }
            return 1;
        }


        public static List<Jurnal> GetJurnal(DateTime start, DateTime end)
        {

            string sql = @"


SELECT 1 AS Nomor, T.*   
FROM (

SELECT  p.PurchaseDate AS TransDate, DATE_FORMAT(p.PurchaseDate, '%d-%m-%Y %H:%i' ) AS Tanggal, CONCAT('Pembelian dari ', p.supplier) AS Keterangan , pd.TotalPrice AS Pengeluaran, 0  AS Pemasukan, 0 AS SaldoAwal, 0 AS SaldoSekarang
FROM PurchaseDetail pd
JOIN Purchase p ON p.PurchaseNo = pd.PurchaseNo
where   CAST(p.PurchaseDate AS DATE) between @start and @end
GROUP BY CAST(p.PurchaseDate AS DATE),  p.supplier 

UNION ALL

SELECT  s.SaleDate  AS TransDate,  DATE_FORMAT(s.SaleDate, '%d-%m-%Y %H:%i' ) AS Tanggal,  CONCAT('Penjualan dari ', s.Customer) AS Keterangan , 0 AS Pengeluaran , sd.TotalPrice AS Pemasukan , 0 AS SaldoAwal, 0 AS SaldoSekarang
FROM SaleDetail sd
JOIN Sale s ON s.SaleNo = sd.SaleNo
where  CAST(s.SaleDate AS DATE) between @start and @end
GROUP BY CAST(s.SaleDate AS DATE),  s.Customer
) AS T 

ORDER BY  T.TransDate
";

            IDBHelper ictx = new DBHelper();
            ictx.CommandText = sql;
            ictx.CommandType = CommandType.Text;
            ictx.AddParameter("@start", start.Date);
            ictx.AddParameter("@end", end.Date);
            return DBUtil.ExecuteMapper<Jurnal>(ictx, new Jurnal());

        }

        public static void UpdatePaymentNotes(string SaleNo, string notes)
        {
            IDBHelper ictx = new DBHelper();
            ictx.CommandType = CommandType.Text;
            ictx.CommandText = @"Update Sale set PaymentNotes=@PaymentNotes where SaleNo = @SaleNo ";
            ictx.AddParameter("@PaymentNotes", notes);
            ictx.AddParameter("@SaleNo", SaleNo);
            DBUtil.ExecuteNonQuery(ictx);
        }
    }
}
