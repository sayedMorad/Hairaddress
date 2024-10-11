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
    class SMS
    {
        private SqlConnection LocalCon;
        public SMS()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }
        public DataTable GetData()
        {
            string str = "Select * from tblSMSData";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
           
            }
                
        }
        public int ID { get; set; }
        public Boolean UpDate (string NameSander,string number , string API, decimal vatPercent, bool Allow = true)
        {
            string str = "UPDATE [dbo].[tblSMSData]   SET[SMS_NameSander] = @name ,[SMS_API] = @API,[SMS_PhoneNumberSend] = @Phone"
                         + ",[SMS_AllowSend] = @Allow, VATpercent =@vat WHERE SMS_ID=@Id";




            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@name", NameSander);
                cmd.Parameters.AddWithValue("@Phone", number);
                cmd.Parameters.AddWithValue("@API", API);
                cmd.Parameters.AddWithValue("@Allow", Allow);
                cmd.Parameters.AddWithValue("@Id", ID);
                cmd.Parameters.AddWithValue("@vat", vatPercent);
                bool result = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    result = true;
                    return result;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    result = false;
                    return result;
                }
            }
               
        }
    }
}
