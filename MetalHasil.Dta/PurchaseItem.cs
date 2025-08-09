using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using MetalHasil.Dto;

namespace MetalHasil.Dta
{
    public partial class PurchaseItem
    {

        public static List<Purchase> GetAll()
        {
            IDBHelper ictx = new DBHelper();
            ictx.CommandText = @" SELECT * FROM Purchase  ";
            ictx.CommandType = CommandType.Text;

            return DBUtil.ExecuteMapper<Purchase>(ictx, new Purchase());
        }

        public static int GetTotalPurchase(DateTime PurchaseDate)
        {
            IDBHelper ictx = new DBHelper();
            ictx.CommandText = @"


SELECT COUNT(1) LAST_INDEX FROM Purchase 
WHERE DATE_FORMAT(PurchaseDate,'%Y-%m-%d') =  DATE_FORMAT(@NOW,'%Y-%m-%d')
  
";
            ictx.CommandType = CommandType.Text;
            ictx.AddParameter("@NOW", PurchaseDate);
            int lastIndex = 1;
            object item = DBUtil.ExecuteScalar(ictx);
            if (item != null)
            {
                int.TryParse(item.ToString(), out lastIndex);
                return lastIndex + 1;
            }
            return 1;
        }


        public static int GetLastIndex()
        {
            IDBHelper ictx = new DBHelper();
            ictx.CommandText = @"

SELECT MAX(counter) LAST_INDEX FROM Purchase 
  
";
            ictx.CommandType = CommandType.Text;
            ictx.AddParameter("@NOW", DateTime.Now);
            int lastIndex = 1;
            object item = DBUtil.ExecuteScalar(ictx);
            if (item != null)
            {
                int.TryParse(item.ToString(), out lastIndex);
                return lastIndex + 1;
            }
            return 1;
        }

        public static Purchase GetByCode(string purchaseNo)
        {
            IDBHelper ictx = new DBHelper();
            ictx.CommandText = @"
SELECT p.*, s.Name as SupplierName FROM Purchase p
join Supplier s on s.Code=p.Supplier
  where p.PurchaseNo =@PurchaseNo
";
            ictx.CommandType = CommandType.Text;
            ictx.AddParameter("@PurchaseNo", purchaseNo);
            Purchase item = DBUtil.ExecuteMapper<Purchase>(ictx, new Purchase()).FirstOrDefault();
            if (item != null)
            {
                item.Details = PurchaseDetailItem.GetByPurchaseNo(item.PurchaseNo);
            }
            return item;
        }


        public static Purchase GetByCounter(int counter)
        {
            IDBHelper ictx = new DBHelper();
            ictx.CommandText = @"
SELECT p.*, s.Name as SupplierName FROM Purchase p
join Supplier s on s.Code=p.Supplier
  where Counter =@counter
limit 1
";
            ictx.CommandType = CommandType.Text;
            ictx.AddParameter("@counter", counter);
            Purchase item = DBUtil.ExecuteMapper<Purchase>(ictx, new Purchase()).FirstOrDefault();
            if (item != null)
            {
                item.Details = PurchaseDetailItem.GetByPurchaseNo(item.PurchaseNo);
            }
            return item;
        }


        public static List<CstmPurchasePriceRate> GetHargaBeliRata(string catalogID, DateTime transDate)
        {
            IDBHelper context = new DBHelper();
            //            context.CommandText = @"
            //SELECT CASE WHEN a.PricePerUnit IS NULL THEN 0 ELSE a.PricePerUnit END AS PricePerUnit, b.PurchaseDate FROM purchasedetail a
            //INNER JOIN Purchase b  ON a.PurchaseNo =b.PurchaseNo 
            //WHERE a.catalogID = @catalogID AND b.PurchaseDate <=@PurchaseDate
            //ORDER BY b.PurchaseDate DESC
            //limit 3

            //";
            //            SELECT SUM(CASE WHEN a.PricePerUnit IS NULL THEN 0 ELSE a.PricePerUnit END)/ COUNT(1) AS PricePerUnit, COUNT(1) AS totalItem, DATE_FORMAT(b.PurchaseDate ,'%d-%m-%Y') AS PurchaseDate FROM purchasedetail a
            //INNER JOIN Purchase b  ON a.PurchaseNo =b.PurchaseNo 
            //WHERE a.catalogID = @catalogID AND b.PurchaseDate <=@PurchaseDate
            //GROUP BY CAST(s.transactiondate AS DATE) , a.CatalogID
            //ORDER BY b.PurchaseDate DESC
            //LIMIT 2
            context.CommandText = @"
SELECT SUM(CASE WHEN a.PricePerUnit IS NULL THEN 0 ELSE a.PricePerUnit END)/ COUNT(1) AS PricePerUnit, COUNT(1) AS totalItem,  CAST(b.PurchaseDate AS DATE) AS PurchaseDate FROM purchasedetail a
INNER JOIN Purchase b  ON a.PurchaseNo =b.PurchaseNo 
WHERE a.catalogID =  @catalogID AND CAST( b.PurchaseDate as Date) <= CAST( @PurchaseDate as Date)
GROUP BY CAST(b.PurchaseDate AS DATE) , a.CatalogID
ORDER BY b.PurchaseDate DESC
LIMIT 2 

 ";
            context.CommandType = CommandType.Text;
            context.AddParameter("@catalogID", catalogID);
            context.AddParameter("@PurchaseDate", transDate);
            List<CstmPurchasePriceRate> result = DBUtil.ExecuteMapper<CstmPurchasePriceRate>(context, new CstmPurchasePriceRate());
            return result;

        }

