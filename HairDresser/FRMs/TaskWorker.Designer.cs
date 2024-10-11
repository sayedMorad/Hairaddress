namespace HairDresser.FRMs
{
    partial class TaskWorker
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TaskWorker));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlMainBtn = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.ButtonDisplayTasks = new HairDresser.UC.CirculeButton();
            this.ButtonQuaryCounterTask = new HairDresser.UC.CirculeButton();
            this.buttonAddTaskWorker = new HairDresser.UC.CirculeButton();
            this.buttonAddWorker = new HairDresser.UC.CirculeButton();
            this.buttonWorker = new HairDresser.UC.CirculeButton();
            this.pnlMainSource = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.pnlMainBtn.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1003, 47);
            this.panel1.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.Location = new System.Drawing.Point(969, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(34, 34);
            this.btnClose.TabIndex = 6;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(447, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 26);
            this.label1.TabIndex = 0;
            this.label1.Text = "شاشة العاملين";
            // 
            // pnlMainBtn
            // 
            this.pnlMainBtn.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlMainBtn.Controls.Add(this.tableLayoutPanel1);
            this.pnlMainBtn.Location = new System.Drawing.Point(0, 48);
            this.pnlMainBtn.Name = "pnlMainBtn";
            this.pnlMainBtn.Size = new System.Drawing.Size(1003, 103);
            this.pnlMainBtn.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 5;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.83333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.83333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.83333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.83333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.Controls.Add(this.ButtonDisplayTasks, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.ButtonQuaryCounterTask, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.buttonAddTaskWorker, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.buttonAddWorker, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.buttonWorker, 3, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(517, 5);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(486, 100);
            this.tableLayoutPanel1.TabIndex = 5;
            // 
            // ButtonDisplayTasks
            // 
            this.ButtonDisplayTasks.BackColor = System.Drawing.Color.Maroon;
            this.ButtonDisplayTasks.FlatAppearance.BorderSize = 0;
            this.ButtonDisplayTasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ButtonDisplayTasks.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButtonDisplayTasks.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ButtonDisplayTasks.Location = new System.Drawing.Point(104, 3);
            this.ButtonDisplayTasks.Name = "ButtonDisplayTasks";
            this.ButtonDisplayTasks.Size = new System.Drawing.Size(75, 94);
            this.ButtonDisplayTasks.TabIndex = 5;
            this.ButtonDisplayTasks.Text = "عرض المهام";
            this.ButtonDisplayTasks.UseVisualStyleBackColor = false;
            this.ButtonDisplayTasks.Click += new System.EventHandler(this.ButtonDisplayTasks_Click);
            // 
            // ButtonQuaryCounterTask
            // 
            this.ButtonQuaryCounterTask.BackColor = System.Drawing.Color.Maroon;
            this.ButtonQuaryCounterTask.FlatAppearance.BorderSize = 0;
            this.ButtonQuaryCounterTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ButtonQuaryCounterTask.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButtonQuaryCounterTask.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ButtonQuaryCounterTask.Location = new System.Drawing.Point(3, 3);
            this.ButtonQuaryCounterTask.Name = "ButtonQuaryCounterTask";
            this.ButtonQuaryCounterTask.Size = new System.Drawing.Size(75, 94);
            this.ButtonQuaryCounterTask.TabIndex = 4;
            this.ButtonQuaryCounterTask.Text = "عداد مهام العاملين";
            this.ButtonQuaryCounterTask.UseVisualStyleBackColor = false;
            this.ButtonQuaryCounterTask.Click += new System.EventHandler(this.ButtonQuaryCounterTask_Click);
            // 
            // buttonAddTaskWorker
            // 
            this.buttonAddTaskWorker.BackColor = System.Drawing.Color.Maroon;
            this.buttonAddTaskWorker.FlatAppearance.BorderSize = 0;
            this.buttonAddTaskWorker.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAddTaskWorker.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAddTaskWorker.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonAddTaskWorker.Location = new System.Drawing.Point(205, 3);
            this.buttonAddTaskWorker.Name = "buttonAddTaskWorker";
            this.buttonAddTaskWorker.Size = new System.Drawing.Size(75, 94);
            this.buttonAddTaskWorker.TabIndex = 2;
            this.buttonAddTaskWorker.Text = "توزيع المهام";
            this.buttonAddTaskWorker.UseVisualStyleBackColor = false;
            this.buttonAddTaskWorker.Click += new System.EventHandler(this.buttonAddTaskWorker_Click);
            // 
            // buttonAddWorker
            // 
            this.buttonAddWorker.BackColor = System.Drawing.Color.Maroon;
            this.buttonAddWorker.FlatAppearance.BorderSize = 0;
            this.buttonAddWorker.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAddWorker.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAddWorker.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonAddWorker.Location = new System.Drawing.Point(407, 3);
            this.buttonAddWorker.Name = "buttonAddWorker";
            this.buttonAddWorker.Size = new System.Drawing.Size(75, 94);
            this.buttonAddWorker.TabIndex = 1;
            this.buttonAddWorker.Text = "New";
            this.buttonAddWorker.UseVisualStyleBackColor = false;
            this.buttonAddWorker.Click += new System.EventHandler(this.buttonAddWorker_Click);
            // 
            // buttonWorker
            // 
            this.buttonWorker.BackColor = System.Drawing.Color.Maroon;
            this.buttonWorker.FlatAppearance.BorderSize = 0;
            this.buttonWorker.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonWorker.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonWorker.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonWorker.Location = new System.Drawing.Point(306, 3);
            this.buttonWorker.Name = "buttonWorker";
            this.buttonWorker.Size = new System.Drawing.Size(75, 94);
            this.buttonWorker.TabIndex = 3;
            this.buttonWorker.Text = "العمال";
            this.buttonWorker.UseVisualStyleBackColor = false;
            this.buttonWorker.Click += new System.EventHandler(this.buttonWorker_Click);
            // 
            // pnlMainSource
            // 
            this.pnlMainSource.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMainSource.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMainSource.Location = new System.Drawing.Point(0, 152);
            this.pnlMainSource.Name = "pnlMainSource";
            this.pnlMainSource.Size = new System.Drawing.Size(1003, 554);
            this.pnlMainSource.TabIndex = 3;
            // 
            // TaskWorker
            // 
            this.AllowDrop = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1003, 706);
            this.Controls.Add(this.pnlMainSource);
            this.Controls.Add(this.pnlMainBtn);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TaskWorker";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TaskWorker";
            this.Load += new System.EventHandler(this.TaskWorker_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlMainBtn.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private UC.CirculeButton buttonAddWorker;
        private System.Windows.Forms.Panel pnlMainBtn;
        private System.Windows.Forms.Label label1;
        private UC.CirculeButton buttonAddTaskWorker;
        private System.Windows.Forms.Button btnClose;
        private UC.CirculeButton buttonWorker;
        public System.Windows.Forms.Panel pnlMainSource;
        private UC.CirculeButton ButtonQuaryCounterTask;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private UC.CirculeButton ButtonDisplayTasks;
    }
}