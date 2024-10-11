using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;


namespace HairDresser.Classes
{
    class Category
    {
        SqlConnection LocalCon; 
        public Category()
        {
            LocalCon = new SqlConnection (Connection.connection_string);
        }
        public int ID { get; set; }

        public DataTable GetItemsCategory(int CategoryID)
        {
            string sql = "";
            if (CategoryID == 20)
            {
                 sql = "Select P_Id,P_NameProduct,P_barcode,P_Price,Cg_Description,Cg_CategoriesName from Products " +
                " left join Categories on Cg_ID=P_CategoryID where P_CategoryID=@Cagty and P_StockOnHand>0 and Forsales = 1";
            }
            else
            {
                 sql = "Select P_Id,P_NameProduct,P_barcode,P_Price,Cg_Description,Cg_CategoriesName from Products " +
                " left join Categories on Cg_ID=P_CategoryID where P_CategoryID=@Cagty";
            }

            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                com.Parameters.AddWithValue("@Cagty", CategoryID);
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
                dt.Columns["Cg_Description"].ColumnMapping = MappingType.Element;
                dt.Columns["Cg_CategoriesName"].ColumnMapping = MappingType.Element;
                dt.Columns["P_Id"].ColumnName = "Code Product";
                dt.Columns["P_NameProduct"].ColumnName = "اسم الخدمة";
                dt.Columns["P_barcode"].ColumnName = "باركود";
                dt.Columns["P_Price"].ColumnName = "السعر";
                dt.Columns["Cg_Description"].ColumnName = "الفئة";
                dt.Columns["Cg_CategoriesName"].ColumnName = "Cateogry";

                return dt;
            }
              
        }
        public DataTable GetItemsCategory()
        {
            string sql = "Select P_Id,P_NameProduct,P_barcode,P_Price from Products where P_CategoryID>19 or P_CategoryID=0";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {
                //com.Parameters.AddWithValue("@Cagty", CategoryID);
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

                dt.Columns["P_Id"].ColumnName = "Code Product";
                dt.Columns["P_NameProduct"].ColumnName = "اسم الخدمة";
                dt.Columns["P_barcode"].ColumnName = "باركود";
                dt.Columns["P_Price"].ColumnName = "السعر";

                return dt;
            }
                
        }
        public DataTable GetAllGategory()
        {
            string sql = "Select Cg_ID,Cg_CategoriesName,Cg_Description From Categories";
            using (SqlCommand cmd = new SqlCommand(sql, LocalCon))
            {
                DataTable dt = new DataTable();
                SqlDataAdapter SDA = new SqlDataAdapter(cmd);
                SDA.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["Cg_Id"].ColumnMapping = MappingType.Element;
                dt.Columns["Cg_CategoriesName"].ColumnMapping = MappingType.Element;
                dt.Columns["Cg_Description"].ColumnMapping = MappingType.Element;

                dt.Columns["Cg_Id"].ColumnName = "Code";
                dt.Columns["Cg_CategoriesName"].ColumnName = "اسم الفئة";
                dt.Columns["Cg_Description"].ColumnName = "الوصف";
                return dt;
            }
        }
        public Boolean Delete()
        {
            string str = "Delete From Categories where Cg_ID=@ID";
            using (SqlCommand com = new SqlCommand(str, LocalCon)) 
            {
                com.Parameters.AddWithValue("@ID", ID);
                Boolean result = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                    {
                        LocalCon.Open();
                    }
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
    }
}
