namespace HairDresser.FRMs
{
    partial class FrmPreviewCustmer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPreviewCustmer));
            this.pnlMenuPar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.fLPnlMainButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.btn_story = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.filter1 = new UserControls.Filter();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlMenuPar.SuspendLayout();
            this.fLPnlMainButtons.SuspendLayout();
            this.pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenuPar
            // 
            this.pnlMenuPar.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlMenuPar.Controls.Add(this.lblTitle);
            this.pnlMenuPar.Controls.Add(this.btnExit);
            this.pnlMenuPar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuPar.Location = new System.Drawing.Point(0, 0);
            this.pnlMenuPar.Name = "pnlMenuPar";
            this.pnlMenuPar.Size = new System.Drawing.Size(1073, 45);
            this.pnlMenuPar.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTitle.Location = new System.Drawing.Point(440, 13);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(64, 22);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "العمـــلاء";
            // 
            // fLPnlMainButtons
            // 
            this.fLPnlMainButtons.Controls.Add(this.button1);
            this.fLPnlMainButtons.Controls.Add(this.btn_story);
            this.fLPnlMainButtons.Controls.Add(this.button2);
            this.fLPnlMainButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.fLPnlMainButtons.Location = new System.Drawing.Point(0, 45);
            this.fLPnlMainButtons.Name = "fLPnlMainButtons";
            this.fLPnlMainButtons.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.fLPnlMainButtons.Size = new System.Drawing.Size(1073, 75);
            this.fLPnlMainButtons.TabIndex = 1;
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlBody.Controls.Add(this.panel1);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 120);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1073, 541);
            this.pnlBody.TabIndex = 2;
            this.pnlBody.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBody_Paint);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 73);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1061, 462);
            this.dataGridView1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.button1.Image = global::HairDresser.Properties.Resources.if_db_update_3213;
            this.button1.Location = new System.Drawing.Point(956, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(114, 66);
            this.button1.TabIndex = 0;
            this.button1.Text = "New ";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_story
            // 
            this.btn_story.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.btn_story.Image = global::HairDresser.Properties.Resources.if_Preview_71060;
            this.btn_story.Location = new System.Drawing.Point(836, 3);
            this.btn_story.Name = "btn_story";
            this.btn_story.Size = new System.Drawing.Size(114, 66);
            this.btn_story.TabIndex = 1;
            this.btn_story.Text = "Story";
            this.btn_story.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_story.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btn_story.UseVisualStyleBackColor = true;
            this.btn_story.Click += new System.EventHandler(this.btn_story_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.button2.Image = global::HairDresser.Properties.Resources.iconfinder_Arrow_doodle_16_3847918;
            this.button2.Location = new System.Drawing.Point(716, 3);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(114, 66);
            this.button2.TabIndex = 2;
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnExit
            // 
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Image = ((System.Drawing.Image)(resources.GetObject("btnExit.Image")));
            this.btnExit.Location = new System.Drawing.Point(0, 0);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(34, 32);
            this.btnExit.TabIndex = 7;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // filter1
            // 
            this.filter1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.filter1.EmptyStringText = "تصفية البيانات ...";
            this.filter1.Font = new System.Drawing.Font("Times New Roman", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.filter1.Location = new System.Drawing.Point(22, 34);
            this.filter1.Name = "filter1";
            this.filter1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.filter1.Size = new System.Drawing.Size(1032, 22);
            this.filter1.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.filter1);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1073, 541);
            this.panel1.TabIndex = 2;
            // 
            // FrmPreviewCustmer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1073, 661);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.fLPnlMainButtons);
            this.Controls.Add(this.pnlMenuPar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmPreviewCustmer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmPreviewCustmer";
            this.Load += new System.EventHandler(this.FrmPreviewCustmer_Load);
            this.pnlMenuPar.ResumeLayout(false);
            this.pnlMenuPar.PerformLayout();
            this.fLPnlMainButtons.ResumeLayout(false);
            this.pnlBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMenuPar;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.FlowLayoutPanel fLPnlMainButtons;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btn_story;
        private UserControls.Filter filter1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel panel1;
    }
}