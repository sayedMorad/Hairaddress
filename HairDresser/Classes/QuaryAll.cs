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
    public class QueryAll
    {
        SqlConnection LocalCon;
        public QueryAll()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }
        public DataTable GetCounterServes(DateTime dtFrom, DateTime dtTo, int ServesID)
        {
            using (SqlCommand cmd = new SqlCommand("[GetCounterServeseByDate]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);

                Param_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
                Param_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);

                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);

                if (ServesID > 0) cmd.Parameters.AddWithValue("@ProductID", ServesID);

                DataTable dt = new DataTable();
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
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
        public (DateTime startOfYear, DateTime endOfYear) GetYearStartAndEndDates(int year)
        {
            DateTime startOfYear = new DateTime(year, 1, 1);
            DateTime endOfYear = new DateTime(year, 12, 31);
            return (startOfYear, endOfYear);
        }


        public DataTable GetTasksWorkerMonthly(int year, int WorkerID)
        {
            try
            {
                //var (startOfYear, endOfYear) = GetYearStartAndEndDates(year);
                using (SqlCommand command = new SqlCommand("[GetTasksWorker]", LocalCon))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (WorkerID > 0) command.Parameters.AddWithValue("@WorkerID", WorkerID);
                    command.Parameters.Add(new SqlParameter("@Year", SqlDbType.Int) { Value = year });
                    //command.Parameters.Add(new SqlParameter("@To", SqlDbType.Date) { Value = endOfYear });
                    DataTable dt = new DataTable();

                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    dt.Load(command.ExecuteReader());
                    return dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }
        public async Task<DataTable> GetTasksWorkerMonthlyAsync(int year, int WorkerID)
        {
            try
            {
                using (SqlCommand command = new SqlCommand("[GetTasksWorker]", LocalCon))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    if (WorkerID > 0) command.Parameters.Add("@WorkerID", SqlDbType.Int).Value = WorkerID;
                    command.Parameters.Add("@Year", SqlDbType.Int).Value = year;

                    if (LocalCon.State == ConnectionState.Closed)
                        await LocalCon.OpenAsync();

                    DataTable dt = new DataTable();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        dt.Load(reader);
                    }

                    return dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }


        public DataTable GetOperatMaterialWithdraw(DateTime dtFrom, DateTime dtTo, int WorkerID, int ProductsId)
        {
            using (SqlCommand cmd = new SqlCommand("[GetOperatMaterialWithdraw]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);

                Param_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
                Param_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);

                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);

                if (WorkerID > 0) cmd.Parameters.AddWithValue("@WorkerID", WorkerID);
                if (ProductsId > 0) cmd.Parameters.AddWithValue("@ProductsId", ProductsId);
                DataTable dt = new DataTable();
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                    return dt;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }
        public DataTable GetQueryPrintVoice(DateTime dtFrom, DateTime dtTo, int WorkerID, int CustmerID)
        {
            using (SqlCommand cmd = new SqlCommand("[spGetQueryPrintVoice]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@dtFrom", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@dtTo", SqlDbType.DateTime);

                Param_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
                Param_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);

                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);

                if (WorkerID > 0) cmd.Parameters.AddWithValue("@user", WorkerID);
                if (CustmerID > 0) cmd.Parameters.AddWithValue("@custmer", CustmerID);

                DataTable dt = new DataTable();
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                    return dt;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }
    }
}
