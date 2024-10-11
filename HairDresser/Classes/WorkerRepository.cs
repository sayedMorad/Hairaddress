using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Reporting.Map.WebForms.BingMaps;
using System.Windows.Forms;
using HairDresser.UC;
using ADODB;

namespace HairDresser.Classes
{
    public class WorkerRepository
    {
        private readonly SqlConnection _connection;

        public WorkerRepository(SqlConnection connection)
        {
            _connection = connection;
        }

        public DataTable GetAllWorkers()
        {
            const string sql = "SELECT tblWorker.*, N_Nationailty FROM tblWorker " +
                               "LEFT JOIN tblNationalty ON N_ID = W_Nationalty " +
                               "WHERE W_isActive = 1 ORDER BY W_name";
            var dt = new DataTable();
            try
            {
                using (SqlConnection connectionDb = new SqlConnection(Connection.connection_string))
                {
                    using (var cmd = new SqlCommand(sql, connectionDb))
                    {
                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            if (connectionDb.State == ConnectionState.Closed)
                                connectionDb.Open();
                            adapter.Fill(dt);
                        }
                    }
                }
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
            }
            catch (Exception ex)
            {
                // التعامل مع الاستثناءات
                Console.WriteLine($"Error fetching workers: {ex.Message}");
                // يمكنك أيضًا تسجيل الخطأ أو التعامل معه بطريقة أخرى
            }

            return dt;


        }

        public bool AddWorker(Worker worker)
        {
            const string sql = "INSERT INTO [dbo].[tblWorker] ([W_name], [W_Nationalty], [W_phone], [W_Job], " +
                               "[W_BankCardNo], [W_CivilID], [W_PassportNo], [W_Salary], [W_BankSalary], [W_CreateBy]) " +
                               "VALUES (@name, @nationalty, @phone, @job, @bankNo, @civil, @PassportNo, @salary, @BankSalary, @user)";
            using (var cmd = new SqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("@name", worker.Name);
                cmd.Parameters.AddWithValue("@nationalty", worker.Nationalty);
                cmd.Parameters.AddWithValue("@phone", worker.Phone);
                cmd.Parameters.AddWithValue("@job", worker.Job);
                cmd.Parameters.AddWithValue("@bankNo", worker.BankNo);
                cmd.Parameters.AddWithValue("@civil", worker.CivilID);
                cmd.Parameters.AddWithValue("@PassportNo", worker.Passport);
                cmd.Parameters.AddWithValue("@salary", worker.Salary);
                cmd.Parameters.AddWithValue("@BankSalary", worker.BankSalary);
                cmd.Parameters.AddWithValue("@user", User.CurrentUserID);

                try
                {
                    if (_connection.State == ConnectionState.Closed)
                        _connection.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // Log exception
                    Console.WriteLine(ex.Message);
                    return false;
                }
            }
        }

        public bool UpdateWorker(Worker worker)
        {
            const string sql = "UPDATE [dbo].[tblWorker] SET [W_name] = @name, [W_Nationalty] = @nationalty, [W_phone] = @phone, " +
                               "[W_Job] = @job, [W_BankCardNo] = @BankCardNo, [W_CivilID] = @CivilID, [W_PassportNo] = @PassportNo, " +
                               "[W_Salary] = @Salary, [W_BankSalary] = @BankSalary, [W_ModifyBy] = @ModifyBy, [W_ModifyDate] = GetDate() " +
                               "WHERE W_ID = @ID";
            using (var cmd = new SqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("@ID", worker.ID);
                cmd.Parameters.AddWithValue("@name", worker.Name);
                cmd.Parameters.AddWithValue("@nationalty", worker.Nationalty);
                cmd.Parameters.AddWithValue("@phone", worker.Phone);
                cmd.Parameters.AddWithValue("@job", worker.Job);
                cmd.Parameters.AddWithValue("@BankCardNo", worker.BankNo);
                cmd.Parameters.AddWithValue("@CivilID", worker.CivilID);
                cmd.Parameters.AddWithValue("@PassportNo", worker.Passport);
                cmd.Parameters.AddWithValue("@salary", worker.Salary);
                cmd.Parameters.AddWithValue("@BankSalary", worker.BankSalary);
                cmd.Parameters.AddWithValue("@ModifyBy", User.CurrentUserID);

                try
                {
                    if (_connection.State == ConnectionState.Closed)
                        _connection.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // Log exception
                    Console.WriteLine(ex.Message);
                    return false;
                }
            }
        }

