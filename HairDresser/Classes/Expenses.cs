using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HairDresser.Classes
{
    class Expenses
    {
        public SqlConnection LocalCon;

        public int ID { get; set; }

        public int idItem { get; set; }
               
        public int ProId { get; set; }

        public decimal Value { get; set; }

        public string datePay { get; set; }

        
        public bool GenrORproj { get; set; }
        
       public string Consultative { get; set; }

        // varaible to Expenses Items 
        public string nameA { get; set; }
        public string nameE { get; set; }
        public int NoAcount { get; set; }

        public Expenses()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }

        public void GetRecord(int? ID)
        {
            if (ID == null)
            {
                throw new ArgumentNullException("لا يوجد قيمة لكود المشروع");

            }
            string query = "SELECT * from tblExpenses where E_ID= " + @ID;
            using (SqlCommand cmd = new SqlCommand(query, LocalCon))
            {
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            //this.Name = dr["E_NameCountry"].ToString();
                        }
                        dr.Close();
                    }
                }
                catch //(Exception ex)
                {

                }
            }
                
        }

        public DataTable GetAll()
        {
            string sql = "select tblExpenses.* ,Et_NameA from tblExpenses left join tblExpensesItems on Et_Id=E_Itemid  order by E_dateExp DESC";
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
                    dt.Columns["E_Id"].ColumnMapping = MappingType.Element;
                    dt.Columns["Et_nameA"].ColumnMapping = MappingType.Element;
                    dt.Columns["E_dateExp"].ColumnMapping = MappingType.Element;
                    dt.Columns["E_Value"].ColumnMapping = MappingType.Element;
                    dt.Columns["E_Id"].ColumnName = "Code ";
                    dt.Columns["Et_NameA"].ColumnName = "Name Arabic";
                    dt.Columns["E_dateExp"].ColumnName = "Date Pay";
                    dt.Columns["E_Value"].ColumnName = "Value";
                    return dt;
                }
            }             
        }
        
        public DataTable GetItems()
        {
            string sql = "select Et_Id,Et_NameA  From tblExpensesItems ";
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
                    dt.Columns["Et_Id"].ColumnMapping = MappingType.Element;
                    // dt.Columns["Et_NameE"].ColumnMapping = MappingType.Element;
                    dt.Columns["Et_NameA"].ColumnMapping = MappingType.Element;
                    dt.Columns["Et_Id"].ColumnName = "ID Expenses";
                    //  dt.Columns["Et_NameE"].ColumnName = "NameEnglish";
                    dt.Columns["Et_NameA"].ColumnName = "NameArabic";
                    return dt;
                }
            }
                
        }

        public Boolean Add()
        {
            if (User.CurrentUserShiftID == 0) return false;
            string sql = "INSERT INTO tblExpenses (E_Itemid,E_dateExp,E_Value,E_CreateBy,E_CreateDate,E_ShiftID) VALUES (@ExpItemid,@date,@Amount,@user,GetDate(),@shift)";
            using (SqlCommand command = new SqlCommand(sql, LocalCon))
            {
                command.Parameters.AddWithValue("@ExpItemid", idItem);
                command.Parameters.AddWithValue("@date", Convert.ToDateTime(datePay));
                command.Parameters.AddWithValue("@Amount", Value);
                command.Parameters.AddWithValue("@user", User.CurrentUserID);
                command.Parameters.AddWithValue("@shift", User.CurrentUserShiftID);
                bool result = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    command.ExecuteNonQuery();
                    result = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                return result;
            }
        }
        public Boolean AddItemExp()
        {
            //if (Validate() == false) return false;
            string sql = "INSERT INTO tblExpensesItems (Et_NameA,Et_No) VALUES (@nameA,@NoAcc)";
            using (SqlCommand command = new SqlCommand(sql, LocalCon))
            {
                command.Parameters.AddWithValue("@nameA", nameA);
                command.Parameters.AddWithValue("@NoAcc", NoAcount);
                bool result = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    command.ExecuteNonQuery();
                    result = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                return result;
            }
        }
        public Boolean Update()
        {
            //if (Validate() == false) return false;

            string sql = "UPDATE tblExpenses SET E_Itemid = @name  WHERE E_Id = @ID";
            using (SqlConnection con = Connection.Connect())
            {
                using (SqlCommand command = new SqlCommand(sql, con))
                {
                    command.Parameters.AddWithValue("@ID", ID);
                    // command.Parameters.AddWithValue("@name", Name);
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        command.ExecuteNonQuery();
                        return true;
                    }
                    catch //(Exception ex)
                    {
                    }
                    finally
                    {
                    }
                    return true;
                }
            }
               


        }
        public Boolean Delete()
        {
            if (ID < 0) return false;

            string sql = "DELETE FROM tblProjects WHERE Pr_Id = @id";
            //SqlConnection con = Connection.Connect();
            using (SqlCommand command = new SqlCommand(sql, LocalCon))
            {
                command.Parameters.AddWithValue("@id", ID);
                try
                {
                    if (LocalCon.State != ConnectionState.Open)
                        LocalCon.Open();
                    command.ExecuteNonQuery();

                    return true;
                }
                catch //(Exception ex)
                {
                    return false;
                }
                finally
                {
                }
            }
        }
       
        public DataTable GetExpensesForPriod(DateTime dtFrom, DateTime dtTo)
        {
            //  string sql = "select E_Id,E_Itemid,E_dateExp,E_Value,E_GorP,E_NoProject,E_DepitAccount,Et_NameE,Et_NameA from tblExpenses  Left join "
            //    + " tblExpensesItems on Et_Id=E_Itemid Where E_dateExp<= DATEADD(DAY,30,GETDATE())";

            using (SqlCommand command = new SqlCommand("[spQExpensesPirod]", LocalCon))
            {
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter Parm_From = new SqlParameter("@dtFrom", SqlDbType.DateTime);
                SqlParameter Parm_To = new SqlParameter("@dtTo", SqlDbType.DateTime);
                Parm_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
                Parm_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);
                command.Parameters.Add(Parm_From);
                command.Parameters.Add(Parm_To);

                DataTable dt = new DataTable();
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    dt.Load(command.ExecuteReader());
                    return dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                    return null;
                }
            }
               
        }
        public DataTable GetExpensesForPriodForONE(DateTime dtFrom, DateTime dtTo,int idExp)
        {
            using (SqlCommand command = new SqlCommand("[spQExpensesPirodForONE]", LocalCon))
            {
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter Parm_From = new SqlParameter("@dtFrom", SqlDbType.DateTime);
                SqlParameter Parm_To = new SqlParameter("@dtTo", SqlDbType.DateTime);
                SqlParameter Parm_idExp = new SqlParameter("@idExp", SqlDbType.Int);

                Parm_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
                Parm_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);
                Parm_idExp.Value = idExp;

                command.Parameters.Add(Parm_From);
                command.Parameters.Add(Parm_To);
                command.Parameters.Add(Parm_idExp);
                DataTable dt = new DataTable();
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    dt.Load(command.ExecuteReader());
                    return dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return null;
                }
            }
                
        }

        public decimal GetExpMonthly()
        {
            string sql = "select isnull(Sum(E_Value),0) from tblExpenses  Where month(E_dateExp)=month(getdate()) and year(E_dateExp)=year(getdate()) ";


            using (SqlCommand sqlcom = new SqlCommand(sql, LocalCon))
            {
                sqlcom.CommandType = CommandType.Text;


                decimal value;
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                value = Convert.ToDecimal(sqlcom.ExecuteScalar());
                return value;

            }
        }

    }
}
