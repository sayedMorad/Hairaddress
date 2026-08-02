using FastReport;
// أو إذا كنت تستخدم التصدير لـ PDF:
using FastReport.Export.PdfSimple;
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

                // 1. جلب البيانات من الكلاس الخاص بك
                DataTable dt = clsExp.GetExpensesForPriod(dTPFrom.Value, dTPTo.Value);

                // 2. التحقق من وجود بيانات
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للطباعة في الفترة المحددة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. إنشاء كائن التقرير FastReport
                using (Report report = new Report())
                {
                    // مسار ملف التقرير (.frx)
                    string reportPath = @"D:\MyReportMM.frx";
                    report.Load(reportPath);

                    // 4. ربط البيانات
                    report.RegisterData(dt, "TExpenses");

                    // 5. تمرير النصوص والتواريخ للتقرير
                    report.SetParameterValue("TxtFrom", "مصروفات الفترة من: " + dTPFrom.Value.ToShortDateString());
                    report.SetParameterValue("TxtTo", "إلى: " + dTPTo.Value.ToShortDateString());

                    // 6. تحضير التقرير
                    report.Prepare();

                    // 7. تصدير التقرير لملف PDF مؤقت وفتحه للمستخدم
                    string tempPdfPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ExpensesReport.pdf");

                    FastReport.Export.PdfSimple.PDFSimpleExport pdfExport = new FastReport.Export.PdfSimple.PDFSimpleExport();
                    report.Export(pdfExport, tempPdfPath);

                    // 8. فتح ملف الـ PDF تلقائياً (يعمل كمعاينة مريحة للعميل ويمكنه الطباعة منها مباشرة)
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(tempPdfPath) { UseShellExecute = true });
                }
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
