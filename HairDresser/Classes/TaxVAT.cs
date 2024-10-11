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
    class TaxVAT
    {
        public SqlConnection LocalCon;
        
        public TaxVAT()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }

        public int IdOrder { get;  set; }
        public decimal Amount { get;  set; }
        public decimal taxVAT { get;  set; }

        public void Add()
        {
            string str = "insert into tblVATax (v_Id,v_IdOrder,v_OrderAmount,V_VAT,v_ShiftID,v_CreateBy,V_CreateDate) " +
                "values((Select isnull(max(v_ID),0)+1 from tblVATax),@order,@amount,@vat,@shift,@user,getdate()) ";

            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();

                try
                {

                    cmd.Parameters.AddWithValue("@order", IdOrder);
                    cmd.Parameters.AddWithValue("@amount", Amount);
                    cmd.Parameters.AddWithValue("@vat", taxVAT);
                    cmd.Parameters.AddWithValue("@shift", User.CurrentUserShiftID);
                    cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }

        }
        public decimal GetVAT()
        {
            string str = "SELECT VATpercent from tblSMSData ";
            decimal vat=0;
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();

                try
                {
                    decimal.TryParse(cmd.ExecuteScalar().ToString(), out vat);

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                return vat;
            }
                
        }
        public DataTable Getquary(DateTime Dt_From, DateTime Dt_To,int user)
        {
            using (SqlCommand cmd = new SqlCommand("[GetquaryVAT]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);

                Param_From.Value = new DateTime(Dt_From.Year, Dt_From.Month, Dt_From.Day, 00, 00, 00);
                Param_To.Value = new DateTime(Dt_To.Year, Dt_To.Month, Dt_To.Day, 23, 59, 59);

                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);
                if (user > 0) cmd.Parameters.AddWithValue("@user", user);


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
    }
}
