namespace HairDresser.UC
{
    partial class AddTasksForWorkerNew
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
            this.components = new System.ComponentModel.Container();
            this.cmboxWorker = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dtPFrom = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblJob = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblCivil = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblNationalty = new System.Windows.Forms.Label();
            this.lblNationaltyTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dTPTo = new System.Windows.Forms.DateTimePicker();
            this.btnAddService = new System.Windows.Forms.Button();
            this.btnSaveTasks = new System.Windows.Forms.Button();
            this.btnAddOtherTask = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.حذفالخدمةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmboxWorker
            // 
            this.cmboxWorker.FormattingEnabled = true;
            this.cmboxWorker.Location = new System.Drawing.Point(17, 26);
            this.cmboxWorker.Margin = new System.Windows.Forms.Padding(5);
            this.cmboxWorker.Name = "cmboxWorker";
            this.cmboxWorker.Size = new System.Drawing.Size(199, 29);
            this.cmboxWorker.TabIndex = 10;
            this.cmboxWorker.SelectedIndexChanged += new System.EventHandler(this.cmboxWorker_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(224, 29);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label2.Size = new System.Drawing.Size(124, 21);
            this.label2.TabIndex = 9;
            this.label2.Text = "اختر العمال المناسب : ";
            // 
            // dtPFrom
            // 
            this.dtPFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtPFrom.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtPFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtPFrom.Location = new System.Drawing.Point(728, 37);
            this.dtPFrom.Margin = new System.Windows.Forms.Padding(5);
            this.dtPFrom.Name = "dtPFrom";
            this.dtPFrom.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtPFrom.Size = new System.Drawing.Size(158, 24);
            this.dtPFrom.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Location = new System.Drawing.Point(884, 38);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label1.Size = new System.Drawing.Size(44, 22);
            this.label1.TabIndex = 7;
            this.label1.Text = " من :";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblJob);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.lblCivil);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.lblPhone);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.lblNationalty);
            this.groupBox1.Controls.Add(this.lblNationaltyTitle);
            this.groupBox1.Controls.Add(this.lblName);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(3, 72);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(328, 248);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "بيانات العامل ";
            // 
            // lblJob
            // 
            this.lblJob.Location = new System.Drawing.Point(17, 184);
            this.lblJob.Name = "lblJob";
            this.lblJob.Size = new System.Drawing.Size(245, 27);
            this.lblJob.TabIndex = 9;
            this.lblJob.Text = "label10";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(268, 185);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(57, 21);
            this.label11.TabIndex = 8;
            this.label11.Text = "الوظيفة :";
            // 
            // lblCivil
            // 
            this.lblCivil.Location = new System.Drawing.Point(17, 148);
            this.lblCivil.Name = "lblCivil";
            this.lblCivil.Size = new System.Drawing.Size(245, 27);
            this.lblCivil.TabIndex = 7;
            this.lblCivil.Text = "label8";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(268, 149);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(49, 21);
            this.label9.TabIndex = 6;
            this.label9.Text = "الهوية :";
            // 
            // lblPhone
            // 
            this.lblPhone.Location = new System.Drawing.Point(17, 112);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(245, 27);
            this.lblPhone.TabIndex = 5;
            this.lblPhone.Text = "label6";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(268, 113);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(52, 21);
            this.label7.TabIndex = 4;
            this.label7.Text = "الهاتف :";
            // 
            // lblNationalty
            // 
            this.lblNationalty.Location = new System.Drawing.Point(17, 76);
            this.lblNationalty.Name = "lblNationalty";
            this.lblNationalty.Size = new System.Drawing.Size(245, 27);
            this.lblNationalty.TabIndex = 3;
            this.lblNationalty.Text = "label4";
            // 
            // lblNationaltyTitle
            // 
            this.lblNationaltyTitle.AutoSize = true;
            this.lblNationaltyTitle.Location = new System.Drawing.Point(268, 77);
            this.lblNationaltyTitle.Name = "lblNationaltyTitle";
            this.lblNationaltyTitle.Size = new System.Drawing.Size(57, 21);
            this.lblNationaltyTitle.TabIndex = 2;
            this.lblNationaltyTitle.Text = "الجنسية :";
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(17, 40);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(245, 27);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "label4";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(268, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 21);
            this.label3.TabIndex = 0;
            this.label3.Text = "الاسم :";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(690, 39);
            this.label4.Name = "label4";
            this.label4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label4.Size = new System.Drawing.Size(34, 21);
            this.label4.TabIndex = 12;
            this.label4.Text = "الي :";
            // 
            // dTPTo
            // 
            this.dTPTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dTPTo.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dTPTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dTPTo.Location = new System.Drawing.Point(514, 37);
            this.dTPTo.Margin = new System.Windows.Forms.Padding(5);
            this.dTPTo.Name = "dTPTo";
            this.dTPTo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dTPTo.Size = new System.Drawing.Size(171, 24);
            this.dTPTo.TabIndex = 13;
            // 
            // btnAddService
            // 
            this.btnAddService.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddService.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnAddService.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddService.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnAddService.Location = new System.Drawing.Point(763, 72);
            this.btnAddService.Name = "btnAddService";
            this.btnAddService.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnAddService.Size = new System.Drawing.Size(161, 35);
            this.btnAddService.TabIndex = 14;
            this.btnAddService.Text = "اختر الخدمة للعامل ..";
            this.btnAddService.UseVisualStyleBackColor = false;
            this.btnAddService.Click += new System.EventHandler(this.btnAddService_Click);
            // 
            // btnSaveTasks
            // 
            this.btnSaveTasks.BackColor = System.Drawing.Color.ForestGreen;
            this.btnSaveTasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveTasks.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveTasks.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnSaveTasks.Location = new System.Drawing.Point(191, 386);
            this.btnSaveTasks.Name = "btnSaveTasks";
            this.btnSaveTasks.Size = new System.Drawing.Size(133, 51);
            this.btnSaveTasks.TabIndex = 15;
            this.btnSaveTasks.Text = "حفظ المهام";
            this.btnSaveTasks.UseVisualStyleBackColor = false;
            this.btnSaveTasks.Click += new System.EventHandler(this.btnSaveTasks_Click);
            // 
            // btnAddOtherTask
            // 
            this.btnAddOtherTask.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAddOtherTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddOtherTask.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddOtherTask.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnAddOtherTask.Location = new System.Drawing.Point(17, 387);
            this.btnAddOtherTask.Name = "btnAddOtherTask";
            this.btnAddOtherTask.Size = new System.Drawing.Size(139, 51);
            this.btnAddOtherTask.TabIndex = 19;
            this.btnAddOtherTask.Text = "إضافة مهمة من فرع اخر";
            this.btnAddOtherTask.UseVisualStyleBackColor = false;
            this.btnAddOtherTask.Click += new System.EventHandler(this.btnAddOtherTask_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.ContextMenuStrip = this.contextMenuStrip1;
            this.dataGridView1.Location = new System.Drawing.Point(350, 113);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dataGridView1.Size = new System.Drawing.Size(591, 419);
            this.dataGridView1.TabIndex = 20;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.حذفالخدمةToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(145, 26);
            // 
            // حذفالخدمةToolStripMenuItem
            // 
            this.حذفالخدمةToolStripMenuItem.Name = "حذفالخدمةToolStripMenuItem";
            this.حذفالخدمةToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.حذفالخدمةToolStripMenuItem.Text = "حذف الخدمة ..";
            this.حذفالخدمةToolStripMenuItem.Click += new System.EventHandler(this.حذفالخدمةToolStripMenuItem_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(803, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(121, 21);
            this.label5.TabIndex = 21;
            this.label5.Text = "تاريخ الخدمات المقدمة";
            // 
            // AddTasksForWorkerNew
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnAddOtherTask);
            this.Controls.Add(this.btnSaveTasks);
            this.Controls.Add(this.btnAddService);
            this.Controls.Add(this.dTPTo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cmboxWorker);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtPFrom);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "AddTasksForWorkerNew";
            this.Size = new System.Drawing.Size(950, 550);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmboxWorker;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtPFrom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblJob;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblCivil;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblNationalty;
        private System.Windows.Forms.Label lblNationaltyTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dTPTo;
        private System.Windows.Forms.Button btnAddService;
        private System.Windows.Forms.Button btnSaveTasks;
        private System.Windows.Forms.Button btnAddOtherTask;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem حذفالخدمةToolStripMenuItem;
    }
}
