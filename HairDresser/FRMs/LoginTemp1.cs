using System;
using System.Windows.Forms;
using HairDresser.Classes;

namespace HairDresser.FRMs
{
    public partial class LoginTemp1 : Form
    {
        public string _lang;
        public bool ApprovedUser { get; set; }

        public LoginTemp1()
        {
            InitializeComponent();
            _lang = Properties.Settings.Default.Lang;

            login1.LoginClick += new EventHandler(Login_click);
            login1.ExitApp = true;
        }

        private void login1_Load(object sender, EventArgs e)
        {
            this.AcceptButton = login1.LoginButton;
            this.CancelButton = login1.CancelButton;

            // فحص ترخيص/تفعيل البرنامج
            CheckAppLicensing();
        }

        private void CheckAppLicensing()
        {
            // إذا كان البرنامج مفعلاً بنجاح، لا نقوم بأي فحص
            if (Properties.Settings.Default.Actavation) return;

            string firstDateStr = Properties.Settings.Default.FristDate;

            // 1. الحالة الأولى: تسجيل أول يوم تشغيل للبرنامج
            if (string.IsNullOrEmpty(firstDateStr) || firstDateStr == "01/01/0001")
            {
                Properties.Settings.Default.FristDate = DateTime.Now.Date.ToString("yyyy-MM-dd");
                Properties.Settings.Default.Save();
                return;
            }

            // 2. الحالة الثانية: انتهاء فترة التجربة المحددة سابقاً
            if (firstDateStr == "01/01/9999")
            {
                RequireActivation();
                return;
            }

            // 3. الحالة الثالثة: حساب الأيام المنقضية
            if (DateTime.TryParse(firstDateStr, out DateTime firstDate))
            {
                int daysPassed = (DateTime.Now.Date - firstDate.Date).Days;

                // حماية بسيطة: لو رجع العميل تاريخ الجهاز للخلف
                if (daysPassed < 0)
                {
                    MessageBox.Show("تم التلاعب بتاريخ الجهاز! يرجى ضبط التاريخ الصحيح.", "خطأ في النظام", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    RequireActivation();
                    return;
                }

                // تجاور فترة المسموح بها (أكثر من 3 أيام)
                if (daysPassed > 7)
                {
                    Properties.Settings.Default.FristDate = "01/01/9999";
                    Properties.Settings.Default.Save();

                    RequireActivation();
                }
            }
        }

        private void RequireActivation()
        {
            MessageBox.Show("انتهت الفترة التجريبية للبرنامج، يرجى التواصل مع المطور للتفعيل.", "تنبيه التفعيل", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            using (FrmActivate1 ctv = new FrmActivate1())
            {
                ctv.ShowDialog();
            }

            // إعادة الفحص بعد إغلاق شاشة التفعيل
            if (!Properties.Settings.Default.Actavation)
            {
                Application.Exit();
            }
        }

        private void Login_click(object sender, EventArgs e)
        {
            if (!login1.Logedin) return;

            string selectedLang = login1.cmb_Language.Text;

            if (selectedLang == "اختر لغة" || selectedLang == "Choose Language" || string.IsNullOrWhiteSpace(selectedLang))
            {
                MessageBox.Show("أختر لغة البرنامج المستخدمة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (selectedLang == "العربية" || selectedLang == "Arabic")
            {
                Properties.Settings.Default.Lang = "ar-eg";
            }
            else if (selectedLang == "الانجليزية" || selectedLang == "English")
            {
                Properties.Settings.Default.Lang = "en";
            }

            Properties.Settings.Default.Save();
            ApprovedUser = true;
            this.Close();
        }

        private void frmLogin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Escape)
                this.Close();
        }

        private void LoginTemp1_Load(object sender, EventArgs e)
        {
        }
    }
}