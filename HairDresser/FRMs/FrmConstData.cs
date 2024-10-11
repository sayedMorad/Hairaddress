using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HairDresser.FRMs
{
    public partial class FrmConstData : Form
    {
        public FrmConstData()
        {
            InitializeComponent();
        }
        Classes.Order clsOrder = new Classes.Order();
        Classes.Products clsProduct = new Classes.Products();
        Classes.Partnership clsPartner = new Classes.Partnership();
        public string FromName { get; set; }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
       
       
        private void btnSaveUpdate_Click(object sender, EventArgs e)
        {
            decimal  ValueFreeServes, AmountServise,Cost,DiscountAmont;
            decimal ValSrvToDisPre,ValSrvToDisAmount;
            int CountFreeServes,DayPiord,DiscountPre,countGift,countServiceTogift;
            decimal.TryParse(txtCostPartnership.Text, out Cost);
            decimal.TryParse(txtDiscountAmount.Text, out DiscountAmont);
            decimal.TryParse(txtServiceValueToGift.Text, out AmountServise);
            decimal.TryParse(txtValueFreeServ.Text, out ValueFreeServes);
            decimal.TryParse(txtValueServiceToDiscount.Text, out ValSrvToDisPre);
            decimal.TryParse(txtValueServiceToDisAmount.Text, out ValSrvToDisAmount);
            int.TryParse(txtDayPoird.Text, out DayPiord);
            int.TryParse(txtDiscountPercent.Text, out DiscountPre);
            int.TryParse(txtCountFreeSer.Text, out CountFreeServes);
            int.TryParse(txtCountGift.Text, out countGift);
            int.TryParse(txtCountServicesToGift.Text, out countServiceTogift);
            clsPartner.NamePart = txtName.Text;
            clsPartner.CostPartner = Cost;//txtCostPartnership.Text; 
            clsPartner.DiscountPrecent = DiscountPre;//txtDiscountPercent.Text;
            clsPartner.DiscntAmnt = DiscountAmont;//txtDiscountAmount.Text;
            clsPartner.CountFreeServices = CountFreeServes;//txtCountFreeSer.Text;
            clsPartner.CountFreeServiceConditional = countGift;//txtCountGift.Text;
            clsPartner.CountServiceToGetGiftCondtion = countServiceTogift;// txtCountServicesToGift.Text;
            clsPartner.ExpiredPartner = DayPiord;//txtDayPoird.Text;
            clsPartner.FreeServiceAmount = ValueFreeServes;//txtValueFreeServ.Text;
            clsPartner.ServiceAmountToPrecentDiscount = ValSrvToDisPre;// txtValueServiceToDiscount;
            clsPartner.ServiceAmountToGitGift = AmountServise;// txtServiceValueToGift.Text;
            clsPartner.ServiceAmountToDiscountValue = ValSrvToDisAmount;// txtValueServiceToDisAmount.Text;
            clsPartner.IsCFreeSCondtionAvalible = cboGiftCount.Checked;
            if (FromName == "Add")
            {
               
                clsPartner.AddFeaturePartner(clsPartner.AddTypePatner());

            }else if (FromName == "UpDate")
            {
                int part;
                int.TryParse(txtCode.Text, out part);
                if (clsPartner.UpdateTypePatner(part))
                {
                    clsPartner.UpdateFeaturePartner(part);
                    btnSaveUpdate.Enabled = false;
                    txtCountFreeSer.Enabled = false;
                    txtCostPartnership.Enabled = false;
                    //  txtAmountServeAcount.Enabled = false;
                    txtValueFreeServ.Enabled = false;
                    txtDayPoird.Enabled = false;
                   

                    MessageBox.Show("لقد تم التعديل بنجاح", "Info");

                }
            }
            
        }

        private void FrmConstData_Load(object sender, EventArgs e)
        {
           
        }

        private void btn_OpenTXT_Click(object sender, EventArgs e)
        {

        }
    }
}
