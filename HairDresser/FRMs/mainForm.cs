using HairDresser.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using UserControls;
using HairDresser.UC;
using Microsoft.VisualBasic.Logging;
using System.Configuration;

namespace HairDresser.FRMs
{
    public partial class mainForm : Form
    {
        private static mainForm FrmM;
        public SqlConnection LocalCon;
        static void FrmM_FormClosed(object sender, FormClosedEventArgs e)
        {
            FrmM = null;
        }
        public static mainForm GetFrmProjects
        {
            get
            {
                
                if (FrmM == null)
                {

                    FrmM = new mainForm();                    
                    FrmM.FormClosed += new FormClosedEventHandler(FrmM_FormClosed);

                }
                return FrmM;
            }
        }
        public mainForm()
        {
           
                Thread.CurrentThread.CurrentUICulture
               = new System.Globalization.CultureInfo(Properties.Settings.Default.Lang);           
            InitializeComponent();
        }
       
        private void ApplyResources(ComponentResourceManager resources, Control.ControlCollection ctls)
        {
            foreach (Control ctl in ctls)
            {
                resources.ApplyResources(ctl, ctl.Name);
                ApplyResources(resources, ctl.Controls);
            }
        }
        Classes.Box clsBox = new Classes.Box();
        private void button3_Click(object sender, EventArgs e)
        {
            DataTable dt = clsBox.GetBoxsOpened();
            try
            {
                 TaskScheduler.Instance.ScheduleTask(12, 04, 0.00417,
                    () =>{
                            Debug.WriteLine("task1: " + DateTime.Now);
                        //here write the code that you want to schedule
                        string path= @"C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\Backup";
                        LocalCon = User.CurrentSqlConn;
                        if (path != string.Empty)
                        {
                            string Day = DateTime.Now.ToShortDateString();
                            Day = Day.Replace("/", "-");
                            string timenow = DateTime.Now.ToLongTimeString();
                            timenow = timenow.Replace(":", "-");
                            string fileName = path + "\\HairDresser " + Day + " " + timenow;
                            string sqlString = "Backup Database HairDresserDB to disk='" + fileName + ".bak'";
                            SqlCommand command = new SqlCommand(sqlString, LocalCon);
                            if (LocalCon.State == ConnectionState.Closed)
                                LocalCon.Open();
                            command.ExecuteNonQuery();                           

                        }
                        
                    });
                if (dt != null)
                {
                    string _message="",_tital ="";

                    if (Properties.Settings.Default.Lang == "ar-eg")
                    {
                        _message = "هناك درج مفتوح هل تريد اغلاقه ؟" + "\n" + "ملحوظة : لن يستطيع المستخدم التالي فتح درج طالما درجك مفتوح ";
                        _tital = "تنبية";
                    }
                    else if (Properties.Settings.Default.Lang == "en")
                    {
                        _message = "There are openning box , Do you want close it ?" + "\n" + "Notes : The next user cannot open the box if you leave it openning . ";
                        _tital = "Attention";
                    }
                       
                    if (MessageBox.Show(_message, _tital, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        NewShift1 frmShift = new NewShift1();
                        frmShift.ShowDialog();
                        if (User.CurrentSqlConn.State == ConnectionState.Open)
                            User.CurrentSqlConn.Close();
                        Application.Exit();
                    }
                    else
                    {
                        if (User.CurrentSqlConn.State == ConnectionState.Open)
                            User.CurrentSqlConn.Close();

                        Application.Exit();
                    }
                }
            }
            catch
            {

            }
            finally
            {
                Application.Exit();
            }
            
           
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            FRMs.FrmListCategories asC = new FrmListCategories();
            asC.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmListProduct Frmpro = new frmListProduct();
            Frmpro.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (User.CurrentUserShiftID > 0)
            {
                  FrmPOS pos = new FrmPOS();
               // FrmPOSSourse pos = new FrmPOSSourse();
                pos.ShowDialog();
            }
            else
            {
                NewShift1 shift = new NewShift1();
                shift.ShowDialog();
            }
              
        }
        void DrawRedPoint()
        {
            GetRedPoint_MainChasher();
            if (CountRedPoint >0)
            {
                redPointDraw1.Controls.Add(btn_MainSafe, CountRedPoint);
                
                redPointDraw1.ActivateRedPoint();
            }
        }
        private void mainForm_Load(object sender, EventArgs e)
        {
           
            if (User.AdminOK!=true && User.CurrentUserLevel!=1)
            {
                //btnSetting.Enabled = false;
                //btnReturn.Enabled = false;
                button6.Visible = false;
                button12.Visible = false;
                btn_MainSafe.Enabled = false;
                btnPreviewSales.Enabled = false;
                button5.Enabled = false;
                button1.Enabled = false;
                btn_Units.Enabled = false;
                button2.Enabled = false;
                btn_Booking.Enabled = false;
                button10.Enabled = false;
                btn_CounterService.Enabled = false;
                button16.Visible = false; // اخفاء زرار التقارير عن المستخدمين
                btnReturn.Visible = false;
                label6.Visible = false;
                btnOfferSetting.Visible = false;

            }else if(User.CurrentUserLevel == 3)
            {
                btnPreviewSales.Visible = false;
                btn_ReportSales.Visible = false;
                button6.Visible = false;
                btn_ReportShifts.Visible = false; 
               // button9.Visible = false;
            }
            lblUsrName.Text = User.CurrentUserLogName;
            DrawRedPoint();


        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_Units_Click(object sender, EventArgs e)
        {
            FRMs.FrmListCategories asC = new FrmListCategories();
            asC.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FRMs.FrmPOSPrintRfilterS1 frm = new FrmPOSPrintRfilterS1();
            frm.ShowDialog();
        }

        private void btn_BoxShift_Click(object sender, EventArgs e)
        {
            NewShift1 pos = new NewShift1();
            pos.ShowDialog();
        }

        private void btn_MainSafe_Click(object sender, EventArgs e)
        {
            FrmMainBoxIncome1 frm = new FrmMainBoxIncome1();
            frm.ShowDialog();
            redPointDraw1.Controls.Clear();
            DrawRedPoint();



        }

        private void btnExpnses_Click(object sender, EventArgs e)
        {
           
            if (User.CurrentUserShiftID > 0 || User.AdminOK)
            {
                FRMs.ExpensesOLM1 frmExp = new ExpensesOLM1();
                frmExp.ShowDialog();
            }
            else
            {
                NewShift1 shift = new NewShift1();
                shift.ShowDialog();
            }
           
        }

        private void button6_Click(object sender, EventArgs e)
        {
            FrmPreviewSales sales = new FrmPreviewSales();
            sales.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (User.CurrentUserShiftID > 0 || User.AdminOK)
            {
                //FrmReturnSales frmReturn = new FrmReturnSales();
                //frmReturn.ShowDialog();
                UserControls.QRefundsReport uc = new UserControls.QRefundsReport();
                this.panel3.Controls.Add(uc);
                uc.Dock = DockStyle.Fill;
                uc.BringToFront();
                uc.Visible = true;
            }
            else
            {
                NewShift1 shift = new NewShift1();
                shift.ShowDialog();
            }
            
        }

        private void btn_Booking_Click(object sender, EventArgs e)
        {
            frmListProduct Frmpro = new frmListProduct();
            Frmpro.ShowDialog();
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            pnlSettings.Visible =! pnlSettings.Visible;

        }

        private void button8_Click(object sender, EventArgs e)
        {
            FrmRestore1 frmRestore = new FrmRestore1();
            pnlSettings.Visible = !pnlSettings.Visible;
            frmRestore.ShowDialog();

        }

        private void btnBackUp_Click(object sender, EventArgs e)
        {
            FrmBackUp1 frmback = new FrmBackUp1();
           
            pnlSettings.Visible = !pnlSettings.Visible;
            frmback.ShowDialog();

        }

        private void btnCustmer_Click(object sender, EventArgs e)
        {
            //SQLConn.adding = true;
            //SQLConn.updating = false;
            //int init = 0;
            //FRMs.FrmAddEditCustmer frmCustmer = new FrmAddEditCustmer(init);
            //frmCustmer.ShowDialog();

            FRMs.FrmPreviewCustmer frm = new FrmPreviewCustmer();
            frm.ShowDialog();

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            FrmAddUser frmUser = new FrmAddUser();
            pnlSettings.Visible = !pnlSettings.Visible;

            frmUser.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            FrmManageUser frmMngUser = new FrmManageUser();
            pnlSettings.Visible = !pnlSettings.Visible;

            frmMngUser.ShowDialog();
        }

        private void btn_Person_Click(object sender, EventArgs e)
        {
            //SQLConn.adding = true;
            //SQLConn.updating = false;
            //int init = 0;
            //FRMs.FrmAddEditCustmer frmCustmer = new FrmAddEditCustmer(init);
            //frmCustmer.ShowDialog();
            FRMs.FrmPreviewCustmer frm = new FrmPreviewCustmer();
            frm.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            //FrmPurachersAllTask.GetFrmPur.ShowDialog();
            //if (User.AdminOK)
            //{
                pnlPurchers.Visible = !pnlPurchers.Visible;
                pnl_Reports.Visible = false;
          // }


        }

        private void BtnActivity_Click(object sender, EventArgs e)
        {
            FrmActivate1 frmAct = new FrmActivate1();
            frmAct.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            FRMs.FrmConstData frmConst = new FrmConstData();
            frmConst.ShowDialog();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            

        }

        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();

        private void btnWorkerTasks_Click(object sender, EventArgs e)
        {
            try
            {
                var taskWorker = TaskWorker.GetTaskWorker;

                if (taskWorker == null)
                {
                    MessageBox.Show("لم يتم تهيئة نافذة TaskWorker بشكل صحيح.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Logger.Error("TaskWorker instance is null.");
                    return;
                }

                Logger.Info("Opening TaskWorker dialog...");
                taskWorker.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء فتح نافذة المهام: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.Error(ex, "An error occurred while opening TaskWorker dialog.");
            }
        }
        MainSafe clsMainsafe = new MainSafe();
        int CountRedPoint;
        void GetRedPoint_MainChasher()
        {            
             DataTable dt= clsMainsafe.GetAllSendToSafe();
             ////CountRedPoint = dt.Rows.Count;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            FrmSMS frmSMS = new FrmSMS();
            pnlSettings.Visible = !pnlSettings.Visible;

            frmSMS.ShowDialog();

        }

        private void button13_Click(object sender, EventArgs e)
        {
            UC.PartnerShipFeatures uc = new UC.PartnerShipFeatures();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;

        }

        private void button14_Click(object sender, EventArgs e)
        {
            button3_Click(sender, e);

        }

        private void Button15_Click(object sender, EventArgs e)
        {
            frmDataSheift frm = new frmDataSheift();
            frm.ShowDialog();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (User.AdminOK)
            {
                pnl_Reports.Visible = !pnl_Reports.Visible;
                pnlPurchers.Visible = false;
            }
               
        }

        private void btn_ReportPartner_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QPartnerReport uc = new UserControls.QPartnerReport();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btn_ReportPurcheus_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QPurcheresReport uc = new UserControls.QPurcheresReport();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btn_ReportShifts_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QureyReportShift uc = new UserControls.QureyReportShift();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void panel3_Click(object sender, EventArgs e)
        {
            if (pnl_Reports.Visible == true)
                pnl_Reports.Visible = false;
            if (pnlPurchers.Visible == true)
                pnlPurchers.Visible = false;
        }

        private void btn_CounterService_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QuaryCounterServ uc = new UserControls.QuaryCounterServ();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btn_ReportCuctmer_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QureyR_Custmer uc = new UserControls.QureyR_Custmer();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btn_ReportSales_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QureyReportSales uc = new UserControls.QureyReportSales();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btn_ReportRetuen_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QRefundsReport uc = new UserControls.QRefundsReport();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btn_ReportBank_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QureyReportBank uc = new UserControls.QureyReportBank();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btn_ReportInbility_Click(object sender, EventArgs e)
        {
            pnlInbility.Visible = !pnlInbility.Visible; 
        }

        private void btn_ReportPayedBefore_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QureyReportPayedBefore uc = new UserControls.QureyReportPayedBefore();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btn_OtherIncome_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QIncomeReport uc = new UserControls.QIncomeReport();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btnPurAddPurs_Click(object sender, EventArgs e)
        {
            FrmPrucherAppLibary frmAdd = new FrmPrucherAppLibary();
            frmAdd.ShowDialog();
        }

        private void btnPurAddVander_Click(object sender, EventArgs e)
        {
            pnlPurchers.Visible = !pnlPurchers.Visible;
            frmToPreviewGrid frmSource = new frmToPreviewGrid();
            AddSuppliers ucAll = new AddSuppliers();
            frmSource.pnlSource.Controls.Add(ucAll);
            frmSource.lblTitle.Text = "إضافة مورد";
            ucAll.Dock = DockStyle.Fill;
            ucAll.BringToFront();
            ucAll.Visible = true;
            frmSource.ShowDialog();

        }

        private void btnPurOMwith_Click(object sender, EventArgs e)
        {
            pnlPurchers.Visible = !pnlPurchers.Visible;
            frmToPreviewGrid frmSource = new frmToPreviewGrid();
            AddWithDrawOM ucAll = new AddWithDrawOM();
            frmSource.pnlSource.Controls.Add(ucAll);
            frmSource.lblTitle.Text = "صرف مواد التشغيل";
            ucAll.Dock = DockStyle.Fill;
            ucAll.BringToFront();
            ucAll.Visible = true;
            frmSource.ShowDialog();
        }

        private void btnPurPreviewPur_Click(object sender, EventArgs e)
        {
            pnlPurchers.Visible = !pnlPurchers.Visible;
            Purcheres clsPur = new Purcheres();
            frmToPreviewGrid frmSource = new frmToPreviewGrid();
            ExpGrid ucAll = new ExpGrid();
            ucAll.FormName = ExpGrid.TargetName.Purchases;
            frmSource.pnlSource.Controls.Add(ucAll);
            frmSource.lblTitle.Text = "عرض المشتريات";
            DataTable dt = clsPur.GetAll();
            if (dt.Columns.Contains("الكود"))
            {
                dt.Columns["الكود"].ColumnMapping = MappingType.Hidden;
            }
            ucAll.SetLoadData(dt);
            ucAll.Dock = DockStyle.Fill;
            ucAll.BringToFront();
            ucAll.Visible = true;
            frmSource.ShowDialog();
        }

        private  void btnPurPraviewOMwith_Click(object sender, EventArgs e)
        {
            pnlPurchers.Visible = !pnlPurchers.Visible;
           
            frmToPreviewGrid frmSource = new frmToPreviewGrid();
            ExpGrid ucAll = new ExpGrid();
            ucAll.FormName = ExpGrid.TargetName.OperatingMaterial;
            frmSource.pnlSource.Controls.Add(ucAll);
            frmSource.lblTitle.Text = "عرض مواد التشغيل";
            
            ucAll.Dock = DockStyle.Fill;
            ucAll.BringToFront();
            ucAll.Visible = true;
            ucAll.LoadRequestedDataAsync();
            
            frmSource.ShowDialog();
        }

        private void btnPurPraviewOM_Click(object sender, EventArgs e)
        {
            
            pnlPurchers.Visible = !pnlPurchers.Visible;

            frmToPreviewGrid frmSource = new frmToPreviewGrid();
            QueryOperationMaterialWithDraw ucAll = new QueryOperationMaterialWithDraw();
          
            frmSource.pnlSource.Controls.Add(ucAll);
            frmSource.lblTitle.Text = "استعلام عن المواد المصروفة";

            ucAll.Dock = DockStyle.Fill;
            ucAll.BringToFront();
            ucAll.Visible = true;
          
            frmSource.ShowDialog();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_rptPrintVoice_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QureyReportPrintVoice uc = new UserControls.QureyReportPrintVoice();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btnTransfar_Click(object sender, EventArgs e)
        {
            pnlPurchers.Visible = !pnlPurchers.Visible;
            FRMs.TransfarMaterial frmTrans = new TransfarMaterial();
            frmTrans.ShowDialog();
        }

        private void btnOfferSetting_Click(object sender, EventArgs e)
        {
            //pnlPurchers.Visible = !pnlPurchers.Visible;
            FRMs.FrmOfferSetting frmOffers = new FrmOfferSetting();
            frmOffers.ShowDialog();
        }

        private void btnRptSalesProducts_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QureySalesProduct uc = new UserControls.QureySalesProduct();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btnVATreport_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QueryVAT uc = new UserControls.QueryVAT();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btn_DepoditBank_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QureyReportDepoditBank uc = new UserControls.QureyReportDepoditBank();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btnInability_Click(object sender, EventArgs e)
        {
            pnlInbility.Visible = !pnlInbility.Visible;
            UserControls.QureyReportInibility uc = new UserControls.QureyReportInibility();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btnNewRptInability_Click(object sender, EventArgs e)
        {
            pnlInbility.Visible = !pnlInbility.Visible;
            UserControls.QureyReportInibilityNew uc = new UserControls.QureyReportInibilityNew();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        private void btnWorkerService_Click(object sender, EventArgs e)
        {
            pnl_Reports.Visible = !pnl_Reports.Visible;
            UserControls.QuaryCounterWorker uc = new UserControls.QuaryCounterWorker();
            this.panel3.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }
    }
}  