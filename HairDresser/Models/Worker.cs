//using System;
//using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

namespace HairDresser.Classes
{
    public class Worker
    {
        /*SqlConnection LocalCon = new SqlConnection();
        public Worker()
        {
            LocalCon = User.CurrentSqlConn;

        }
        */
        // Properties representing worker details
        public int ID { get; set; }
        public string Name { get; set; }
        public int Nationalty { get; set; }
        public string Phone { get; set; }
        public string Job { get; set; }
        public string BankNo { get; set; }
        public string CivilID { get; set; }
        public string Passport { get; set; }
        public decimal Salary { get; set; }
        public decimal BankSalary { get; set; }
        public bool IsActive { get; set; }

        // Additional properties for task management
        public int IdOrderDetails { get; set; }
        public int Qte { get; set; }
        public bool TransfarYN { get; set; }
        public int IDProduct { get; set; }
        public string RemarkTasks { get; set; }
        public decimal AmountTask { get; set; }
        public string DateExe { get; set; }
        public string DateCreate { get; set; }
        /*
        public DataTable GetAll()
        {
            string sql = "Select tblWorker.*,N_Nationailty from tblWorker left join tblNationalty on N_ID=W_Nationalty Where W_isActive=1 order by W_name";
            SqlCommand cmd = new SqlCommand(sql, LocalCon);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dataAdapter.Fill(dt);
            foreach (DataColumn c in dt.Columns)
            {
                c.ColumnMapping = MappingType.Hidden;
            }
            dt.Columns["W_id"].ColumnMapping = MappingType.Element;
            dt.Columns["W_name"].ColumnMapping = MappingType.Element;
            dt.Columns["N_Nationailty"].ColumnMapping = MappingType.Element;
            dt.Columns["W_phone"].ColumnMapping = MappingType.Element;
            dt.Columns["W_Job"].ColumnMapping = MappingType.Element;
            dt.Columns["W_BankCardNo"].ColumnMapping = MappingType.Element;
            dt.Columns["W_CivilID"].ColumnMapping = MappingType.Element;
            dt.Columns["W_Salary"].ColumnMapping = MappingType.Element;
            dt.Columns["W_BankSalary"].ColumnMapping = MappingType.Element;

            dt.Columns["W_id"].ColumnName = "الكود";
            dt.Columns["W_name"].ColumnName = "الأسم";
            dt.Columns["N_Nationailty"].ColumnName = "الجنسية";
            dt.Columns["W_phone"].ColumnName = "الهاتف";
            dt.Columns["W_job"].ColumnName = "الوظيفة";
            dt.Columns["W_BankCardNo"].ColumnName = "رقم بطاقة البنك";
            dt.Columns["W_CivilID"].ColumnName = "الهوية";
            dt.Columns["W_Salary"].ColumnName = "الراتب الاجمالى";
            dt.Columns["W_BankSalary"].ColumnName = "راتب البنك";



            return dt;
        }
        */

