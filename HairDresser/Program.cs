using HairDresser.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace HairDresser
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            AppLogin _app = new AppLogin();
            Application.Run(_app);
        }
        private class AppLogin : ApplicationContext
        {
            FRMs.LoginTemp1 Frm1;

            //FrmMain _mainForm;

            public AppLogin()
            {
                Frm1 = new FRMs.LoginTemp1();
                Frm1.ShowDialog();
                if (Frm1.ApprovedUser)
                {
                    //  _mainForm = new FrmMain();
                    Frm1.Close();
                    FRMs.mainForm main = new FRMs.mainForm();
                    if (User.AdminOK != true && User.CurrentUserLevel != 1)
                    {
                        //main.btnSetting.Enabled = false;
                       // main.btnReturn.Enabled = false;
                        main.btn_MainSafe.Enabled = false;
                        main.btnPreviewSales.Enabled = false;
                        main.button5.Enabled = false;
                    }
                    main.Show();
                }
            }

        }
    }
}