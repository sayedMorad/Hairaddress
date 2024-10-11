using HairDresser.Classes;
using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;

public class EmailSender
{
    public static void SendEmail(string recipientEmail, string subject, string body)
    {
        // قراءة البيانات من ملف الإعدادات
        string senderEmail = ConfigurationManager.AppSettings["SMTP_Email"];
        string encryptedPassword = ConfigurationManager.AppSettings["EncryptedPassword"];
        string smtpServer = ConfigurationManager.AppSettings["SMTP_Host"];
        int smtpPort = int.Parse(ConfigurationManager.AppSettings["SMTP_Port"]);
        //zwee oxol pbzm krra
        // فك تشفير كلمة المرور
        string senderPassword = EncryptionHelper.Decrypt(encryptedPassword);

        try
        {
            // إعداد البريد الإلكتروني
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(senderEmail);
            mail.To.Add(recipientEmail);
            mail.Subject = subject;
            mail.Body = body;

            // إعداد خادم SMTP
            SmtpClient smtpClient = new SmtpClient(smtpServer, smtpPort);
            smtpClient.Credentials = new NetworkCredential(senderEmail, senderPassword);
            smtpClient.EnableSsl = true; // تفعيل التشفير

            // إرسال البريد الإلكتروني
            smtpClient.Send(mail);
            Console.WriteLine("تم إرسال البريد الإلكتروني بنجاح!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("حدث خطأ أثناء إرسال البريد الإلكتروني: " + ex.Message);
        }
    }
}