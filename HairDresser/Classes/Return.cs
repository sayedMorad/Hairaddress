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
    class Return
    {
        SqlConnection LocalCon ;
        public Return()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }
       
        public DataTable GetData(int IdDetailsOrder)
        {
            string str = " select OrderDetails.*,P_NameProduct,Cg_Description,Custmer_ID,Name from OrderDetails left join Products on P_Id=Id_Product " +
                " left join Categories on Cg_ID=P_CategoryID left join [Order] on [Order].Id_Order=OrderDetails.ID_ORDER  " +
                " left join [Custmer] on Custmer.Id=Custmer_ID where OrderDetails.Id=@id and Isnull(OrderDetails.IsReturn,0) != 1";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {

                cmd.Parameters.AddWithValue("@id", IdDetailsOrder);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
                    
            }
        }
        #region query report
        public DataTable GetQauryReturns(DateTime Dt_From, DateTime Dt_To, int UserID, int SheftNo)
        {
            using (SqlCommand cmd = new SqlCommand("[spGetQauryReturns]", LocalCon))
            {
                // GetServrseForDateToTaskWorker
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);

                Param_From.Value = new DateTime(Dt_From.Year, Dt_From.Month, Dt_From.Day, 00, 00, 00);
                Param_To.Value = new DateTime(Dt_To.Year, Dt_To.Month, Dt_To.Day, 23, 59, 59);

                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);
                if (UserID > 0) cmd.Parameters.AddWithValue("@userID", UserID);
                if (SheftNo > 0) cmd.Parameters.AddWithValue("@UserShift", SheftNo);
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

        #endregion query report

    }
}
