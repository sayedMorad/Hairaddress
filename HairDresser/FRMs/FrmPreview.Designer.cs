namespace HairDresser.FRMs
{
    partial class FrmPreview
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPreview));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitalAddress = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvLoadData = new System.Windows.Forms.DataGridView();
            this.lblTital = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblAmountFreePayed = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoadData)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Controls.Add(this.lblTitalAddress);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(875, 48);
            this.panel1.TabIndex = 0;
            // 
            // lblTitalAddress
            // 
            this.lblTitalAddress.AutoSize = true;
            this.lblTitalAddress.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitalAddress.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTitalAddress.Location = new System.Drawing.Point(372, 13);
            this.lblTitalAddress.Name = "lblTitalAddress";
            this.lblTitalAddress.Size = new System.Drawing.Size(161, 24);
            this.lblTitalAddress.TabIndex = 8;
            this.lblTitalAddress.Text = "شــاشــــــة الـــــــــدرج";
            // 
            // button3
            // 
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Image = ((System.Drawing.Image)(resources.GetObject("button3.Image")));
            this.button3.Location = new System.Drawing.Point(0, 1);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(34, 32);
            this.button3.TabIndex = 8;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvLoadData);
            this.panel2.Location = new System.Drawing.Point(0, 50);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(875, 503);
            this.panel2.TabIndex = 1;
            // 
            // dgvLoadData
            // 
            this.dgvLoadData.AllowUserToAddRows = false;
            this.dgvLoadData.AllowUserToDeleteRows = false;
            this.dgvLoadData.AllowUserToResizeColumns = false;
            this.dgvLoadData.AllowUserToResizeRows = false;
            this.dgvLoadData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoadData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoadData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoadData.Location = new System.Drawing.Point(0, 0);
            this.dgvLoadData.MultiSelect = false;
            this.dgvLoadData.Name = "dgvLoadData";
            this.dgvLoadData.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvLoadData.Size = new System.Drawing.Size(875, 503);
            this.dgvLoadData.TabIndex = 0;
            // 
            // lblTital
            // 
            this.lblTital.AutoSize = true;
            this.lblTital.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTital.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblTital.Location = new System.Drawing.Point(707, 569);
            this.lblTital.Name = "lblTital";
            this.lblTital.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTital.Size = new System.Drawing.Size(69, 21);
            this.lblTital.TabIndex = 2;
            this.lblTital.Text = "الأجمالى :";
            // 
            // lblAmount
            // 
            this.lblAmount.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount.Location = new System.Drawing.Point(502, 561);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblAmount.Size = new System.Drawing.Size(178, 35);
            this.lblAmount.TabIndex = 3;
            this.lblAmount.Text = "label2";
            this.lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAmount.Click += new System.EventHandler(this.lblAmount_Click);
            // 
            // lblAmountFreePayed
            // 
            this.lblAmountFreePayed.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmountFreePayed.Location = new System.Drawing.Point(168, 561);
            this.lblAmountFreePayed.Name = "lblAmountFreePayed";
            this.lblAmountFreePayed.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblAmountFreePayed.Size = new System.Drawing.Size(178, 35);
            this.lblAmountFreePayed.TabIndex = 5;
            this.lblAmountFreePayed.Text = "label2";
            this.lblAmountFreePayed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAmountFreePayed.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label2.Location = new System.Drawing.Point(373, 569);
            this.label2.Name = "label2";
            this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label2.Size = new System.Drawing.Size(99, 21);
            this.label2.TabIndex = 4;
            this.label2.Text = "المدفوع مسبقا :";
            this.label2.Visible = false;
            // 
            // FrmPreview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(875, 611);
            this.Controls.Add(this.lblAmountFreePayed);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblTital);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmPreview";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmPreview";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoadData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label lblTital;
        public System.Windows.Forms.Label lblAmount;
        public System.Windows.Forms.DataGridView dgvLoadData;
        public System.Windows.Forms.Label lblAmountFreePayed;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label lblTitalAddress;
    }
}