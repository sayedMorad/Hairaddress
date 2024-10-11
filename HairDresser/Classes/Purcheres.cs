using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace HairDresser.Classes
{
    class Purcheres
    {
        SqlConnection LocalCon;
        public Purcheres()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }
        public int IdProduct { get; set; }
        public DataTable GetAll()
        {
            try
            {
                string str = @"Select Tbl_Purchares.ID,invoiceNo,DatePur,P_NameProduct,Qte,Total as AmountPurItem
                    ,Sup_Name,tax,totalAmount from Tbl_Purchares 
                    left join TblSuppluier on Sup_id=VonderID 
                    Left join Tbl_PurDetails on Id_Pur =ID  Left join Products on P_Id=id_Product
                    order by DatePur DESC";
                using (SqlCommand cmd = new SqlCommand(str, LocalCon))
                {
                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);
                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }

                    dt.Columns["ID"].ColumnMapping = MappingType.Element;
                    dt.Columns["invoiceNo"].ColumnMapping = MappingType.Element;
                    dt.Columns["DatePur"].ColumnMapping = MappingType.Element;
                    dt.Columns["Sup_Name"].ColumnMapping = MappingType.Element;
                    dt.Columns["tax"].ColumnMapping = MappingType.Element;
                    dt.Columns["totalAmount"].ColumnMapping = MappingType.Element;
                    dt.Columns["P_NameProduct"].ColumnMapping = MappingType.Element;
                    dt.Columns["Qte"].ColumnMapping = MappingType.Element;
                    dt.Columns["AmountPurItem"].ColumnMapping = MappingType.Element;
                    dt.Columns["ID"].ColumnName = "الكود";
                    dt.Columns["Qte"].ColumnName = "الكمية";
                    dt.Columns["invoiceNo"].ColumnName = "رقم الفاتورة";
                    dt.Columns["DatePur"].ColumnName = "تاريخ الشراء";
                    dt.Columns["Sup_Name"].ColumnName = "اسم المورد";
                    dt.Columns["tax"].ColumnName = "الضريبة";
                    dt.Columns["totalAmount"].ColumnName = "اجمالى الفاتورة";
                    dt.Columns["P_NameProduct"].ColumnName = "الغرض المشتري";
                    dt.Columns["AmountPurItem"].ColumnName = "قيمة الغرض";
                    return dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }
        //لجلب بيانات المنتجات بالباركود
        public DataTable get_Product(string barCode)
        {
            string sql = " select * from Products where P_barcode=@BarCode and P_CategoryID=20";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                DataTable dt = new DataTable();
                com.Parameters.AddWithValue("@BarCode", barCode);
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
                dt.Columns["P_Id"].ColumnName = "Code Product";
                dt.Columns["P_NameProduct"].ColumnName = "اسم الخدمة";
                dt.Columns["P_barcode"].ColumnName = "باركود";
                dt.Columns["P_Price"].ColumnName = "السعر";
                dt.Columns["P_CategoryID"].ColumnName = "الفئة";
                //sda.Dispose();
                return dt;
            }
        }
        public int AddPurchas(string invNo, int CreatBy, int VonId, DateTime day, string tax, string totalAmount)
        {
            string sql = "Insert into Tbl_Purchares (invoiceNo , VonderID, DatePur , Tax , totalAmount, CreatBy) Values(@invoiceNo, @VonderId,"
                        + "@datePur, @tax, @TotalAmount, @CrBY); select scope_identity()";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@invoiceNo", invNo);
                com.Parameters.AddWithValue("@VonderId", VonId);
                com.Parameters.AddWithValue("@datePur", day);
                com.Parameters.AddWithValue("@tax", tax);
                com.Parameters.AddWithValue("@TotalAmount", totalAmount);
                com.Parameters.AddWithValue("@CrBY", CreatBy);
                int PurId;
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                PurId = Convert.ToInt32(com.ExecuteScalar());

                return PurId;
            }
        }
        public DataTable SearchVonder(string Vonder)
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ID", SqlDbType.NVarChar, 50);
            param[0].Value = Vonder;
            DataTable datat = new DataTable();
            //datat = dal.SelectDate("SearchVonder", param);
            return datat;
        }
        public void AddPurchDetails(string Barcode, int PurchasesID, int Qut, string PriceBuy, int TypeMateral, int UnitM)
        {
            //string sql = "Insert into Tbl_PurDetails (Id_Pur, id_Product , Qte , PriceBuy) Values(@idPur , @IdProduct , @Qte , @PriceBuy)";
            using (SqlCommand com = new SqlCommand("[Add_PurDetails]", LocalCon))
            {
                com.CommandType = CommandType.StoredProcedure;

                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@idPur", SqlDbType.Int);
                param[0].Value = PurchasesID;

                //param[1] = new SqlParameter("@IdPro", SqlDbType.Int);
                //param[1].Value = PurchasesID;

                param[1] = new SqlParameter("@Qte", SqlDbType.Int);
                param[1].Value = Qut;

                param[2] = new SqlParameter("@PriceBuy", SqlDbType.VarChar, 20);
                param[2].Value = PriceBuy;
                param[3] = new SqlParameter("@typeMateral", SqlDbType.Int);
                param[3].Value = TypeMateral;
                param[4] = new SqlParameter("@unitMateral", SqlDbType.Int);
                param[4].Value = UnitM;
                param[5] = new SqlParameter("@IdPro", SqlDbType.Int);
                param[5].Value = IdProduct;

                com.Parameters.AddRange(param);
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                com.ExecuteNonQuery();
                //dal.Executedata("Add_PurDetails", param);
            }
        }
        public int IdPurchers { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public int TypeMat { get; set; }
        public int UnitMat { get; set; }
        public void AddDetails()
        {
            try
            {
                string sql = "Insert into Tbl_PurDetails(Id_Pur, id_Product, Qte, PriceBuy, D_TypeItem, D_TypeQte)" +/*typeItem this is Type Materal like Opreting Materal & Toza3a , TypeQte this is Unit materal like Kilo & Mater &Count*/
                    " Values(@idPur, @IDProduct  , @Qte  , @PriceBuy  , @typeMateral  , @unitMateral)";
                using (SqlCommand com = new SqlCommand(sql, LocalCon))
                {
                    com.Parameters.AddWithValue("@idPur", IdPurchers);
                    com.Parameters.AddWithValue("@IDProduct", IdProduct);
                    com.Parameters.AddWithValue("@Qte", Qty);
                    com.Parameters.AddWithValue("@PriceBuy", Price);
                    com.Parameters.AddWithValue("@typeMateral", TypeMat);
                    com.Parameters.AddWithValue("@unitMateral", UnitMat);

                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    com.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public Double get_LastPurchasesID()
        {

            int Val = 0;
            //Val = Convert.ToInt32(dal.SelectSingleValue("get_LastPurchasesID", null));
            return Val;

        }
        public Decimal get_CashDay(DateTime dayTo)
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@day", SqlDbType.DateTime);
            param[0].Value = dayTo;
            decimal dt;
            dt = 0;
            //Convert.ToDecimal(dal.SelectSingleValue("get_CashDay", param));
            return dt;

        }

        public DataTable Get_PurchasesProduct()
        {
            DataTable dt = new DataTable();
            //dt = dal.SelectDate("Get_PurchasesProduct", null);
            return dt;
        }
        public DataTable GetDetailsPurchases(int idPur)
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@IdPurchases", SqlDbType.Int);
            param[0].Value = idPur;
            DataTable datat = new DataTable();
            //datat = dal.SelectDate("GetDetailsPurchases", param);
            return datat;
        }
        public DataTable getUnitsMaterals()
        {
            string str = "Select * From tblUnitsMatraltblUnitsMatral";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["U_Id"].ColumnMapping = MappingType.Element;
                dt.Columns["U_UnitName"].ColumnMapping = MappingType.Element;
                dt.Columns["U_Id"].ColumnName = "الكود";
                dt.Columns["U_UnitName"].ColumnName = "الوحدة";

                return dt;
            }
        }

        public DataTable getTypePurchers()
        {
            string str = "Select * From tblTypePurchers";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["tp_Id"].ColumnMapping = MappingType.Element;
                dt.Columns["tp_TypePurchers"].ColumnMapping = MappingType.Element;
                dt.Columns["tp_Id"].ColumnName = "الكود";
                dt.Columns["tp_TypePurchers"].ColumnName = "النوع";

                return dt;
            }
        }
        public DataTable GetOperatingMaterial()
        {
            //"SELECT [OpertMat_ID],[P_NameProduct],[U_UnitName],[OpertMat_Stock],[OperMat_IdProduct]" +
            //        ",[OperMat_IdPurchers]  FROM[dbo].[tblOperatingMaterials]  left join Products on P_Id = OperMat_IdProduct "+
            //        "left join tblUnitsMatral on U_Id = OpertMat_Unit";
            string str = @"SELECT 
                P.P_Id AS CodeProduct,
                P.P_NameProduct,
                P.P_StockOnHand,   
                -- المخزون الحالي من جدول InventoryTransactions
                ISNULL(SUM(CASE 
                    WHEN IT.TranType = 'IN'  THEN IT.Qty
                    WHEN IT.TranType = 'OUT' THEN -IT.Qty
                    WHEN IT.TranType = 'OPERATING_OUT' THEN -IT.Qty
                    ELSE 0 END), 0) AS CurrentStock,

                -- آخر تاريخ شراء
                MAX(CASE WHEN IT.TranType = 'IN' --AND IT.StockType = 'توزيع' 
                    THEN IT.TranDate END) AS LastPurchaseDate,

                -- آخر صرف تشغيل
                MAX(CASE WHEN IT.TranType = 'OUT' --AND IT.StockType = 'Operating'
                    THEN IT.TranDate END) AS LastOperatingOutDate

            FROM Products P
            --LEFT JOIN tblUnitsMatral U ON U.U_Id = P.P_Unit
            LEFT JOIN InventoryTransactions IT ON IT.ProductID = P.P_Id
            where P_CategoryID =20
            GROUP BY 
                P.P_Id,
                P.P_NameProduct,
                P.P_StockOnHand;";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                /*
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                
                dt.Columns["P_StockOnHand"].ColumnMapping = MappingType.Element;
                dt.Columns["P_NameProduct"].ColumnMapping = MappingType.Element;
                dt.Columns["U_UnitName"].ColumnMapping = MappingType.Element;
                dt.Columns["OpertMat_Stock"].ColumnMapping = MappingType.Element;
                dt.Columns["LastPur"].ColumnMapping = MappingType.Element;
                dt.Columns["SumQty"].ColumnMapping = MappingType.Element;
                dt.Columns["OutgoingPro"].ColumnMapping = MappingType.Element;
                dt.Columns["LastDate"].ColumnMapping = MappingType.Element;
                //dt.Columns[""].ColumnMapping = MappingType.Element; // Who expenses this matarail
                dt.Columns["OperMat_IdProduct"].ColumnMapping = MappingType.Element;
                dt.Columns["OperMat_IdProduct"].ColumnName = "كود المنتج";
                dt.Columns["P_StockOnHand"].ColumnName = "كمية التوزيع";
                dt.Columns["P_NameProduct"].ColumnName = "اسم المنتج";
                dt.Columns["OpertMat_Stock"].ColumnName = "الكمية المتاحة للتشغيل";
                dt.Columns["U_UnitName"].ColumnName = "الوحدة";
                dt.Columns["LastPur"].ColumnName = "تاريخ اخر شراء";
                dt.Columns["SumQty"].ColumnName = "الكمية الواردة";
                dt.Columns["OutgoingPro"].ColumnName = "اجمالي المنصرف";
                dt.Columns["LastDate"].ColumnName = "تاريخ اخر صرف";
                // dt.Columns[""].ColumnName = "المنصرف له"; */
                return dt;
            }
        }
        public int WorkerID { get; set; }
        public int ProductID { get; set; }
        public string DateWithdarwOM { get; set; }
        public int Qte { get; set; }
        public int ID_OMWith { get; set; }
        public string notes { get; set; }


        public Boolean AddWithdrawOM()
        {
            string sql = @"DECLARE @StockOperating DECIMAL(18,2);
                        SELECT @StockOperating = ISNULL(Stock_Operating,0) FROM dbo.v_ProductStock 
                        WHERE P_ID = @ProductID;
                        INSERT INTO dbo.OperatingMaterialIssue (EmployeeID, IssueDate, Notes) VALUES (@EmployeeID, GETDATE(), @Notes);
                        DECLARE @IssueID INT = SCOPE_IDENTITY();
                        INSERT INTO dbo.InventoryTransactions (ProductID, Qty, TranType, StockType, SourceTable, SourceID, Notes)
                        VALUES  (@ProductID, @Qty, 'OPERATING_OUT', 'Operating', 'OperatingIssue', @IssueID, @Notes);
                        DECLARE @InvID INT = SCOPE_IDENTITY();
                        UPDATE dbo.OperatingMaterialIssue 
                        SET InvID = @InvID 
                        WHERE IssueID = @IssueID;
";
            using (SqlCommand cmd = new SqlCommand(sql, LocalCon))
            {
                cmd.Parameters.AddWithValue("@EmployeeID", WorkerID);
                cmd.Parameters.AddWithValue("@ProductID", ProductID);
                cmd.Parameters.AddWithValue("@Qty", Qte);
                cmd.Parameters.AddWithValue("@Notes", notes ?? (object)DBNull.Value);
                bool ResultAdd = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    ResultAdd = true;
                    return ResultAdd;
                }
                catch
                {
                    return ResultAdd;
                }
            }
        }
        #region QueryPurches
        public DataTable GetQauryPurches(DateTime Dt_From, DateTime Dt_To, int ProductID, int TypeItemID)
        {
            using (SqlCommand cmd = new SqlCommand("[spGetQauryPurcheres]", LocalCon))// GetServrseForDateToTaskWorker
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);

                Param_From.Value = new DateTime(Dt_From.Year, Dt_From.Month, Dt_From.Day, 00, 00, 00);
                Param_To.Value = new DateTime(Dt_To.Year, Dt_To.Month, Dt_To.Day, 23, 59, 59);

                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);
                if (ProductID > 0) cmd.Parameters.AddWithValue("@ProductID", ProductID);
                if (TypeItemID > 0) cmd.Parameters.AddWithValue("@TypeItem", TypeItemID);
                DataTable dt = new DataTable();
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                    {
                        LocalCon.Open();
                    }
                    dt.Load(cmd.ExecuteReader());
                    return dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return null;
                }
            }
        }
        #endregion QueryPurches
    }
}
