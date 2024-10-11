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
    class Suppliers
    {
        public SqlConnection LocalCon;
        public Suppliers()
        {
            LocalCon = new SqlConnection(Connection.connection_string);

        }

        public string Name { get; set; }
        public string Phone { get; set; }
        public int ID { get; set; }
        public DataTable GetAll()
        {
            DataTable dt = new DataTable();
            try
            {
                string sql = "select * from TblSuppluier";
                using (SqlCommand sqlcom = new SqlCommand(sql, LocalCon))
                {
                    using (SqlDataAdapter adp = new SqlDataAdapter(sqlcom))
                    {
                        adp.Fill(dt);
                    }

                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }

                    dt.Columns["Sup_Id"].ColumnMapping = MappingType.Element;
                    dt.Columns["SUP_Name"].ColumnMapping = MappingType.Element;
                    dt.Columns["SUP_Phone"].ColumnMapping = MappingType.Element;
                    //dt.Columns["SubscriptionDate"].ColumnMapping = MappingType.Element;
                    //dt.Columns["Address"].ColumnMapping = MappingType.Element;
                    //dt.Columns["IsSubscrptionOK"].ColumnMapping = MappingType.Element;
                    dt.Columns["Sup_Id"].ColumnName = "رقم المورد";
                    dt.Columns["SUP_Name"].ColumnName = "اسم المورد";
                    dt.Columns["SUP_Phone"].ColumnName = "التليفون";
                    //dt.Columns["SubscriptionDate"].ColumnName = "تاريخ الاشتراك";
                    //dt.Columns["Address"].ColumnName = "العنوان";
                    //dt.Columns["IsSubscrptionOK"].ColumnName = "الاشتراك";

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
                throw new ArgumentNullException("لا يوجد قيمة لكود المشروع");

            }

            string query = "SELECT * from TblSuppluier where Sup_ID= " + @ID;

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
                            this.Phone = dr["SUP_Phone"].ToString();
                            this.Name = dr["SUP_Name"].ToString();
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
            string sql = "INSERT INTO  tblSuppluier (SUP_Name,SUP_Phone,SUP_CreateBy) VALUES (@name,@Phone,@user)";
            using (SqlCommand command = new SqlCommand(sql, LocalCon))
            {
                command.Parameters.AddWithValue("@name", Name);
                command.Parameters.AddWithValue("@user", User.CurrentUserID);
                command.Parameters.AddWithValue("@Phone", Phone);
                Boolean result = false;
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

        public Boolean UpDate()
        {
            //if (Validate() == false) return false;
            string sql = " UPDATE [dbo].[TblSuppluier] SET[SUP_Name] = @Name ,[SUP_Phone] = @Phone ,[SUP_ModifyBy] =@user" +
      ",[SUP_ModifyDate] = Getdate()   WHERE Sup_Id = @ID ";
            using (SqlCommand command = new SqlCommand(sql, LocalCon))
            {
                command.Parameters.AddWithValue("@name", Name);
                command.Parameters.AddWithValue("@user", User.CurrentUserID);
                command.Parameters.AddWithValue("@Phone", Phone);
                command.Parameters.AddWithValue("@ID", ID);
                Boolean result = false;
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

        public void Delete()
        {
            string str = "DELETE FROM [dbo].[TblSuppluier]  WHERE Sup_Id=@ID ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@ID", ID);
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}