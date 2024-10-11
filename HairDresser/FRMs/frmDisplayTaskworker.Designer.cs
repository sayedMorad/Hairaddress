namespace HairDresser.FRMs
{
    partial class frmDisplayTaskworker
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDisplayTaskworker));
            this.panelTital = new System.Windows.Forms.Panel();
            this.panelDisplayG = new System.Windows.Forms.Panel();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panelTital.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTital
            // 
            this.panelTital.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panelTital.Controls.Add(this.label1);
            this.panelTital.Controls.Add(this.btn_Exit);
            this.panelTital.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTital.Location = new System.Drawing.Point(0, 0);
            this.panelTital.Name = "panelTital";
            this.panelTital.Size = new System.Drawing.Size(1081, 53);
            this.panelTital.TabIndex = 0;
            // 
            // panelDisplayG
            // 
            this.panelDisplayG.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelDisplayG.Location = new System.Drawing.Point(0, 52);
            this.panelDisplayG.Name = "panelDisplayG";
            this.panelDisplayG.Size = new System.Drawing.Size(1081, 538);
            this.panelDisplayG.TabIndex = 1;
            // 
            // btn_Exit
            // 
            this.btn_Exit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Exit.FlatAppearance.BorderSize = 0;
            this.btn_Exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Exit.Image = ((System.Drawing.Image)(resources.GetObject("btn_Exit.Image")));
            this.btn_Exit.Location = new System.Drawing.Point(1035, 12);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new System.Drawing.Size(34, 34);
            this.btn_Exit.TabIndex = 7;
            this.btn_Exit.UseVisualStyleBackColor = true;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(477, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 22);
            this.label1.TabIndex = 8;
            this.label1.Text = "عرض مهام الموظفات";
            // 
            // frmDisplayTaskworker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1081, 590);
            this.Controls.Add(this.panelDisplayG);
            this.Controls.Add(this.panelTital);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmDisplayTaskworker";
            this.Text = "frmDisplayTaskworker";
            this.Load += new System.EventHandler(this.frmDisplayTaskworker_Load);
            this.panelTital.ResumeLayout(false);
            this.panelTital.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTital;
        private System.Windows.Forms.Panel panelDisplayG;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.Label label1;
    }
}