        public static CstmPurchaseDetail GetCatalogReconcilePrice(int catalogID)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"

SELECT pd.*,c.Name AS CatalogName, p.PurchaseDate FROM Purchase  p
LEFT JOIN Supplier s ON s.Code = p.Supplier
LEFT JOIN purchasedetail pd ON pd.PurchaseNo =p.PurchaseNo 
INNER JOIN Catalog c ON c.ID =pd.CatalogID
WHERE pd.CatalogID = @catalogID
ORDER BY p.PurchaseDate desc
limit 5
            ";
            context.CommandType = CommandType.Text;
            context.AddParameter("@catalogID", catalogID);
            List<CstmPurchaseDetail> result = DBUtil.ExecuteMapper<CstmPurchaseDetail>(context, new CstmPurchaseDetail());

            return result.FirstOrDefault();
        }


        public static List<Purchase> GetCstmPaging(string text, int offset, int pageSize)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT p.*, s.Name AS SupplierName 
FROM Purchase  p
LEFT JOIN Supplier s ON s.Code = p.Supplier
WHERE ( p.Notes LIKE concat ('%', @text ,'%') OR s.Name  LIKE concat ('%', @text ,'%') )
order by p.PurchaseDate desc
LIMIT  @pageSize OFFSET @offset
            ";
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            List<Purchase> result = DBUtil.ExecuteMapper<Purchase>(context, new Purchase());

