using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace HairDresser.Classes
{
    class BoxShift
    {
        public int ID { get; set; }
        public int BoxID { get; set; }
        public int CasherID { get; set; }
        public int StatusID { get; set; }
        public DateTime StartDate { get; set; }
        public decimal  StartValue { get; set; }
        public DateTime EndDate { get; set; }
        public decimal EndValue { get; set; }
        public decimal ToMain { get; set; }
        public decimal StayInBox { get; set; }

        public decimal Inability { get; set; } // لحساب اى عجز فى الصندوق 

        public decimal CurrentValue { get; set; }
        public string BoxName { get; set; }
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

        public decimal OpenActualValue { get;  set; }
        public decimal CloseActualValue { get; set; }
        public string NotesOpen { get; set; }

        SqlConnection LocalCon;

        public BoxShift()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }

        public void GetCasherCurrentShift(int ID)
        {
            try
            {
                string query = "select tblBoxShift.*,bx_name,bx_value from tblBoxShift left join tblbox on bst_boxid=bx_id where Bst_CasherID=@CasherID " +
                    "and Bst_StatusID=1";
                using (SqlConnection con = Connection.Connect())
                {

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CasherID", ID);

                        if (con.State != ConnectionState.Open)
                            con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {


                            while (dr.Read())
                            {
                                int _ID;
                                int.TryParse(dr["Bst_ID"].ToString(), out _ID);
                                this.ID = _ID;
                                int BoxID;
                                int.TryParse(dr["Bst_BoxID"].ToString(), out BoxID);
                                this.BoxID = BoxID;

                                BoxName = dr["Bx_Name"].ToString();
                                decimal _CurrentValue;
                                decimal.TryParse(dr["Bx_Value"].ToString(), out _CurrentValue);
                                CurrentValue = _CurrentValue;

                                DateTime _StartDate;
                                DateTime.TryParse(dr["Bst_StartDate"].ToString(), out _StartDate);
                                StartDate = _StartDate;

                                decimal _StartValue;
                                decimal.TryParse(dr["Bst_StartValue"].ToString(), out _StartValue);
                                StartValue = _StartValue;

                                DateTime _EndDate;
                                DateTime.TryParse(dr["Bst_EndDate"].ToString(), out _EndDate);
                                EndDate = _EndDate;

                                decimal _EndValue;
                                decimal.TryParse(dr["Bst_EndValue"].ToString(), out _EndValue);
                                EndValue = _EndValue;

                                decimal _SendToMainValue;
                                decimal.TryParse(dr["Bst_ToMainBoxValue"].ToString(), out _SendToMainValue);
                                ToMain = _SendToMainValue;

                                decimal _StayInBox;
                                decimal.TryParse(dr["Bst_StayinBoxValue"].ToString(), out _StayInBox);
                                StayInBox = _StayInBox;

                                decimal _acualOpenValuebyCasher;
                                decimal.TryParse(dr["Bst_ActualOpenValue"].ToString(), out _acualOpenValuebyCasher);
                                OpenActualValue = _acualOpenValuebyCasher;
                            }
                            dr.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);

            }

        }
        public DataTable GetAllCasherShift()
        {
            string query = "select tblBoxShift.*,bx_name,bx_value from tblBoxShift left join tblbox on bst_boxid=bx_id ";
            using (SqlConnection con = Connection.Connect())
            {


                using (SqlCommand cmd = new SqlCommand(query, con))
                {


                    //cmd.Parameters.AddWithValue("@CasherID", ID);
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();

                        DataTable dt = new DataTable();
                        SqlDataAdapter SDA = new SqlDataAdapter(cmd);
                        SDA.Fill(dt);
                        return dt;

                    }
                    catch (Exception ex)
                    {
                        System.Windows.Forms.MessageBox.Show(ex.Message);
                        return null;

                    }
                }
            }

        }
        public Boolean Add(decimal _Value)
        {
            //if (Validate() == false) return false;
            string sql = "insert into tblBoxShift(Bst_BoxID,Bst_CasherID,Bst_StatusID,Bst_StartDate" +
                ",Bst_StartValue,Bst_CreateBy,Bst_ActualOpenValue,Bst_MarkActualOPEN) " +
                " values (@BoxID,@CasherID,1,GETDATE(),@StartValue,@user,@openValue,@MarkOpen)";

            using (SqlCommand command = new SqlCommand(sql, LocalCon))
            {
                command.Parameters.AddWithValue("@BoxID", BoxID);
                command.Parameters.AddWithValue("@CasherID", User.CurrentUserID);
                command.Parameters.AddWithValue("@StartValue", _Value);
                command.Parameters.AddWithValue("@user", User.CurrentUserID);
                command.Parameters.AddWithValue("@openValue", OpenActualValue);
                command.Parameters.AddWithValue("@MarkOpen", NotesOpen);

                bool result = false;
                try
                {
                    if (LocalCon.State != ConnectionState.Open)
                        LocalCon.Open();
                    command.ExecuteNonQuery();


                    return result;

                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);
                }
                finally
                {
                    if (LocalCon.State != ConnectionState.Closed)
                        LocalCon.Close();
                }

                return true;
            } 
        }
        public Boolean CloseShift(string RemarkClose )
        {
            //if (Validate() == false) return false;
            string sql = "update tblBoxShift set Bst_EndDate=getdate() ,Bst_StatusID=2, Bst_EndValue=@EndValue, Bst_ToMainBoxValue=@ToMainBoxValue"
                       + ", Bst_StayinBoxValue=@StayinBoxValue, Bst_Inability=@Inability , Bst_ActualCloseValue=@closeValue" 
                       + ", ShiftEndNotes = @notesEnd  "
                      + "  where BSt_ID=@ID";

            using (SqlCommand command = new SqlCommand(sql, LocalCon))
            {


                command.Parameters.AddWithValue("@ID", ID);
                command.Parameters.AddWithValue("@EndValue", EndValue);
                command.Parameters.AddWithValue("@ToMainBoxValue", ToMain);
                command.Parameters.AddWithValue("@StayinBoxValue", StayInBox);
                command.Parameters.AddWithValue("@Inability", Inability);
                command.Parameters.AddWithValue("@closeValue", CloseActualValue);
                command.Parameters.AddWithValue("@notesEnd", RemarkClose);
                bool result = false;
                try
                {
                    if (LocalCon.State != ConnectionState.Open)
                        LocalCon.Open();
                    command.ExecuteNonQuery();


                    return result;

                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);
                }
                finally
                {
                    if (LocalCon.State != ConnectionState.Closed)
                        LocalCon.Close();
                }

                return true;
            }
        }
        public DataTable GetCurrantShiftAmount()
        {
            string sql = "SELECT [BSt_ID],[Bst_StartDate],[Bst_EndDate],[Bst_StartValue],isnull([Bst_EndValue],0) as EndValue,isnull([Bst_ToMainBoxValue],0) as ReciValue"
                + ",[Bst_StayinBoxValue],[Bst_Inability],isnull([SumSales],0) as SalesShift,isnull([SumExpenses],0) as ExpensesShift ,isnull(Refounds,0) as Refounds"
                + ",[us_Username],[Bst_CasherID],Bx_value,isnull([SumVisaPay],0) as SumVisaPay,Case When[Bst_StatusID] = 1   then 'مفتوح'  Else 'مغلق'  END as Statecv "
                + " ,isnull([SumBankRec],0) as SumBankRec FROM [dbo].[tblBoxShift]  left join tblUsers on us_id= Bst_CasherID  left join tblBox on Bx_Id=BST_BoxID "
                + "left join (SELECT Sum(TotalAmount) SumSales ,SheftID from [ORDER] group by SheftID) as child on(BSt_ID = child.SheftID) and(child.SumSales = SumSales)"
                + "Left join (Select Sum(v_Value) SumVisaPay ,v_IdShift from tblVisaPayment group by v_IdShift ) as ch1 on (Bst_ID=ch1.v_IdShift) and (ch1.SumVisaPay = SumVisaPay)"
                + "left join (Select Sum(E_Value) as SumExpenses,E_ShiftID shiftID from tblExpenses group by E_ShiftID ) as child2 on(BSt_ID = child2.shiftID)and(child2.SumExpenses =[SumExpenses]) "
                + "left join (SELECT Sum(R_Amount) Refounds, R_ShiftId from tblReturnSales    group by R_ShiftId )as ch6 on(BSt_ID = ch6.R_ShiftId) and(ch6.Refounds = Refounds) "
               + " Left join(Select Sum(B_Value) SumBankRec, B_IdShift from tblBankPayment group by B_IdShift) as Bch1 on(Bst_ID = Bch1.B_IdShift) and(Bch1.SumBankRec = SumBankRec)"
               + "where Bst_ID=@id order by Bst_StartDate";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {


                com.Parameters.AddWithValue("@id", User.CurrentUserShiftID);

                SqlDataAdapter sda = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["BSt_ID"].ColumnMapping = MappingType.Element;
                dt.Columns["Bst_StartValue"].ColumnMapping = MappingType.Element;
                dt.Columns["EndValue"].ColumnMapping = MappingType.Element;
                dt.Columns["ReciValue"].ColumnMapping = MappingType.Element;
                dt.Columns["Bst_StayinBoxValue"].ColumnMapping = MappingType.Element;
                dt.Columns["Bst_StartDate"].ColumnMapping = MappingType.Element;
                dt.Columns["Statecv"].ColumnMapping = MappingType.Element;
                dt.Columns["us_Username"].ColumnMapping = MappingType.Element;
                dt.Columns["Bst_EndDate"].ColumnMapping = MappingType.Element;
                dt.Columns["Bst_Inability"].ColumnMapping = MappingType.Element;
                dt.Columns["SalesShift"].ColumnMapping = MappingType.Element;
                dt.Columns["ExpensesShift"].ColumnMapping = MappingType.Element;
                dt.Columns["Bx_value"].ColumnMapping = MappingType.Element;
                dt.Columns["SumVisaPay"].ColumnMapping = MappingType.Element;
                dt.Columns["us_Username"].ColumnName = "الكاشير";
                dt.Columns["BSt_ID"].ColumnName = "الكود";
                dt.Columns["Bst_StartValue"].ColumnName = "قيمة البداية";
                dt.Columns["EndValue"].ColumnName = "نهاية الشفت";
                dt.Columns["ReciValue"].ColumnName = "القيمة المسلمة";
                dt.Columns["Bst_StayinBoxValue"].ColumnName = "المتبقى فى الدرج";
                dt.Columns["Bst_Inability"].ColumnName = "العجز";
                dt.Columns["Bst_StartDate"].ColumnName = "بداية الشفت";
                dt.Columns["Bst_EndDate"].ColumnName = "وقت نهاية الشفت";
                dt.Columns["SalesShift"].ColumnName = "مبيعات الشيفت";
                dt.Columns["ExpensesShift"].ColumnName = "مصروفات الشيفت";
                dt.Columns["Statecv"].ColumnName = "حالة الدرج";
                dt.Columns["Bx_value"].ColumnName = "BoxValue";
                return dt;
            }
        }
        public DataTable GetSumPayedBeforOrderbyShift()
        {
            string sql = "SELECT isnull(sum(TotalAmount),0) valuePayed,SheftID FROM [ORDER] " +
                " where SheftID=@shift and PayedFree=1 group by SheftID ";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {


                com.Parameters.AddWithValue("@shift", User.CurrentUserShiftID);
                SqlDataAdapter sda = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["valuePayed"].ColumnMapping = MappingType.Element;
                dt.Columns["SheftID"].ColumnMapping = MappingType.Element;

                dt.Columns["valuePayed"].ColumnName = "value";
                dt.Columns["SheftID"].ColumnName = "Sheft";
                return dt;
            }
        }

        public DataTable GetSumPartanerbyShift()
        {
            string sql = "SELECT isnull(sum(Part_PayedValue),0) valuePayed,Part_SheftId FROM tblPartnerships   " +
                "  where Part_SheftId=@shift group by Part_SheftId ";
            using (SqlCommand com = new SqlCommand(sql, LocalCon))
            {


                com.Parameters.AddWithValue("@shift", User.CurrentUserShiftID);
                SqlDataAdapter sda = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                foreach (DataColumn c in dt.Columns)
                {
                    c.ColumnMapping = MappingType.Hidden;
                }
                dt.Columns["valuePayed"].ColumnMapping = MappingType.Element;
                dt.Columns["Part_SheftId"].ColumnMapping = MappingType.Element;

                dt.Columns["valuePayed"].ColumnName = "value";
                dt.Columns["Part_SheftId"].ColumnName = "Sheft";
                return dt;
            }
        }
        #region Quary Report 
        public DataTable GetQauryInbility (DateTime dtFrom, DateTime dtTo)
        {
            using (SqlCommand cmd = new SqlCommand("[spGetQauryInbility]", LocalCon))
            {


                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);

                Param_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
                Param_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);

                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);

                //if (CustmerID > 0) cmd.Parameters.AddWithValue("@CustmerID", CustmerID);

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
        public DataTable GetQauryInbilityNew(DateTime dtFrom, DateTime dtTo)
        {
            using (SqlCommand cmd = new SqlCommand("[spGetQauryInbilityNew]", LocalCon))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);
                Param_From.Value = new DateTime(dtFrom.Year, dtFrom.Month, dtFrom.Day, 00, 00, 00);
                Param_To.Value = new DateTime(dtTo.Year, dtTo.Month, dtTo.Day, 23, 59, 59);
                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);
                //if (CustmerID > 0) cmd.Parameters.AddWithValue("@CustmerID", CustmerID);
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
        public void CalculateShiftValues(decimal endValue, decimal sendValue, decimal actualValue)
        {
            this.Inability = endValue - actualValue;
            this.StayInBox = endValue - sendValue;
            this.CloseActualValue = actualValue;
        }
    }
}
