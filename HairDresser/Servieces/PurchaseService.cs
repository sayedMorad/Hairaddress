using HairDresser.Classes;
using HairDresser.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HairDresser.Servieces
{
    public class PurchaseService
    {
        private readonly string _connectionString;

        public PurchaseService(string connectionString)
        {

            _connectionString = connectionString;
        }

        // إضافة فاتورة ومتفصلاتها وتحديث المخزون داخل transaction
        public int AddPurchase(PurchaseHeader header, IEnumerable<PurchaseItem> items)
        {
            if (header == null) throw new ArgumentNullException(nameof(header));
            if (items == null) throw new ArgumentNullException(nameof(items));

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // Insert Purchase header (using parameterized query)
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO Tbl_Purchares (InvoiceNo, CreatBy, VonderID, DatePur, Tax, totalAmount)
                            VALUES (@InvoiceNo, @CreatedBy, @SupplierId, @PurchaseDate, @Tax, @AmountTotal);
                            SELECT SCOPE_IDENTITY();", conn, tx))
                            /* "Insert into Tbl_Purchares (invoiceNo , VonderID, DatePur , Tax , totalAmount, CreatBy) Values(@invoiceNo, @VonderId,"
                        + "@datePur, @tax, @TotalAmount, @CrBY); select scope_identity()";*/
                        {
                            cmd.Parameters.AddWithValue("@InvoiceNo", header.InvoiceNo);
                            cmd.Parameters.AddWithValue("@CreatedBy", header.CreatedBy);
                            cmd.Parameters.AddWithValue("@SupplierId", header.SupplierId);
                            cmd.Parameters.AddWithValue("@PurchaseDate", header.PurchaseDate.Date);
                            cmd.Parameters.AddWithValue("@Tax", header.Tax);
                            cmd.Parameters.AddWithValue("@AmountTotal", header.AmountTotal);

                            var idObj = cmd.ExecuteScalar();
                            header.Id = Convert.ToInt32(idObj);
                        }

                        // Insert details and update stock
                        foreach (var item in items)
                        {
                            using (var cmdDet = new SqlCommand(@"
                                INSERT INTO Tbl_PurDetails (Id_Pur, id_Product, Qte, PriceBuy, D_TypeItem, D_TypeQte, Total)
                                VALUES (@PurchaseId, @ProductId, @Quantity, @Price, @TypeId, @UnitId, @Total);", conn, tx))
                                /* "Insert into Tbl_PurDetails(Id_Pur, id_Product, Qte, PriceBuy, D_TypeItem, D_TypeQte)" //typeItem this is Type Materal like Opreting Materal & Toza3a , TypeQte this is Unit materal like Kilo & Mater &Count
                                " Values(@idPur, @IDProduct  , @Qte  , @PriceBuy  , @typeMateral  , @unitMateral)"; */

                            {
                                cmdDet.Parameters.AddWithValue("@PurchaseId", header.Id);
                                cmdDet.Parameters.AddWithValue("@ProductId", item.ProductId);
                                cmdDet.Parameters.AddWithValue("@Quantity", item.Quantity);
                                cmdDet.Parameters.AddWithValue("@Price", item.Price);
                                cmdDet.Parameters.AddWithValue("@TypeId", item.TypeId);
                                cmdDet.Parameters.AddWithValue("@UnitId", item.UnitId);
                                cmdDet.Parameters.AddWithValue("@Total", item.Total);

                                cmdDet.ExecuteNonQuery();
                            }

                            // Update stock table (increment qty and update price)
                            using (var cmdStock = new SqlCommand(@"
                               INSERT INTO dbo.InventoryTransactions (ProductID, Qty, TranType, StockType, UnitPrice, SourceTable, SourceID, Notes)
                               VALUES (@ProductID, @Quantity, 'IN', @StockType, @UnitPrice, 'Purchases', @PurchaseID, @Notes);"
                                , conn, tx))
                               /* "INSERT INTO StockIn(ProductNo, Quantity, DateIn,Cg_CreateBy,Cg_CreateDate,St_PriceIn,Sn_TypePur) Values(@ProID, @Stock, "
                    + "@Date,@user,GETDATE(),@Price,@typeItem)"*/
                            {
                                cmdStock.Parameters.AddWithValue("@ProductId", item.ProductId);
                                cmdStock.Parameters.AddWithValue("@Quantity", item.Quantity);
                                cmdStock.Parameters.AddWithValue("@StockType", item.TypeName);
                                cmdStock.Parameters.AddWithValue("@UnitPrice", item.Price);
                                cmdStock.Parameters.AddWithValue("@PurchaseID", header.Id);
                                cmdStock.Parameters.AddWithValue("@Notes", item.Description);
                                cmdStock.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return header.Id;
                    }
                    catch
                    {
                        try { tx.Rollback(); } catch { }
                        throw; // إعادة رمي الاستثناء ليعالجه الطبقة الأعلى
                    }
                }
            }
        }

        // مثال للدوال المساعدة
        public DataTable GetPurchaseTypes()
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT [tp_ID] as Id, [tp_TypePurchers] as TypeName FROM tblTypePurchers", conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable GetUnits()
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT U_Id as Id, U_UnitName as UnitName  FROM tblUnitsMatral", conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable GetProductByBarcode(string barcode)
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT ProductId, Name, Barcode, Price, UnitId, TypeId FROM Products WHERE Barcode = @Barcode", conn))
            {
                cmd.Parameters.AddWithValue("@Barcode", barcode);
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetSuppliers()
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT SupplierId, Name FROM Suppliers", conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
            return dt;
        }
        public DataTable GetAllProducts()
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                @"Select P_Id, P_NameProduct,P_Barcode, P_Price, Cg_Description, Cg_CategoriesName,P_StockOnHand FROM Products as P LEFT JOIN 
                Categories C ON P.P_CategoryID = C.Cg_ID Where P.P_CategoryID=20", conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }

                dt.Columns["P_Id"].ColumnMapping = MappingType.Element;
                dt.Columns["P_NameProduct"].ColumnMapping = MappingType.Element;
                dt.Columns["P_barcode"].ColumnMapping = MappingType.Element;
                dt.Columns["P_Price"].ColumnMapping = MappingType.Element;
                dt.Columns["Cg_CategoriesName"].ColumnMapping = MappingType.Element;
                dt.Columns["P_StockOnHand"].ColumnMapping = MappingType.Element;
                dt.Columns["P_Id"].ColumnName = "Code Product";
                dt.Columns["P_NameProduct"].ColumnName = "اسم الخدمة";
                dt.Columns["P_barcode"].ColumnName = "باركود";
                dt.Columns["P_Price"].ColumnName = "السعر";
                dt.Columns["Cg_CategoriesName"].ColumnName = "الفئة";
                dt.Columns["P_StockOnHand"].ColumnName = "رصيد";
            }
            return dt;
        }

    }
}
