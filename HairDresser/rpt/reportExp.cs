using FastReport;
using FastReport.Data;
using System;
using System.Collections.Generic;
using System.IO;
using FastReport.Export.PdfSimple;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HairDresser.rpt
{
    internal class reportExp
    {
           
        
            public void CreateReport(string reportPath, DataTable table)
            {
                // إنشاء كائن التقرير
                Report report = new Report();

                // إنشاء صفحة جديدة للتقرير
                var page = new ReportPage();
                report.Pages.Add(page);

                // إضافة عنوان إلى التقرير
                var titleBand = new ReportTitleBand();
                page.Bands.Add(titleBand);

                var textObject = new TextObject();
                textObject.Bounds = new System.Drawing.RectangleF(0, 0,200, 60);
                textObject.Text = "!";
                titleBand.Objects.Add(textObject);
            


            // تسجيل مصدر البيانات في التقرير
            report.RegisterData(table, "MyData");

                // إضافة جدول إلى التقرير
                var dataBand = new DataBand();
                page.Bands.Add(dataBand);

                var dataText = new TextObject();
                dataText.Bounds = new System.Drawing.RectangleF(0, 0, 200, 30);
                dataText.Text = "[MyData.NameExp]";
                dataBand.Objects.Add(dataText);
                // حفظ التقرير
                 report.Save(reportPath);

                // رسالة تأكيد
                Console.WriteLine("تم إنشاء التقرير وحفظه في: " + reportPath);
            }

            // دالة لإنشاء التقرير وتصديره إلى PDF
            public void GenerateReport(string reportPath, string outputPath)
            {
                try
                {
                    // إنشاء كائن التقرير
                    Report report = new Report();

                    // تحميل التقرير
                    report.Load(reportPath);

                    // إعداد التقرير
                    report.Prepare();

                    // تصدير التقرير إلى PDF
                    using (FileStream fs = new FileStream(outputPath, FileMode.Create))
                    {
                        PDFSimpleExport pdfExport = new PDFSimpleExport();
                        pdfExport.Export(report, fs);
                    }

                    // فتح ملف PDF باستخدام التطبيق الافتراضي
                    System.Diagnostics.Process.Start(outputPath);

                    // إغلاق التقرير
                    report.Dispose();

                    // رسالة تأكيد
                    Console.WriteLine("تم إنشاء التقرير بنجاح!");
                }
                catch (Exception ex)
                {
                    // معالجة الأخطاء
                    Console.WriteLine("حدث خطأ أثناء إنشاء التقرير: " + ex.Message);
                }
            }

    }
}
   


