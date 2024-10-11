   using Microsoft.VisualBasic;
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
    public class Products
    {
        SqlConnection LocalCon;
        public Products()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }
        public int IDPro { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public int TypeItem { get; set; }
        public void AddTableStock()
        {
            using (SqlConnection con = Connection.ConnectWithoutOpen())
            {
                con.Open();
                string StatmentSql = "INSERT INTO [dbo].[tblStockProduct]  ([IDProduct]  ,[IncomingPro]  ,[OutgoingPro]  )"
                     + " VALUES(@IDProduct   ,@Incoming  ,0)";
                SqlCommand cmd = new SqlCommand(StatmentSql, con);
                cmd.Parameters.AddWithValue("@IDProduct", IDPro);
                cmd.Parameters.AddWithValue("@Incoming", Qty);
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        public DataTable GetAll()
        {
            string sql = "Select P_Id, P_NameProduct,P_Barcode, P_Price, Cg_Description, Cg_CategoriesName,P_StockOnHand  FROM Products as P LEFT JOIN "
                + "Categories C ON P.P_CategoryID = C.Cg_ID order by P_NameProduct";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                SqlDataAdapter sda = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                sda.Fill(dt);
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
                dt.Columns["Cg_Description"].ColumnName = "الفئة";
                dt.Columns["P_StockOnHand"].ColumnName = "رصيد";

                return dt;
            }
        }
        public DataTable GetAllProducts()
        {
            string sql = "Select P_Id, P_NameProduct,P_Barcode, P_Price, Cg_Description,Cg_CategoriesName" +
                ",P_StockOnHand,P_CategoryID  FROM Products as P LEFT JOIN Categories C ON P.P_CategoryID = C.Cg_ID";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                SqlDataAdapter sda = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                sda.Fill(dt);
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
                dt.Columns["P_CategoryID"].ColumnMapping = MappingType.Element;
                dt.Columns["P_Id"].ColumnName = "Code Product";
                dt.Columns["P_NameProduct"].ColumnName = "اسم الخدمة";
                dt.Columns["P_barcode"].ColumnName = "باركود";
                dt.Columns["P_Price"].ColumnName = "السعر";
                dt.Columns["Cg_Description"].ColumnName = "الفئة";
                dt.Columns["P_StockOnHand"].ColumnName = "رصيد";
                dt.Columns["P_CategoryID"].ColumnName = "Category";

                return dt;
            }
        }
        public DataTable GetAllProducts(decimal Price)
        {
            string sql = "Select P_Id, P_NameProduct,P_Barcode, P_Price, Cg_Description, Cg_CategoriesName,P_StockOnHand,P_CategoryID FROM Products as P LEFT JOIN "
                + "Categories C ON P.P_CategoryID = C.Cg_ID Where P_Price <= @Price";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@Price", Price);
                SqlDataAdapter sda = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                sda.Fill(dt);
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
                dt.Columns["P_CategoryID"].ColumnMapping = MappingType.Element;
                dt.Columns["P_Id"].ColumnName = "Code Product";
                dt.Columns["P_NameProduct"].ColumnName = "اسم الخدمة";
                dt.Columns["P_barcode"].ColumnName = "باركود";
                dt.Columns["P_Price"].ColumnName = "السعر";
                dt.Columns["Cg_Description"].ColumnName = "الفئة";
                dt.Columns["P_StockOnHand"].ColumnName = "رصيد";
                dt.Columns["P_CategoryID"].ColumnName = "Category";

                return dt;
            }
        }
        public DataTable GetProductsOnly()
        {
            string sql = "Select P_Id, P_NameProduct,P_Barcode, P_Price, Cg_Description, Cg_CategoriesName,P_StockOnHand FROM Products as P LEFT JOIN "
                + "Categories C ON P.P_CategoryID = C.Cg_ID Where P.P_CategoryID=20";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                SqlDataAdapter sda = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                sda.Fill(dt);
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

                return dt;
            }
        }
        public DataTable GetRecorder(int ProductID)
        {
            string sql = "Select P_Id,P_NameProduct,P_barcode,P_Price,P_StockOnHand from Products where P_CategoryID=@Cagty";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@Cagty", ProductID);
                SqlDataAdapter sda = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }

                dt.Columns["P_Id"].ColumnMapping = MappingType.Element;
                dt.Columns["P_NameProduct"].ColumnMapping = MappingType.Element;
                dt.Columns["P_barcode"].ColumnMapping = MappingType.Element;
                dt.Columns["P_Price"].ColumnMapping = MappingType.Element;
                dt.Columns["P_StockOnHand"].ColumnMapping = MappingType.Element;
                dt.Columns["P_Id"].ColumnName = "Code Product";
                dt.Columns["P_NameProduct"].ColumnName = "اسم الخدمة";
                dt.Columns["P_barcode"].ColumnName = "باركود";
                dt.Columns["P_Price"].ColumnName = "السعر";
                dt.Columns["P_StockOnHand"].ColumnName = "رصيد";

                return dt;
            }
        }
        public void AddStockIn()
        { 
            try
            {
                SQLConn.sqL = "INSERT INTO StockIn(ProductNo, Quantity, DateIn,Cg_CreateBy,Cg_CreateDate,St_PriceIn,Sn_TypePur) Values(@ProID, @Stock, "
                    + "@Date,@user,GETDATE(),@Price,@typeItem)";
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, LocalCon);
                SQLConn.cmd.Parameters.AddWithValue("@ProID", IDPro);
                SQLConn.cmd.Parameters.AddWithValue("@Stock", Qty);
                SQLConn.cmd.Parameters.AddWithValue("@Date", DateTime.Now);
                SQLConn.cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                SQLConn.cmd.Parameters.AddWithValue("@Price", Price);
                SQLConn.cmd.Parameters.AddWithValue("@typeItem", TypeItem);
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                SQLConn.cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Interaction.MsgBox(ex.ToString());
            }
            finally
            {
                SQLConn.cmd.Dispose();
                SQLConn.conn.Close();
            }
        }
        public Boolean Delete()
        {
            string sql = " Delete from Products where P_Id=@ID ";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@ID", IDPro);
                bool result = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    com.ExecuteNonQuery();
                    result = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                return result;
            }
        }
        public Int32 GetMaxID()
        {
            string sql = "Select Isnull(max(P_ID),1) from Products";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                int maxId;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    maxId = Convert.ToInt32(com.ExecuteScalar());
                }
                catch
                {
                    maxId = 0;
                }
                return maxId;
            }
        }
        public void UpdatePartnerShip(decimal PartnerShipValue)
        {
            string str = "Update [dbo].[Products] Set [P_Price] = @newPrice where [P_Id]=135 and P_NameProduct like N'رسوم اشتراك'";
            using (SqlCommand command = new SqlCommand(str, LocalCon))
            {
                command.Parameters.AddWithValue("@newPrice", PartnerShipValue);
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
        public DataTable GetAllStock()
        {
            string str = "Select IDProduct N'الكود',P_NameProduct N'اسم المنتج',[P_StockOnHand] N'كمية التوزيع', OpertMat_Stock N'كمية التشغيل'" +
                ",IncomingPro N'اجمالي الوارد',OutgoingPro N'أجمالي الصادر' , BalancePro N'الرصيد' from tblStockProduct " +
                " left join Products on P_Id=IDProduct  left join tblOperatingMaterials on OperMat_IdProduct=IDProduct";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }
        public Int32 GetQtyProductMatOpr(int ProductID)
        {
            string str = "Select OpertMat_Stock from [tblOperatingMaterials] where OperMat_IdProduct=@id";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@id", ProductID);
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                int Stock = 0;
                try
                {
                    Stock = (Int32)cmd.ExecuteScalar();
                }
                catch
                {

                }
                return Stock;
            }
        }
        public Boolean TrancfarQty(int ProID, int qty)
        {
            bool _exe = false;
            if (LocalCon.State == ConnectionState.Closed)
                LocalCon.Open();
            string str = "if Exists (select OperMat_IdProduct from tblOperatingMaterials where OperMat_IdProduct = " + ProID + " ) Begin " +
                "UPDATE [dbo].[tblOperatingMaterials] SET [OpertMat_Stock] =[OpertMat_Stock] +" + qty + " where [OperMat_IdProduct]=" + ProID + " End  Else " +
                " Begin Insert into tblOperatingMaterials ([OpertMat_CreateBy],[OpertMat_CreateDate] ,[OpertMat_Stock],[OperMat_IdProduct]) Values (" + User.CurrentUserID + ",Getdate()," + qty + " , " + ProID + ") End";

            SqlTransaction transaction = LocalCon.BeginTransaction();
            try
            {
                new SqlCommand(" UPDATE [dbo].[Products] SET [P_StockOnHand] =[P_StockOnHand] -" + qty + " where [P_Id]=" + ProID + "", LocalCon, transaction)
                    .ExecuteNonQuery();
                new SqlCommand(str, LocalCon, transaction)
                    .ExecuteNonQuery();
                transaction.Commit();
                _exe = true;
            }
            catch (Exception sqlError)
            {
                transaction.Rollback();
                MessageBox.Show(sqlError.Message);
            }
            return _exe;
        }
        public Boolean TrancfarQtyToSales(int ProID, int qty)
        {
            bool _exe = false;
            if (LocalCon.State == ConnectionState.Closed)
                LocalCon.Open();
            SqlTransaction _transaction = LocalCon.BeginTransaction();
            try
            {
                new SqlCommand("UPDATE [dbo].[tblOperatingMaterials] SET [OpertMat_Stock] =[OpertMat_Stock] -" + qty + " where [OperMat_IdProduct]=" + ProID + "", LocalCon, _transaction)
                    .ExecuteNonQuery();
                new SqlCommand(" UPDATE [dbo].[Products] SET [P_StockOnHand] =[P_StockOnHand] +" + qty + " where [P_Id]=" + ProID + "", LocalCon, _transaction)
                    .ExecuteNonQuery();
                _transaction.Commit();
                _exe = true;
            }
            catch (Exception sqlError)
            {
                _transaction.Rollback();
                MessageBox.Show(sqlError.Message);
            }
            return _exe;
        }
    }
}
