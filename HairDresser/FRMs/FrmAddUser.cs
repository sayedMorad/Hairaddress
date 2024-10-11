using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace HairDresser.FRMs
{
    public partial class FrmAddUser : Form
    {
        Classes.User cls = new Classes.User();
        string Psw, Auth;
        public string frmName { get; set; }
        public int IdUser { get; set; }
        public string Pw;
        public FrmAddUser()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();

        }
        public void FILL()
        {
            cls.GetRecord(IdUser);
            btn_adduser.Text = "UpDate";
            string N = cls.Name;
            string[] FristLast = N.Split(' ');
            try
            {
                TextBox1.Text = FristLast[0];
                TextBox2.Text = FristLast[1];
            }
            catch
            {

            }

            TextBox5.Text = cls.LoginName;
            Pw = cls.Password;
            TextBox3.Text = Pw;
            TextBox4.Text = Pw;
            if (cls.level == 1)
            {
                ComboBox1.SelectedIndex = 0;
            }
            else if (cls.level==3)
            {
                ComboBox1.SelectedIndex = 1;
            }else if (cls.level == 2)
            {
                ComboBox1.SelectedIndex = 2;
            }



        }
        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (ComboBox1.SelectedIndex)
            {
                case 0:

                    Auth = "Admin";
                    break;

                case 2:
                    Auth = "User";
                    break;
                case 1:
                    Auth = "SubAdmin";
                    break;
            }


        }

        private void TextBox4_Validating(object sender, CancelEventArgs e)
        {
            if (TextBox3.Text == TextBox4.Text)
            {
                if (frmName == "Add")
                    Psw = TextBox3.Text;
                else if (frmName == "UpDate")
                    Pw = TextBox3.Text;

            }
            else
            {
                MessageBox.Show("خطأ فى تاكيد كلمة السر", "Info", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                TextBox4.Focus();

            }
        }
        void clearTxt()
        {
            TextBox1.Clear();
            TextBox2.Clear();
            TextBox5.Clear();
            TextBox3.Clear();
            TextBox4.Clear();
            ComboBox1.Text = "";
        }

        private void FrmAddUserApp_Load(object sender, EventArgs e)
        {
            if (frmName == "UpDate")
            {
                FILL();
            }
            else
            {
                frmName = "Add";
            }
        }

        private void TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_adduser_Click(object sender, EventArgs e)
        {
            if (frmName == "Add")
            {
                if (TextBox1.Text != string.Empty && TextBox2.Text != string.Empty && Psw != null && TextBox5.Text != string.Empty)
                {
                    string Fname, Lname, userName;
                    try
                    {
                        Fname = TextBox1.Text;
                        Lname = TextBox2.Text;
                        userName = TextBox5.Text;
                        cls.Name = Fname + " " + Lname;
                        cls.LoginName = userName;
                        cls.Password = Psw;
                        cls.IsActive = true;
                        if (Auth == "Admin")
                        {
                            cls.IsAdmin = true;
                            cls.level = 1;
                        }
                        else if (Auth == "User")
                        {
                            cls.IsAdmin = false;
                            cls.level = 2;
                        }
                        else if(Auth=="SubAdmin")
                        {
                            cls.IsAdmin = true ;
                            cls.level = 3;
                        }
                        if (cls.Add())
                        {
                            MessageBox.Show("Successefully Insert !", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            clearTxt();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("استكمل البيانات لاتمام التسجيل ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (frmName == "UpDate")
            {
                string strSearch = Interaction.InputBox("ادخل كلمة السر الحاليه حتى تتمكن من تعديل البيانات ", "كلمة السر", " ");

                if (strSearch == Pw)
                {
                    if (TextBox1.Text != string.Empty && TextBox2.Text != string.Empty && Pw != null && TextBox5.Text != string.Empty)
                    {
                        string Fname, Lname, userName;
                        try
                        {
                            cls.ID = IdUser;
                            Fname = TextBox1.Text;
                            Lname = TextBox2.Text;
                            userName = TextBox5.Text;
                            cls.Name = Fname + " " + Lname;
                            cls.LoginName = userName;
                            cls.Password = Pw;
                            cls.IsActive = true;
                            if (Auth == "Admin")
                            {
                                cls.IsAdmin = true;
                                cls.level = 1;
                            }
                            else if (Auth == "User")
                            {
                                cls.IsAdmin = false;
                                cls.level = 2;
                            }
                            else if(Auth == "SubAdmin")
                            {
                                cls.IsAdmin = true;
                                cls.level = 3;
                            }
                            if (cls.Update())
                            {
                                clearTxt();
                            }
                        }
                        catch
                        {

                        }
                    }

                }
                else
                {
                    MessageBox.Show("كلمة المرور خاطئة ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

            }

        }
    }
}
