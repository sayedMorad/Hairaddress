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
    class InabilitySheft
    {
        public SqlConnection LocalCon;
        public InabilitySheft()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }
        public int ID { get; set; }
        public int userId { get; set; }
        public int TypeInability { get; set; }
        public double  Amount { get; set; }
        public int SheftID { get; set; }
        public string  DateInbaility { get; set; }
        public string Remark { get; set; }
        public decimal AcualValue { get; set; }


        
        public DataTable GetAll()
        {
            DataTable dt = new DataTable();
            try
            {
                string sql = "select   * from tblInabilityMoney";
                using (SqlCommand sqlcom = new SqlCommand(sql, LocalCon))
                {
                    SqlDataAdapter adp = new SqlDataAdapter(sqlcom);

                    adp.Fill(dt);

                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }

                    dt.Columns["Id"].ColumnMapping = MappingType.Element;
                    dt.Columns["b_Date"].ColumnMapping = MappingType.Element;
                    dt.Columns["b_Casher"].ColumnMapping = MappingType.Element;
                    dt.Columns["b_typeIn"].ColumnMapping = MappingType.Element;
                    dt.Columns["b_Amount"].ColumnMapping = MappingType.Element;
                    dt.Columns["b_Sheft"].ColumnMapping = MappingType.Element;
                    dt.Columns["b_Remark"].ColumnMapping = MappingType.Element;
                    dt.Columns["b_AcualBox"].ColumnMapping = MappingType.Element;
                    dt.Columns["Id"].ColumnName = "Code";
                    dt.Columns["b_Date"].ColumnName = "التاريخ";
                    dt.Columns["b_Casher"].ColumnName = "كود المستخدم";
                    dt.Columns["b_typeIn"].ColumnName = "نوع العجز";
                    dt.Columns["b_Amount"].ColumnName = "قيمة العجز";
                    dt.Columns["b_Sheft"].ColumnName = "كود الشيفت";
                    dt.Columns["b_Remark"].ColumnName = "ملاحظات";
                    dt.Columns["b_AcualBox"].ColumnName = "قيمة الدرج الفعلية";
                    sqlcom.Dispose();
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
                throw new ArgumentNullException("لا يوجد قيمة لكود العجز");

            }

            string query = "SELECT * from tblInabilityMoney where ID=@ID";
            using (SqlCommand cmd = new SqlCommand(query, LocalCon))
            {

                cmd.Parameters.AddWithValue("@ID", ID);

                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                    {
                        LocalCon.Open();
                    }

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            this.TypeInability = Convert.ToInt32(dr["b_typeIn"].ToString());
                            this.SheftID = Convert.ToInt32(dr["b_Sheft"].ToString());
                            this.userId = Convert.ToInt32(dr["b_Casher"].ToString());
                            this.Amount = Convert.ToDouble(dr["b_Amount"].ToString());
                            this.DateInbaility = dr["b_Date"].ToString();
                            this.Remark = dr["b_Remark"].ToString();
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
            string sql = "INSERT INTO  [tblInabilityMoney] ([b_Date],[b_Casher],[b_Amount],[b_typeIn],[b_Sheft] ,[b_Remark] ,[b_createBy],[b_createDate] {0}) " +
                "VALUES (@date,@casher,@amount,@type,@sheft,@remark,@userId,Getdate() {1})";
            if (AcualValue == 0) {
                sql = string.Format(sql, "", "");
            }
            else
            {
                sql = string.Format(sql, ",[b_AcualBox]", ",@acualValue");
            }
            bool result = false;
            if (LocalCon.State == ConnectionState.Open)
                LocalCon.Close();
            using (SqlConnection connection =  new SqlConnection(Connection.connection_string))
            {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@date", Convert.ToDateTime(DateInbaility));
                    command.Parameters.AddWithValue("@casher", userId);
                    command.Parameters.AddWithValue("@Amount", Amount);
                    command.Parameters.AddWithValue("@type", TypeInability);
                    command.Parameters.AddWithValue("@remark", Remark);
                    command.Parameters.AddWithValue("@sheft", SheftID);
                    command.Parameters.AddWithValue("@userId", User.CurrentUserID);
                    command.Parameters.AddWithValue("@acualValue", AcualValue);
                    try
                    {
                        if (connection.State == ConnectionState.Closed)
                            connection.Open();
                        command.ExecuteNonQuery();
                        result = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }

            }
            
            return result;
        }
        public Boolean Update()
        {
         
            string sql = "UPDATE tblInabilityMoney SET b_Date = @date , b_Casher= @casher , b_Amount=@Amount , b_typeIn=@type" +
                ", b_Remark=@remark,b_Sheft=@sheft  WHERE Id = @ID";
            SqlConnection con = Connection.Connect();
            using (SqlCommand command = new SqlCommand(sql, con))
            {
                command.Parameters.AddWithValue("@ID", ID);
                command.Parameters.AddWithValue("@date", Convert.ToDateTime(DateInbaility));
                command.Parameters.AddWithValue("@casher", userId);
                command.Parameters.AddWithValue("@Amount", Amount);
                command.Parameters.AddWithValue("@type", TypeInability);
                command.Parameters.AddWithValue("@remark", Remark);
                command.Parameters.AddWithValue("@sheft", SheftID);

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
               
        }
        public Boolean Delete()
        {
            if (ID < 0) return false;

            string sql = "DELETE FROM [tblInabilityMoney] WHERE Id = @id";
            SqlConnection con = Connection.Connect();
            using (SqlCommand command = new SqlCommand(sql, con))
            {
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
               
        }
        public DataTable GetAllType()
        {
            DataTable dt = new DataTable();
            try
            {
                string sql = "select   * from tblInabilityType";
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
                        dt.Columns["T_NameIbility"].ColumnMapping = MappingType.Element;
                        dt.Columns["Id"].ColumnName = "Code";
                        dt.Columns["T_NameIbility"].ColumnName = "النوع";
                        sqlcom.Dispose();
                    }
                }
            }
            catch
            {

            }
            return dt;
        }
        public Boolean UpdateTblBoxShift()
        {
            bool result=false;
            string str = "update tblBoxShift set  Bst_Inability=@Inability where BSt_ID = @shift";
            SqlCommand cmd = new SqlCommand(str, LocalCon);
            cmd.Parameters.AddWithValue("@shift", SheftID);
            cmd.Parameters.AddWithValue("@Inability", Amount);
            if (LocalCon.State == ConnectionState.Closed)
                LocalCon.Open();
            try
            {
                cmd.ExecuteNonQuery();
                updateMainSafe();
                result = true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
            return result;

        }
        public void updateMainSafe()
        {
            string str = "update tblMainSafe set  Ms_Inability=@Inability where Ms_BoxShiftID = @shift";
            SqlCommand cmd = new SqlCommand(str, LocalCon);
            cmd.Parameters.AddWithValue("@shift", SheftID);
            cmd.Parameters.AddWithValue("@Inability", Amount);
            if (LocalCon.State == ConnectionState.Closed)
                LocalCon.Open();
            try
            {
                cmd.ExecuteNonQuery();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
