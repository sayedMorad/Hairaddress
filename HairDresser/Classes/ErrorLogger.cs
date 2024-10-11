using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HairDresser.Classes
{
    public static class ErrorLogger
    {
        private static readonly string logFilePath = "ErrorLog.txt"; // مسار ملف تسجيل الأخطاء

        public static void LogError(string message)
        {
            try
            {
                // صياغة الرسالة مع التاريخ والوقت
                string logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}: {message}{Environment.NewLine}";

                // كتابة الرسالة إلى ملف النصوص
                System.IO.File.AppendAllText(logFilePath, logMessage);
            }
            catch (Exception ex)
            {
                // إذا حدث خطأ أثناء تسجيل الأخطاء، يمكن التعامل معه هنا
                Console.WriteLine("Error while logging: " + ex.Message);
            }
        }
    }
}
