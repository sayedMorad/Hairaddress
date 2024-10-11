using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace HairDresser.Classes
{
    class Customer
    {
        public SqlConnection LocalCon;
        public Customer()
        {
           // LocalCon = User.CurrentSqlConn;
            LocalCon = new SqlConnection(Connection.connection_string) ;
        }
        public int ID { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string Phone { get; set; }

        public DateTime SubscrabitionDate { get; set; }

        public int IdCustmer { get; set; }

        public string Email { get; set; }

        public bool IsSub { get; set; }

        public decimal Amount { get; set; } //to payment
        public string datePayment { get; set; }
        public string Remark { get; set; }


        public DataTable GetAll()
        {
            DataTable dt = new DataTable();
            
            string sql = "select Custmer.*,Ps_NamePart from Custmer left join tblPartnerships on " +
                "part_IdCustmer=Id and part_IsAvailable=1 left join tblPartnershipType on Ps_Id=Part_IdPartnerType  Order by Name ";
            using (SqlCommand sqlcom = new SqlCommand(sql, LocalCon))
            {
                try
                {
                    SqlDataAdapter adp = new SqlDataAdapter(sqlcom);

                    adp.Fill(dt);

                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }

                    dt.Columns["Id"].ColumnMapping = MappingType.Element;
                    dt.Columns["Name"].ColumnMapping = MappingType.Element;
                    dt.Columns["TEL"].ColumnMapping = MappingType.Element;
                    dt.Columns["SubscriptionDate"].ColumnMapping = MappingType.Element;
                    dt.Columns["Ps_NamePart"].ColumnMapping = MappingType.Element;
                    dt.Columns["IsSubscrptionOK"].ColumnMapping = MappingType.Element;
                    dt.Columns["DateRenewPartner"].ColumnMapping = MappingType.Element;
                    dt.Columns["Id"].ColumnName = "رقم العميل";
                    dt.Columns["Name"].ColumnName = "اسم العميل";
                    dt.Columns["TEL"].ColumnName = "التليفون";
                    dt.Columns["SubscriptionDate"].ColumnName = "تاريخ الاشتراك";
                    dt.Columns["Ps_NamePart"].ColumnName = "نوع الاشتراك";
                    dt.Columns["IsSubscrptionOK"].ColumnName = "الاشتراك";
                    dt.Columns["DateRenewPartner"].ColumnName = "تاريخ انتهاء الاشتراك";
                    sqlcom.Dispose();
                    
                }
                catch
                {

                }
            }
            return dt;
        }
        public DataTable GetAllPartnership()
        {
            DataTable dt = new DataTable();
            try
            {
                string sql = "select * from Custmer where IsSubscrptionOK=0";
                using (SqlCommand sqlcom = new SqlCommand(sql, LocalCon))
                {
                    using (SqlDataAdapter adp = new SqlDataAdapter(sqlcom))
                    {
                        adp.Fill(dt);
                        foreach (DataColumn c in dt.Columns)
                        {
                            c.ColumnMapping = MappingType.Hidden;
                        }
                        dt.Columns["Id"].ColumnMapping = MappingType.Element;
                        dt.Columns["Name"].ColumnMapping = MappingType.Element;
                        dt.Columns["TEL"].ColumnMapping = MappingType.Element;
                        dt.Columns["SubscriptionDate"].ColumnMapping = MappingType.Element;
                        dt.Columns["Address"].ColumnMapping = MappingType.Element;
                        dt.Columns["IsSubscrptionOK"].ColumnMapping = MappingType.Element;
                        dt.Columns["DateRenewPartner"].ColumnMapping = MappingType.Element;
                        dt.Columns["Id"].ColumnName = "رقم العميل";
                        dt.Columns["Name"].ColumnName = "اسم العميل";
                        dt.Columns["TEL"].ColumnName = "التليفون";
                        dt.Columns["SubscriptionDate"].ColumnName = "تاريخ الاشتراك";
                        dt.Columns["Address"].ColumnName = "العنوان";
                        dt.Columns["IsSubscrptionOK"].ColumnName = "الاشتراك";
                        dt.Columns["DateRenewPartner"].ColumnName = "تاريخ انتهاء الاشتراك";
                        sqlcom.Dispose();
                    }
                }
            }
            catch
            {
            }
                
            return dt;
        }


        public void GetRecord(int? ID)
        {
            if (ID == null)
            {
                throw new ArgumentNullException("لا يوجد قيمة لكود المشروع");

            }

            string query = "SELECT * from CUSTMER where ID=@ID";
            using (SqlConnection con = Connection.ConnectWithoutOpen())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", ID);
                try
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        string subScr;
                        while (dr.Read())
                        {
                            this.Phone = dr["Tel"].ToString();
                            this.Name = dr["Name"].ToString();
                            this.Address = dr["Address"].ToString();
                            this.Email = dr["Email"].ToString();
                            subScr = dr["subscriptionDate"].ToString();
                            if (subScr != "") this.SubscrabitionDate = Convert.ToDateTime(subScr);
                            this.IsSub = Convert.ToBoolean(dr["IsSubscrptionOK"].ToString());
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
        public Boolean Add()
        {
            //if (Validate() == false) return false;
            string sql = "INSERT INTO  Custmer (Name,Tel,Address,Email,IsSubscrptionOK) VALUES (@name,@Phone,@Address,@Mail,0)";
            using (SqlCommand command = new SqlCommand(sql, LocalCon))
            {
                command.Parameters.AddWithValue("@name", Name);
                // command.Parameters.AddWithValue("@user", User.CurrentUserID);
                command.Parameters.AddWithValue("@Address", Address);
                command.Parameters.AddWithValue("@Phone", Phone);
                command.Parameters.AddWithValue("@Mail", Email);
                Boolean result = false;
                try
                {
                    command.ExecuteNonQuery();
                    result = true;
                }
                catch //(Exception ex)
                {
                }
                return result;
            }
        }
        public Boolean Update()
        {
            string sql = "UPDATE Custmer SET Name = @name , Tel= @Tel , Address=@address , Email=@mail  WHERE C_Id = @ID";
            SqlConnection con = Connection.Connect();
            SqlCommand command = new SqlCommand(sql, con);
            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@name", Name);
            command.Parameters.AddWithValue("@Tel", Phone);
            command.Parameters.AddWithValue("@address", Address);
          // command.Parameters.AddWithValue("@DateSub", SubscrabitionDate);
            command.Parameters.AddWithValue("@mail", Email);
            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }

            finally
            {
            }         
        }
        public Boolean Delete()
        {
            if (ID < 0) return false;

            string sql = "DELETE FROM Custmer WHERE Id = @id";
            SqlConnection con = Connection.Connect();
            SqlCommand command = new SqlCommand(sql, con);
            command.Parameters.AddWithValue("@id", ID);
            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();
                command.ExecuteNonQuery();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;               
            }
            finally
            {
            }
        }

        public Boolean AddFree(int cust)
        {
            //if (Validate() == false) return false;
            string sql = "INSERT INTO tblFreeServec ( Fs_idCustmer , Fs_DateStartFree,Fs_NoServec , Fs_DateEperd ,Fs_IsGetFreeServ, " 
                +"Fs_CreateBy ,Fs_createDate ) Values(@CustmerID, @DateMSub, 0, DATEADD(month, 4, @DateMSub), 0, @user, Getdate())";
            SqlCommand command = new SqlCommand(sql, LocalCon);
            command.Parameters.AddWithValue("@CustmerID", cust);
            command.Parameters.AddWithValue("@user", User.CurrentUserID);
            command.Parameters.AddWithValue("@DateMSub", DateTime.Now);
           
            Boolean result = false;
            try
            {
                command.ExecuteNonQuery();
                result = true;

            }
            catch //(Exception ex)
            {

            }


            return result;

        }
        public Boolean FreeServeUpdate(int idC,int FreeID)
        {
            string sql = "UPDATE tblFreeServec Set Fs_IsGetFreeServ=1,Fs_State=2, Fs_WhenGetFree=getdate()" +
                " where Fs_idCustmer=@id and Fs_IsGetFreeServ!=1 and Fs_Id=@idFree ";
            SqlCommand com = new SqlCommand(sql, LocalCon);
            com.Parameters.AddWithValue("@id", idC);
            com.Parameters.AddWithValue("@idFree", FreeID);
            Boolean test = false;
            try
            {
                com.ExecuteNonQuery();
                test = true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                test = false;
            }
            return test;
        }
        public DataTable GetOrderCustmer(int IdCustmer)
        {
            string str = "Select [ORDER].*,us_Username from [ORDER] Left join tblBoxShift on BST_ID=SheftID"+
                " Left join tblUsers on us_id =tblBoxShift.Bst_CreateBy where CUSTMER_ID=@ID";
            SqlCommand cmd = new SqlCommand(str, LocalCon);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@ID", IdCustmer);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            foreach (DataColumn c in dt.Columns)
            {
                c.ColumnMapping = MappingType.Hidden;
            }
            dt.Columns["Id_Order"].ColumnMapping = MappingType.Element;
            dt.Columns["Id_Order"].ColumnName = "الرقم";
            dt.Columns["DAte_Order"].ColumnMapping = MappingType.Element;
            dt.Columns["DAte_Order"].ColumnName = "التاريخ";
            dt.Columns["Discount"].ColumnMapping = MappingType.Element;
            dt.Columns["Discount"].ColumnName = "الخصم";
            dt.Columns["TotalAmount"].ColumnMapping = MappingType.Element;
            dt.Columns["TotalAmount"].ColumnName = "اجمالى الاوردر";
            dt.Columns["us_Username"].ColumnMapping = MappingType.Element;
            dt.Columns["us_Username"].ColumnName = "اسم المستخدم";
            dt.Columns["PayedFree"].ColumnMapping = MappingType.Element;
            dt.Columns["PayedFree"].ColumnName = "هل مسبق الدفع";

            return dt;

        }
        public Boolean AddAccountCustmer(int idCustmer,decimal Payed, decimal Amount)
        {
            string str = " UPDATE [dbo].[tblAccountCustmer] SET [AccountCredit] = @Credit+Isnull(AccountCredit,0)"+//,[AccountDebit] = @Debit+Isnull(AccountDebit,0)" +
                         " ,[LastUpdate] = Getdate() WHERE IdCustmer=@idCustmer ";
            SqlCommand cmd = new SqlCommand(str, LocalCon);
            cmd.Parameters.AddWithValue("@Credit", Amount);
           // cmd.Parameters.AddWithValue("@Debit", Payed);
            decimal Balance = Amount - Payed;
            cmd.Parameters.AddWithValue("@Balance", Balance);
            cmd.Parameters.AddWithValue("@idCustmer", idCustmer);
            bool Result = false;
            try
            {
                cmd.ExecuteNonQuery();
                Result = true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return Result;
        }
        public Boolean AddPayment(int custmer,decimal payment,string date)
        {
            string str = " INSERT INTO [dbo].[tblPayment]([Py_PayedAmount] ,[Py_date] ,[Py_CustmerID] ,[Py_CreateBy],Py_Mark) VALUES " +
                         "(@PayedAmount ,@date ,@CustmerID,@user,@Remark)";
                         
            SqlCommand cmd = new SqlCommand(str, LocalCon);
            cmd.Parameters.AddWithValue("@PayedAmount", payment);
            cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(date));
            cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
            cmd.Parameters.AddWithValue("@CustmerID", custmer);
            cmd.Parameters.AddWithValue("@Remark", Remark);
            bool Result = false;
            try
            {
                cmd.ExecuteNonQuery();
                Result = true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return Result;
        }
        public DataTable GetPayment (int custmer)
        {
            SqlCommand cmd = new SqlCommand("[GetPaymentByCustmer]", LocalCon);
            cmd.CommandType = CommandType.StoredProcedure;
            if (custmer > 0) cmd.Parameters.AddWithValue("@id", custmer);
            DataTable dt = new DataTable();
            SqlDataAdapter sqlData = new SqlDataAdapter(cmd);
            sqlData.Fill(dt);
            return dt;

        }
        public DataTable GetOrderBeforePayed(int idCustmer)
        {
            string str = "Select d.ID_ORDER 'كود الشراء',[ORDER].DATE_ORDER 'التاريخ',P_NameProduct 'اسم الخدمة',Qte 'الكمية',Price 'السعر',Amount 'اجمالى',PayedFree 'مدفوع مسبقا',us_Username 'اسم الكاشير',SheftID 'كود الشيفت' From OrderDetails d " +
                "left join [ORDER] on [ORDER].Id_Order=d.Id_ORDER left join tblUsers on us_id=d.CREATEBY" +
                " left join Products on P_Id = Id_PRODUCT Where PayedFree=1 and Custmer_ID=@id";
            SqlCommand cmd = new SqlCommand(str, LocalCon);
            cmd.Parameters.AddWithValue("@id", idCustmer);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            //foreach(DataColumn c in dt.Columns)
            //{
            //    c.ColumnMapping = MappingType.Hidden;
            //}
            //dt.Columns[]
            return dt;


        }
        public DataTable GetFreeServiceByCustmer(int idCustmer)
        {
            string str = "Select Fs_ID 'كود الخدمات',Fs_DateStartFree 'تاريخ الخدمة',SF_State 'الحالة',Fs_IsGetFreeServ 'هل تمت؟'" +
                ",Fs_WhenGetFree 'تاريخ الاستلام'  From tblFreeServec F " +
                "left join [tblStateFreeServes] on SF_Id=F.Fs_STATE " +
                "  Where Fs_idCustmer=@id";
            SqlCommand cmd = new SqlCommand(str, LocalCon);
            cmd.Parameters.AddWithValue("@id", idCustmer);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            //foreach(DataColumn c in dt.Columns)
            //{
            //    c.ColumnMapping = MappingType.Hidden;
            //}
            //dt.Columns[]
            return dt;


        }
        public DataTable GetAccountCustmer(int custmer)
        {
            string str = "Select * from tblAccountCustmer where IdCustmer=@id  ";
            SqlCommand cmd = new SqlCommand(str, LocalCon);
            cmd.Parameters.AddWithValue("@id", custmer);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dataAdapter.Fill(dt);
            return dt;
        }
        public Boolean AddPayment()
        {
            string str = "Insert into tblPayment ([Py_PayedAmount],[Py_date],[Py_CustmerID],[Py_CreateBy],[Py_CreateDate],[Py_Mark])" +
                " Values (@Amount,@date,@Custmer,@user,getdate(),@mark)";
            SqlCommand cmd = new SqlCommand(str, LocalCon);
            cmd.Parameters.AddWithValue("@Amount", Amount);
            cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(datePayment));
            cmd.Parameters.AddWithValue("@Custmer", IdCustmer);
            cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
            cmd.Parameters.AddWithValue("@mark", Remark);
            bool Result;
            try
            {
                cmd.ExecuteNonQuery();
                Result = true;

            }
            catch(Exception ex)
            {
                Result = false;
                MessageBox.Show(ex.Message);
            }
            return Result;
        }
        public DataTable GetTypePartner(int Id)
        {
            string str = "Select Part_IdPartnerType,Part_Date,Part_RenewDate,Ps_NamePart from tblPartnerships left join " +
                " tblPartnershipType on Ps_ID=Part_IdPartnerType where Part_IdCustmer=@id and Part_IsAvailable=1";
            SqlCommand cmd = new SqlCommand(str, LocalCon);
            cmd.Parameters.AddWithValue("@id", Id);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
        public DataTable GetAllCustmerQuery(DateTime dtFrom, DateTime dtTo, int PartnerID)
        {
            SqlCommand cmd = new SqlCommand("[GetAllCustmerQuery]", LocalCon);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
            SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);

            Param_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
            Param_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);

            cmd.Parameters.Add(Param_From);
            cmd.Parameters.Add(Param_To);

            if (PartnerID > 0) cmd.Parameters.AddWithValue("@PartnerID", PartnerID);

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
