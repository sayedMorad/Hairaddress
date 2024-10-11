using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HairDresser.Classes;
using HairDresser.Properties;
using System.Threading;

namespace UserControls
{
    public partial class Login : UserControl
    {
        User _currentUser = new User();

        public Login()
        {
           
            InitializeComponent();
        }

        public event EventHandler LoginClick;
        public string _Language;
        public Button LoginButton
        {
            get { return btnLogin; }
        }
        public Button CancelButton
        {
            get { return btnCancel; }
        }
        public bool Logedin
        {
            get; set;
        }
        User CurrentUser { get;  set; }

        public bool ExitApp { get; set; }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (ExitApp)
                Application.Exit();
            else
            {

                this.Dispose();
            }
        }

        private void cmdNewLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Control ucMain = Parent;
            ucMain.Controls.Clear();
            //Billing.UserControls.NewLogin ucNewLogin = new Billing.UserControls.NewLogin();
            //ucMain.Controls.Add(ucNewLogin);
            //ucNewLogin.Dock = DockStyle.Fill;            
            //ucNewLogin.Visible = true;                    
        }

        private void cmdNewPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Control ucMain = Parent;
            ucMain.Controls.Clear();
            //Billing.UserControls.NewPassword  ucPassword = new Billing.UserControls.NewPassword ();
            //ucMain.Controls.Add(ucPassword);
            //ucPassword.Dock = DockStyle.Fill;
            //ucPassword.Visible = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Connection.ReadIni();

            CurrentUser = _currentUser.IsValidUser(txtUser.Text, txtPassword.Text);
            Cursor.Current = Cursors.Default;

            if (CurrentUser == null)
            {
                Logedin = false;
                MessageBox.Show("هذا المستخدم غير صحيح, الرجاء التاكد من اسم المستخدم وكلمة المرور");
            }     
            else
            {
                Logedin = true;
                GetBoxShift();
            }
            if (this.LoginClick != null)
            {

                this.LoginClick(this, e);
            }
        }

        private void cmdNewPassword_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Control ucMain = Parent;
            ucMain.Controls.Clear();
            //Billing.UserControls.NewPassword ucPassword = new Billing.UserControls.NewPassword();
            //ucMain.Controls.Add(ucPassword);
            //ucPassword.Dock = DockStyle.Fill;
            //ucPassword.Visible = true;
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
        void GetBoxShift()
        {
            BoxShift clsBoxShift = new BoxShift();
            clsBoxShift.GetCasherCurrentShift(User.CurrentUserID);
            User.CurrentUserShiftID = clsBoxShift.ID;
            User.CurrentUserBoxID = clsBoxShift.BoxID;

        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void LinkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void cmb_Language_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnLogin_Click(sender, e);
        }
    }
}
