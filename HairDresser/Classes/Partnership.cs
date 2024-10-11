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
    class Partnership
    {
        SqlConnection LocalCon;
        public Partnership()
        {
            LocalCon = new SqlConnection(Connection.connection_string);
        }
        public int TypePartner {get;set;}
        public string DatePart { get; set; }
        public string  RenewPart { get; set; }
        public decimal CostPartner { get; set; }
        public int CustmerId { get; set; }
        // Feature Partnership
        public int IdPartner { set; get; } 
        public string NamePart { set; get; }
        public int DiscountPrecent { set; get; } // قيمة النسبة المئوية  للخصم التى يستحقها العميل 
        public decimal DiscntAmnt { get; set; } // قيمة الخصم التى يستحقها العميل
        public int CountFreeServices { get; set; } // عدد الخدمات المجانية المتاحة للعميل بدون شروط لاشتراكه فقط
        public int CountFreeServiceConditional { get; set; } // عدد الخدمات المجانية المشروطه 
        public int CountServiceToGetGiftCondtion { get; set; }// الشرط (عدد الخدمات التى يجب الحصول عليها لاستحقاق الخدمة المجانية ) شرط
        public decimal ServiceAmountToPrecentDiscount { get; set; } //قيمة الخدمة التى تستحق خصم نسبة مئوية
        public decimal ServiceAmountToDiscountValue { get; set; }//قيمة الخدمة التى تستحق خصم مبلغ معين 
        public decimal ServiceAmountToGitGift { get; set; }//قيمة الخدمة التى تحتسب من ضمن عداد خدمات العميل لاحتساب خدمة مجاني 
        public decimal FreeServiceAmount { get; set; }//قيمة الخدمة المجانية المقدمة للعميل 
        public int ExpiredPartner { get; set; } // Month
        public bool IsCFreeSCondtionAvalible { get; set; }//هل يتم احتساب عدد الخدمات المجانية المقدمة ام لا لنهاية الاشتراك

        public bool IsPayedVisa { get; set; }

        public int AddTypePatner()
        {
            string Str = "Insert into [tblPartnershipType] ([Ps_NamePart]  ,[Ps_CostPart],[Ps_createBy] ,[Ps_CreateDate])  " +
                " output inserted.Ps_Id VALUES (@name,@Cost,@user,GetDate())";
            using (SqlCommand command = new SqlCommand(Str, LocalCon))
            {
                command.Parameters.AddWithValue("@name", NamePart);
                command.Parameters.AddWithValue("@Cost", CostPartner);
                command.Parameters.AddWithValue("@user", User.CurrentUserID);
                int Result = 0;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    Result = Convert.ToInt32(command.ExecuteScalar());

                }
                catch (Exception ex)
                {
                    Result = 0;
                    MessageBox.Show(ex.Message);
                }
                return Result;
            }
               
        }
        public Boolean AddFeaturePartner(int Partner)
        {
            string str = "INSERT INTO [dbo].[tblFeaturePartnership] ([f_Id],[IdPartner]," +
                "[DiscountValue%],[DiscountValueAmount],[CountFreeServese],[CtFreeServesconditional]"+
           ",[ConditionalFServes],[ExpiredForMonth],[ValueFreeServies],[ValueServicesToDiscount]," +
           "[ValueServicesToFreeSv],[ValueServiceToDiscAmount],[IsCtFreeServiceCondOrExp]" +
          " ,[CreateBy],[CreateDate]) VALUES (@id,@PartId,@DicPercent,@DicAmount,@ContFreeSev,@ContGift" +
          ",@ConServForGift,@Exp,@VFreeServ,@VServToDic,@VServtoFreeSv,@VSerDicAmot,@IsContGift,@user,Getdate())";

            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@PartId", Partner);
                cmd.Parameters.AddWithValue("@id", MaxPart());
                cmd.Parameters.AddWithValue("@DicPercent", DiscountPrecent);
                cmd.Parameters.AddWithValue("@DicAmount", DiscntAmnt);
                cmd.Parameters.AddWithValue("@ContFreeSev", CountFreeServices);
                cmd.Parameters.AddWithValue("@ContGift", CountFreeServiceConditional);
                cmd.Parameters.AddWithValue("@ConServForGift", CountServiceToGetGiftCondtion);
                cmd.Parameters.AddWithValue("@Exp", ExpiredPartner);
                cmd.Parameters.AddWithValue("@VFreeServ", FreeServiceAmount);
                cmd.Parameters.AddWithValue("@VServToDic", ServiceAmountToPrecentDiscount);
                cmd.Parameters.AddWithValue("@VServtoFreeSv", ServiceAmountToGitGift);
                cmd.Parameters.AddWithValue("@VSerDicAmot", ServiceAmountToDiscountValue);
                cmd.Parameters.AddWithValue("@IsContGift", IsCFreeSCondtionAvalible);
                cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                bool Result;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    Result = true;
                }
                catch (Exception ex)
                {
                    Result = false;
                    MessageBox.Show(ex.Message);
                }
                return Result;
            }
                
        }
        public int MaxPart()
        {
            string str = "Select Isnull(Max(f_Id),0)+1 from tblFeaturePartnership";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                int max = 0;
                try
                {
                    max = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    max = 0;
                    MessageBox.Show(ex.Message);
                }
                return max;
            }
                
        }
        public void GetConstPartnership(int? ID) //ID is ID Order
        {
            if (ID == null)
            {
                throw new ArgumentNullException("لا يوجد قيمة لكود العميل");

            }

            string query = "select Part_IdPartnerType ,Ps_NamePart ,isnull(ConditionalFServes,0) 'ConditionServices'" +
                ",isnull([DiscountValue%],0) 'DiscountPrecent',isnull(DiscountValueAmount,0) 'DiscountAmount',CountFreeServese" +
                ",CtFreeServesconditional,ExpiredForMonth ,ValueFreeServies ,isnull(ValueServicesToDiscount,0) 'ValueServicesToDiscount'" +
                ",ValueServicesToFreeSv,IsCtFreeServiceCondOrExp,isnull(ValueServiceToDiscAmount,0) 'ValueServiceToDiscAmount' from tblPartnerships " +
                " left join tblFeaturePartnership on  IdPartner = Part_IdPartnerType  Left join  tblPartnershipType " +
                " on Ps_ID=Part_IdPartnerType where Part_IdCustmer = @ID and part_IsAvailable=1";

            using (SqlCommand cmd = new SqlCommand(query, LocalCon))
            {
                cmd.Parameters.AddWithValue("@ID", ID);
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    try
                    {
                        if (LocalCon.State == ConnectionState.Closed)
                        {
                            LocalCon.Open();
                        }

                        // dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            this.NamePart = dr["Ps_NamePart"].ToString();
                            this.DiscountPrecent = Convert.ToInt32(dr["DiscountPrecent"].ToString());
                            this.DiscntAmnt = Convert.ToDecimal(dr["DiscountAmount"].ToString());

                            int ctFree;
                            int.TryParse(dr["CtFreeServesconditional"].ToString(), out ctFree);
                            this.CountFreeServiceConditional = ctFree;

                            this.CountServiceToGetGiftCondtion = Convert.ToInt32(dr["ConditionServices"].ToString());
                            this.ServiceAmountToPrecentDiscount = Convert.ToDecimal(dr["ValueServicesToDiscount"].ToString());
                            this.ServiceAmountToDiscountValue = Convert.ToDecimal(dr["ValueServiceToDiscAmount"].ToString());
                            decimal VStFS;
                            decimal.TryParse(dr["ValueServicesToFreeSv"].ToString(), out VStFS);
                            this.ServiceAmountToGitGift = VStFS;
                            decimal VFServ;
                            decimal.TryParse(dr["ValueFreeServies"].ToString(), out VFServ);
                            this.FreeServiceAmount = VFServ;
                            this.ExpiredPartner = Convert.ToInt32(dr["ExpiredForMonth"].ToString());
                            int CFServ;
                            int.TryParse(dr["CountFreeServese"].ToString(), out CFServ);
                            this.CountFreeServices = CFServ;
                            bool IsAllow;
                            bool.TryParse(dr["IsCtFreeServiceCondOrExp"].ToString(), out IsAllow);
                            this.IsCFreeSCondtionAvalible = IsAllow;

                        }
                        dr.Close();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);

                    }
                    finally
                    {

                    }
                }

            }

        }
        public Boolean addPartnerShip(int CustmerID)
        {
            string str = "Insert Into tblPartnerships (Part_IdCustmer,Part_IdPartnerType,Part_Date,Part_RenewDate,Part_PayedValue" +
                ",Part_CreateBy,Part_IsAvailable,Part_CreateDate,Part_SheftId,Part_Isvisa)" +
                " Values (@IDCustmer,@Type,@Date,@Renew,@Value,@user,1,getdate(),@shift,@IsVisa)";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@IDCustmer", CustmerID);
                cmd.Parameters.AddWithValue("@Type", TypePartner);
                cmd.Parameters.AddWithValue("@Date", Convert.ToDateTime(DatePart));
                cmd.Parameters.AddWithValue("@Renew", Convert.ToDateTime(RenewPart));
                cmd.Parameters.AddWithValue("@value", CostPartner);
                cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                cmd.Parameters.AddWithValue("@shift", User.CurrentUserShiftID);
                cmd.Parameters.AddWithValue("@IsVisa", IsPayedVisa);
                bool Result = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    Result = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    Result = false;
                }
                return Result;
            }           
        }
        public Boolean IncreaseCounterService(int IdCustmer)
        {
            string str = "Update tblCounterServicesCondition SET [Counter] = Isnull([Counter],0)+1 " +
               "  WHERE  [ID_Custmer] = @Id ";
            //string str = "Update tblCounterServicesCondition SET [Counter] = Isnull([Counter],0)+1 "+
            // " from tblCounterServicesCondition t1 left join OrderDetails t2 on t2.Id_custmer = t1.ID_Custmer "+
            // " WHERE  t1.[ID_Custmer] = @Id and t2.DiscountFreeServ = 0";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {

                cmd.Parameters.AddWithValue("@Id", IdCustmer);
                bool Result = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    Result = true;
                }
                catch (Exception ex)
                {
                    Result = false;
                    MessageBox.Show(ex.Message);
                }
                return Result;

            }
        }

        //زيادة العداد لعمل ليميتد لوقف الخصم 25%للاشتراك الذهبي
        public Boolean IncreaseCounterServiceForDiscount(int IdCustmer)
        {
            string str = "Update tblCounterServicesCondition SET [CounterForDiscount] = Isnull([CounterForDiscount],0)+1 " +
               "  WHERE  [ID_Custmer] = @Id ";
            //string str = "Update tblCounterServicesCondition SET [Counter] = Isnull([Counter],0)+1 "+
            // " from tblCounterServicesCondition t1 left join OrderDetails t2 on t2.Id_custmer = t1.ID_Custmer "+
            // " WHERE  t1.[ID_Custmer] = @Id and t2.DiscountFreeServ = 0";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@Id", IdCustmer);
                bool Result = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    Result = true;
                }
                catch (Exception ex)
                {
                    Result = false;
                    MessageBox.Show(ex.Message);
                }
                return Result;
            }
               

        }
        public Boolean PlusFreeService(int IdCustmer)
        {
            string str = "Update tblCounterFreeServices SET [Cf_CounterFreeServices] = Isnull([Cf_CounterFreeServices],0)+1 " +
                "  WHERE  [CF_IdCustmer] = @Id ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@Id", IdCustmer);
                bool Result = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    Result = true;
                }
                catch (Exception ex)
                {
                    Result = false;
                    MessageBox.Show(ex.Message);
                }
                return Result;
            }
                

        }
        //public Int32 GetTypePartnership(int Order)
        //{
        //    string str = @"select isnull(ConditionalFServes,0)  
        //         from tblPartnerships  left join tblFeaturePartnership on  IdPartner = Part_IdPartnerType 
        //         where Part_IdCustmer = @Id and part_IsAvailable=1 ";
        //    using (SqlCommand cmd = new SqlCommand(str, LocalCon))
        //    {
        //        cmd.Parameters.AddWithValue("@Id", Order);
        //        int TypePart;
        //        try
        //        {
        //            if (LocalCon.State == ConnectionState.Closed)
        //                LocalCon.Open();

        //            TypePart = (int)cmd.ExecuteScalar();

        //        }
        //        catch
        //        {
        //            // MessageBox.Show(ex.Message);
        //            TypePart = 0;
        //        }
        //        return TypePart;
        //    }

        //}
        public int GetTypePartnership(int Custmer)
        {
            string str = @"
        SELECT ISNULL(ConditionalFServes, 0) AS Part_IdPartnerType
        FROM tblPartnerships
        LEFT JOIN tblFeaturePartnership ON IdPartner = Part_IdPartnerType
        WHERE Part_IdCustmer = @Id AND Part_IsAvailable = 1";

            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@Id", Custmer);

                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();

                    // استخدام ExecuteScalar مع التحقق من القيمة
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
                catch (Exception ex)
                {
                    // تسجيل الخطأ إذا لزم الأمر
                    ErrorLogger.LogError("Error in GetTypePartnership: " + ex.Message);
                    return 0;
                }
                finally
                {
                    if (LocalCon.State == ConnectionState.Open)
                        LocalCon.Close();
                }
            }
        }
        public Int32 GetPrecentageDiscountPartnership(int Custmer)
        {
            string str = @"select isnull([DiscountValue%],0) AS ValueDiscount
                 from tblPartnerships  left join tblFeaturePartnership on  IdPartner = Part_IdPartnerType 
                 where Part_IdCustmer = @Id and part_IsAvailable=1 ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@Id", Custmer);

                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();

                    // استخدام ExecuteScalar مع التحقق من القيمة
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
                catch (Exception ex)
                {
                    // تسجيل الخطأ إذا لزم الأمر
                    ErrorLogger.LogError("Error in GetTypePartnership: " + ex.Message);
                    return 0;
                }
                finally
                {
                    if (LocalCon.State == ConnectionState.Open)
                        LocalCon.Close();
                }
            }
        }
        #region Get Data Partner
        public DataTable GetCutmerPartnership()
        {
            string str = "SELECT [part_ID]   ,[Name] ,[Ps_NamePart]  ,[Part_Date]  ,[Part_RenewDate]  ,[Part_PayedValue] ,[us_Username] ,[Part_IsAvailable]"+
     " ,[Part_CreateDate],[Part_SheftId],Part_IdCustmer,Part_IdPartnerType,Part_IsVisa  FROM[dbo].[tblPartnerships]  left join Custmer on Id = Part_IdCustmer " +
     " left join tblPartnershipType on Ps_Id = Part_IdPartnerType  left join tblUsers on us_id = Part_CreateBy where Part_IsAvailable=1  order by Part_Date Desc, [Name] ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {

                DataTable TypePart = new DataTable();
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                try
                {
                    adapter.Fill(TypePart);

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    TypePart = null;
                }
                return TypePart;
            }

        }
        public DataTable GetPartnershipByCustmer(int Custmer)
        {
            string str = "select Part_ID 'كود الاشتراك',Name 'اسم العميل',Part_Date 'تاريخ الاشتراك ',Part_PayedValue 'القيمة',Part_RenewDate 'تاريخ التجديد',Part_IsAvailable 'الاشتراك متاح'" +
                " from tblPartnerships  left join tblFeaturePartnership on IdPartner = Part_IdPartnerType left join " +
                " tblPartnershipType on Ps_ID=Part_IdPartnerType  left join CUSTMER on Id=Part_IdCustmer " +
                " where Part_IdCustmer = @Id ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@Id", Custmer);
                DataTable TypePart = new DataTable();
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                try
                {
                    adapter.Fill(TypePart);

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    TypePart = null;
                }
                return TypePart;
            }
              
        }
        public Int32 GetFreeServiceCounter(int Custmer)
        {
            string str = "select CF_CounterFreeServices  from tblCounterFreeServices   " +
                "where CF_IdCustmer = @Id ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@Id", Custmer);
                int TypePart;
                try
                {
                    TypePart = (int)cmd.ExecuteScalar();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    TypePart = 0;
                }
                return TypePart;
            }
                
        }
        public DataTable GetPartnership()
        {
            string str = "Select tblPartnershipType.*,ExpiredForMonth from tblPartnershipType left join " +
                " tblFeaturePartnership on IdPartner=Ps_ID";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);
                return dt;
            }
                
        }

        public DataTable GetPartnership(int part)
        {
            string str = "Select tblPartnershipType.*,ExpiredForMonth from tblPartnershipType left join " +
                " tblFeaturePartnership on IdPartner=Ps_ID where Ps_ID=@id";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@id", part);
                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);
                return dt;
            }
                
        }
        public void GetRecorderFeaturePartnership(int? IDPart)
        {
            string str = "Select * from tblPartnershipType left join " +
                " tblFeaturePartnership on IdPartner=Ps_ID Where Ps_ID=@ID";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@ID", IDPart);
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            decimal DisAoumt, ServAmountToDicAmont, VFS, VSTD, VSTFS;
                            int DisValue, ConFS, ConFScondit, ConStoGetF, exp;
                            IdPartner = Convert.ToInt32(dr["Ps_Id"].ToString());
                            NamePart = dr["Ps_NamePart"].ToString();
                            CostPartner = Convert.ToDecimal(dr["Ps_CostPart"].ToString());
                            int.TryParse(dr["DiscountValue%"].ToString(), out DisValue);
                            int.TryParse(dr["CountFreeServese"].ToString(), out ConFS);
                            int.TryParse(dr["CtFreeServesconditional"].ToString(), out ConFScondit);
                            int.TryParse(dr["ConditionalFSerVes"].ToString(), out ConStoGetF);
                            int.TryParse(dr["ExpiredForMonth"].ToString(), out exp);
                            DiscountPrecent = DisValue;
                            CountFreeServices = ConFS;
                            CountFreeServiceConditional = ConFScondit;
                            CountServiceToGetGiftCondtion = ConStoGetF;
                            ExpiredPartner = exp;

                            decimal.TryParse(dr["DiscountValueAmount"].ToString(), out DisAoumt);
                            decimal.TryParse(dr["ValueServiceToDiscAmount"].ToString(), out ServAmountToDicAmont);
                            decimal.TryParse(dr["ValueFreeServies"].ToString(), out VFS);
                            decimal.TryParse(dr["ValueServicesToDiscount"].ToString(), out VSTD);
                            decimal.TryParse(dr["ValueServicesToFreeSv"].ToString(), out VSTFS);
                            FreeServiceAmount = VFS;
                            ServiceAmountToPrecentDiscount = VSTD;
                            ServiceAmountToGitGift = VSTFS;
                            ServiceAmountToDiscountValue = ServAmountToDicAmont;
                            DiscntAmnt = DisAoumt;

                            IsCFreeSCondtionAvalible = Convert.ToBoolean(dr["IsCtFreeServiceCondOrExp"].ToString());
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
        public DataTable GetAllFeaturePartnership()
        {
            string str = "Select * from tblPartnershipType left join " +
                " tblFeaturePartnership on IdPartner=Ps_ID ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    dataAdapter.Fill(dt);
                    foreach (DataColumn c in dt.Columns)
                    {
                        c.ColumnMapping = MappingType.Hidden;
                    }
                    dt.Columns["Ps_Id"].ColumnMapping = MappingType.Element;
                    dt.Columns["Ps_NamePart"].ColumnMapping = MappingType.Element;
                    dt.Columns["Ps_CostPart"].ColumnMapping = MappingType.Element;
                    dt.Columns["DiscountValue%"].ColumnMapping = MappingType.Element;
                    dt.Columns["DiscountValueAmount"].ColumnMapping = MappingType.Element;
                    dt.Columns["CountFreeServese"].ColumnMapping = MappingType.Element;
                    dt.Columns["CtFreeServesconditional"].ColumnMapping = MappingType.Element;
                    dt.Columns["ConditionalFSerVes"].ColumnMapping = MappingType.Element;
                    dt.Columns["ExpiredForMonth"].ColumnMapping = MappingType.Element;
                    dt.Columns["ValueFreeServies"].ColumnMapping = MappingType.Element;
                    dt.Columns["ValueServicesToDiscount"].ColumnMapping = MappingType.Element;
                    dt.Columns["ValueServicesToFreeSv"].ColumnMapping = MappingType.Element;
                    dt.Columns["IsCtFreeServiceCondOrExp"].ColumnMapping = MappingType.Element;
                    dt.Columns["ValueServiceToDiscAmount"].ColumnMapping = MappingType.Element;
                    dt.Columns["Ps_Id"].ColumnName = "كود الاشتراك";
                    dt.Columns["Ps_NamePart"].ColumnName = "اسم الاشتراك";
                    dt.Columns["Ps_CostPart"].ColumnName = "التكلفة";
                    dt.Columns["DiscountValue%"].ColumnName = "قيمة نسبة الخصم";
                    dt.Columns["DiscountValueAmount"].ColumnName = "قيمة الخصم";
                    dt.Columns["CountFreeServese"].ColumnName = "خدمات مجانية متاحة";
                    dt.Columns["CtFreeServesconditional"].ColumnName = "خدمات مجانية مشروطة";
                    dt.Columns["ConditionalFSerVes"].ColumnName = "شرط الخدمات";
                    dt.Columns["ExpiredForMonth"].ColumnName = "صلاحية الاشتراك";
                    dt.Columns["ValueFreeServies"].ColumnName = "قيمة الخدمة المجانية";
                    dt.Columns["ValueServicesToDiscount"].ColumnName = "قيمة الخدمة المستحقة لنسبة الخصم";
                    dt.Columns["ValueServicesToFreeSv"].ColumnName = "قيمة الخدمة للحصول على خدمة مجانية";
                    dt.Columns["IsCtFreeServiceCondOrExp"].ColumnName = "اعتماد عدد خدمات مجانية مشروطة";
                    dt.Columns["ValueServiceToDiscAmount"].ColumnName = "قيمة الخدمة المستحقة للخصم";
                    return dt;
                }
            }
               
        }
        #endregion Get Data Partner
        public Boolean ZeroUpdateCounterFreeService(int Custmer)
        {
            string str = "update tblCounterFreeServices   Set  CF_CounterFreeServices =0 " +
                " where CF_IdCustmer = @Id ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@Id", Custmer);
                bool TypePart;
                try
                {
                    cmd.ExecuteNonQuery();
                    TypePart = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    TypePart = false;
                }
                return TypePart;

            }
        }
        public Boolean ZeroUpdateCounterServiceCondition(int Custmer)
        {
            string str = "update tblCounterServicesCondition  " +
                " Set  [Counter] =0 " +
                " where Id_Custmer = @Id ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@Id", Custmer);
                bool TypePart;
                try
                {
                    cmd.ExecuteNonQuery();
                    TypePart = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    TypePart = false;
                }
                return TypePart;
            }
                
        }
        public Boolean DeleteFreeService(int Custmer)
        {
            string str = "Delete From tblFreeServec  where Fs_IdCustmer = @Id ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@Id", Custmer);
                bool TypePart;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    TypePart = true;
                    ZeroUpdateCounterFreeService(Custmer);
                    ZeroUpdateCounterServiceCondition(Custmer);
                    UpdatePartnershipCustmerForDel(Custmer);
                    UpdatePartnershipDel(Custmer);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    TypePart = false;
                }
                return TypePart;
            }
               
        }
        public Boolean updatePartnership()
        {
            string str = "UPDATE [dbo].[tblPartnerships]   SET [Part_IdCustmer] = @IdCustmer ,[Part_IdPartnerType] = @IdType "+
             ",[Part_Date] = @Date,[Part_RenewDate] = @RenewDate,[Part_PayedValue] = @Value "+
             " ,[Part_ModifyBy]=@user , [Part_ModifyDate]=GetDate()  WHERE part_ID=@id";
            bool result = false;
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                try
                {
                    cmd.Parameters.AddWithValue("@IdCustmer", CustmerId);
                    cmd.Parameters.AddWithValue("@IdType", TypePartner);
                    cmd.Parameters.AddWithValue("@Date", Convert.ToDateTime(DatePart));
                    cmd.Parameters.AddWithValue("@RenewDate", Convert.ToDateTime(RenewPart));
                    cmd.Parameters.AddWithValue("@Value", CostPartner);
                    cmd.Parameters.AddWithValue("@id", IdPartner);
                    cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    result = true;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
                return result;
            }
               
        }
        #region To Clear Partinership 
        public Boolean UpdatePartnershipCustmerForDel(int Custmer)
        {
            string str = "update [CUSTMER]  " +
                " Set  IsSubscrptionOK =0 " +
                " where Id = @Id ";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@Id", Custmer);
                bool TypePart;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    TypePart = true;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    TypePart = false;
                }
                return TypePart;
            }
        }
        public Boolean UpdatePartnershipDel(int Custmer)
        {
            string str = "update [tblPartnerships]   Set  Part_IsAvailable =0 " +
                " where Part_IdCustmer = @Id and Part_IsAvailable =1";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@Id", Custmer);
                bool TypePart;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    TypePart = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    TypePart = false;
                }
                return TypePart;
            }
              
        }
        public void ClearPartTblCustmer(int IDCustomer)
        {
            string sql= "update CUSTMER set IsSubscrptionOK = 0 where IsSubscrptionOK=1 and  DateRenewPartner<GETDATE() and Id=@idCustmer ";
            using (SqlCommand cmd = new SqlCommand(sql, LocalCon))
            {
                cmd.Parameters.AddWithValue("@idCustmer", IDCustomer);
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
        public void ClearPartTblPartner(int IdCustomer)
        {
            string sql = "update tblPartnerships set Part_IsAvailable=0 where Part_RenewDate <GETDATE() and Part_IdCustmer =@idCustomer";
            using (SqlCommand cmd = new SqlCommand(sql, LocalCon))
            {
                cmd.Parameters.AddWithValue("@idCustomer", IdCustomer);
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch
                {

                }

            }
        }
        public void ClearCounterPartner(int IdCustomer)
        {
            string sql = "UPDATE [dbo].[tblCounterServicesCondition]  SET  [Counter] = 0    ,[CounterForDiscount] =0 where [ID_Custmer] =@ID";
            using (SqlCommand cmd = new SqlCommand(sql, LocalCon))
            {
                cmd.Parameters.AddWithValue("@id", IdCustomer);
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch
                {

                }
            }
        }
        #endregion
        public Boolean UpdateTypePatner(int Id)
        {
            string Str = "Update [tblPartnershipType] Set [Ps_NamePart]=@name ,[Ps_CostPart]=@cost  " +
                " where Ps_Id=@id";
            using (SqlCommand command = new SqlCommand(Str, LocalCon))
            {

                command.Parameters.AddWithValue("@name", NamePart);
                command.Parameters.AddWithValue("@Cost", CostPartner);
                command.Parameters.AddWithValue("@id", Id);

                bool Result = false;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    command.ExecuteNonQuery();
                    Result = true;

                }
                catch (Exception ex)
                {
                    Result = false;
                    MessageBox.Show(ex.Message);
                }
                return Result;
            }
        }
        public Boolean UpdateFeaturePartner(int Partner)
        {
            string str = "Update [dbo].[tblFeaturePartnership] SET " +
                "[DiscountValue%]=@DicPercent,[DiscountValueAmount]=@DicAmount,[CountFreeServese]=@ContFreeSev" +
                ",[CtFreeServesconditional]=@ContGift,[ConditionalFServes]=@ConServForGift" +
           ",[ExpiredForMonth]=@Exp,[ValueFreeServies]=@VFreeServ,[ValueServicesToDiscount]=@VServToDic" +
           ",[ValueServicesToFreeSv]=@VServtoFreeSv,[ValueServiceToDiscAmount]=@VSerDicAmot" +
           ",[IsCtFreeServiceCondOrExp]=@IsContGift,[ModifyBy]=@user,[ModifyDate]=Getdate()" +
          " where IdPartner=@PartId ";

            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@PartId", Partner);
                cmd.Parameters.AddWithValue("@id", MaxPart());
                cmd.Parameters.AddWithValue("@DicPercent", DiscountPrecent);
                cmd.Parameters.AddWithValue("@DicAmount", DiscntAmnt);
                cmd.Parameters.AddWithValue("@ContFreeSev", CountFreeServices);
                cmd.Parameters.AddWithValue("@ContGift", CountFreeServiceConditional);
                cmd.Parameters.AddWithValue("@ConServForGift", CountServiceToGetGiftCondtion);
                cmd.Parameters.AddWithValue("@Exp", ExpiredPartner);
                cmd.Parameters.AddWithValue("@VFreeServ", FreeServiceAmount);
                cmd.Parameters.AddWithValue("@VServToDic", ServiceAmountToPrecentDiscount);
                cmd.Parameters.AddWithValue("@VServtoFreeSv", ServiceAmountToGitGift);
                cmd.Parameters.AddWithValue("@VSerDicAmot", ServiceAmountToDiscountValue);
                cmd.Parameters.AddWithValue("@IsContGift", IsCFreeSCondtionAvalible);
                cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                bool Result;
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    Result = true;
                }
                catch (Exception ex)
                {
                    Result = false;
                    MessageBox.Show(ex.Message);
                }
                return Result;
            }
               
        }
        public Boolean DelPartnership()
        {
            string str = "DELETE FROM [dbo].[tblPartnerships]  WHERE  part_ID = @id";
            bool result = false;
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                try
                {
                    cmd.Parameters.AddWithValue("@id", IdPartner);

                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    result = true;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
                return result;

            }

        }
        public Boolean InsertExpensWhenDelorUpdate(decimal cost)
        {
            string str = "Insert into  tblExpenses (E_Itemid,E_dateExp,E_Value,E_CreateBy,E_CreateDate,E_ShiftID) " +
            "Values ((select Et_id from tblExpensesItems where Et_NameA like '%مردودات اشتراكات'),getdate()" +
            ",@value,@user,GETDATE(),@shift)";
            bool result = false;
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                cmd.Parameters.AddWithValue("@value", cost);
                cmd.Parameters.AddWithValue("@user", User.CurrentUserID);
                cmd.Parameters.AddWithValue("@shift", User.CurrentUserShiftID);
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                        LocalCon.Open();
                    cmd.ExecuteNonQuery();
                    result = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    result = false;
                }
                return result;
            }
                
        }
        #region Query 
        public DataTable GetStatePart()
        {
            string str = "Select * from tblPartnershipType";
            using (SqlCommand cmd = new SqlCommand(str, LocalCon))
            {
                using(SqlDataAdapter SDAp = new SqlDataAdapter(cmd))
                {
                    DataTable DT = new DataTable();
                    SDAp.Fill(DT);
                    foreach (DataColumn col in DT.Columns)
                    {
                        col.ColumnMapping = MappingType.Hidden;
                    }
                    DT.Columns["Ps_ID"].ColumnMapping = MappingType.Element;
                    DT.Columns["Ps_NamePart"].ColumnMapping = MappingType.Element;
                    DT.Columns["Ps_ID"].ColumnName = "الكود";
                    DT.Columns["Ps_NamePart"].ColumnName = "نوع الاشتراك";
                    return DT;
                }
            }
                
            
        }

        public DataTable GetQauryPartner(DateTime Dt_From,DateTime Dt_To,int CustmerID ,int PartnerID)
        {
            using (SqlCommand cmd = new SqlCommand("[spGetQauryPartner]", LocalCon))
            {
                // GetServrseForDateToTaskWorker
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter Param_From = new SqlParameter("@From", SqlDbType.DateTime);
                SqlParameter Param_To = new SqlParameter("@To", SqlDbType.DateTime);

                Param_From.Value = new DateTime(Dt_From.Year, Dt_From.Month, Dt_From.Day, 00, 00, 00);
                Param_To.Value = new DateTime(Dt_To.Year, Dt_To.Month, Dt_To.Day, 23, 59, 59);

                cmd.Parameters.Add(Param_From);
                cmd.Parameters.Add(Param_To);
                if (CustmerID > 0) cmd.Parameters.AddWithValue("@CustmerID", CustmerID);
                if (PartnerID > 0) cmd.Parameters.AddWithValue("@TypePart", PartnerID);
                DataTable dt = new DataTable();
                try
                {
                    if (LocalCon.State == ConnectionState.Closed)
                    {
                        LocalCon.Open();
                    }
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
        #endregion Query
    }
}
