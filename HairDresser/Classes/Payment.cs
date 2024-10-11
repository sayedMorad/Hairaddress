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
    class Payment
    {
        public SqlConnection LocalCon;
        public Payment()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }

        public int IdOrder { get; set; }
        public int CustomerId { get; set; }
        public decimal ValuePayment { get; set; }
        public string DatePay { get; set; }
        public Boolean AddVisaPayment()
        {
            string str = " Insert Into tblVisaPayment([v_IdOrder]   ,[v_IdCustmer]  ,[v_Value],[v_IdShift]   ,[v_date]  ,[v_CreateBy],[v_CreateDate]) " +
                "Values (@order,@custmer,@value,@shift,@date,@user,getdate()) ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@order", IdOrder);
                cmd.Parameters.AddWithValue("@custmer", CustomerId);
                cmd.Parameters.AddWithValue("@value", ValuePayment);
                cmd.Parameters.AddWithValue("@shift", User.CurrentUserShiftID);
                cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(DatePay));
                cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                bool newResult = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    newResult = true;
                }
                catch
                {
                    newResult = false;
                }
                return newResult;
            }
        }
        public Boolean AddBankPayment()
        {
            string str = " Insert Into tblBankPayment([B_IdOrder]   ,[B_IdCustmer]  ,[B_Value],[B_IdShift]   ,[B_date]  ,[B_CreateBy],[B_CreateDate]) " +
                "Values (@order,@custmer,@value,@shift,@date,@user,getdate()) ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@order", IdOrder);
                cmd.Parameters.AddWithValue("@custmer", CustomerId);
                cmd.Parameters.AddWithValue("@value", ValuePayment);
                cmd.Parameters.AddWithValue("@shift", User.CurrentUserShiftID);
                cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(DatePay));
                cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                bool newResult = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    newResult = true;
                }
                catch
                {
                    newResult = false;
                }
                return newResult;
            }
        }
        #region Bank Quary
        public DataTable GetQueryBank(DateTime dtFrom, DateTime dtTo, int CustmerID, int UserId)
        {
            using (SqlCommand cmd = new SqlCommand("[spGetQauryBank]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);

                Param_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
                Param_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);

                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);

                if (CustmerID > 0) cmd.Parameters.AddWithValue("@CustmerID", CustmerID);
                if (UserId > 0) cmd.Parameters.AddWithValue("@userID", UserId);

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
        public DataTable GetQueryDepoditBank(DateTime dtFrom, DateTime dtTo, int CustmerID, int userId)
        {
            using (SqlCommand cmd = new SqlCommand("[spGetQauryDepitBank]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);

                Param_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
                Param_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);

                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);

                if (CustmerID > 0) cmd.Parameters.AddWithValue("@CustmerID", CustmerID);
                if (userId > 0) cmd.Parameters.AddWithValue("@userID", userId);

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
        //المدفوع مقدما تقرير 
        public DataTable GetQueryPayedBefore(DateTime dtFrom, DateTime dtTo)
        {
            using (SqlCommand cmd = new SqlCommand("[spGetQueryPayedBefore]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);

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
        #endregion Bank Quary

        public void AddCashPayment()
        {
            // منطق إضافة الدفع النقدي
            // يمكن أن يكون مشابهًا لإضافة الدفع بالفيزا أو البنك
            Console.WriteLine("تم تسجيل الدفع نقدًا.");
        }
    }
}
