using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserControls;
using System.Threading;
using HairDresser.Classes;

namespace HairDresser.UC
{
    public partial class PartnerShipFeatures : UserControl
    {
        public PartnerShipFeatures()
        {
            InitializeComponent();
            filter1.FilterTextChanged += new System.EventHandler(BoxFilter_FilterTextChanged);
        }
        public void RefreshData()
        {
            
            Thread th = new Thread(LoadRequestedData);
            th.Start(this);
            //AddListview(LoadData);
            //pnlDetail.Visible = false;
            panel3.Visible = true;
            panel3.BringToFront();

        }


        Classes.Partnership clsPart = new Classes.Partnership();
        DataTable LoadData ;
        DataTable dt;
        DataView DV;
        bool custmerData = false;
        private void PartnerShipFeatures_Load(object sender, EventArgs e)
        {
            if (User.AdminOK != true && User.CurrentUserLevel != 1)
            {
                button1.Visible = false;
            }
                DataTable dt = clsPart.GetPartnership();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    Label lbl = new Label();
                    lbl.Text = r[1].ToString();
                    lbl.AutoSize = false;
                    lbl.Size = new Size(120, 75);
                    lbl.BackColor = Color.LimeGreen;
                    lbl.Font = new Font("times new roman", 16, FontStyle.Bold);
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    
                    //listView1.Items.Add(r[1].ToString());

                }
                RefreshData();
                //Thread th = new Thread(LoadRequestedData);
                //th.Start(this);
                AddListview(LoadData);
            }
        }
        public void LoadRequestedData(object obj)
        {
            Control ctrl = (Control)obj;
            //if (LoadData != null)
            //    LoadData.Clear();
            if(!custmerData)
                LoadData = clsPart.GetAllFeaturePartnership();
            else
            {
                dt = clsPart.GetCutmerPartnership();
                //يخفى العمود ولكن يسبب خطأ لانه لا يقراه بعد ذلك
                // dt.Columns["part_ID"].ColumnMapping = MappingType.Hidden;
                dt.Columns["Name"].ColumnName = "اسم العميل";
                dt.Columns["Ps_NamePart"].ColumnName = "نوع الاشتراك";
                dt.Columns["Part_Date"].ColumnName = "تاريخ الاشتراك";
                dt.Columns["Part_RenewDate"].ColumnName = "تاريخ انتهاء الاشتراك";
                dt.Columns["Part_PayedValue"].ColumnName = "القيمة المدفوعة";
                dt.Columns["us_Username"].ColumnName = "اسم الكاشير";
                dt.Columns["Part_IsAvailable"].ColumnName = "متاح / لا";
                dt.Columns["Part_IsVisa"].ColumnName = "مدفوع بالفيزا";
            }
           //AddListview(LoadData);
        }

        void AddListview(DataTable data)
        {
            DGVData.DataSource = data;
            if (custmerData)
            {
                try
                {
                    DGVData.Columns["part_ID"].Visible = false;
                    DGVData.Columns["Part_CreateDate"].Visible = false;
                    DGVData.Columns["Part_SheftId"].Visible = false;
                    DGVData.Columns["Part_IdCustmer"].Visible = false;
                    DGVData.Columns["Part_IdPartnerType"].Visible = false;
                }
                catch
                {

                }
                
            }
           
        }
        private void filter1_FilterTextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnAddPartner_Click(object sender, EventArgs e)
        {
            UC.AddPartnershipForCustmer uc = new AddPartnershipForCustmer();
            uc.IsNew = true;
            this.panel2.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            uc.BringToFront();
            uc.Visible = true;
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            FRMs.FrmConstData frmConst = new FRMs.FrmConstData();
            frmConst.FromName = "Add";
            
            frmConst.ShowDialog();
        }

        private void DGVData_DoubleClick(object sender, EventArgs e)
        {
            if (!custmerData)
            {
                int p = 0;
                int.TryParse(DGVData.CurrentRow.Cells["كود الاشتراك"].Value.ToString(), out p);
                clsPart.GetRecorderFeaturePartnership(p);
                FRMs.FrmConstData frmFeatrue = new FRMs.FrmConstData();
                frmFeatrue.txtCode.Text = clsPart.IdPartner.ToString();
                frmFeatrue.txtName.Text = clsPart.NamePart;
                frmFeatrue.txtDayPoird.Text = clsPart.ExpiredPartner.ToString();
                frmFeatrue.txtCostPartnership.Text = clsPart.CostPartner.ToString();
                frmFeatrue.txtCountGift.Text = clsPart.CountFreeServiceConditional.ToString();
                frmFeatrue.txtCountFreeSer.Text = clsPart.CountFreeServices.ToString();
                frmFeatrue.txtCountServicesToGift.Text = clsPart.CountServiceToGetGiftCondtion.ToString();
                frmFeatrue.txtServiceValueToGift.Text = clsPart.ServiceAmountToGitGift.ToString();
                frmFeatrue.txtValueFreeServ.Text = clsPart.FreeServiceAmount.ToString();
                frmFeatrue.txtValueServiceToDisAmount.Text = clsPart.ServiceAmountToDiscountValue.ToString();
                frmFeatrue.txtValueServiceToDiscount.Text = clsPart.ServiceAmountToPrecentDiscount.ToString();
                frmFeatrue.txtDiscountAmount.Text = clsPart.DiscntAmnt.ToString();
                frmFeatrue.txtDiscountPercent.Text = clsPart.DiscountPrecent.ToString();
                frmFeatrue.cboGiftCount.Checked = clsPart.IsCFreeSCondtionAvalible;
                frmFeatrue.FromName = "UpDate";
                frmFeatrue.btnSaveUpdate.Text = "  تعديل ";
                frmFeatrue.ShowDialog();
            }
            else
            {
                UC.AddPartnershipForCustmer uc = new AddPartnershipForCustmer();
                uc.IsNew = false;
                int CstmrId,typPart,Idpart;
                decimal cost;
                int.TryParse(DGVData.CurrentRow.Cells["Part_IdCustmer"].Value.ToString(), out CstmrId);
                uc.CustmerID = CstmrId;
                uc.NameCustmr =DGVData.CurrentRow.Cells["اسم العميل"].Value.ToString();
                uc.DatePart =DGVData.CurrentRow.Cells["تاريخ الاشتراك"].Value.ToString();
                int.TryParse(DGVData.CurrentRow.Cells["Part_IdPartnerType"].Value.ToString(), out typPart);
                uc.TypePartID =typPart;
                int.TryParse(DGVData.CurrentRow.Cells["part_ID"].Value.ToString(), out Idpart);
                uc.PartnershipID = Idpart;
                decimal.TryParse(DGVData.CurrentRow.Cells["القيمة المدفوعة"].Value.ToString(), out cost);
                uc.CostPart = cost;
                uc.costLastPartner = cost;
                bool visa;
                bool.TryParse(DGVData.CurrentRow.Cells["مدفوع بالفيزا"].Value.ToString(), out visa);
                uc.PayVisa = visa;
                this.panel2.Controls.Add(uc);
                uc.Dock = DockStyle.Fill;
                uc.BringToFront();
                uc.Visible = true;
                //btnCustmers_Click(sender, e);
            }
            
        }
        private void BoxFilter_FilterTextChanged(object sender, EventArgs e)
        {

            if (LoadData == null) return;
            //throw new NotImplementedException();
            if (custmerData)
                LoadData = dt;
            string Field = "";
            if ((filter1.Text == string.Empty) || (filter1.Text == filter1.EmptyStringText))
            {
                Field = string.Empty;
                DGVData.DataSource = LoadData;

                return;
            }
            DV = new DataView(LoadData);
            int i = 0;

            string sColumn = "";

            for (i = 0; i < LoadData.Columns.Count; i++)
            {
                if (Field.Trim() != "") Field = Field + " OR ";


                switch (LoadData.Columns[i].DataType.ToString())
                {
                    case "System.String":
                        sColumn = string.Format("[{0}] like '{1}%' ", LoadData.Columns[i].ColumnName, filter1.Text);
                        break;
                    case "System.DateTime":
                        DateTime date;
                        bool Ret = DateTime.TryParse(filter1.Text, out date);
                        if (Ret)
                            sColumn = string.Format("[{0}] >= '{1}' and [{0}] <'{2}' ", LoadData.Columns[i].ColumnName, date.ToShortDateString(), date.AddDays(1).ToShortDateString());
                        break;
                    case "System.Byte":
                    case "System.Int16":
                    case "System.Int32":
                    case "System.Int64":
                        Int64 value = -1;
                        bool ret = Int64.TryParse(filter1.Text, out value);
                        if (ret)
                            sColumn = string.Format("[{0}] = {1}", LoadData.Columns[i].ColumnName, value);
                        break;


                }


                Field = string.Format("{0} {1} ", Field, sColumn);

            }

            DV.RowFilter = Field;
            DGVData.DataSource = DV;

        }
        public Filter FilterText
        {

            get { return filter1; }

        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            custmerData = false;
            RefreshData();
            AddListview(LoadData);
        }

        private void btnCustmers_Click(object sender, EventArgs e)
        {
            custmerData = true;
            Thread th = new Thread(LoadRequestedData);
            th.Start(this);
            AddListview(dt);
        }
    }
}
