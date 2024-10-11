using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace HairDresser.Classes
{
    public class Order
    {
        public SqlConnection LocalCon;
        public Order()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }
        public int ID { get; set; }
        public DateTime DateOrder { get; set; }
        public int CustmerID { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        public int PayState { get; set; } // for description the sales cash or for custmer  (tbl_statePay)
        public Boolean payedBfrFree { get; set; } // لتسجيل الفاتورة ولكن مع عدم احتساب السعر مدفوعه مسبقا
        // Varbails For OrderDetails
        public int ProductID { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public decimal AmountItem { get; set; }
        public string Reson { get; set; }
        //The Const value in DataBase 
        public decimal ValueToFree { get; set; } //قيمة الخدمة المجانية المقدمة للعميل 
        public int CountServToFree { get; set; } // عدد الخدمات التى يستحق بها العميل الخدمة المجانية
        public int PairodDay { get; set; } // عدد الايام التى يحسب بهاالخدمة المجانية
        public decimal AmountServes { get; set; } // قيمة الخدمة التى تحسب من عداد خدمات العميل
        public decimal ValuePartnership { get; set; }
        public int VoiceID { get; set; }
        public bool VisaPayment { get; set; }
        public bool BankPayment { get; set; }
        public string ReasonPrint { get; set; }
        public bool OfferOrder { get; set; }

        // Add Order & Details       
        public int Add()
        {
            using (SqlConnection connection = new SqlConnection(Connection.connection_string))
            {
                if (connection.State == ConnectionState.Closed)
                    connection.Open();
                int idOrderInsert = 0;
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string sql = @"INSERT INTO [dbo].[ORDER]  ([DATE_ORDER] ,[CUSTMER_ID] ,[CreateBy]
                         ,[Discount] ,[PayState],[TotalAmount],[SheftID],[PayedFree],[VisaPayment],[BankPayment],[OfferOrder])
                         VALUES (GetDATE() ,@CUSTMERID,@user , @Discount, @PayState ,@TotalAmount,@Sheftid
                         ,@payBefor,@VISA,@bank,@Isoffer); select scope_identity()";
                        using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@CustmerID", CustmerID);
                            command.Parameters.AddWithValue("@user", User.CurrentUserID);
                            command.Parameters.AddWithValue("@Discount", Discount);
                            command.Parameters.AddWithValue("@PayState", PayState);
                            command.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                            command.Parameters.AddWithValue("@Sheftid", User.CurrentUserShiftID);
                            command.Parameters.AddWithValue("@PayBefor", payedBfrFree);
                            command.Parameters.AddWithValue("@VISA", VisaPayment);
                            command.Parameters.AddWithValue("@BANK", BankPayment);
                            command.Parameters.AddWithValue("@Isoffer", OfferOrder);                        
                            idOrderInsert = Convert.ToInt32(command.ExecuteScalar());
                            // الاستعلام الثاني: تحديث قيمة Bx_value في جدول tblbox
                            string updateBoxQuery = @" UPDATE [tblbox] SET Bx_value = isnull(Bx_value,0) + @TotalAmount
                                                      WHERE Bx_ID = @BoxID"; // استبدل BoxID بالمعرف المناسب
                            using (SqlCommand updateBoxCommand = new SqlCommand(updateBoxQuery, connection, transaction))
                            {
                                updateBoxCommand.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                                updateBoxCommand.Parameters.AddWithValue("@BoxID", User.CurrentUserBoxID);
                                updateBoxCommand.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            Console.WriteLine("تمت العملية بنجاح. رقم الطلب الجديد: " + idOrderInsert);

                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        idOrderInsert = 0;
                        ErrorLogger.LogError($" خطأ فى تنفيذ تسجيل المبيعات {ex.Message}");

                    }
                }

                return idOrderInsert;
            }
               
        }
        public Boolean AddDetails()
        {
            using (SqlConnection connection = new SqlConnection(Connection.connection_string))
            {
                if (connection.State == ConnectionState.Closed)
                    connection.Open();
                bool test = false;
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        
                        string sql = "INSERT INTO [dbo].[OrderDetails] ([Id_PRODUCT],[ID_ORDER] ,[QTE],[Price],[Amount] ,[Id_Custmer],[CREATEBY]) VALUES (@IdPRODUCT"
                     + "  ,@IDORDER,@QTE ,@Price,@Amount  ,@IdCustmer,@USER)";
                        using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@IdPRODUCT", ProductID);
                            command.Parameters.AddWithValue("@IDORDER", ID);
                            command.Parameters.AddWithValue("@QTE", Qty);
                            command.Parameters.AddWithValue("@Amount", AmountItem);
                            command.Parameters.AddWithValue("@IdCustmer", CustmerID);
                            command.Parameters.AddWithValue("@Price", Price);
                            command.Parameters.AddWithValue("@USER", User.CurrentUserID);
                            command.ExecuteNonQuery();                           
                        }
                       
                            string insertInvontory = @"INSERT INTO InventoryTransactions (ProductID, Qty, TranType, StockType, UnitPrice, SourceTable, SourceID, Notes)
                                                       SELECT @ProductID, @Qty, 'OUT', 'Distribution', @UnitPrice, 'Sales', @SaleID, @Notes
                                                       FROM Products
                                                       WHERE P_Id = @ProductID AND P_CategoryID = 20;";
                            using (SqlCommand InventoryCommand = new SqlCommand(insertInvontory, connection, transaction))
                            {
                                InventoryCommand.Parameters.AddWithValue("@ProductID", ProductID);
                                InventoryCommand.Parameters.AddWithValue("@Qty", Qty);
                                InventoryCommand.Parameters.AddWithValue("@UnitPrice", Price);
                                InventoryCommand.Parameters.AddWithValue("@SaleID", ID);
                                InventoryCommand.Parameters.AddWithValue("@Notes", "");
                                InventoryCommand.ExecuteNonQuery();
                            }
                        
                        transaction.Commit();
                        test = true;

                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        test = false;
                        ErrorLogger.LogError($" خطأ فى تنفيذ تسجيل المبيعات {ex.Message}");
                    }

                }
                return test;
            }
        }
        //  View & Get Data BY Order
        public DataTable getInvoice(int? IdOrder)
        {
            string sql = " select [OrderDetails].*,DATE_ORDER,CUSTMER_ID,Discount,TotalAmount,isnull(P_NameProduct,N'مرتجع') P_NameProduct" +
                ",isnull([CUSTMER].Name,N'نقدى')  as CustmerName, [Order].Id_ORDER ,Isnull(QTE,-1) Qty ,P_CategoryID " +
                ",isnull(v_VAT,0) VAT  from [ORDER] Left join tblVATax on v_IdOrder = [Order].Id_ORDER "
                + " inner join [OrderDetails] on OrderDetails.ID_ORDER=[Order].Id_ORDER inner join Products on P_Id = [OrderDetails].Id_PRODUCT "
                + " left join CUSTMER on [CUSTMER].Id= [Order].CUSTMER_ID where [Order].ID_ORDER=@id";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                DataTable dt = new DataTable();
                com.Parameters.AddWithValue("@id", IdOrder);
                SqlDataAdapter sda = new SqlDataAdapter(com);
                sda.Fill(dt);
                return dt;
            }            
        }
      
        public DataTable GetAllShift(DateTime StartDay,DateTime EndDay)
        {
            string sql = "SELECT [Id_ORDER],[DATE_ORDER],[CUSTMER_ID],isnull([NAME],N'نقدى') as CustmerName,[ORDER].[CreateBy],[Discount]" +
                ",[PayState],[TotalAmount] ,[SheftID] , [us_Username], [PayedFree],isnull([VisaPayment],0) VisaPayment " +
                " ,isnull([BankPayment],0) BankPayment, [bst_StartValue],[bst_EndValue]  FROM [dbo].[ORDER]  left join tblBoxShift on BSt_ID=SheftID "
                + "  left join CUSTMER on CUSTMER.Id=[ORDER].CUSTMER_ID  left join tblUsers on us_id=Bst_CasherID " +
                "where DATE_ORDER Between @StarDate and @EndDate order by DATE_ORDER";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@StarDate", StartDay);
                com.Parameters.AddWithValue("@EndDate", EndDay);
                using (SqlDataAdapter sda = new SqlDataAdapter(com))
                {
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }
                    dt.Columns["Id_ORDER"].ColumnMapping = MappingType.Element;
                    dt.Columns["DATE_ORDER"].ColumnMapping = MappingType.Element;
                    dt.Columns["CustmerName"].ColumnMapping = MappingType.Element;
                    dt.Columns["Discount"].ColumnMapping = MappingType.Element;
                    dt.Columns["TotalAmount"].ColumnMapping = MappingType.Element;
                    dt.Columns["SheftID"].ColumnMapping = MappingType.Element;
                    dt.Columns["us_Username"].ColumnMapping = MappingType.Element;
                    dt.Columns["PayedFree"].ColumnMapping = MappingType.Element;
                    dt.Columns["VisaPayment"].ColumnMapping = MappingType.Element;
                    dt.Columns["BankPayment"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_Startvalue"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_EndValue"].ColumnMapping = MappingType.Element;
                    dt.Columns["Id_ORDER"].ColumnName = "الكود";
                    dt.Columns["DATE_ORDER"].ColumnName = "التاريخ";
                    dt.Columns["CustmerName"].ColumnName = "اسم العميل";
                    dt.Columns["Discount"].ColumnName = "الخصم الممنوح";
                    dt.Columns["TotalAmount"].ColumnName = "الإجمالى";
                    dt.Columns["SheftID"].ColumnName = "الشيفت";
                    dt.Columns["us_Username"].ColumnName = "اسم مسوؤل الشيفت";
                    dt.Columns["PayedFree"].ColumnName = "مدفوعه مسبقا";
                    dt.Columns["VisaPayment"].ColumnName = "دفع بالفيزا";
                    dt.Columns["BankPayment"].ColumnName = "ايداع بنكى";
                    dt.Columns["Bst_StartValue"].ColumnName = "رصيد بداية الشفت";
                    dt.Columns["Bst_EndValue"].ColumnName = "رصيد نهاية الشفت";
                    return dt;
                }
                    
            }             
        }
        public DataTable GetAllShift(int SheftID)
        {
            string sql = "SELECT [Id_ORDER],[DATE_ORDER],[CUSTMER_ID],isnull([NAME],N'نقدى') as CustmerName,[ORDER].[CreateBy],[Discount]" +
                ",[PayState],[TotalAmount] ,[SheftID] , [us_Username], [PayedFree] " +
                " FROM [dbo].[ORDER]  left join tblBoxShift on BSt_ID=SheftID "
                + "  left join CUSTMER on CUSTMER.Id=[ORDER].CUSTMER_ID  left join tblUsers on us_id=Bst_CasherID " +
                " where SheftID=@SftId order by DATE_ORDER desc";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@SftID", SheftID);
                //com.Parameters.AddWithValue("@EndDate", EndDay);
                SqlDataAdapter sda = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["Id_ORDER"].ColumnMapping = MappingType.Element;
                dt.Columns["DATE_ORDER"].ColumnMapping = MappingType.Element;
                dt.Columns["CustmerName"].ColumnMapping = MappingType.Element;
                dt.Columns["Discount"].ColumnMapping = MappingType.Element;
                dt.Columns["TotalAmount"].ColumnMapping = MappingType.Element;
                dt.Columns["SheftID"].ColumnMapping = MappingType.Element;
                dt.Columns["us_Username"].ColumnMapping = MappingType.Element;
                dt.Columns["PayedFree"].ColumnMapping = MappingType.Element;
                dt.Columns["Id_ORDER"].ColumnName = "الكود";
                dt.Columns["DATE_ORDER"].ColumnName = "التاريخ";
                dt.Columns["CustmerName"].ColumnName = "اسم العميل";
                dt.Columns["Discount"].ColumnName = "الخصم الممنوح";
                dt.Columns["TotalAmount"].ColumnName = "الإجمالى";
                dt.Columns["SheftID"].ColumnName = "الشيفت";
                dt.Columns["us_Username"].ColumnName = "اسم مسوؤل الشيفت";
                dt.Columns["PayedFree"].ColumnName = "مدفوعه مسبقا";
                return dt;
            }
                
        }
        public DataTable GetShiftAmount(DateTime StartDay, DateTime EndDay)
        {
            string sql = @"WITH SalesCTE AS (
                SELECT 
                    SheftID, 
                    SUM(TotalAmount) AS SumSales 
                FROM [ORDER] 
                GROUP BY SheftID
            ),
            ExpensesCTE AS (
                SELECT 
                    E_ShiftID AS ShiftID, 
                    SUM(E_Value) AS SumExpenses 
                FROM tblExpenses 
                GROUP BY E_ShiftID
            ),
            FreeSalesCTE AS (
                SELECT 
                    SheftID, 
                    SUM(TotalAmount) AS SumFreeSales 
                FROM [ORDER] 
                WHERE PayedFree = 1 
                GROUP BY SheftID
            ),
            VisaPayCTE AS (
                SELECT 
                    SheftID, 
                    SUM(TotalAmount) AS VisaPay 
                FROM [ORDER] 
                WHERE VisaPayment = 1 
                GROUP BY SheftID
            ),
            BankPayCTE AS (
                SELECT 
                    SheftID, 
                    SUM(TotalAmount) AS BankPay 
                FROM [ORDER] 
                WHERE BankPayment = 1 
                GROUP BY SheftID
            )
            -- Add other CTEs here

            SELECT 
                BSt_ID,
                us_Username,
                Bst_StartValue,
                ISNULL(Bst_EndValue, 0) AS EndValue,
                ISNULL(Bst_ToMainBoxValue, 0) AS ReciValue,
                Bst_StayinBoxValue,
                Bst_Inability,
                Bst_ActualOpenValue,
                Bst_ActualCloseValue,
                ISNULL(SalesCTE.SumSales, 0) AS SalesShift,
                ISNULL(VisaPayCTE.VisaPay, 0) AS VisaPay,
	            ISNULL(BankPayCTE.BankPay, 0) AS BankPay,
                ISNULL(ExpensesCTE.SumExpenses, 0) AS ExpensesShift,
                ISNULL(FreeSalesCTE.SumFreeSales, 0) AS 'مدفوع مسبقا',
                -- Add other columns here
                CASE 
                    WHEN Bst_StatusID = 1 THEN N'مفتوح' 
                    ELSE N'مغلق' 
                END AS StateShift,
                Bst_StartDate,
                Bst_EndDate
            FROM [dbo].[tblBoxShift]
            LEFT JOIN tblUsers ON us_id = Bst_CasherID
            LEFT JOIN SalesCTE ON BSt_ID = SalesCTE.SheftID
            LEFT JOIN ExpensesCTE ON BSt_ID = ExpensesCTE.ShiftID
            LEFT JOIN FreeSalesCTE ON BSt_ID = FreeSalesCTE.SheftID
            LEFT JOIN VisaPayCTE ON BSt_ID = VisaPayCTE.SheftID
            LEFT JOIN BankPayCTE ON BSt_ID = BankPayCTE.SheftID
            -- Add other joins here
            WHERE Bst_StartDate BETWEEN @StarDate AND @EndDate
            ORDER BY Bst_StartDate;"; 
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@StarDate", StartDay);
                com.Parameters.AddWithValue("@EndDate", EndDay);
                using (SqlDataAdapter sda = new SqlDataAdapter(com))
                {
                    com.CommandTimeout = 120; // Set timeout to 120 seconds
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }
                    dt.Columns["BSt_ID"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_StartValue"].ColumnMapping = MappingType.Element;
                    dt.Columns["EndValue"].ColumnMapping = MappingType.Element;
                    dt.Columns["ReciValue"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_StayinBoxValue"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_StartDate"].ColumnMapping = MappingType.Element;
                    dt.Columns["StateShift"].ColumnMapping = MappingType.Element;
                    dt.Columns["us_Username"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_EndDate"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_Inability"].ColumnMapping = MappingType.Element;
                    dt.Columns["SalesShift"].ColumnMapping = MappingType.Element;
                    dt.Columns["ExpensesShift"].ColumnMapping = MappingType.Element;
                    dt.Columns["مدفوع مسبقا"].ColumnMapping = MappingType.Element;
                    //dt.Columns["الاشتراكات"].ColumnMapping = MappingType.Element;
                    dt.Columns["VisaPay"].ColumnMapping = MappingType.Element;
                    dt.Columns["BankPay"].ColumnMapping = MappingType.Element;
                    //dt.Columns["الخصومات"].ColumnMapping = MappingType.Element;
                    //dt.Columns["ايرادات اخرى"].ColumnMapping = MappingType.Element;
                    //dt.Columns["المرتجعات"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_ActualOpenValue"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_ActualCloseValue"].ColumnMapping = MappingType.Element;
                    dt.Columns["us_Username"].ColumnName = "الكاشير";
                    dt.Columns["BSt_ID"].ColumnName = "الكود";
                    dt.Columns["Bst_StartValue"].ColumnName = "قيمة البداية";
                    dt.Columns["EndValue"].ColumnName = "نهاية الشفت";
                    dt.Columns["ReciValue"].ColumnName = "القيمة المسلمة";
                    dt.Columns["Bst_StayinBoxValue"].ColumnName = "المتبقى فى الدرج";
                    dt.Columns["Bst_Inability"].ColumnName = "العجز";
                    dt.Columns["Bst_StartDate"].ColumnName = "بداية الشفت";
                    dt.Columns["Bst_EndDate"].ColumnName = "وقت نهاية الشفت ";
                    dt.Columns["SalesShift"].ColumnName = "مبيعات الشيفت";
                    dt.Columns["ExpensesShift"].ColumnName = "مصروفات الشيفت";
                    dt.Columns["StateShift"].ColumnName = "حالة الدرج";
                    dt.Columns["BankPay"].ColumnName = "الإيداع البنكي";
                    dt.Columns["Bst_ActualOpenValue"].ColumnName = "القيمة الفعلية لفتح الدرج";
                    dt.Columns["Bst_ActualCloseValue"].ColumnName = "القيمة الفعلية لغلق الدرج";
                    dt.Columns["VisaPay"].ColumnName = "مبيعات الفيزا";
                    return dt;
                }
                    
            }
        }
        public DataTable getDetailsOrderByOrder(int orderId)
        {
            string sql = " Select OrderDetails.[Id] ,[P_barcode],[Id_PRODUCT],[ID_ORDER] ,[QTE],[Price],[Amount],[P_NameProduct],[Id_Custmer],isnull(CUSTMER.NAME,N'نقدى') "
                + " as CustmerName FROM [dbo].[OrderDetails] left join tblReturnSales on R_VoiceID=ID_ORDER "
                + " left join CUSTMER on CUSTMER.Id=Id_Custmer  left join  Products on P_Id = Id_PRODUCT  " +
                " Where ID_ORDER = @Id ";// and R_ProductCode <> Id_PRODUCT";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@Id", orderId);
                SqlDataAdapter sda = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["ID"].ColumnMapping = MappingType.Element;
                dt.Columns["P_barcode"].ColumnMapping = MappingType.Element;
                dt.Columns["Id_PRODUCT"].ColumnMapping = MappingType.Element;
                dt.Columns["Price"].ColumnMapping = MappingType.Element;
                dt.Columns["QTE"].ColumnMapping = MappingType.Element;
                dt.Columns["Amount"].ColumnMapping = MappingType.Element;
                dt.Columns["P_NameProduct"].ColumnMapping = MappingType.Element;
                dt.Columns["CustmerName"].ColumnMapping = MappingType.Element;

                dt.Columns["Id_PRODUCT"].ColumnName = "كود البند";
                dt.Columns["P_barcode"].ColumnName = "باركود";
                dt.Columns["ID"].ColumnName = "الكود";
                dt.Columns["QTE"].ColumnName = "الكمية";
                dt.Columns["Price"].ColumnName = "السعر";
                dt.Columns["Amount"].ColumnName = "الاجمالى";
                dt.Columns["P_NameProduct"].ColumnName = "اسم البند";
                dt.Columns["CustmerName"].ColumnName = "اسم العميل";
               

                return dt;
            }
                
        }
        
        public void ReturnSales()
        {
            string sql = " Insert Into tblReturnSales (R_ProductCode,R_VoiceID,R_Qty,R_Price,R_Amount,R_CreateBy,R_CreateDate " +
                ",R_Reson,R_Custmer,R_ShiftId) Values (@idPro,@Voic,@Qty,@Price,@Amount,@user,GetDate(),@reson,@custmer,@shift)";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@idPro", ProductID);
                com.Parameters.AddWithValue("@Voic", VoiceID);
                com.Parameters.AddWithValue("@Qty", Qty);
                com.Parameters.AddWithValue("@Price", Price);
                com.Parameters.AddWithValue("@Amount", AmountItem);
                com.Parameters.AddWithValue("@user", User.CurrentUserID);
                com.Parameters.AddWithValue("@reson", Reson);
                com.Parameters.AddWithValue("@custmer", CustmerID);
                com.Parameters.AddWithValue("@shift", User.CurrentUserShiftID);
                // Boolean test = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    com.ExecuteNonQuery();
                    //test = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    //  test = false;
                }
            }
        }   
        public Boolean UpdateConstData()
        {
            string sql = " UPDATE [dbo].[TblConstValues] SET[ValueFreeServic] = @VFreeServ ,[CountServesToGet] = @ConutServs "+
      " ,AmountServesToGet=@AmountServs,AvaiblePeriotDay= @PeriotDay,PartnerashipValue= @Partneraship "+
      " WHERE Id=1 ";
            using (SqlCommand cmd = new SqlCommand(sql, LocalCon))
            {
                cmd.Parameters.AddWithValue("@VFreeServ", ValueToFree);
                cmd.Parameters.AddWithValue("@ConutServs", CountServToFree);
                cmd.Parameters.AddWithValue("@AmountServs", AmountServes);
                cmd.Parameters.AddWithValue("@PeriotDay", PairodDay);
                cmd.Parameters.AddWithValue("@Partneraship", ValuePartnership);
                bool result = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    result = true;
                }
                catch
                {
                    result = false;
                }
                return result;
            }
               
        }
        public void VerifayedRenewDateForCustmer(int IdCustmer)
        {
            using(SqlCommand command = new SqlCommand("[Sp_UpdateCounterAndDateRenew]", LocalCon))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@IdCustmer", IdCustmer);
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            
        }
        public DataTable getDetailsOrderForCustmerStory(int orderId)
        {
            string sql = " Select [P_barcode],[ID_ORDER] ,[QTE],[Price],[Amount],[P_NameProduct] "
                + "  FROM [dbo].[OrderDetails]"
                + " left join CUSTMER on CUSTMER.Id=Id_Custmer  left join  Products on P_Id = Id_PRODUCT " +
                " Where ID_ORDER = @Id";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@Id", orderId);
                SqlDataAdapter sda = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                //dt.Columns["ID"].ColumnMapping = MappingType.Element;
                dt.Columns["P_barcode"].ColumnMapping = MappingType.Element;
                //  dt.Columns["Id_PRODUCT"].ColumnMapping = MappingType.Element;
                dt.Columns["Price"].ColumnMapping = MappingType.Element;
                dt.Columns["QTE"].ColumnMapping = MappingType.Element;
                dt.Columns["Amount"].ColumnMapping = MappingType.Element;
                dt.Columns["P_NameProduct"].ColumnMapping = MappingType.Element;
                // dt.Columns["CustmerName"].ColumnMapping = MappingType.Element;

                // dt.Columns["Id_PRODUCT"].ColumnName = "كود البند";
                dt.Columns["P_barcode"].ColumnName = "باركود";
                // dt.Columns["ID"].ColumnName = "الكود";
                dt.Columns["QTE"].ColumnName = "الكمية";
                dt.Columns["Price"].ColumnName = "السعر";
                dt.Columns["Amount"].ColumnName = "الاجمالى";
                dt.Columns["P_NameProduct"].ColumnName = "اسم البند";
                // dt.Columns["CustmerName"].ColumnName = "اسم العميل";

                return dt;
            }
                
        }
        public DataTable getDetailsOrderByCustmer(int CustmerId)
        {
            string sql = " Select OrderDetails.[ID_ORDER] 'IdOr',[P_barcode],DATE_ORDER,[QTE],[Price],[Amount],[P_NameProduct] "
                + "  FROM [dbo].[OrderDetails]"
                + " left join CUSTMER on CUSTMER.Id=Id_Custmer  left join  Products on P_Id = Id_PRODUCT " +
                "left join [ORDER] on [ORDER].Id_ORDER=OrderDetails.ID_ORDER " +
                "Where Id_Custmer = @Id order by Date_Order ";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@Id", CustmerId);
                SqlDataAdapter sda = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }

                dt.Columns["P_barcode"].ColumnMapping = MappingType.Element;
                dt.Columns["Price"].ColumnMapping = MappingType.Element;
                dt.Columns["QTE"].ColumnMapping = MappingType.Element;
                dt.Columns["Amount"].ColumnMapping = MappingType.Element;
                dt.Columns["P_NameProduct"].ColumnMapping = MappingType.Element;
                dt.Columns["IdOr"].ColumnMapping = MappingType.Element;
                dt.Columns["DATE_ORDER"].ColumnMapping = MappingType.Element;
                dt.Columns["IdOr"].ColumnName = "كود المشتريات";
                dt.Columns["DATE_ORDER"].ColumnName = "التاريخ";
                dt.Columns["P_barcode"].ColumnName = "باركود";
                dt.Columns["QTE"].ColumnName = "الكمية";
                dt.Columns["Price"].ColumnName = "السعر";
                dt.Columns["Amount"].ColumnName = "الاجمالى";
                dt.Columns["P_NameProduct"].ColumnName = "اسم البند";
                // dt.Columns["CustmerName"].ColumnName = "اسم العميل";

                return dt;
            }
                
        }
        public Int32 GetServeCount(int IdCstmr)
        {
            string sql = "Select [Counter] From tblCounterServicesCondition where ID_Custmer=@id";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@id", IdCstmr);
                int ServNo = 0;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    ServNo = Convert.ToInt32(com.ExecuteScalar());

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                return ServNo;
            }
               
        }
        //جلب عدد الخدمات التي حصل عليها 25% مخصم
        public Int32 GetCounterForDiscount(int IdCstmr)
        {
            string sql = "Select isnull([CounterForDiscount],0) From tblCounterServicesCondition where ID_Custmer=@id";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@id", IdCstmr);
                int ServNo = 0;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    ServNo = Convert.ToInt32(com.ExecuteScalar());

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                return ServNo;
            }
                
        }

        public DataTable GetAllOrder(DateTime StartDay, DateTime EndDay,int custmer)
        {
            string sql = "SELECT [Id_ORDER],Convert(Date,[DATE_ORDER]) as OrderDate,isnull([NAME],N'نقدى') as CustmerName,[Discount]"
                + ",[TotalAmount],[us_Username],[PayedFree] FROM [ORDER] left join tblBoxShift on BSt_ID=SheftID "
                + "  left join CUSTMER on CUSTMER.Id=[ORDER].CUSTMER_ID  left join tblUsers on us_id=Bst_CasherID "
                +"where DATE_ORDER Between @StarDate and @EndDate and CUSTMER_ID = @CUSTMERID order by DATE_ORDER ";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@StarDate", StartDay);
                com.Parameters.AddWithValue("@EndDate", EndDay);
                com.Parameters.AddWithValue("@CUSTMERID", custmer);
                SqlDataAdapter sda = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["Id_ORDER"].ColumnMapping = MappingType.Element;
                dt.Columns["OrderDate"].ColumnMapping = MappingType.Element;
                dt.Columns["CustmerName"].ColumnMapping = MappingType.Element;
                dt.Columns["Discount"].ColumnMapping = MappingType.Element;
                dt.Columns["TotalAmount"].ColumnMapping = MappingType.Element;

                dt.Columns["us_Username"].ColumnMapping = MappingType.Element;
                dt.Columns["PayedFree"].ColumnMapping = MappingType.Element;
                dt.Columns["Id_ORDER"].ColumnName = "الكود";
                dt.Columns["OrderDate"].ColumnName = "التاريخ";
                dt.Columns["CustmerName"].ColumnName = "اسم العميل";
                dt.Columns["Discount"].ColumnName = "الخصم الممنوح";
                dt.Columns["TotalAmount"].ColumnName = "الإجمالى";

                dt.Columns["us_Username"].ColumnName = "اسم مسوؤل الشيفت";
                dt.Columns["PayedFree"].ColumnName = "مدفوعه مسبقا";
                return dt;
            }
              
        }

        // To Get Data Products

        public DataTable getProudect(int? Id)
        {
            string sql = " select * from Products where P_Id=@id";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                DataTable dt = new DataTable();
                com.Parameters.AddWithValue("@id", Id);
                SqlDataAdapter sda = new SqlDataAdapter(com);
                sda.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["P_Id"].ColumnMapping = MappingType.Element;
                dt.Columns["P_NameProduct"].ColumnMapping = MappingType.Element;
                dt.Columns["P_barcode"].ColumnMapping = MappingType.Element;
                dt.Columns["P_Price"].ColumnMapping = MappingType.Element;
                dt.Columns["P_CategoryID"].ColumnMapping = MappingType.Element;
                dt.Columns["P_StockOnHand"].ColumnMapping = MappingType.Element;
                dt.Columns["P_Id"].ColumnName = "Code Product";
                dt.Columns["P_NameProduct"].ColumnName = "اسم الخدمة";
                dt.Columns["P_barcode"].ColumnName = "باركود";
                dt.Columns["P_Price"].ColumnName = "السعر";
                dt.Columns["P_CategoryID"].ColumnName = "الفئة";
                dt.Columns["P_StockOnHand"].ColumnName = "Stock";
                //sda.Dispose();
                return dt;
            }
               
        }
        public DataTable getProudectByBarcode(string Barcode)
        {
            string sql = " select * from Products where P_barcode=@BarCode ";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                DataTable dt = new DataTable();
                com.Parameters.AddWithValue("@BarCode", Barcode);
                SqlDataAdapter sda = new SqlDataAdapter(com);
                sda.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["P_Id"].ColumnMapping = MappingType.Element;
                dt.Columns["P_NameProduct"].ColumnMapping = MappingType.Element;
                dt.Columns["P_barcode"].ColumnMapping = MappingType.Element;
                dt.Columns["P_Price"].ColumnMapping = MappingType.Element;
                dt.Columns["P_CategoryID"].ColumnMapping = MappingType.Element;
                dt.Columns["P_StockOnHand"].ColumnMapping = MappingType.Element;
                dt.Columns["P_Id"].ColumnName = "Code Product";
                dt.Columns["P_NameProduct"].ColumnName = "اسم الخدمة";
                dt.Columns["P_barcode"].ColumnName = "باركود";
                dt.Columns["P_Price"].ColumnName = "السعر";
                dt.Columns["P_CategoryID"].ColumnName = "الفئة";
                dt.Columns["P_StockOnHand"].ColumnName = "Stock";
                //sda.Dispose();
                return dt;
            }
               
        }
        public void GetConstData()
        {
            string sql = " Select ValueFreeServic,CountServesToGet,AmountServesToGet,AvaiblePeriotDay,PartnerashipValue from TblConstValues";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {

                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                    {
                        LocalCon.Open();
                    }
                    using (SqlDataReader dr = com.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            this.ValueToFree = Convert.ToDecimal(dr["ValueFreeServic"].ToString());
                            this.CountServToFree = Convert.ToInt32(dr["CountServesToGet"].ToString());
                            this.PairodDay = Convert.ToInt32(dr["AvaiblePeriotDay"].ToString());
                            this.AmountServes = Convert.ToDecimal(dr["AmountServesToGet"].ToString());
                            this.ValuePartnership = Convert.ToDecimal(dr["PartnerashipValue"].ToString());
                        }
                        dr.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        public void AddPrint()
        {
            string str = "Insert INTO [dbo].[tplPrint]  ([Pr_Id] ,[Pr_IdCustomer]  ,[Pr_ShiftId] ,[Pr_user] ,[Pr_Resons] ,[Pr_TotalVoince] "+
           ",[Pr_Date]) Values ((Select isnull(Max(Pr_Id),0) +1 from tplPrint),@custmerId,@shift,@user,@reson,@total,Getdate())";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.Parameters.AddWithValue("@custmerId", CustmerID);
                    cmd.Parameters.AddWithValue("@shift", User.CurrentUserShiftID);
                    cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                    cmd.Parameters.AddWithValue("@reson", ReasonPrint);
                    cmd.Parameters.AddWithValue("@total", TotalAmount);
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }            
        }
        public Decimal GetCashInSheft(int IdSheft)
        {
            decimal  CashInShift = 0  ;
            string str = @"SELECT  Sum(TotalAmount) SumSales from [ORDER] where 
                          PayedFree = 0 and VisaPayment = 0 and BankPayment = 0 
                          and SheftID = @ShiftId  ";
            try
            {
                using (var connection = new SqlConnection(Connection.connection_string))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(str, LocalCon))
                    {

                        if (LocalCon.State == ConnectionState.Closed)
                            LocalCon.Open();
                        // cmd.Parameters.AddWithValue("@ShiftId", IdSheft);
                        cmd.Parameters.Add(new SqlParameter("@ShiftId", SqlDbType.Int) { Value = IdSheft });
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            CashInShift = Convert.ToDecimal(result);
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.LogError($"خطأ فى جلب البيانات {ex.Message}");
                throw;
            }

            return CashInShift;
        }
        public DataTable GetShiftAmountbyShift(int ShiftID)
        {
            string sql = @"WITH SalesCTE AS (
                SELECT 
                    SheftID, 
                    SUM(TotalAmount) AS SumSales 
                FROM [ORDER] 
                GROUP BY SheftID
            ),
            ExpensesCTE AS (
                SELECT 
                    E_ShiftID AS ShiftID, 
                    SUM(E_Value) AS SumExpenses 
                FROM tblExpenses 
                GROUP BY E_ShiftID
            ),
            FreeSalesCTE AS (
                SELECT 
                    SheftID, 
                    SUM(TotalAmount) AS SumFreeSales 
                FROM [ORDER] 
                WHERE PayedFree = 1 
                GROUP BY SheftID
            ),
            VisaPayCTE AS (
                SELECT 
                    SheftID, 
                    SUM(TotalAmount) AS VisaPay 
                FROM [ORDER] 
                WHERE VisaPayment = 1 
                GROUP BY SheftID
            ),
            BankPayCTE AS (
                SELECT 
                    SheftID, 
                    SUM(TotalAmount) AS BankPay 
                FROM [ORDER] 
                WHERE BankPayment = 1 
                GROUP BY SheftID
            )
            -- Add other CTEs here

            SELECT 
                BSt_ID,
                us_Username,
                Bst_StartValue,
                ISNULL(Bst_EndValue, 0) AS EndValue,
                ISNULL(Bst_ToMainBoxValue, 0) AS ReciValue,
                Bst_StayinBoxValue,
                Bst_Inability,
                Bst_ActualOpenValue,
                Bst_ActualCloseValue,
                Bst_MarkActualOPEN,
                ShiftEndNotes,
                ISNULL(SalesCTE.SumSales, 0) AS SalesShift,
                ISNULL(VisaPayCTE.VisaPay, 0) AS VisaPay,
	            ISNULL(BankPayCTE.BankPay, 0) AS BankPay,
                ISNULL(ExpensesCTE.SumExpenses, 0) AS ExpensesShift,
                ISNULL(FreeSalesCTE.SumFreeSales, 0) AS 'مدفوع مسبقا',
                -- Add other columns here
                CASE 
                    WHEN Bst_StatusID = 1 THEN N'مفتوح' 
                    ELSE N'مغلق' 
                END AS StateShift,
                Bst_StartDate,
                Bst_EndDate
            FROM [dbo].[tblBoxShift]
            LEFT JOIN tblUsers ON us_id = Bst_CasherID
            LEFT JOIN SalesCTE ON BSt_ID = SalesCTE.SheftID
            LEFT JOIN ExpensesCTE ON BSt_ID = ExpensesCTE.ShiftID
            LEFT JOIN FreeSalesCTE ON BSt_ID = FreeSalesCTE.SheftID
            LEFT JOIN VisaPayCTE ON BSt_ID = VisaPayCTE.SheftID
            LEFT JOIN BankPayCTE ON BSt_ID = BankPayCTE.SheftID
            -- Add other joins here
            WHERE Bst_ID = @ShiftId
            ORDER BY Bst_StartDate;";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.Add(new SqlParameter ("@ShiftId", SqlDbType.Int) { Value = ShiftID });
            
                using (SqlDataAdapter sda = new SqlDataAdapter(com))
                {
                    com.CommandTimeout = 120; // Set timeout to 120 seconds
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }
                    dt.Columns["BSt_ID"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_StartValue"].ColumnMapping = MappingType.Element;
                    dt.Columns["EndValue"].ColumnMapping = MappingType.Element;
                    dt.Columns["ReciValue"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_StayinBoxValue"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_StartDate"].ColumnMapping = MappingType.Element;
                    dt.Columns["StateShift"].ColumnMapping = MappingType.Element;
                    dt.Columns["us_Username"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_EndDate"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_Inability"].ColumnMapping = MappingType.Element;
                    dt.Columns["SalesShift"].ColumnMapping = MappingType.Element;
                    dt.Columns["ExpensesShift"].ColumnMapping = MappingType.Element;
                    dt.Columns["مدفوع مسبقا"].ColumnMapping = MappingType.Element;
                    //dt.Columns["الاشتراكات"].ColumnMapping = MappingType.Element;
                    dt.Columns["VisaPay"].ColumnMapping = MappingType.Element;
                    dt.Columns["BankPay"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_MarkActualOPEN"].ColumnMapping = MappingType.Element;
                    dt.Columns["ShiftEndNotes"].ColumnMapping = MappingType.Element;
                    //dt.Columns["المرتجعات"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_ActualOpenValue"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bst_ActualCloseValue"].ColumnMapping = MappingType.Element;
                    dt.Columns["us_Username"].ColumnName = "الكاشير";
                    dt.Columns["BSt_ID"].ColumnName = "الكود";
                    dt.Columns["Bst_StartValue"].ColumnName = "قيمة البداية";
                    dt.Columns["EndValue"].ColumnName = "نهاية الشفت";
                    dt.Columns["ReciValue"].ColumnName = "القيمة المسلمة";
                    dt.Columns["Bst_StayinBoxValue"].ColumnName = "المتبقى فى الدرج";
                    dt.Columns["Bst_Inability"].ColumnName = "العجز";
                    dt.Columns["Bst_StartDate"].ColumnName = "بداية الشفت";
                    dt.Columns["Bst_EndDate"].ColumnName = "وقت نهاية الشفت ";
                    dt.Columns["SalesShift"].ColumnName = "مبيعات الشيفت";
                    dt.Columns["ExpensesShift"].ColumnName = "مصروفات الشيفت";
                    dt.Columns["StateShift"].ColumnName = "حالة الدرج";
                    dt.Columns["BankPay"].ColumnName = "الإيداع البنكي";
                    dt.Columns["Bst_ActualOpenValue"].ColumnName = "القيمة الفعلية لفتح الدرج";
                    dt.Columns["Bst_ActualCloseValue"].ColumnName = "القيمة الفعلية لغلق الدرج";
                    dt.Columns["VisaPay"].ColumnName = "مبيعات الفيزا";
                    dt.Columns["Bst_MarkActualOPEN"].ColumnName = "ملاحظات بداية الشيفت";
                    dt.Columns["ShiftEndNotes"].ColumnName = "ملاحظات نهاية الشيفت";

                    return dt;
                }

            }
        }

    }

}
