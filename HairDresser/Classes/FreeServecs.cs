using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HairDresser.Classes
{
    class FreeServecs
    {
        SqlConnection LocalCon = new SqlConnection();
        public FreeServecs()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }
        public Int32 GetFreeServes (int CustmerID)
        {
            string str = " Select Count(Fs_Id) From tblFreeServec where Fs_idCustmer = @ID and Fs_state=1";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon)) 
            {
                cmd.Parameters.AddWithValue("@ID", CustmerID);
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                int counter = Convert.ToInt32(cmd.ExecuteScalar());
                //SqlDataAdapter sqlData = new SqlDataAdapter(cmd);
                //DataTable dt = new DataTable();
                //sqlData.Fill(dt);
                return counter;
            }    
        }
        public Int32 GetCounterAllFreeServes(int CustmerID)
        {
            string str = " Select Count(Fs_Id) From tblFreeServec where Fs_idCustmer = @ID ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@ID", CustmerID);
                int counter = Convert.ToInt32(cmd.ExecuteScalar());
                //SqlDataAdapter sqlData = new SqlDataAdapter(cmd);
                //DataTable dt = new DataTable();
                //sqlData.Fill(dt);
                return counter;
            }
                
        }
        public DataTable GetAllFreeServes(int CustmerID,int State)
        {

            using (SqlCommand cmd = new SqlCommand("[GetAllFreeServes]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustmerID", CustmerID);
                if (State > 0) cmd.Parameters.AddWithValue("@State", State);
                SqlDataAdapter sqlData = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sqlData.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["Fs_Id"].ColumnMapping = MappingType.Element;
                dt.Columns["Fs_DateStartFree"].ColumnMapping = MappingType.Element;
                dt.Columns["SF_State"].ColumnMapping = MappingType.Element;
                dt.Columns["Fs_WhenGetFree"].ColumnMapping = MappingType.Element;
                dt.Columns["Fs_Id"].ColumnName = "الرقم";
                dt.Columns["Fs_DateStartFree"].ColumnName = "تاريخ استحقاق الخدمة";
                dt.Columns["SF_State"].ColumnName = "الحالة";
                dt.Columns["Fs_WhenGetFree"].ColumnName = "وقت تحصيلها";
                return dt;
            }          
        }
    }
}
