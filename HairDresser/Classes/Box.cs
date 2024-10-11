using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Controls.Primitives;

namespace HairDresser.Classes
{
    class Box
    {
        SqlConnection LocalCon;

        public int ID { get; set; }
        public string Name { get; set; }
        public int Status { get; set; }
        public decimal  Value { get; set; }
        public bool IsActive { get; set; }
        public decimal AcualValueClosed { get; set; }
        public string UserCreation
        {
            get { return UserCreation; }

        }
        public DateTime CreateDate
        {
            get { return CreateDate; }

        }

        public string UserModification
        {
            get { return UserModification; }

        }


        public DateTime ModifyDate
        {
            get { return ModifyDate; }

        }


        public Box()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }
        private bool ParseDecimal(string input, out decimal result)
        {
            return decimal.TryParse(input, out result);
        }
        public void GetRecord(int ID)
        {

            using (SqlConnection con = Connection.ConnectWithoutOpen())
            {
                try
                {
                    con.Open();
                    
                    //"SELECT * from tblBox where Bx_ID= " + @ID;
                    string query = @"SELECT
                        b.*, --جميع بيانات الصندوق من الجدول tblBox
                        bs.Bst_ActualCloseValue -- قيمة Bst_ActualCloseValue من آخر شيفت
                    FROM
                        tblBox b
                    LEFT JOIN
                        (SELECT TOP 1
                             Bst_BoxID, 
                             Bst_ActualCloseValue
                         FROM
                             tblBoxShift
                         WHERE
                             Bst_BoxID = @ID and Bst_StatusID = 2-- الربط مع الصندوق المطلوب
                         ORDER BY
                             Bst_StartDate DESC --ترتيب الشيفتات حسب تاريخ البدء تنازليًا
                        ) bs
                    ON
                        b.Bx_ID = bs.Bst_BoxID -- الربط بين الجدولين
                    WHERE
                        b.Bx_ID = @ID; --تحديد الصندوق المطلوب";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", ID);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                int BoxID;
                                int.TryParse(dr["Bx_ID"].ToString(), out BoxID);
                                this.ID = BoxID;
                                this.Name = dr["Bx_Name"].ToString();
                                decimal _value;
                                decimal.TryParse(dr["Bx_Value"].ToString(), out _value);
                                Value = _value;
                                int BoxStatusID;
                                int.TryParse(dr["Bx_status"].ToString(), out BoxStatusID);
                                this.Status = BoxStatusID;
                                bool _IsActive;
                                bool.TryParse(dr["Bx_IsActive"].ToString(), out _IsActive);
                                this.IsActive = _IsActive;
                                decimal _acualValueClosed;
                                ParseDecimal(dr["Bst_ActualCloseValue"].ToString(), out _acualValueClosed);
                                AcualValueClosed = _acualValueClosed;
                            }
                            dr.Close();
                        }
                    }
                }

                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);
                }

            }
        }

        public DataTable GetAllAvailable()
        {

            string query = "SELECT * from tblbox where bx_isActive=1 and bx_status=2";
            // using (SqlConnection con = Connection.Connect())
            using (SqlCommand cmd = new SqlCommand(query, LocalCon))
            {
                DataTable dt = new DataTable();
                try
                {
                    if (LocalCon.State != ConnectionState.Open)
                        LocalCon.Open();
                    dt.Load(cmd.ExecuteReader());
                    if (dt.Rows.Count == 0)
                        return null;
                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }
                    dt.Columns["Bx_ID"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bx_Name"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bx_Value"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bx_ID"].ColumnName = "ID";
                    dt.Columns["Bx_Name"].ColumnName = "Name";
                    dt.Columns["Bx_value"].ColumnName = "Value";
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
        public DataTable GetBoxsOpened()
        {

            string query = "SELECT tblbox.* from tblbox left join tblBoxShift on Bst_BoxID=Bx_ID where bx_isActive=1 and bx_status=1 and BSt_ID=@shift";

            // SqlConnection con = Connection.Connect();
            using (SqlCommand cmd = new SqlCommand(query, LocalCon))
            {
                cmd.Parameters.AddWithValue("@shift", User.CurrentUserShiftID);
                DataTable dt = new DataTable();
                try
                {
                    if (LocalCon.State != ConnectionState.Open)
                        LocalCon.Open();

                    dt.Load(cmd.ExecuteReader());
                    if (dt.Rows.Count == 0)
                        return null;

                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }
                    dt.Columns["Bx_ID"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bx_Name"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bx_Value"].ColumnMapping = MappingType.Element;
                    dt.Columns["Bx_ID"].ColumnName = "ID";
                    dt.Columns["Bx_Name"].ColumnName = "Name";
                    dt.Columns["Bx_value"].ColumnName = "Value";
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
    }
}
