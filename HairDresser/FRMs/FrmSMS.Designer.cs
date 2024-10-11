namespace HairDresser.FRMs
{
    partial class FrmSMS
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSMS));
            this.panel1 = new System.Windows.Forms.Panel();
            this.BtnExit = new System.Windows.Forms.Button();
            this.lblTital = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNameSander = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAPI = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.btnSaveUpdate = new System.Windows.Forms.Button();
            this.btn_OpenTXT = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtVatPercentag = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Controls.Add(this.BtnExit);
            this.panel1.Controls.Add(this.lblTital);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1064, 69);
            this.panel1.TabIndex = 1;
            // 
            // BtnExit
            // 
            this.BtnExit.FlatAppearance.BorderSize = 0;
            this.BtnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnExit.Image = ((System.Drawing.Image)(resources.GetObject("BtnExit.Image")));
            this.BtnExit.Location = new System.Drawing.Point(0, 4);
            this.BtnExit.Margin = new System.Windows.Forms.Padding(4);
            this.BtnExit.Name = "BtnExit";
            this.BtnExit.Size = new System.Drawing.Size(51, 50);
            this.BtnExit.TabIndex = 6;
            this.BtnExit.UseVisualStyleBackColor = true;
            this.BtnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // lblTital
            // 
            this.lblTital.AutoSize = true;
            this.lblTital.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblTital.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblTital.Location = new System.Drawing.Point(411, 22);
            this.lblTital.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTital.Name = "lblTital";
            this.lblTital.Size = new System.Drawing.Size(172, 27);
            this.lblTital.TabIndex = 0;
            this.lblTital.Text = " بيانات أساسية";
            // 
            // txtID
            // 
            this.txtID.Enabled = false;
            this.txtID.Font = new System.Drawing.Font("Tahoma", 14F);
            this.txtID.Location = new System.Drawing.Point(273, 44);
            this.txtID.Margin = new System.Windows.Forms.Padding(4);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(373, 41);
            this.txtID.TabIndex = 4;
            this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arabic Typesetting", 22F);
            this.label1.Location = new System.Drawing.Point(657, 43);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label1.Size = new System.Drawing.Size(155, 51);
            this.label1.TabIndex = 3;
            this.label1.Text = "الرقم التعريفى :";
            // 
            // txtNameSander
            // 
            this.txtNameSander.Enabled = false;
            this.txtNameSander.Font = new System.Drawing.Font("Tahoma", 14F);
            this.txtNameSander.Location = new System.Drawing.Point(11, 102);
            this.txtNameSander.Margin = new System.Windows.Forms.Padding(4);
            this.txtNameSander.Name = "txtNameSander";
            this.txtNameSander.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNameSander.Size = new System.Drawing.Size(636, 41);
            this.txtNameSander.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arabic Typesetting", 22F);
            this.label2.Location = new System.Drawing.Point(657, 101);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label2.Size = new System.Drawing.Size(142, 51);
            this.label2.TabIndex = 5;
            this.label2.Text = "اسم المرسل :";
            // 
            // txtPhone
            // 
            this.txtPhone.Enabled = false;
            this.txtPhone.Font = new System.Drawing.Font("Tahoma", 14F);
            this.txtPhone.Location = new System.Drawing.Point(11, 161);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(4);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPhone.Size = new System.Drawing.Size(636, 41);
            this.txtPhone.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arabic Typesetting", 22F);
            this.label3.Location = new System.Drawing.Point(657, 160);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label3.Size = new System.Drawing.Size(235, 51);
            this.label3.TabIndex = 7;
            this.label3.Text = "رقم الهاتف المرسل اليه:";
            // 
            // txtAPI
            // 
            this.txtAPI.Enabled = false;
            this.txtAPI.Font = new System.Drawing.Font("Tahoma", 14F);
            this.txtAPI.Location = new System.Drawing.Point(11, 225);
            this.txtAPI.Margin = new System.Windows.Forms.Padding(4);
            this.txtAPI.Multiline = true;
            this.txtAPI.Name = "txtAPI";
            this.txtAPI.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAPI.Size = new System.Drawing.Size(636, 93);
            this.txtAPI.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arabic Typesetting", 22F);
            this.label4.Location = new System.Drawing.Point(657, 223);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label4.Size = new System.Drawing.Size(307, 51);
            this.label4.TabIndex = 9;
            this.label4.Text = "كود الـ API لارسال الـSMS :";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Enabled = false;
            this.checkBox1.Font = new System.Drawing.Font("Arabic Typesetting", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox1.Location = new System.Drawing.Point(439, 334);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.checkBox1.Size = new System.Drawing.Size(206, 55);
            this.checkBox1.TabIndex = 11;
            this.checkBox1.Text = "السماح بالارسال ";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // btnSaveUpdate
            // 
            this.btnSaveUpdate.Enabled = false;
            this.btnSaveUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSaveUpdate.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
            this.btnSaveUpdate.ForeColor = System.Drawing.Color.Maroon;
            this.btnSaveUpdate.Image = global::HairDresser.Properties.Resources.if_db_update_3213;
            this.btnSaveUpdate.Location = new System.Drawing.Point(264, 624);
            this.btnSaveUpdate.Margin = new System.Windows.Forms.Padding(4);
            this.btnSaveUpdate.Name = "btnSaveUpdate";
            this.btnSaveUpdate.Size = new System.Drawing.Size(188, 64);
            this.btnSaveUpdate.TabIndex = 13;
            this.btnSaveUpdate.Text = "حفظ";
            this.btnSaveUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSaveUpdate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSaveUpdate.UseVisualStyleBackColor = true;
            this.btnSaveUpdate.Click += new System.EventHandler(this.btnSaveUpdate_Click);
            // 
            // btn_OpenTXT
            // 
            this.btn_OpenTXT.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_OpenTXT.Font = new System.Drawing.Font("Times New Roman", 13F, System.Drawing.FontStyle.Bold);
            this.btn_OpenTXT.ForeColor = System.Drawing.Color.Green;
            this.btn_OpenTXT.Image = global::HairDresser.Properties.Resources.if_system_software_update_28709__2_;
            this.btn_OpenTXT.Location = new System.Drawing.Point(582, 624);
            this.btn_OpenTXT.Margin = new System.Windows.Forms.Padding(4);
            this.btn_OpenTXT.Name = "btn_OpenTXT";
            this.btn_OpenTXT.Size = new System.Drawing.Size(188, 64);
            this.btn_OpenTXT.TabIndex = 12;
            this.btn_OpenTXT.Text = "تعديل القيم ";
            this.btn_OpenTXT.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_OpenTXT.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_OpenTXT.UseVisualStyleBackColor = true;
            this.btn_OpenTXT.Click += new System.EventHandler(this.btn_OpenTXT_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtID);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtAPI);
            this.groupBox1.Controls.Add(this.txtNameSander);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtPhone);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 11F);
            this.groupBox1.Location = new System.Drawing.Point(25, 89);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(971, 397);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SMS بيانات ارسال رسائل الــ ";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.txtVatPercentag);
            this.groupBox2.Font = new System.Drawing.Font("Tahoma", 11F);
            this.groupBox2.Location = new System.Drawing.Point(25, 496);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(971, 100);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "بيانات اخري";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(234, 31);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(33, 27);
            this.label6.TabIndex = 7;
            this.label6.Text = "%";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arabic Typesetting", 22F);
            this.label5.Location = new System.Drawing.Point(658, 23);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label5.Size = new System.Drawing.Size(209, 51);
            this.label5.TabIndex = 5;
            this.label5.Text = "ضريبة القيمة المضافة:";
            // 
            // txtVatPercentag
            // 
            this.txtVatPercentag.Enabled = false;
            this.txtVatPercentag.Font = new System.Drawing.Font("Tahoma", 14F);
            this.txtVatPercentag.Location = new System.Drawing.Point(274, 24);
            this.txtVatPercentag.Margin = new System.Windows.Forms.Padding(4);
            this.txtVatPercentag.Name = "txtVatPercentag";
            this.txtVatPercentag.Size = new System.Drawing.Size(373, 41);
            this.txtVatPercentag.TabIndex = 6;
            this.txtVatPercentag.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtVatPercentag_KeyPress);
            // 
            // FrmSMS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1064, 715);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnSaveUpdate);
            this.Controls.Add(this.btn_OpenTXT);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmSMS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmSMS";
            this.Load += new System.EventHandler(this.FrmSMS_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BtnExit;
        private System.Windows.Forms.Label lblTital;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNameSander;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAPI;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Button btnSaveUpdate;
        private System.Windows.Forms.Button btn_OpenTXT;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtVatPercentag;
    }
}