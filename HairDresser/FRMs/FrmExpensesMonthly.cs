using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using HairDresser.rpt;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace HairDresser.FRMs
{
    public partial class FrmExpensesMonthly : Form
    {
        public FrmExpensesMonthly()
        {
            InitializeComponent();
        }
        Classes.Expenses clsExp = new Classes.Expenses();
        Classes.Reports clsReport = new Classes.Reports();
        DataTable LoadData = new DataTable();


        private void LoadRequestedData(object obj)
        {
            Control ctrl = (Control)obj;

            //Classes.RentPayment clsRentPayment = new Classes.RentPayment();
            LoadData = clsExp.GetExpensesForPriod(dTPFrom.Value, dTPTo.Value);

            ctrl.Invoke((MethodInvoker)delegate
            {
                DGV_data.DataSource = LoadData;
                if (DGV_data.Rows.Count > 0)
                {
                    DGV_data.Columns[0].Visible = false;
                    DGV_data.Columns[1].Visible = false;
                    DGV_data.Columns[4].Visible = false;
                }


                //imgLoading.Visible = false;
                CalcTotal();
            });



        }
        void CalcTotal()
        {
           // int _No = 0;
            decimal _sum = 0;
            int value_index = LoadData.Columns["Value"].Ordinal;
            for (int i = 0; i < DGV_data.Rows.Count; i++)
            {
                decimal value = 0;
                decimal.TryParse(DGV_data.Rows[i].Cells[value_index].Value.ToString(), out value);
                _sum = _sum + value;
            }
            lblNo.Text = DGV_data.Rows.Count.ToString();
            lblValue.Text = _sum.ToString();

        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {

            // DGV_data.DataSource = clsExp.GetExpensesForPriod();
            Thread th = new Thread(LoadRequestedData);
            th.Start(this);
            btnPrint.Enabled = true;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            
                try
                {
                    this.Cursor = Cursors.WaitCursor;

                    // إنشاء التقرير والنوافذ
                    rpt.CryExpenses MyReport = new rpt.CryExpenses();
                    rpt.FrmReportView frmCrystal = new rpt.FrmReportView();
                    DS.ExpensesDs DsExpResours = new DS.ExpensesDs();

                    // جلب البيانات
                    DataTable dt = clsExp.GetExpensesForPriod(dTPFrom.Value, dTPTo.Value);

                    if (dt == null || dt.Rows.Count == 0)
                    {
                        MessageBox.Show("لا توجد بيانات للطباعة في الفترة المحددة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // استيراد البيانات إلى DataSet
                    foreach (DataRow dr in dt.Rows)
                    {
                        DsExpResours.Tables["TExpenses"].ImportRow(dr);
                    }

                    // تخصيص النصوص في التقرير
                    CrystalDecisions.CrystalReports.Engine.TextObject objTAmount =
                        (TextObject)MyReport.ReportDefinition.Sections[2].ReportObjects["TxtFrom"];
                    objTAmount.Text = "مصروفات الفترة من: " + dTPFrom.Value.ToShortDateString();

                    CrystalDecisions.CrystalReports.Engine.TextObject objToDate =
                        (TextObject)MyReport.ReportDefinition.Sections[2].ReportObjects["TxtTo"];
                    objToDate.Text = "إلى: " + dTPTo.Value.ToShortDateString();

                    // إعداد مصدر البيانات للتقرير
                    MyReport.SetDataSource(DsExpResours);

                    // عرض التقرير
                    frmCrystal.cryRptVeiw.ReportSource = MyReport;
                    frmCrystal.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء طباعة التقرير: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = Cursors.Default;
                }
            
        }

        private void FrmExpensesMonthly_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        { 
                try
                {
                    // إنشاء كائن من الكلاس
                    reportExp reportGenerator = new reportExp();

                    // تحديد مسار التقرير وملف الإخراج
                    string reportPath = @"D:\MyReportMM.frx"; // مسار ملف التقرير
                    string outputPath = @"D:\MyReportMM.pdf"; // مسار ملف PDF الناتج 

                    // استدعاء الدالة لتوليد التقرير
                    reportGenerator.CreateReport(reportPath, LoadData);
                    reportGenerator.GenerateReport(reportPath, outputPath);


                    // رسالة تأكيد
                    MessageBox.Show("تم إنشاء التقرير بنجاح!");
                }
                catch (Exception ex)
                {
                    // عرض رسالة خطأ إذا حدثت مشكلة
                    MessageBox.Show("حدث خطأ: " + ex.Message);
                }
            

        }
    }
}
