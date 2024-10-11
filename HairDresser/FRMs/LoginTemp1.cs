using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using HairDresser.Classes;
using Microsoft.VisualBasic;


namespace HairDresser.FRMs
{
    public partial class LoginTemp1 : Form
    {
        public LoginTemp1()
        {
            _lang = Properties.Settings.Default.Lang;
            //Thread.CurrentThread.CurrentUICulture
            //   = new System.Globalization.CultureInfo(_lang);
            
            InitializeComponent();

            login1.LoginClick += new EventHandler(Login_click);
           
            login1.ExitApp = true;

        }
        public string _lang;

        public bool ApprovedUser { get; set; }
        // public object DateAndTime { get; private set; }
        //  public object DateDiff { get; private set; }
        FrmActivate1 ctv = new FrmActivate1();

        private void login1_Load(object sender, EventArgs e)
        {
            this.AcceptButton = login1.LoginButton;
            this.CancelButton = login1.CancelButton;
            if (Properties.Settings.Default.Actavation == false)
            {
                DateTime FristD;
                DateTime.TryParse(Properties.Settings.Default.FristDate, out FristD);
                if (Properties.Settings.Default.FristDate == "01/01/0001")
                {
                    string FrDate;
                    FrDate = Properties.Settings.Default.FristDate;
                    MessageBox.Show(FrDate);
                    Properties.Settings.Default.FristDate = DateTime.Now.ToShortDateString();
                    Properties.Settings.Default.Save();
                    // MessageBox.Show(Properties.Settings.Default.FristDate);
                }
                else if (Properties.Settings.Default.FristDate == "01/01/9999")
                {
                    // MessageBox.Show("01/01/9999" + Properties.Settings.Default.FristDate);
                    ctv.ShowDialog();
                    
                    Application.Exit();
                    return;
                }
                else if (Simulate.DateDiff(Simulate.DateInterval.Day, FristD, DateTime.Now.Date) > 3)
                {
                   // MessageBox.Show(" انتهت فترة التجربة للبرنامج هل تريد شراء البرنامج ؟");

                    Properties.Settings.Default.FristDate = "01/01/9999";
                    Properties.Settings.Default.Save();

                }
                else
                {
                    //MessageBox.Show(Properties.Settings.Default.FristDate+"the frist");
                    // Application.Exit();
                }
            }
            else
            {

            }
        }
        private void Login_click(object sender, EventArgs e)
        {
            if (login1.Logedin)
            {
                //  AUI();
                if(login1.cmb_Language.Text=="اختر لغة" || login1.cmb_Language.Text== "Choose Language")
                {
                    MessageBox.Show("أختر لغة البرنامج المستخدمة");
                    return;
                }else if (login1.cmb_Language.Text == "العربية" || login1.cmb_Language.Text=="Arabic")
                {
                    Properties.Settings.Default.Lang = "ar-eg";
                    Properties.Settings.Default.Save();
                    ApprovedUser = true;
                    this.Close();
                }
                else if (login1.cmb_Language.Text== "الانجليزية" || login1.cmb_Language.Text=="English")
                {
                    Properties.Settings.Default.Lang = "en";
                    Properties.Settings.Default.Save();
                    ApprovedUser = true;
                    this.Close();
                }
                        

               
            }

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
