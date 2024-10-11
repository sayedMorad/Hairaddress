using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Data.SqlClient;
using System.Data;
using HairDresser.Classes;
using System.Windows.Forms;

namespace HairDresser.Classes
{
    class Reports
    {
        public SqlConnection LocalCon;

        public Reports()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }

        public DataTable GetCotation(int ProjectID)
        {
            DataTable Dt = new DataTable();
            string sql = "SELECT IPr_ProjectID as 'IDProject',Pr_Name as 'NamePro',Pr_totalValue as CostPro,C_Name as 'NameCustmer',"
                + "Mi_Descraption as 'NameMainDetails',SM_Descraption as 'NameSubDetails',IPr_Quantity as 'quaityDetails',IPr_PricePerUnit"
                + " as 'PriceDetails',UM_NUnit as UnitDetails,IPr_Cost as 'AmountDetails',IPr_Marks as 'MarkDetails' From tblItemProjects "
                + " Left join tblProjects On Pr_Id=IPr_ProjectId   left join tblMainItems  on Mi_Id=IPr_MainItemId    Left join  tblSubMainItems"
                + " on SM_Id= IPr_SubMain  left join tblUnitMasure on UM_id=IPr_Unit  left join tblCustmer  on  C_Id=Pr_IdCustmer  where IPr_ProjectId=@Id "
                + "  order by IPr_MainItemId ASC";
            using (SqlCommand command = new SqlCommand(sql, LocalCon))
            {
                using (SqlDataAdapter adp = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@Id", ProjectID);
                    adp.Fill(Dt);
                }
                foreach (DataColumn c in Dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }

                Dt.Columns["NamePro"].ColumnMapping = MappingType.Element;
                Dt.Columns["IDProject"].ColumnMapping = MappingType.Element;
                Dt.Columns["CostPro"].ColumnMapping = MappingType.Element;
                Dt.Columns["NameCustmer"].ColumnMapping = MappingType.Element;
                Dt.Columns["quaityDetails"].ColumnMapping = MappingType.Element;
                Dt.Columns["PriceDetails"].ColumnMapping = MappingType.Element;
                Dt.Columns["AmountDetails"].ColumnMapping = MappingType.Element;
                Dt.Columns["MarkDetails"].ColumnMapping = MappingType.Element;
                Dt.Columns["NameMainDetails"].ColumnMapping = MappingType.Element;
                Dt.Columns["NameSubDetails"].ColumnMapping = MappingType.Element;
                Dt.Columns["UnitDetails"].ColumnMapping = MappingType.Element;

                return Dt;
            }
        }

        public DataTable GetHaeder()
        {
            string sql = "select Pic_Name,Pic_imag from tblImages where Pic_Name ='Header'";
            using (SqlCommand sqlcom = new SqlCommand(sql, LocalCon))
            {
                using (SqlDataAdapter adp = new SqlDataAdapter(sqlcom))
                {
                    DataTable dt = new DataTable();
                    adp.Fill(dt);

                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }

                    dt.Columns["Pic_Name"].ColumnMapping = MappingType.Element;
                    dt.Columns["Pic_imag"].ColumnMapping = MappingType.Element;

                    dt.Columns["Pic_Name"].ColumnName = "NamePicH";
                    dt.Columns["Pic_imag"].ColumnName = "HeaderPic";

                    return dt;
                }
            }
        }

        public DataTable GetFooter()
        {
            string sql = "select Pic_Name,Pic_imag from tblImages where Pic_Name ='Footer'";
            using (SqlCommand sqlcom = new SqlCommand(sql, LocalCon))
            {
                using (SqlDataAdapter adp = new SqlDataAdapter(sqlcom))
                {
                    DataTable dt = new DataTable();
                    adp.Fill(dt);

                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }

                    dt.Columns["Pic_Name"].ColumnMapping = MappingType.Element;
                    dt.Columns["Pic_imag"].ColumnMapping = MappingType.Element;

                    dt.Columns["Pic_Name"].ColumnName = "NamePicF";
                    dt.Columns["Pic_imag"].ColumnName = "FooterPic";

                    return dt;
                }
            }
        }

        public DataTable GetQuerySales(DateTime dtFrom, DateTime dtTo, int CustmerId, int ProductId, int userId)
        {
            using (SqlCommand cmd = new SqlCommand("[spSalesReport]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@StarDate", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@EndDate", SqlDbType.DateTime);

                Param_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
                Param_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);
                if (CustmerId > 0) cmd.Parameters.AddWithValue("@custmerId", CustmerId);
                if (ProductId > 0) cmd.Parameters.AddWithValue("@ProductId", ProductId);
                if (userId > 0) cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);

                DataTable dt = new DataTable();
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    using (SqlDataAdapter adp = new SqlDataAdapter(cmd))
                    {
                        adp.Fill(dt);
                    }
                    return dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return null;
                }
            }
        }

        public DataTable GetQueryProductsSales(DateTime dtFrom, DateTime dtTo, int CustmerId, int ProductId)
        {
            using (SqlCommand cmd = new SqlCommand("[spProductsSales]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@StarDate", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@EndDate", SqlDbType.DateTime);

                Param_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
                Param_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);
                if (CustmerId > 0) cmd.Parameters.AddWithValue("@custmerId", CustmerId);
                if (ProductId > 0) cmd.Parameters.AddWithValue("@ProductId", ProductId);
                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);

                DataTable dt = new DataTable();
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    using (SqlDataAdapter adp = new SqlDataAdapter(cmd))
                    {
                        adp.Fill(dt);
                    }
                    return dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return null;
                }
            }
        }
    }
}
