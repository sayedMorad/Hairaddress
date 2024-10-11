using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HairDresser.Classes
{
    
    class Offers
    {
        SqlConnection LocalCon;
        public decimal ValueOffer { get; set; }
        
        public int CountService { get; set; }
        public int PeriodOffer { get; set; }
        public int OfferID { get; set; }
        public int CatgyID { get; set; } // To Add in tblOfferDetails
        public int ServcID { get; set; }
        public bool Actavition { get; set; }
        public Offers()
        {
            LocalCon = new SqlConnection (Connection.connection_string);
        }
        public void GetRecordOffer()
        {
            string str = "select * from tblOffersProperties ";
            using(SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                try
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            CountService = Convert.ToInt32(dr["Of_CountService"]);
                            ValueOffer = Convert.ToDecimal(dr["Of_ValueOffer"]);
                            PeriodOffer = Convert.ToInt32(dr["Of_PeriodOffer"]);
                            OfferID = Convert.ToInt32(dr["Of_ID"]);
                            Actavition = Convert.ToBoolean(dr["Of_IsActive"]);
                        }
                        dr.Close();
                    }
                }
                catch (Exception ex)
                {
                    LocalCon.Close();
                    MessageBox.Show(ex.Message);
                }
            }              
        }
        public DataTable GetGategoryOffer()
        {
            string sql = "Select distinct DOf_CategoryId,Cg_CategoriesName,Cg_Description From tblOfferDetails left join Categories on Cg_ID=DOf_CategoryId";
            using (SqlCommand cmd = new SqlCommand(sql, LocalCon))
            {
                DataTable dt = new DataTable();
                using (SqlDataAdapter SDA = new SqlDataAdapter(cmd))
                {
                    SDA.Fill(dt);
                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }
                    dt.Columns["DOf_CategoryId"].ColumnMapping = MappingType.Element;
                    dt.Columns["Cg_CategoriesName"].ColumnMapping = MappingType.Element;
                    dt.Columns["Cg_Description"].ColumnMapping = MappingType.Element;
                    dt.Columns["DOf_CategoryId"].ColumnName = "Code";
                    dt.Columns["Cg_CategoriesName"].ColumnName = "اسم الفئة";
                    dt.Columns["Cg_Description"].ColumnName = "الوصف";
                    return dt;
                }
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
        public DataTable GetItemsCategoryToOffer(int CategoryID)
        {
            string sql = "Select P_Id,P_NameProduct,P_barcode,P_Price,Cg_Description,Cg_CategoriesName from tblOfferDetails "+
             "  left join Products on P_ID = DOf_ServicesID   left join Categories on Cg_ID = P_CategoryID  where P_CategoryID = @Cagty";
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
        
        public DataTable GetAllItemsToOffer()
        {
            string sql = "Select P_Id,P_NameProduct,P_barcode,P_Price,Cg_Description,Cg_CategoriesName,P_CategoryID ,P_StockOnHand,Of_ID from tblOfferDetails    " +
                " left join Products on P_ID = DOf_ServicesID left join Categories on Cg_ID = P_CategoryID       " +
                " left join tblOffersProperties on Of_ID=Dof_Id  order by Cg_Description";  //where  Of_IsActive=1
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
                dt.Columns["Cg_Description"].ColumnMapping = MappingType.Element;
                dt.Columns["P_CategoryID"].ColumnMapping = MappingType.Element;
                dt.Columns["P_StockOnHand"].ColumnMapping = MappingType.Element;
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
        #region Add & update

        public Boolean AddService()
        {
            string str = "if Not Exists(Select * from tblOfferDetails where DOF_SErvicesID = @ser ) Begin Insert into tblOfferDetails (DOF_Id,DOF_CategoryId,DOF_SErvicesID)" +
                " Values(@id,@cat,@ser) End";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                bool CHECK = false;
                try
                {
                    cmd.Parameters.AddWithValue("@id", OfferID);
                    cmd.Parameters.AddWithValue("@cat", CatgyID);
                    cmd.Parameters.AddWithValue("@ser", ServcID);
                    cmd.ExecuteNonQuery();
                    CHECK = true;
                    return CHECK;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return CHECK;
                }
            }
               

        }
        public Boolean UpdateProperties()
        {
            string str = "Update tblOffersProperties set [Of_CountService] =  @Count  ,[Of_ValueOffer] =@value " +
                ",[Of_PeriodOffer] = @period where  [Of_ID]=@id ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                bool Check = false;
                try
                {
                    cmd.Parameters.AddWithValue("@Value", ValueOffer);
                    cmd.Parameters.AddWithValue("@Count", CountService);
                    cmd.Parameters.AddWithValue("@period", PeriodOffer);
                    cmd.Parameters.AddWithValue("@id", OfferID);
                    cmd.ExecuteNonQuery();
                    Check = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                return Check;
            }
                
        }
        public void ActivateOffer(bool Activate)
        {
            string str = "UPDATE [dbo].[tblOffersProperties]   SET [Of_IsActive]= @Active where [Of_ID]=@id ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                try
                {
                    cmd.Parameters.AddWithValue("@Active", Activate);
                    cmd.Parameters.AddWithValue("@id", OfferID);
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }

        }
        public bool Delete()
        {
            bool Check=false;
            string str = "Delete from tblOfferDetails where DOf_CategoryId=@cat and DOf_ServicesID=@ser and DOf_ID=@offer";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {

                cmd.Parameters.AddWithValue("@cat", CatgyID);
                cmd.Parameters.AddWithValue("@ser", ServcID);
                cmd.Parameters.AddWithValue("@offer", OfferID);
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                try
                {
                    cmd.ExecuteNonQuery();
                    Check = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                return Check;
            }
        }
        #endregion
    }

}
