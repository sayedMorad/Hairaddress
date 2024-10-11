namespace HairDresser.FRMs
{
    partial class AddOtherTaskWorker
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddOtherTaskWorker));
            this.Pnl_Main = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtService = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.cboWorker = new System.Windows.Forms.ComboBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.txtOrderDetails = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.Pnl_Main.SuspendLayout();
            this.SuspendLayout();
            // 
            // Pnl_Main
            // 
            resources.ApplyResources(this.Pnl_Main, "Pnl_Main");
            this.Pnl_Main.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Pnl_Main.Controls.Add(this.label2);
            this.Pnl_Main.Controls.Add(this.btn_Exit);
            this.Pnl_Main.Name = "Pnl_Main";
            this.toolTip1.SetToolTip(this.Pnl_Main, resources.GetString("Pnl_Main.ToolTip"));
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Name = "label2";
            this.toolTip1.SetToolTip(this.label2, resources.GetString("label2.ToolTip"));
            // 
            // btn_Exit
            // 
            resources.ApplyResources(this.btn_Exit, "btn_Exit");
            this.btn_Exit.FlatAppearance.BorderSize = 0;
            this.btn_Exit.Name = "btn_Exit";
            this.toolTip1.SetToolTip(this.btn_Exit, resources.GetString("btn_Exit.ToolTip"));
            this.btn_Exit.UseVisualStyleBackColor = true;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            this.toolTip1.SetToolTip(this.label1, resources.GetString("label1.ToolTip"));
            // 
            // txtCode
            // 
            resources.ApplyResources(this.txtCode, "txtCode");
            this.txtCode.Name = "txtCode";
            this.txtCode.ReadOnly = true;
            this.toolTip1.SetToolTip(this.txtCode, resources.GetString("txtCode.ToolTip"));
            // 
            // txtService
            // 
            resources.ApplyResources(this.txtService, "txtService");
            this.txtService.BackColor = System.Drawing.Color.LightCoral;
            this.txtService.Name = "txtService";
            this.toolTip1.SetToolTip(this.txtService, resources.GetString("txtService.ToolTip"));
            //this.txtService.TextChanged += new System.EventHandler(this.txtService_TextChanged);
            this.txtService.Enter += new System.EventHandler(this.txtService_Enter);
            this.txtService.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtService_KeyDown);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            this.toolTip1.SetToolTip(this.label3, resources.GetString("label3.ToolTip"));
            // 
            // txtQty
            // 
            resources.ApplyResources(this.txtQty, "txtQty");
            this.txtQty.Name = "txtQty";
            this.toolTip1.SetToolTip(this.txtQty, resources.GetString("txtQty.ToolTip"));
            this.txtQty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQty_KeyPress);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            this.toolTip1.SetToolTip(this.label4, resources.GetString("label4.ToolTip"));
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            this.toolTip1.SetToolTip(this.label5, resources.GetString("label5.ToolTip"));
            // 
            // txtRemark
            // 
            resources.ApplyResources(this.txtRemark, "txtRemark");
            this.txtRemark.Name = "txtRemark";
            this.toolTip1.SetToolTip(this.txtRemark, resources.GetString("txtRemark.ToolTip"));
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            this.toolTip1.SetToolTip(this.label6, resources.GetString("label6.ToolTip"));
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.ForeColor = System.Drawing.Color.ForestGreen;
            this.btnSave.Name = "btnSave";
            this.toolTip1.SetToolTip(this.btnSave, resources.GetString("btnSave.ToolTip"));
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // cboWorker
            // 
            resources.ApplyResources(this.cboWorker, "cboWorker");
            this.cboWorker.FormattingEnabled = true;
            this.cboWorker.Name = "cboWorker";
            this.toolTip1.SetToolTip(this.cboWorker, resources.GetString("cboWorker.ToolTip"));
            this.cboWorker.SelectedIndexChanged += new System.EventHandler(this.cboWorker_SelectedIndexChanged);
            // 
            // txtOrderDetails
            // 
            resources.ApplyResources(this.txtOrderDetails, "txtOrderDetails");
            this.txtOrderDetails.Name = "txtOrderDetails";
            this.toolTip1.SetToolTip(this.txtOrderDetails, resources.GetString("txtOrderDetails.ToolTip"));
            this.txtOrderDetails.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOrderDetails_KeyPress);
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            this.toolTip1.SetToolTip(this.label7, resources.GetString("label7.ToolTip"));
            // 
            // AddOtherTaskWorker
            // 
            resources.ApplyResources(this, "$this");
            this.AllowDrop = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtOrderDetails);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cboWorker);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtRemark);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtService);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Pnl_Main);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AddOtherTaskWorker";
            this.toolTip1.SetToolTip(this, resources.GetString("$this.ToolTip"));
            this.Load += new System.EventHandler(this.AddOtherTaskWorker_Load);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.AddOtherTaskWorker_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.AddOtherTaskWorker_DragEnter);
            this.Pnl_Main.ResumeLayout(false);
            this.Pnl_Main.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel Pnl_Main;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.TextBox txtService;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cboWorker;
        private System.Windows.Forms.TextBox txtOrderDetails;
        private System.Windows.Forms.Label label7;
    }
}