        public Worker GetWorkerById(int id)
        {
            const string query = "SELECT * FROM tblWorker WHERE W_ID = @ID";
            using (var connection = new SqlConnection(Connection.connection_string)) // اتصال جديد
            using (var cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                if (connection.State == ConnectionState.Closed)
                    connection.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new Worker
                        {
                            ID = id,
                            Name = dr["W_Name"].ToString(),
                            Nationalty = Convert.ToInt32(dr["W_NAtionalty"]),
                            Phone = dr["W_Phone"].ToString(),
                            Job = dr["W_Job"].ToString(),
                            BankNo = dr["W_BankCardNo"].ToString(),
                            CivilID = dr["W_CivilID"].ToString(),
                            Passport = dr["W_PassportNo"].ToString(),
                            Salary = Convert.ToDecimal(dr["W_Salary"]),
                            BankSalary = Convert.ToDecimal(dr["W_BankSalary"]),
                            IsActive = Convert.ToBoolean(dr["W_isActive"])
                        };
                    }
                }
            }
            return null;
        }   

        public bool DeleteWorker(int id)
        {
            const string str = "UPDATE [dbo].[tblWorker] SET [W_isActive] = 0 WHERE W_id = @Id";
            using (var cmd = new SqlCommand(str, _connection))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                try
                {
                    if (_connection.State == ConnectionState.Closed)
                        _connection.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // Log exception
                    Console.WriteLine(ex.Message);
                    return false;
                }
            }
        }

        public DataTable GetNationalities()
        {
            const string str = "SELECT * FROM tblNationalty";
            using (var cmd = new SqlCommand(str, _connection))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                adapter.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["N_ID"].ColumnMapping = MappingType.Element;
                dt.Columns["N_Nationailty"].ColumnMapping = MappingType.Element;
                dt.Columns["N_ID"].ColumnName = "Code";
                dt.Columns["N_Nationailty"].ColumnName = "Nationlty";
                return dt;
            }
        }


        #region For Task Worker function

        public async Task<DataTable> GetAllTasksAsync()
        {
            const string sql = @"SELECT top (10000)
            t.Id_OrderDetails AS OrderDID,
            t.Qty AS Quntity,
            p.P_NameProduct, 
            t.T_ValueService,
            w.W_id,
            w.W_name,
            w.W_Job,
            w.W_isActive,
            n.N_Nationailty,
            t.T_IdProduct
            FROM tblTasksWorker t
            LEFT JOIN tblWorker w ON w.W_id = t.id_Worker
            LEFT JOIN OrderDetails o ON o.Id = t.id_orderDetails
            LEFT JOIN Products p ON p.P_Id = t.T_IdProduct
            LEFT JOIN tblNationalty n ON n.N_ID = w.W_Nationalty
            WHERE w.W_isActive = 1
            order by t.T_DateExecuate Desc";

            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(Connection.connection_string))
            {
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    if (connection.State == ConnectionState.Closed)
                        await connection.OpenAsync(); // فتح الاتصال بشكل غير متزامن

                    cmd.CommandTimeout = 120; // Set timeout to 120 seconds

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync()) // تنفيذ الاستعلام بشكل غير متزامن
                    {
                         dt.Load(reader); // تحميل البيانات إلى DataTable بشكل غير متزامن
                    }
                }
            }

            // قائمة بالأعمدة المراد إظهارها وإعادة تسميتها
            var columnsMapping = new Dictionary<string, string>
    {
        { "W_id", "الكود" },
        { "W_name", "الأسم" },
        { "N_Nationailty", "الجنسية" },
        { "OrderDID", "كود الاوردر" },
        { "W_Job", "الوظيفة" },
        { "Qte", "الكمية" },
        { "P_NameProduct", "الخدمة" },
        { "T_ValueService", "قيمة الخدمة" }
    };

            // إخفاء جميع الأعمدة
            foreach (DataColumn column in dt.Columns)
            {
                column.ColumnMapping = MappingType.Hidden;
            }

            // إظهار وإعادة تسمية الأعمدة المطلوبة
            foreach (var mapping in columnsMapping)
            {
                if (dt.Columns.Contains(mapping.Key))
                {
                    dt.Columns[mapping.Key].ColumnMapping = MappingType.Element;
                    dt.Columns[mapping.Key].ColumnName = mapping.Value;
                }
            }

            return dt;
        }
        // في WorkerRepository
        public async Task<DataTable> GetServesForDateTaskWorkerAsync(DateTime dtFrom, DateTime dtTo)
        {
            DataTable dt = new DataTable();
            //string storedProcedureName = "[GetServiceseForDataToTaskWorker]";
            string sqlCommandString = @"SELECT 
                od.Id AS OrderDetailsId,
                od.QTE AS Quantity,
                od.Price AS UnitPrice,
                od.Amount AS TotalAmount,
                od.Id_PRODUCT AS ProductId,
                isnull(c.NAME,N'نقدي') AS CustomerName,
                o.DATE_ORDER AS OrderDate,
                o.OfferOrder AS OfferOrder,
                p.P_NameProduct AS ProductName
                 FROM 
                [dbo].[OrderDetails] od
                left JOIN 
                [dbo].[ORDER] o ON   o.Id_ORDER = od.ID_ORDER
                 left JOIN 
                [dbo].[CUSTMER] c ON od.Id_Custmer = c.Id
            left JOIN 
                [dbo].[Products] p ON od.Id_PRODUCT = p.P_Id
            WHERE 
            NOT EXISTS (
                    SELECT 1 
                    FROM [dbo].[tblTasksWorker] tw 
                    WHERE tw.Id_OrderDetails = od.Id
                ) and   o.DATE_ORDER BETWEEN @From AND @to ";

            // حساب بداية اليوم ونهايته
            DateTime startDate = dtFrom.Date; // بداية اليوم
            DateTime endDate = dtTo.Date.AddDays(1).AddTicks(-1); // نهاية اليوم

            using (SqlCommand cmd = new SqlCommand(sqlCommandString, _connection))
            {
                //cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 120; // زيادة المهلة إلى 5 دقائق
                cmd.Parameters.Add("@From", SqlDbType.DateTime).Value = startDate;
                cmd.Parameters.Add("@To", SqlDbType.DateTime).Value = endDate;

                try
                {
                    if (_connection.State == ConnectionState.Closed)
                         _connection.Open();
                    // استخدم ExecuteReaderAsync بدلاً من ExecuteReader
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        dt.Load(reader);
                    }
                    //using (SqlDataReader reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                    //{
                    //    dt.Load(reader);
                    //}

                }
                catch (Exception ex)
                {
                    // تسجيل الخطأ
                    Console.WriteLine($"Error: {ex.Message}");
                    throw; // إعادة رمي الاستثناء
                }
                finally
                {
                    if (_connection.State == ConnectionState.Open)
                         _connection.Close();
                }
            }

            return dt;
        }
        public async Task SaveWorkerTaskAsync(WorkerTask workerTask)
        {
            const string sql = @"INSERT INTO tblTasksWorker
              (id_Worker, id_orderDetails, T_IdProduct, Qty, T_ValueService, T_DateExecuate, T_Remark, T_transfar,CreateBy,CreateDate)
              VALUES (@WorkerId, @OrderDetailsId, @ProductId, @Quantity, @AmountTask, @ExecutionDate, @Remarks, @IsTransferred,@CreateBy, @Now)";
            using (SqlConnection cn = new SqlConnection(Connection.connection_string))
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@WorkerId", SqlDbType.Int).Value = workerTask.WorkerId;
                    cmd.Parameters.Add("@OrderDetailsId", SqlDbType.Int).Value = workerTask.OrderDetailsId;
                    cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = workerTask.ProductId;
                    cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = workerTask.Quantity;
                    cmd.Parameters.Add("@AmountTask", SqlDbType.Decimal).Value = workerTask.AmountTask;
                    cmd.Parameters.Add("@ExecutionDate", SqlDbType.DateTime).Value = DateTime.Parse(workerTask.ExecutionDate);
                    cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar).Value = workerTask.Remarks ?? string.Empty;
                    cmd.Parameters.Add("@IsTransferred", SqlDbType.Bit).Value = workerTask.IsTransferred;
                    cmd.Parameters.Add("@CreateBy", SqlDbType.Int).Value = workerTask.CreateBy;
                    cmd.Parameters.Add("@Now", SqlDbType.DateTime).Value = DateTime.Parse(DateTime.Now.ToString());
                    try
                    {
                        if (cn.State == ConnectionState.Closed)
                             await cn.OpenAsync().ConfigureAwait(false);
                           // _connection.Open();

                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                    }
                    catch
                    {
                        // يمكنك تسجيل الاستثناء أو التعامل معه حسب الحاجة
                        throw;
                    }
                }
            }
            

        }   
        public bool UpdateWorkerTask(WorkerTask workerTask)
        {
            const string sql = "UPDATE [dbo].[tblTasksWorker]  SET[Id_Worker] = @IdNew ,[Id_OrderDetails] = @orderNew " +
                ",[T_DateExecuate] = @date,[Qty] = @qty WHERE Id_Worker=@ID and Id_OrderDetails=@Ordtails";
            //,[T_ValueService]= @Amount  
            using (var cmd = new SqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("@ID", workerTask.IdWorkerOld_update);
                cmd.Parameters.AddWithValue("@Ordtails", workerTask.IdOrderDetailsOld_update);
                cmd.Parameters.AddWithValue("@IdNew", workerTask.WorkerId);
                cmd.Parameters.AddWithValue("@orderNew", workerTask.OrderDetailsId);
                cmd.Parameters.AddWithValue("@qty", workerTask.Quantity);
                cmd.Parameters.AddWithValue("@date", workerTask.ExecutionDate);
               // cmd.Parameters.AddWithValue("@Amount", workerTask.AmountTask);

                try
                {
                    if (_connection.State == ConnectionState.Closed)
                        _connection.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // Log exception
                    Console.WriteLine(ex.Message);
                    
                    return false;
                }
            }
        }

        public WorkerTask GetTaskWorkerById(int idworker , int idOrderDetail)
        {
            const string query = "SELECT * FROM tblTasksWorker WHERE [Id_Worker] = @IDworker and [Id_OrderDetails]=@IdOrder";
            using (var cmd = new SqlCommand(query, _connection))
            {
                cmd.Parameters.AddWithValue("@IDworker", idworker);
                cmd.Parameters.AddWithValue("@IdOrder", idOrderDetail);
                if (_connection.State == ConnectionState.Closed)
                    _connection.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        decimal amountTask;
                        if (!Decimal.TryParse(dr["T_ValueService"].ToString(), out amountTask))
                        {
                            // Handle the case where the conversion fails, e.g., set a default value or throw an exception
                            amountTask = 0; // or handle it as needed
                        }

                        return new WorkerTask
                        {
                            WorkerId = idworker,
                            OrderDetailsId= idOrderDetail,
                            IdWorkerOld_update = idworker,
                            IdOrderDetailsOld_update = idOrderDetail,
                            Quantity = Convert.ToInt32(dr["Qty"].ToString()),
                            IsTransferred = Convert.ToBoolean(dr["T_transfar"]),
                            ProductId = Convert.ToInt32(dr["T_IdProduct"].ToString()),
                            Remarks = dr["T_Remark"].ToString(),
                            ExecutionDate = dr["T_DateExecuate"].ToString(),
                            AmountTask = amountTask
                        };

                    }
                }
            }
            return null;
        }

        public bool DeleteWorkerTask(int idworker , int idOrder)
        {
            const string str = "DELETE FROM [dbo].[tblTasksWorker]    WHERE Id_Worker =@IdWorker and Id_OrderDetails =@idOrder";
            using (var cmd = new SqlCommand(str, _connection))
            {
                cmd.Parameters.AddWithValue("@IdWorker", idworker);
                cmd.Parameters.AddWithValue("@idOrder", idOrder);
                try
                {
                    if (_connection.State == ConnectionState.Closed)
                        _connection.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // Log exception
                    Console.WriteLine(ex.Message);
                    return false;
                }
            }
        }

        public async Task<DataTable> CounterTaskWorkerAsync(DateTime Dt_From, DateTime Dt_To, int WorkerId, bool sortbyCreate)
        {
            string SumBy = "";
            if (sortbyCreate)
            {
                SumBy = "CreateDate";
            }
            else
            {
                SumBy = "T_DateExecuate";
            }
            string sqlstring = $@"SELECT   w.W_id AS WorkerCode, -- كود العاملة  
                w.W_name AS WorkerName, -- اسم العاملة
                COUNT(t.Id_OrderDetails) AS TotalServices, -- عدد الخدمات
                SUM(t.Qty) AS TotalQuantity, -- إجمالي الكميات
                SUM(t.T_ValueService) AS TotalValue -- إجمالي قيمة الخدمات
            FROM tblTasksWorker t
            INNER JOIN tblWorker w ON w.W_id = t.id_Worker -- استخدام INNER JOIN
            WHERE w.W_isActive = 1 
            AND t.{SumBy} >= @StartDate AND t.{SumBy} <= @EndDate -- تصفية حسب التاريخ
            AND (@WorkerId IS NULL OR w.W_id = @WorkerId) -- تصفية حسب كود العامل (اختياري)
            GROUP BY w.W_id, w.W_name -- تجميع حسب كود العاملة واسمها
            ORDER BY TotalValue DESC; -- ترتيب حسب إجمالي القيمة (اختياري)";

            using (SqlCommand cmd = new SqlCommand(sqlstring, _connection))
            {
                SqlParameter Param_From = new SqlParameter("@StartDate", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@EndDate", SqlDbType.DateTime);
                Param_From.Value = new DateTime(Dt_From.Year, Dt_From.Month, Dt_From.Day, 00, 00, 00);
                Param_To.Value = new DateTime(Dt_To.Year, Dt_To.Month, Dt_To.Day, 23, 59, 59);
                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);
                // إضافة المعلمة @WorkerId دائمًا
                SqlParameter Param_WorkerId = new SqlParameter("@WorkerId", SqlDbType.Int);
                if (WorkerId > 0)
                {
                    Param_WorkerId.Value = WorkerId;
                }
                else
                {
                    Param_WorkerId.Value = DBNull.Value; // إذا لم يتم تحديد WorkerId
                }
                cmd.Parameters.Add(Param_WorkerId);

                DataTable dt = new DataTable();
                try
                {
                    if (_connection.State == ConnectionState.Closed)
                        _connection.Open();
                    cmd.CommandTimeout = 120;
                    // استخدم ExecuteReaderAsync بدلاً من ExecuteReader
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        dt.Load(reader);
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
        #endregion
        /* public Boolean AddTask()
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
            */

    }
}