        /*public Boolean Add()
        {
            string sql = "Insert Into [dbo].[tblWorker] ([W_name],[W_Nationalty] ,[W_phone],[W_Job]" +
           ",[W_BankCardNo]  ,[W_CivilID] ,[W_PassportNo] ,[W_Salary] ,[W_BankSalary],[W_CreateBy])" +
           " VALUES (@name,@nationalty,@phone,@job,@bankNo,@civil,@PassportNo,@salary,@BankSalary,@user)";
            SqlCommand cmd = new SqlCommand(sql, LocalCon);
            cmd.Parameters.AddWithValue("@name",Name);
            cmd.Parameters.AddWithValue("@nationalty", Nationalty);
            cmd.Parameters.AddWithValue("@phone", Phone);
            cmd.Parameters.AddWithValue("@job", Job);
            cmd.Parameters.AddWithValue("@bankNo", BankNo);
            cmd.Parameters.AddWithValue("@civil", CivilID);
            cmd.Parameters.AddWithValue("@PassportNo", Passport);
            cmd.Parameters.AddWithValue("@salary", Salary);
            cmd.Parameters.AddWithValue("@BankSalary", BankSalary);
            cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
            bool result = false;
            try
            {
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                cmd.ExecuteNonQuery();
                result = true;
                return result;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return result; 
            }


        }
        public Boolean  UpDate()
        {
            string sql = "UPDATE [dbo].[tblWorker]  SET[W_name] = @name ,[W_Nationalty] = @nationalty ,[W_phone] = @phone,[W_Job] = @job"+
      ",[W_BankCardNo] = @BankCardNo ,[W_CivilID] = @CivilID  ,[W_PassportNo] =@PassportNo  ,[W_Salary] = @Salary"+
      ",[W_BankSalary] = @BankSalary  ,[W_ModifyBy] = @ModifyBy  ,[W_ModifyDate] = GetDate() WHERE W_ID=@ID";
            SqlCommand cmd = new SqlCommand(sql, LocalCon);
            cmd.Parameters.AddWithValue("@ID", ID);
            cmd.Parameters.AddWithValue("@name", Name);
            cmd.Parameters.AddWithValue("@nationalty", Nationalty);
            cmd.Parameters.AddWithValue("@phone", Phone);
            cmd.Parameters.AddWithValue("@job", Job);
            cmd.Parameters.AddWithValue("@BankCardNo", BankNo);
            cmd.Parameters.AddWithValue("@CivilID", CivilID);
            cmd.Parameters.AddWithValue("@PassportNo", Passport);
            cmd.Parameters.AddWithValue("@salary", Salary);
            cmd.Parameters.AddWithValue("@BankSalary", BankSalary);
            cmd.Parameters.AddWithValue("@ModifyBy", User.CurrentUserID);
            bool result = false;

            try
            {
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                cmd.ExecuteNonQuery();
                result = true;
                return result;
            }
            catch
            {
                return result;
            }
        }
      
        public void GetRecord(int? ID)
        {
            if (ID == null)
            {
                throw new ArgumentNullException("لا يوجد قيمة لكود المشروع");

            }

            string query = "SELECT * from tblWorker where W_ID= " + @ID;



            SqlCommand cmd = new SqlCommand(query, LocalCon);
            if (LocalCon.State == ConnectionState.Closed)
                LocalCon.Open();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    this.Phone = dr["W_Phone"].ToString();
                    this.Name = dr["W_Name"].ToString();
                    this.Nationalty = Convert.ToInt32(dr["W_NAtionalty"].ToString());
                    this.Job = dr["W_Job"].ToString();
                    this.BankNo = dr["W_BankCardNo"].ToString();
                    this.CivilID = dr["W_CivilID"].ToString();
                    this.Passport = dr["W_PassportNo"].ToString();
                    this.Salary = Convert.ToDecimal(dr["W_Salary"].ToString());
                    this.BankSalary = Convert.ToDecimal(dr["W_BankSalary"].ToString());
                    this.IsActive = Convert.ToBoolean(dr["W_isActive"].ToString());
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }finally
            {
                
            }
        }
        
        #region Operation Tasks Worker

            public Boolean AddTask()
            {
                string str = " INSERT INTO [dbo].[tblTasksWorker] ([Id_Worker] ,[Id_OrderDetails]  " +
                ",[CreateBy],[Qty],[T_IdProduct],T_Remark,T_transfar,CreateDate,T_ValueService,T_DateExecuate)" +
                      "VALUES  (@WorkerID,@IdOrderD,@user,@qty,@proId,@mark,@tranYN,GetDate(),@value,@dateExe)";
                SqlCommand cmd = new SqlCommand(str, LocalCon);
                cmd.Parameters.AddWithValue("@WorkerID", ID);
                cmd.Parameters.AddWithValue("@IdOrderD", IdOrderDetails);
                cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                cmd.Parameters.AddWithValue("@qty", Qte);
                cmd.Parameters.AddWithValue("@proId", IDProduct);
                cmd.Parameters.AddWithValue("@mark", RemarkTasks);
                cmd.Parameters.AddWithValue("@tranYN", TransfarYN);
                cmd.Parameters.AddWithValue("@value",AmountTask);
                cmd.Parameters.AddWithValue("@dateExe",Convert.ToDateTime(DateExe));
                bool backResult = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    backResult = true;
                    return backResult;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return backResult;
                }
            }
            public DataTable GetAllTasks()
            {
                string sql = "Select OrderDetails.Id OrderDID ,OrderDetails.Qte,P_NameProduct, tblWorker.*,N_Nationailty from tblTasksWorker " +
                " left join tblWorker on W_id=id_Worker left join OrderDetails on Id=id_orderDetails " +
                " left join products on P_Id=Id_Product  left join tblNationalty on N_ID=W_Nationalty Where W_isActive=1";
                SqlCommand cmd = new SqlCommand(sql, LocalCon);
                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["W_id"].ColumnMapping = MappingType.Element;
                dt.Columns["W_name"].ColumnMapping = MappingType.Element;
                dt.Columns["N_Nationailty"].ColumnMapping = MappingType.Element;
                dt.Columns["OrderDID"].ColumnMapping = MappingType.Element;
                dt.Columns["W_Job"].ColumnMapping = MappingType.Element;
                dt.Columns["Qte"].ColumnMapping = MappingType.Element;
                dt.Columns["P_NameProduct"].ColumnMapping = MappingType.Element;
                //dt.Columns["W_Salary"].ColumnMapping = MappingType.Element;
                //dt.Columns["W_BankSalary"].ColumnMapping = MappingType.Element;

                dt.Columns["W_id"].ColumnName = "الكود";
                dt.Columns["W_name"].ColumnName = "الأسم";
                dt.Columns["N_Nationailty"].ColumnName = "الجنسية";
                dt.Columns["OrderDID"].ColumnName = "كود الاوردر";
                dt.Columns["W_job"].ColumnName = "الوظيفة";
                dt.Columns["Qte"].ColumnName = "الكمية";
                dt.Columns["P_NameProduct"].ColumnName = "الخدمة";
                //dt.Columns["W_Salary"].ColumnName = "الراتب الاجمالى";
                //dt.Columns["W_BankSalary"].ColumnName = "راتب البنك";
                return dt;
            }
            public void DelTask()
            {
                string str = " Delete from [dbo].[tblTasksWorker]  where id_Worker = @Id  and Id_OrderDetails=@Ordtails";
                SqlCommand cmd = new SqlCommand(str, LocalCon);
                cmd.Parameters.AddWithValue("@Id", ID);
                cmd.Parameters.AddWithValue("@Ordtails", IdOrderDetails);
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                }
                catch
                {

                }
            }
            public Boolean UpDateTaskWorker(int idWork,int orderIdD)
            {
                string sql = "UPDATE [dbo].[tblTasksWorker]  SET[Id_Worker] = @IdNew ,[Id_OrderDetails] = @orderNew " +
                ",[CreateDate] = @date,[Qty] = @qty   WHERE Id_Worker=@ID and Id_OrderDetails=@Ordtails";
                SqlCommand cmd = new SqlCommand(sql, LocalCon);
                cmd.Parameters.AddWithValue("@ID", ID);
                cmd.Parameters.AddWithValue("@Ordtails", IdOrderDetails);
                cmd.Parameters.AddWithValue("@IdNew", idWork);
                cmd.Parameters.AddWithValue("@orderNew", orderIdD);
                cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(DateCreate));
                cmd.Parameters.AddWithValue("@qty", Qte);
                
                bool result = false;

                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    result = true;
                    return result;
                }
                catch
                {
                    return result;
                }
            }
            public DataTable GetDetailsOrder()
            {
                string str = "SELECT [Id], Convert(nvarchar ,Id)  + ' - ' +P_NameProduct   as 'Service'   ,[QTE]      ,[Price]      ,[Amount]      ,[Id_Custmer]" +
                "  FROM[dbo].[OrderDetails] a left join Products on P_Id = a.Id_PRODUCT";
                SqlCommand cmd = new SqlCommand(str, LocalCon);
                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);
                return dt;

            }
        #endregion Operation Tasks Worker
        public DataTable GetServesForDateTaskWorker(DateTime Dt_From,DateTime Dt_To)
        {
            SqlCommand cmd = new SqlCommand("[GetServrseForDateToTaskWorker]", LocalCon);// GetServrseForDateToTaskWorker
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
            SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);

            Param_From.Value = new DateTime(Dt_From.Year, Dt_From.Month, Dt_From.Day, 00, 00, 00);
            Param_To.Value = new DateTime(Dt_To.Year, Dt_To.Month, Dt_To.Day, 23, 59, 59);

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
        public void Delete()
        {
            string str = " UPDATE [dbo].[tblWorker]  SET[W_isActive] = 0 where W_id = @Id  ";
            SqlCommand cmd = new SqlCommand(str, LocalCon);
            cmd.Parameters.AddWithValue("@Id", ID);
            try
            {
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                cmd.ExecuteNonQuery();
            }
            catch
            {

            }
        }
        public DataTable CounterTaskWorker(DateTime Dt_From, DateTime Dt_To,int WorkerId)
        {
            using (SqlConnection con = Connection.ConnectWithoutOpen())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("[CounterTeskWorker]", con);// GetServrseForDateToTaskWorker
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);
                Param_From.Value = new DateTime(Dt_From.Year, Dt_From.Month, Dt_From.Day, 00, 00, 00);
                Param_To.Value = new DateTime(Dt_To.Year, Dt_To.Month, Dt_To.Day, 23, 59, 59);
                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);
                if (WorkerId > 0) cmd.Parameters.AddWithValue("@WorkerID", WorkerId);
                DataTable dt = new DataTable();
                try
                {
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
        public DataTable GetNantionalty()
        {
            string str = "Select * From tblNationalty";
            SqlCommand cmd = new SqlCommand(str, LocalCon);
            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            foreach(DataColumn c in dt.Columns)
            {
                c.ColumnMapping = MappingType.Hidden;
            }
            dt.Columns["N_ID"].ColumnMapping = MappingType.Element;
            dt.Columns["N_Nationailty"].ColumnMapping = MappingType.Element;
            dt.Columns["N_ID"].ColumnName = "Code";
            dt.Columns["N_Nationailty"].ColumnName = "Nationlty";
            return dt;
        }
        */
    }
    
}
