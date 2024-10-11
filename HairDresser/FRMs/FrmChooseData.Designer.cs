namespace HairDresser.FRMs
{
    partial class FrmChooseData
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmChooseData));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitel = new System.Windows.Forms.Label();
            this.btn_min = new System.Windows.Forms.Button();
            this.btn_max = new System.Windows.Forms.Button();
            this.btn_Close = new System.Windows.Forms.Button();
            this.Dgv_GetData = new System.Windows.Forms.DataGridView();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTitel2 = new System.Windows.Forms.Label();
            this.lblCounterService = new System.Windows.Forms.Label();
            this.lblMinFreeCode = new System.Windows.Forms.Label();
            this.lblTital3 = new System.Windows.Forms.Label();
            this.filterBox1 = new UserControls.Filter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Dgv_GetData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(127)))), ((int)(((byte)(193)))));
            this.panel1.Controls.Add(this.lblTitel);
            this.panel1.Controls.Add(this.btn_min);
            this.panel1.Controls.Add(this.btn_max);
            this.panel1.Controls.Add(this.btn_Close);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // lblTitel
            // 
            resources.ApplyResources(this.lblTitel, "lblTitel");
            this.lblTitel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTitel.Name = "lblTitel";
            // 
            // btn_min
            // 
            resources.ApplyResources(this.btn_min, "btn_min");
            this.btn_min.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_min.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_min.FlatAppearance.BorderSize = 0;
            this.btn_min.ForeColor = System.Drawing.Color.White;
            this.btn_min.Name = "btn_min";
            this.btn_min.UseVisualStyleBackColor = false;
            // 
            // btn_max
            // 
            resources.ApplyResources(this.btn_max, "btn_max");
            this.btn_max.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_max.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_max.FlatAppearance.BorderSize = 0;
            this.btn_max.ForeColor = System.Drawing.Color.White;
            this.btn_max.Name = "btn_max";
            this.btn_max.UseVisualStyleBackColor = false;
            this.btn_max.Click += new System.EventHandler(this.btn_max_Click);
            // 
            // btn_Close
            // 
            resources.ApplyResources(this.btn_Close, "btn_Close");
            this.btn_Close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Close.FlatAppearance.BorderSize = 0;
            this.btn_Close.ForeColor = System.Drawing.Color.White;
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.UseVisualStyleBackColor = false;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // Dgv_GetData
            // 
            this.Dgv_GetData.AllowUserToAddRows = false;
            this.Dgv_GetData.AllowUserToDeleteRows = false;
            this.Dgv_GetData.AllowUserToResizeRows = false;
            this.Dgv_GetData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.Dgv_GetData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Dgv_GetData.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.Dgv_GetData, "Dgv_GetData");
            this.Dgv_GetData.Name = "Dgv_GetData";
            this.Dgv_GetData.ReadOnly = true;
            this.Dgv_GetData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgv_GetData_CellContentClick);
            this.Dgv_GetData.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgv_GetData_CellDoubleClick);
            this.Dgv_GetData.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.Dgv_GetData_RowPostPaint);
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Maroon;
            this.label1.Name = "label1";
            // 
            // lblTitel2
            // 
            resources.ApplyResources(this.lblTitel2, "lblTitel2");
            this.lblTitel2.Name = "lblTitel2";
            // 
            // lblCounterService
            // 
            resources.ApplyResources(this.lblCounterService, "lblCounterService");
            this.lblCounterService.Name = "lblCounterService";
            // 
            // lblMinFreeCode
            // 
            resources.ApplyResources(this.lblMinFreeCode, "lblMinFreeCode");
            this.lblMinFreeCode.Name = "lblMinFreeCode";
            // 
            // lblTital3
            // 
            resources.ApplyResources(this.lblTital3, "lblTital3");
            this.lblTital3.Name = "lblTital3";
            // 
            // filterBox1
            // 
            this.filterBox1.EmptyStringText = "Filter ....";
            resources.ApplyResources(this.filterBox1, "filterBox1");
            this.filterBox1.Name = "filterBox1";
            this.filterBox1.Load += new System.EventHandler(this.filterBox1_Load);
            // 
            // FrmChooseData
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblMinFreeCode);
            this.Controls.Add(this.lblTital3);
            this.Controls.Add(this.lblCounterService);
            this.Controls.Add(this.lblTitel2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.filterBox1);
            this.Controls.Add(this.Dgv_GetData);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmChooseData";
            this.Load += new System.EventHandler(this.FrmChoose_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Dgv_GetData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.DataGridView Dgv_GetData;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        protected System.Windows.Forms.Button btn_min;
        internal System.Windows.Forms.Button btn_max;
        protected System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label lblTitel;
        public System.Windows.Forms.Label lblMinFreeCode;
        public System.Windows.Forms.Label lblTital3;
        public System.Windows.Forms.Label lblCounterService;
        public System.Windows.Forms.Label lblTitel2;
        public UserControls.Filter filterBox1;
    }
}