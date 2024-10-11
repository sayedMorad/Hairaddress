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
    class variousIncome
    {
        SqlConnection LocalCon;
        public variousIncome()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }

        public decimal _Value { get; set; }
        public string _Description { get; set; }
        public Boolean Add()
        {
            string str = "INSERT INTO [dbo].[tblVariousIncome]  ([vr_ID]  ,[vr_ShiftID]  ,[vr_Value],[vr_Description] " 
          +" ,[vr_CreateBy] ,[vr_createDate])  VALUES (@ID, @shift,@value,@description,@user,GetDate())";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@ID", MaxId());
                cmd.Parameters.AddWithValue("@shift", User.CurrentUserShiftID);
                cmd.Parameters.AddWithValue("@value", _Value);
                cmd.Parameters.AddWithValue("@description", _Description);
                cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                bool Re = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    Re = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                return Re;
            }
        }
        public Int32 MaxId()
        {
            string str = "Select Isnull(Max(vr_ID),0) +1  from tblVariousIncome ";
            using (SqlCommand command = new SqlCommand(str, LocalCon))
            {
                int max_VrId = 0;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    max_VrId = (Int32)command.ExecuteScalar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                return max_VrId;
            }
        }
        public DataTable GetAll()
        {
            string str = "Select * from tblVariousIncome";
            using (SqlCommand sqlcmd = new SqlCommand(str, LocalCon))
            {
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlcmd))
                {
                    DataTable dt = new DataTable();
                    dataAdapter.Fill(dt);
                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }
                    dt.Columns["vr_ID"].ColumnMapping = MappingType.Element;
                    dt.Columns["vr_ShiftID"].ColumnMapping = MappingType.Element;
                    dt.Columns["vr_Value"].ColumnMapping = MappingType.Element;
                    dt.Columns["vr_Description"].ColumnMapping = MappingType.Element;
                    dt.Columns["vr_createDate"].ColumnMapping = MappingType.Element;
                    dt.Columns["vr_ID"].ColumnName = "الكود";
                    dt.Columns["vr_ShiftID"].ColumnName = "رقم الشيفت";
                    dt.Columns["vr_Value"].ColumnName = "القيمة";
                    dt.Columns["vr_Description"].ColumnName = "البيان";
                    dt.Columns["vr_createDate"].ColumnName = "التاريخ";

                    return dt;
                }
            }
        }
        #region Quary Report
        public DataTable GetQueryIncomeOther(DateTime dtFrom, DateTime dtTo)
        {
            using (SqlCommand cmd = new SqlCommand("[spGetQueryIncomeOther]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@dtFrom", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@dtTo", SqlDbType.DateTime);

                Param_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
                Param_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);

                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);

                DataTable dt = new DataTable();
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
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
        #endregion Quary Report
    }
}
