namespace HairDresser.FRMs
{
    partial class FrmPOSPrintStokin1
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
            this.StocksInBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsReportC = new HairDresser.FRMs.dsReportC();
            this.DGVLoadData = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.filterBox1 = new UserControls.Filter();
            ((System.ComponentModel.ISupportInitialize)(this.StocksInBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsReportC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVLoadData)).BeginInit();
            this.SuspendLayout();
            // 
            // StocksInBindingSource
            // 
            this.StocksInBindingSource.DataMember = "StocksIn";
            this.StocksInBindingSource.DataSource = this.dsReportC;
            // 
            // dsReportC
            // 
            this.dsReportC.DataSetName = "dsReportC";
            this.dsReportC.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // DGVLoadData
            // 
            this.DGVLoadData.AllowUserToAddRows = false;
            this.DGVLoadData.AllowUserToDeleteRows = false;
            this.DGVLoadData.AllowUserToResizeColumns = false;
            this.DGVLoadData.AllowUserToResizeRows = false;
            this.DGVLoadData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DGVLoadData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGVLoadData.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.DGVLoadData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVLoadData.Location = new System.Drawing.Point(12, 54);
            this.DGVLoadData.Name = "DGVLoadData";
            this.DGVLoadData.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.DGVLoadData.Size = new System.Drawing.Size(862, 463);
            this.DGVLoadData.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.groupBox1.Location = new System.Drawing.Point(12, 523);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(862, 76);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // filterBox1
            // 
            this.filterBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.filterBox1.EmptyStringText = "تصفية البيانات ....";
            this.filterBox1.Font = new System.Drawing.Font("Times New Roman", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.filterBox1.Location = new System.Drawing.Point(63, 13);
            this.filterBox1.Name = "filterBox1";
            this.filterBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.filterBox1.Size = new System.Drawing.Size(767, 22);
            this.filterBox1.TabIndex = 3;
            // 
            // FrmPOSPrintStokin1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(886, 611);
            this.Controls.Add(this.filterBox1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.DGVLoadData);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FrmPOSPrintStokin1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmReportStocksIn_Load);
            ((System.ComponentModel.ISupportInitialize)(this.StocksInBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsReportC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVLoadData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.BindingSource StocksInBindingSource;
        private dsReportC dsReportC;
        private System.Windows.Forms.DataGridView DGVLoadData;
        private System.Windows.Forms.GroupBox groupBox1;
        private UserControls.Filter filterBox1;
    }
}