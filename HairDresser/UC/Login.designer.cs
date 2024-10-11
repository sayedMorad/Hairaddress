
namespace UserControls
{
    partial class Login
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.LinkLabel3 = new System.Windows.Forms.LinkLabel();
            this.Panel1 = new System.Windows.Forms.Panel();
            this.Label2 = new System.Windows.Forms.Label();
            this.cmdNewLogin = new System.Windows.Forms.LinkLabel();
            this.cmdNewPassword = new System.Windows.Forms.LinkLabel();
            this.Label1 = new System.Windows.Forms.Label();
            this.cmb_Language = new System.Windows.Forms.ComboBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.PictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtPassword = new UserControls.pwdBox();
            this.txtUser = new UserControls.wmBox();
            this.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // LinkLabel3
            // 
            resources.ApplyResources(this.LinkLabel3, "LinkLabel3");
            this.LinkLabel3.ActiveLinkColor = System.Drawing.Color.DarkOrange;
            this.LinkLabel3.BackColor = System.Drawing.Color.SteelBlue;
            this.LinkLabel3.LinkColor = System.Drawing.Color.White;
            this.LinkLabel3.Name = "LinkLabel3";
            this.LinkLabel3.TabStop = true;
            this.LinkLabel3.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkLabel3_LinkClicked);
            // 
            // Panel1
            // 
            resources.ApplyResources(this.Panel1, "Panel1");
            this.Panel1.BackColor = System.Drawing.Color.LightGray;
            this.Panel1.Controls.Add(this.Label2);
            this.Panel1.Name = "Panel1";
            // 
            // Label2
            // 
            resources.ApplyResources(this.Label2, "Label2");
            this.Label2.BackColor = System.Drawing.Color.SteelBlue;
            this.Label2.ForeColor = System.Drawing.Color.White;
            this.Label2.Name = "Label2";
            // 
            // cmdNewLogin
            // 
            resources.ApplyResources(this.cmdNewLogin, "cmdNewLogin");
            this.cmdNewLogin.ActiveLinkColor = System.Drawing.Color.DarkOrange;
            this.cmdNewLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmdNewLogin.DisabledLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(91)))), ((int)(((byte)(91)))));
            this.cmdNewLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(91)))), ((int)(((byte)(91)))));
            this.cmdNewLogin.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(91)))), ((int)(((byte)(91)))));
            this.cmdNewLogin.Name = "cmdNewLogin";
            this.cmdNewLogin.TabStop = true;
            this.cmdNewLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.cmdNewLogin_LinkClicked);
            // 
            // cmdNewPassword
            // 
            resources.ApplyResources(this.cmdNewPassword, "cmdNewPassword");
            this.cmdNewPassword.ActiveLinkColor = System.Drawing.Color.DarkOrange;
            this.cmdNewPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmdNewPassword.DisabledLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(91)))), ((int)(((byte)(91)))));
            this.cmdNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(91)))), ((int)(((byte)(91)))));
            this.cmdNewPassword.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(91)))), ((int)(((byte)(91)))));
            this.cmdNewPassword.Name = "cmdNewPassword";
            this.cmdNewPassword.TabStop = true;
            this.cmdNewPassword.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.cmdNewPassword_LinkClicked_1);
            // 
            // Label1
            // 
            resources.ApplyResources(this.Label1, "Label1");
            this.Label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(91)))), ((int)(((byte)(91)))));
            this.Label1.Name = "Label1";
            this.Label1.Click += new System.EventHandler(this.Label1_Click);
            // 
            // cmb_Language
            // 
            resources.ApplyResources(this.cmb_Language, "cmb_Language");
            this.cmb_Language.FormattingEnabled = true;
            this.cmb_Language.Items.AddRange(new object[] {
            resources.GetString("cmb_Language.Items"),
            resources.GetString("cmb_Language.Items1")});
            this.cmb_Language.Name = "cmb_Language";
            this.cmb_Language.SelectedIndexChanged += new System.EventHandler(this.cmb_Language_SelectedIndexChanged);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(133)))), ((int)(((byte)(123)))));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnLogin
            // 
            resources.ApplyResources(this.btnLogin, "btnLogin");
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(216)))), ((int)(((byte)(160)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // PictureBox1
            // 
            resources.ApplyResources(this.PictureBox1, "PictureBox1");
            this.PictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.PictureBox1.Image = global::HairDresser.Properties.Resources.WhatsApp_Image_2018_05_14_at_16_57_12;
            this.PictureBox1.Name = "PictureBox1";
            this.PictureBox1.TabStop = false;
            // 
            // txtPassword
            // 
            resources.ApplyResources(this.txtPassword, "txtPassword");
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.EmptyStringText = "كلمة المرور";
            this.txtPassword.ForeColor = System.Drawing.Color.DarkGray;
            this.txtPassword.Name = "txtPassword";
            // 
            // txtUser
            // 
            resources.ApplyResources(this.txtUser, "txtUser");
            this.txtUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUser.EmptyStringText = "أسم المستخدم";
            this.txtUser.ForeColor = System.Drawing.Color.DarkGray;
            this.txtUser.Name = "txtUser";
            // 
            // Login
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.cmb_Language);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.LinkLabel3);
            this.Controls.Add(this.Panel1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.cmdNewLogin);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.cmdNewPassword);
            this.Controls.Add(this.PictureBox1);
            this.Controls.Add(this.Label1);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "Login";
            this.Load += new System.EventHandler(this.Login_Load);
            this.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.LinkLabel LinkLabel3;
        internal System.Windows.Forms.Panel Panel1;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Button btnCancel;
        internal System.Windows.Forms.Button btnLogin;
        internal System.Windows.Forms.LinkLabel cmdNewPassword;
        internal System.Windows.Forms.PictureBox PictureBox1;
        internal System.Windows.Forms.Label Label1;
        private wmBox txtUser;
        private pwdBox txtPassword;
        protected System.Windows.Forms.LinkLabel cmdNewLogin;
        public System.Windows.Forms.ComboBox cmb_Language;
    }
}