            return result;
        }


        public static int GetCstmRecordCount(string text)
        {
            int result = 0;
            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT count(1) from Purchase p
left JOIN Supplier s ON s.Code = p.Supplier
WHERE ( Notes LIKE concat ('%', @text ,'%')  OR s.Name  LIKE concat ('%', @text ,'%') )
            ";
            context.AddParameter("@Text", text);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;
        }

        public static int GetRecordCount(string text)
        {
            int result = 0;
            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT count(*) from Purchase 
WHERE PurchaseNo LIKE concat ('%', @text ,'%') 
OR Notes LIKE concat ('%', @text ,'%') 
  
            ";
            context.AddParameter("@Text", text);
            context.CommandType = CommandType.Text;
            object obj = DBUtil.ExecuteScalar(context);
            if (obj != null)
                int.TryParse(obj.ToString(), out result);
            return result;
        }

        public static List<Purchase> GetPaging(string text, int offset, int pageSize)
        {
            IDBHelper context = new DBHelper();
            context.CommandText = @"
SELECT * from Purchase 
WHERE PurchaseNo LIKE concat ('%', @text ,'%') 
OR Notes LIKE concat ('%', @text ,'%') 
order by PurchaseDate desc
LIMIT  @pageSize OFFSET @offset
            ";
            context.CommandType = CommandType.Text;
            context.AddParameter("@text", text);
            context.AddParameter("@pageSize", pageSize);
            context.AddParameter("@offset", offset);
            List<Purchase> result = DBUtil.ExecuteMapper<Purchase>(context, new Purchase());
            result.ForEach(item =>
            {
                if (item != null)
                {
                    item.Details = PurchaseDetailItem.GetByPurchaseNo(item.PurchaseNo);
                }
            });
            return result;
        }

        public static Purchase Insert(Purchase item)
        {
            int itemResult = -1;
            IDBHelper ictx = new DBHelper();
            try
            {
                ictx.BeginTransaction();
                ictx.CommandText = @"

INSERT INTO purchase 
	(PurchaseNo, 
	PurchaseDate, 
	Notes, 
	CreatedDate, 
	CreatedBy, 
	Supplier, 
	TotalQty, 
	TotalPrice, 
	AccountPayable, 
	InstallmentAccountPayable, 
	AccountRecievable, 
	TotalPayment, 
	PaymentReturn, Terminal, Counter,PaymentType,
    trans_desc
	)
	VALUES
	(
    @PurchaseNo,
	@PurchaseDate,
	@Notes,
	@CreatedDate,
	@CreatedBy,
	@Supplier,
	@TotalQty,
	@TotalPrice,
	@AccountPayable,
	@InstallmentAccountPayable,
	@AccountRecievable,
	@TotalPayment,
	@PaymentReturn,@Terminal,@Counter,@PaymentType,
    @trans_desc
	)
";



                ictx.CommandType = CommandType.Text;
                ictx.AddParameter("@PurchaseNo", item.PurchaseNo);
                ictx.AddParameter("@Notes", item.Notes);
                ictx.AddParameter("@PurchaseDate", item.PurchaseDate);
                ictx.AddParameter("@CreatedBy", item.CreatedBy);
                ictx.AddParameter("@CreatedDate", DateTime.Now);
                ictx.AddParameter("@Supplier", item.Supplier);
                ictx.AddParameter("@TotalQty", item.TotalQty);
                ictx.AddParameter("@TotalPrice", item.TotalPrice);

                ictx.AddParameter("@AccountPayable", item.AccountPayable);
                ictx.AddParameter("@InstallmentAccountPayable", item.InstallmentAccountPayable);
                ictx.AddParameter("@AccountRecievable", item.AccountRecievable);
                ictx.AddParameter("@TotalPayment", item.TotalPayment);
                ictx.AddParameter("@PaymentReturn", item.PaymentReturn);
                ictx.AddParameter("@Terminal", item.Terminal);
                ictx.AddParameter("@PaymentType", item.PaymentType);
                ictx.AddParameter("@Counter", GetLastIndex());

                //ictx.AddParameter("@IsMax", item.IsMax);
                //ictx.AddParameter("@IsMin", item.IsMin);
                //ictx.AddParameter("@MaxQty", item.MaxQty);
                //ictx.AddParameter("@MaxAmount", item.MaxAmount);
                //ictx.AddParameter("@MinQty", item.MinQty);
                //ictx.AddParameter("@MinAmount", item.MinAmount);
                ictx.AddParameter("@trans_desc", item.trans_desc);

                itemResult = DBUtil.ExecuteNonQuery(ictx);
                foreach (PurchaseDetail itemDetail in item.Details)
                {
                    ictx.CommandType = CommandType.Text;
                    ictx.CommandText = @"

INSERT INTO purchasedetail 
	(PurchaseNo, 
	Catalog, 
	Qty, 
	PricePerUnit, 
	CreatedDate, 
	CreatedBy, 	
	TotalPrice, 
	Unit,
    MinQty, 
	MaxQty, 
	MinAmount, 
	MaxAmount, 
	IsMax, 
	IsMin
	)
	VALUES
	(
    @PurchaseNo, 
	@Catalog, 
	@Qty, 
	@PricePerUnit, 
	@CreatedDate, 
	@CreatedBy, 	
	@TotalPrice, 
	@Unit,
    @MinQty, 
	@MaxQty, 
	@MinAmount, 
	@MaxAmount, 
	@IsMax, 
	@IsMin
	);


                    ";
                    ictx.AddParameter("@PurchaseNo", item.PurchaseNo);
                    ictx.AddParameter("@Catalog", itemDetail.Catalog);
                    ictx.AddParameter("@Qty", itemDetail.Qty);

                    if (itemDetail.Qty > 0)
                    {
                        // update stok
                        CatalogItem.AddStock(itemDetail.Catalog, itemDetail.Qty, item.CreatedBy);
                    }

                    ictx.AddParameter("@PricePerUnit", itemDetail.PricePerUnit);
                    ictx.AddParameter("@CreatedDate", DateTime.Now);
                    ictx.AddParameter("@CreatedBy", itemDetail.CreatedBy);
                    ictx.AddParameter("@TotalPrice", itemDetail.TotalPrice);
                    ictx.AddParameter("@Unit", itemDetail.Unit);
                    ictx.AddParameter("@MinQty", itemDetail.MinQty);
                    ictx.AddParameter("@MaxQty", itemDetail.MaxQty);
                    ictx.AddParameter("@MinAmount", itemDetail.MinAmount);
                    ictx.AddParameter("@MaxAmount", itemDetail.MaxAmount);
                    ictx.AddParameter("@IsMax", (itemDetail.IsMax) ? 1 : 0);
                    ictx.AddParameter("@IsMin", (itemDetail.IsMin) ? 1 : 0);
                    int detailResult = DBUtil.ExecuteNonQuery(ictx);
                }

                ictx.CommitTransaction();
                itemResult = 1;

            }
            catch (Exception)
            {
                itemResult = -1;
            }

            return GetByCode(item.PurchaseNo);
        }

        public static Purchase Delete(string PurchaseNo, string deletedBy)
        {
            int itemResult = -1;
            Purchase item = PurchaseItem.GetByCode(PurchaseNo);
            IDBHelper ictx = new DBHelper();
            try
            {
                ictx.BeginTransaction();
                foreach (var detail in item.Details)
                {
                    ictx.CommandText = " Delete from purchasedetail where ID=@ID";
                    ictx.CommandType = CommandType.Text;
                    ictx.AddParameter("@ID", detail.ID);
                    if (detail.Qty > 0)
                    {
                        CatalogItem.SubtractStock(detail.Catalog, detail.Qty, deletedBy);
                    }

                    DBUtil.ExecuteNonQuery(ictx);

                }

                ictx.CommandText = @" delete from  purchase WHERE PurchaseNo = @PurchaseNo ";
                ictx.CommandType = CommandType.Text;
                ictx.AddParameter("@PurchaseNo", item.PurchaseNo);
                itemResult = DBUtil.ExecuteNonQuery(ictx);


                ictx.CommitTransaction();
                itemResult = 1;

            }
            catch (Exception)
            {
                itemResult = -1;
                item = null;
            }

            return item;
        }
        public static void UpdatePaymentNotes(string purchaseNo, string notes)
        {
            IDBHelper ictx = new DBHelper();
            ictx.CommandType = CommandType.Text;
            ictx.CommandText = @"Update Purchase set PaymentNotes=@PaymentNotes where PurchaseNo = @PurchaseNo ";
            ictx.AddParameter("@PaymentNotes", notes);
            ictx.AddParameter("@PurchaseNo", purchaseNo);
            DBUtil.ExecuteNonQuery(ictx);
        }


        public static List<CstmPurchase> GetAllPurchases(DateTime start, DateTime end, string filterName, string filterValue)
        {
            List<CstmPurchase> result = new List<CstmPurchase>();
            IDBHelper context = new DBHelper();
            string commandText = @" 
SELECT s.Counter PurchaseNo, 
DATE_FORMAT(s.PurchaseDate, '%Y-%m-%d') DATEONLY, 
DATE_FORMAT(s.PurchaseDate,'1900-01-01 %H:%i:%s') TIMEONLY,       
c.Name CustomerName, cat.Name CatalogName, 
d.Qty, d.PricePerUnit Price  FROM Purchasedetail d
JOIN Purchase s ON s.PurchaseNo = d.PurchaseNo
LEFT JOIN Supplier c ON c.Code = s.Supplier
LEFT JOIN Catalog cat ON cat.Code =d.Catalog
where s.PurchaseDate between @start and @end ";

            //Semua
            //Per Orang
            //Per Item
            context.AddParameter("@start", start);
            context.AddParameter("@end", end);
            if (filterName == "Per Orang")
            {
                context.AddParameter("@Supplier", filterValue);
                commandText += " AND c.Code = @Supplier ";
            }
            else if (filterName == "Per Item")
            {
                context.AddParameter("@Catalog", filterValue);
                commandText += " AND cat.Code  = @Catalog ";
            }

            context.CommandText = commandText;
            context.CommandType = CommandType.Text;

            List<CstmPurchaseDetail> details = DBUtil.ExecuteMapper<CstmPurchaseDetail>(context, new CstmPurchaseDetail());
            if (details.Count > 0)
            {
                List<DateTime> dateList = details.Select(t => t.PurchaseDate).Distinct().ToList();
                dateList.ForEach(t =>
                {
                    result.Add(new CstmPurchase(t, details.Where(d => d.PurchaseDate == t).ToList()));
                });
            }
            return result;
        }
    }
}
