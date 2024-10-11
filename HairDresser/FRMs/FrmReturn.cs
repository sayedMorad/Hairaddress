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
    public partial class FrmReturn : Form
    {
        public FrmReturn()
        {
            InitializeComponent();
        }
        Classes.Return clsReturn = new Classes.Return();
        Classes.Customer clsCustmer = new Classes.Customer();
        public int CustmerId,OrderId, detailsId,Qte,ProductId;
        public decimal Amount, Price;
        public string NameCustmer;
        public bool CheckFrm = false; //حتي اذا اغلق الشاشة بدون الحفظ لا تتاثر شاشة البيع

        private void btn_CustmerChoose_Click(object sender, EventArgs e)
        {

            FrmChooseData frmChos = new FrmChooseData();
            frmChos.LoadData = clsCustmer.GetAll();
            frmChos.lblTitel.Text = "العملاء";
            frmChos.ShowDialog();
            NameCustmer= frmChos.Dgv_GetData.CurrentRow.Cells[1].Value.ToString();
            txtCustmer.Text = NameCustmer;
            CustmerId = Convert.ToInt32(frmChos.Dgv_GetData.CurrentRow.Cells[0].Value);
            Boolean Check = Convert.ToBoolean(frmChos.Dgv_GetData.CurrentRow.Cells["الاشتراك"].Value);

        }

        private void txtCodeService_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int.TryParse(txtCodeService.Text, out detailsId);
                DataTable dt=clsReturn.GetData(detailsId);
                if (dt.Rows.Count > 0)
                {
                    txtCategry.Text = dt.Rows[0]["Cg_Description"].ToString();
                    txtNameService.Text = dt.Rows[0]["P_NameProduct"].ToString();
                    decimal.TryParse(dt.Rows[0]["Price"].ToString(), out Price);
                    txtValue.Text = Price.ToString();
                    int.TryParse(dt.Rows[0]["QTE"].ToString(), out Qte);
                    txtQty.Text = Qte.ToString();
                    decimal.TryParse(dt.Rows[0]["Amount"].ToString(), out Amount);
                    txtAmount.Text = Amount.ToString();
                    txtCustmer.Text = dt.Rows[0]["Name"].ToString();
                    int.TryParse(dt.Rows[0]["Custmer_ID"].ToString(), out CustmerId);
                    if (CustmerId == 0)
                    {
                        txtCustmer.Text = "نقدية";
                        btn_CustmerChoose.Enabled = true;
                    }
                    int.TryParse(dt.Rows[0]["ID_ORDER"].ToString(), out OrderId);
                    int.TryParse(dt.Rows[0]["Id_PRODUCT"].ToString(), out ProductId);
                }
                else
                {
                    return;
                }
               
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Classes.Order clsOrder = new Classes.Order();
            if ( txtCodeService.Text != string.Empty)
            {
                if(txtReson.Text != string.Empty)
                {
                    if(CustmerId != 0)
                    {
                        clsOrder.ProductID = ProductId;
                        clsOrder.VoiceID = detailsId;//Convert.ToInt32(txtCodeService.Text); //رقم IDOrderDetailsالفاتورة 
                        clsOrder.Qty =Qte;// Convert.ToInt32(DGV_Products.Rows[i].Cells[4].Value.ToString());
                        clsOrder.Price = Price;//Convert.ToDecimal(DGV_Products.Rows[i].Cells[3].Value.ToString());
                        clsOrder.Reson = txtReson.Text;
                        clsOrder.AmountItem = Amount;//.ToDecimal(DGV_Products.Rows[i].Cells[5].Value.ToString());
                        clsOrder.CustmerID = CustmerId;
                        NameCustmer = txtCustmer.Text;
                        clsOrder.ReturnSales();
                        CheckFrm = true;
                        btn_Exit_Click(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("لابد ان يتم اختيار عميل لتتم عملية الارجاع", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        btn_CustmerChoose.Enabled = true;
                        btn_CustmerChoose.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("لابد من تحديد سبب لعملية المرتجعات", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("لابد من تحديد المنتج الذي سيتم ارجاعه", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
