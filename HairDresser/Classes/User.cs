using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace HairDresser.Classes
{
    class User
    {
        public enum UCForm
        {
            Area = 1,
            Building = 2,
            Unit = 3,
            Person = 4,
            Booking = 5,
            QBookingList = 6,
            PayRentToAll = 7,
            Owner = 8
        }
        SqlConnection LocalCon;
        public static int CurrentUserID;
        public static string CurrentUser;
        public static string CurrentUserLogName;
        public static int CurrentUserLevel;
        public static bool AdminOK;
        public static SqlConnection CurrentSqlConn;
        public static int CurrentUserBoxID;
        public static int CurrentUserShiftID;

        public User IsValidUser(string UserLoginName, string UserPwd)
        {
            try
            {
                string sql = "select * from tblUsers where  us_LoginName= @loginName and us_Password=@Pwd and Us_IsActive=1";
                SqlConnection SqlCon = Connection.Connect();
                using (SqlCommand command = new SqlCommand(sql, SqlCon))
                {
                    command.Parameters.AddWithValue("@LoginName", UserLoginName);
                    command.Parameters.AddWithValue("@Pwd", UserPwd);
                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            int id;

                            Int32.TryParse(dt.Rows[0].ItemArray[0].ToString(), out id);
                            CurrentUserID = id;
                            CurrentUserLogName = dt.Rows[0].ItemArray[1].ToString();
                            CurrentUser = dt.Rows[0].ItemArray[2].ToString();
                            int LevelId;
                            Int32.TryParse(dt.Rows[0].ItemArray[5].ToString(), out LevelId);
                            CurrentUserLevel = LevelId;
                            bool isAdmnK;
                            bool.TryParse(dt.Rows[0].ItemArray[8].ToString(), out isAdmnK);
                            AdminOK = isAdmnK;

                            return this;
                        }
                        else
                            return null;
                    }
                }
            }
            catch //(Exception ex)
            {
                return null;
            }
        }
        public User()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }

        public int ID { get; set; }
        public string Name { get; set; }
        public string LoginName { get; set; }
        public string Password { get; set; }
        public Boolean IsAdmin { get; set; }
        public Boolean IsActive { get; set; }
        public int level { get; set; }
        public Boolean Add()
        {
            //if (Validate() =-= false) return false;
            string sql = "INSERT INTO tblUsers (us_UserName,us_Loginname,us_Password,u_isadmin,us_Level,us_isActive, us_CreateBy,us_CreateDate) VALUES (@UserName,@Loginname,@Password,@isadmin,@level,@isActive,@User,getdate())";
            using (SqlCommand command = new SqlCommand(sql, LocalCon))
            {
                command.Parameters.AddWithValue("@UserName", Name);
                command.Parameters.AddWithValue("@Loginname", LoginName);
                command.Parameters.AddWithValue("@Password", Password);
                command.Parameters.AddWithValue("@isadmin", IsAdmin);
                command.Parameters.AddWithValue("@level", level);
                command.Parameters.AddWithValue("@isActive", IsActive);
                command.Parameters.AddWithValue("@user", User.CurrentUserID);

                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);
                    return false;
                }
            }
        }
        public Boolean Update()
        {
            //if (Validate() == false) return false;

            string sql = "UPDATE tblUsers set us_UserName=@UserName, us_Loginname=@Loginname,us_Password=@Password,u_isadmin=@isadmin,us_isActive=@isActive,us_Level=@level where us_id=@ID";
            using (SqlCommand command = new SqlCommand(sql, LocalCon))
            {
                command.Parameters.AddWithValue("@ID", ID);
                command.Parameters.AddWithValue("@UserName", Name);
                command.Parameters.AddWithValue("@Loginname", LoginName);
                command.Parameters.AddWithValue("@Password", Password);
                command.Parameters.AddWithValue("@isadmin", IsAdmin);
                command.Parameters.AddWithValue("@isActive", IsActive);
                command.Parameters.AddWithValue("@level", level);
                command.Parameters.AddWithValue("@user", User.CurrentUserID);

                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);
                    return false;
                }
            }
        }
        public Boolean Delete()
        {
            if (ID < 0) return false;

            string sql = "DELETE FROM tblUsers WHERE us_ID = @id";
            using (SqlCommand command = new SqlCommand(sql, LocalCon))
            {
                command.Parameters.AddWithValue("@id", ID);
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
                catch //(Exception ex)
                {
                    return false;
                }
            }
        }
        public void GetRecord(int? ID)
        {
            if (ID == null)
            {
                throw new ArgumentNullException("لا يوجد قيمة لكود المستخدم");
            }

            string query = "SELECT * from TblUsers where us_ID= " + @ID;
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
                            this.Name = dr["us_UserName"].ToString();
                            this.LoginName = dr["us_Loginname"].ToString();
                            this.Password = dr["us_Password"].ToString();

                            Boolean _IsAdmin, _IsActive;
                            Boolean.TryParse(dr["u_isadmin"].ToString(), out _IsAdmin);

                            Boolean.TryParse(dr["us_isActive"].ToString(), out _IsActive);
                            int lev;
                            int.TryParse(dr["us_Level"].ToString(), out lev);
                            this.level = lev;
                            IsAdmin = _IsAdmin;
                            IsActive = _IsActive;
                        }
                        dr.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        public DataTable SearchUser(string ID)
        {
            string query = "SELECT * from TblUsers where [us_Username] +[us_Loginname]+ Convert(varchar,[us_id] ) like '% " + @ID + " %'";
            using (SqlCommand cmd = new SqlCommand(query, LocalCon))
            {
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }

                    dt.Columns["us_id"].ColumnMapping = MappingType.Element;
                    dt.Columns["us_UserName"].ColumnMapping = MappingType.Element;
                    dt.Columns["us_Loginname"].ColumnMapping = MappingType.Element;
                    //dt.Columns["IsAdmin"].ColumnMapping = MappingType.Element;

                    dt.Columns["us_id"].ColumnName = "الرقم";
                    dt.Columns["us_UserName"].ColumnName = "الاسم";
                    dt.Columns["us_Loginname"].ColumnName = "اسم الدخول";
                    //dt.Columns["IsAdmin"].ColumnName = "الصلاحية";

                    return dt;
                }
            }
        }

        public DataTable GetAll()
        {
            string sql = "select us_id,us_UserName,us_Loginname,u_IsAdmin,us_Level,us_Password  from tblUsers order by us_CreateDate,us_UserName Asc";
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

                    dt.Columns["us_id"].ColumnMapping = MappingType.Element;
                    dt.Columns["us_UserName"].ColumnMapping = MappingType.Element;
                    dt.Columns["us_Loginname"].ColumnMapping = MappingType.Element;
                    //dt.Columns["IsAdmin"].ColumnMapping = MappingType.Element;

                    dt.Columns["us_id"].ColumnName = "الرقم";
                    dt.Columns["us_UserName"].ColumnName = "الاسم";
                    dt.Columns["us_Loginname"].ColumnName = "اسم الدخول";
                    //dt.Columns["IsAdmin"].ColumnName = "الصلاحية";

                    return dt;
                }
            }
        }
        #region Quary report shift
        public DataTable GetQueryShiftsReport(DateTime dtFrom, DateTime dtTo, int UserID)
        {
            using (SqlCommand cmd = new SqlCommand("[spGetQueryShiftsReport]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);

                Param_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
                Param_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);

                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);

                if (UserID > 0) cmd.Parameters.AddWithValue("@UserShift", UserID);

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
        #endregion
    }
}
