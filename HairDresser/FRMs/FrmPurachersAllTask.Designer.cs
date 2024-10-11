namespace HairDresser.FRMs
{
    partial class FrmPurachersAllTask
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPurachersAllTask));
            this.pnlTools = new System.Windows.Forms.Panel();
            this.ButtonClose = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlBtn = new System.Windows.Forms.Panel();
            this.ButtonTransferMaterial = new HairDresser.UC.CirculeButton();
            this.ButtonShowLibrary = new HairDresser.UC.CirculeButton();
            this.ButtonOperatingMaterial = new HairDresser.UC.CirculeButton();
            this.ButtonWithdrawOM = new HairDresser.UC.CirculeButton();
            this.btnAddPurchers = new HairDresser.UC.CirculeButton();
            this.ButtonAddSupplier = new HairDresser.UC.CirculeButton();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlTools.SuspendLayout();
            this.pnlBtn.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTools
            // 
            this.pnlTools.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlTools.Controls.Add(this.ButtonClose);
            this.pnlTools.Controls.Add(this.label1);
            this.pnlTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTools.Location = new System.Drawing.Point(0, 0);
            this.pnlTools.Name = "pnlTools";
            this.pnlTools.Size = new System.Drawing.Size(1038, 50);
            this.pnlTools.TabIndex = 0;
            // 
            // ButtonClose
            // 
            this.ButtonClose.FlatAppearance.BorderSize = 0;
            this.ButtonClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ButtonClose.Image = ((System.Drawing.Image)(resources.GetObject("ButtonClose.Image")));
            this.ButtonClose.Location = new System.Drawing.Point(3, 7);
            this.ButtonClose.Name = "ButtonClose";
            this.ButtonClose.Size = new System.Drawing.Size(34, 34);
            this.ButtonClose.TabIndex = 8;
            this.ButtonClose.UseVisualStyleBackColor = true;
            this.ButtonClose.Click += new System.EventHandler(this.ButtonClose_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(459, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 26);
            this.label1.TabIndex = 7;
            this.label1.Text = "شاشة المشتريات";
            // 
            // pnlBtn
            // 
            this.pnlBtn.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlBtn.Controls.Add(this.ButtonTransferMaterial);
            this.pnlBtn.Controls.Add(this.ButtonShowLibrary);
            this.pnlBtn.Controls.Add(this.ButtonOperatingMaterial);
            this.pnlBtn.Controls.Add(this.ButtonWithdrawOM);
            this.pnlBtn.Controls.Add(this.btnAddPurchers);
            this.pnlBtn.Controls.Add(this.ButtonAddSupplier);
            this.pnlBtn.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBtn.Location = new System.Drawing.Point(0, 50);
            this.pnlBtn.Name = "pnlBtn";
            this.pnlBtn.Size = new System.Drawing.Size(1038, 112);
            this.pnlBtn.TabIndex = 1;
            // 
            // ButtonTransferMaterial
            // 
            this.ButtonTransferMaterial.BackColor = System.Drawing.Color.Maroon;
            this.ButtonTransferMaterial.FlatAppearance.BorderSize = 0;
            this.ButtonTransferMaterial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ButtonTransferMaterial.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.ButtonTransferMaterial.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.ButtonTransferMaterial.Location = new System.Drawing.Point(443, 3);
            this.ButtonTransferMaterial.Name = "ButtonTransferMaterial";
            this.ButtonTransferMaterial.Size = new System.Drawing.Size(91, 102);
            this.ButtonTransferMaterial.TabIndex = 5;
            this.ButtonTransferMaterial.Text = "نقل التوزيع لتشغيل";
            this.ButtonTransferMaterial.UseVisualStyleBackColor = false;
            this.ButtonTransferMaterial.Click += new System.EventHandler(this.ButtonTransferMaterial_Click);
            // 
            // ButtonShowLibrary
            // 
            this.ButtonShowLibrary.BackColor = System.Drawing.Color.Maroon;
            this.ButtonShowLibrary.FlatAppearance.BorderSize = 0;
            this.ButtonShowLibrary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ButtonShowLibrary.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.ButtonShowLibrary.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.ButtonShowLibrary.Location = new System.Drawing.Point(543, 4);
            this.ButtonShowLibrary.Name = "ButtonShowLibrary";
            this.ButtonShowLibrary.Size = new System.Drawing.Size(91, 102);
            this.ButtonShowLibrary.TabIndex = 4;
            this.ButtonShowLibrary.Text = "المواد المنصرفة";
            this.ButtonShowLibrary.UseVisualStyleBackColor = false;
            this.ButtonShowLibrary.Click += new System.EventHandler(this.ButtonShowLibrary_Click);
            // 
            // ButtonOperatingMaterial
            // 
            this.ButtonOperatingMaterial.BackColor = System.Drawing.Color.Maroon;
            this.ButtonOperatingMaterial.FlatAppearance.BorderSize = 0;
            this.ButtonOperatingMaterial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ButtonOperatingMaterial.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.ButtonOperatingMaterial.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.ButtonOperatingMaterial.Location = new System.Drawing.Point(737, 6);
            this.ButtonOperatingMaterial.Name = "ButtonOperatingMaterial";
            this.ButtonOperatingMaterial.Size = new System.Drawing.Size(91, 102);
            this.ButtonOperatingMaterial.TabIndex = 3;
            this.ButtonOperatingMaterial.Text = "مـــواد التشغيــل ";
            this.ButtonOperatingMaterial.UseVisualStyleBackColor = false;
            this.ButtonOperatingMaterial.Click += new System.EventHandler(this.ButtonOperatingMaterial_Click);
            // 
            // ButtonWithdrawOM
            // 
            this.ButtonWithdrawOM.BackColor = System.Drawing.Color.Maroon;
            this.ButtonWithdrawOM.FlatAppearance.BorderSize = 0;
            this.ButtonWithdrawOM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ButtonWithdrawOM.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.ButtonWithdrawOM.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.ButtonWithdrawOM.Location = new System.Drawing.Point(640, 4);
            this.ButtonWithdrawOM.Name = "ButtonWithdrawOM";
            this.ButtonWithdrawOM.Size = new System.Drawing.Size(91, 102);
            this.ButtonWithdrawOM.TabIndex = 2;
            this.ButtonWithdrawOM.Text = "صرف مواد التشغيل ";
            this.ButtonWithdrawOM.UseVisualStyleBackColor = false;
            this.ButtonWithdrawOM.Click += new System.EventHandler(this.ButtonWithdrawOM_Click);
            // 
            // btnAddPurchers
            // 
            this.btnAddPurchers.BackColor = System.Drawing.Color.Maroon;
            this.btnAddPurchers.FlatAppearance.BorderSize = 0;
            this.btnAddPurchers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPurchers.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.btnAddPurchers.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAddPurchers.Location = new System.Drawing.Point(931, 4);
            this.btnAddPurchers.Name = "btnAddPurchers";
            this.btnAddPurchers.Size = new System.Drawing.Size(95, 102);
            this.btnAddPurchers.TabIndex = 0;
            this.btnAddPurchers.Text = "إضافة مشتريات";
            this.btnAddPurchers.UseVisualStyleBackColor = false;
            this.btnAddPurchers.Click += new System.EventHandler(this.btnAddPurchers_Click);
            // 
            // ButtonAddSupplier
            // 
            this.ButtonAddSupplier.BackColor = System.Drawing.Color.Maroon;
            this.ButtonAddSupplier.FlatAppearance.BorderSize = 0;
            this.ButtonAddSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ButtonAddSupplier.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.ButtonAddSupplier.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.ButtonAddSupplier.Location = new System.Drawing.Point(834, 4);
            this.ButtonAddSupplier.Name = "ButtonAddSupplier";
            this.ButtonAddSupplier.Size = new System.Drawing.Size(91, 102);
            this.ButtonAddSupplier.TabIndex = 1;
            this.ButtonAddSupplier.Text = "إضافة مورد";
            this.ButtonAddSupplier.UseVisualStyleBackColor = false;
            this.ButtonAddSupplier.Click += new System.EventHandler(this.ButtonAddSupplier_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 162);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1038, 456);
            this.pnlMain.TabIndex = 2;
            // 
            // FrmPurachersAllTask
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1038, 618);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlBtn);
            this.Controls.Add(this.pnlTools);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmPurachersAllTask";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmPurachersAllTask";
            this.Load += new System.EventHandler(this.FrmPurachersAllTask_Load);
            this.pnlTools.ResumeLayout(false);
            this.pnlTools.PerformLayout();
            this.pnlBtn.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTools;
        private System.Windows.Forms.Panel pnlBtn;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Button ButtonClose;
        private System.Windows.Forms.Label label1;
        private UC.CirculeButton ButtonAddSupplier;
        private UC.CirculeButton ButtonWithdrawOM;
        private UC.CirculeButton btnAddPurchers;
        private UC.CirculeButton ButtonOperatingMaterial;
        private UC.CirculeButton ButtonShowLibrary;
        private UC.CirculeButton ButtonTransferMaterial;
    }
}