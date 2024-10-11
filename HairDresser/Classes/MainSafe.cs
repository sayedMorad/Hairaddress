using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Data.SqlClient;
using System.Data;

namespace HairDresser.Classes
{
    class MainSafe
    {
        SqlConnection LocalCon;

        public MainSafe()
        {
            //LocalCon = User.CurrentSqlConn;
            LocalCon = new SqlConnection(Connection.connection_string);
        }

        public DataTable GetAllSendToSafe()
        {

            // string query = "select Ms_ID 'رقم الارسال',us_Username 'الكاشير',bx_name 'الدرج' ,Ms_BoxShiftID 'رقم الوردية',Ms_Value 'القيمة المرسلة',Ms_CreateDate 'تاريخ الأرسال',isnull(Ms_Inability,0) 'عجز الوردية' from tblMainSafe left join tblBoxShift on BSt_ID=Ms_BoxShiftID left join tblUsers on Bst_CasherID=us_id left join tblBox on Bst_BoxID=Bx_ID  where Ms_Status=0";
            //SqlConnection con = Connection.Connect();

            using (SqlCommand cmd = new SqlCommand("[GetAllSendToSafe]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 120;

                DataTable dt = new DataTable();
                try
                {
                    if (LocalCon.State != ConnectionState.Open)
                        LocalCon.Open();

                    dt.Load(cmd.ExecuteReader());
                    return dt;
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);
                    return null;
                }
                finally
                {
                    if (LocalCon.State != ConnectionState.Closed)
                        LocalCon.Close();
                }
            }
        }

        public Boolean CloseShift(int _ID)
        {
            //if (Validate() == false) return false;
            string sql = "update tblMainSafe set Ms_status=1,ms_ModifyBy=@User,ms_ModifyDate=getdate() where Ms_ID=@ID";
            using (SqlConnection con = Connection.Connect())
            {
                using (SqlCommand command = new SqlCommand(sql, con))
                {
                    command.Parameters.AddWithValue("@ID", _ID);
                    command.Parameters.AddWithValue("@User", User.CurrentUserID);
                    bool result = false;
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        command.ExecuteNonQuery();
                        return result;
                    }
                    catch (Exception ex)
                    {
                        System.Windows.Forms.MessageBox.Show(ex.Message);
                    }
                    finally
                    {
                        if (con.State != ConnectionState.Closed)
                            con.Close();
                    }
                    return true;
                }
            }
        }
    }
}
