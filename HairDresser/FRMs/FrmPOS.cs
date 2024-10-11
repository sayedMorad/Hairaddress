using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using HairDresser.Classes;
using Microsoft.VisualBasic;
using Zen.Barcode;

namespace HairDresser.FRMs
{
    public partial class FrmPOS : Form
    {
        public FrmPOS()
        {

            Thread.CurrentThread.CurrentUICulture
               = new System.Globalization.CultureInfo(Properties.Settings.Default.Lang);
            InitializeComponent();
            CreateDT();
            // getGatogery();
        }
        #region All Varebiles
        Classes.Category clsCatgry = new Classes.Category();
        Classes.Order clsOrder = new Classes.Order();
        Classes.Customer clsCustmer = new Classes.Customer();
        Classes.Products clsProducts = new Classes.Products();
        Partnership ClsPartnership = new Partnership();
        FreeServecs clsFreeServec = new FreeServecs();
        Payment clsPayment = new Payment();
        TaxVAT clsVat = new TaxVAT();
        /* ValueServiceToCounter قيمة الخدمة حتي تحسب فى العداد
            CountServerGf عدد الخدمات التي سيأخذها العميل للحصول على خدمة مجانية
            ValueFreeServ قيمة الخدمة المجانية
            PeriodFreeServ فترة الاشتراك التي يتم الغاءه بعدها
            ValueSerToDiscountAmount قيمة الخدمة التي سيحصل علي خصم قيمة لها
            ValueSerToDiscountPercent قيمة الخدمة التي سيحصل علي خصم نستة لها
            IsContrFrSvCdtionAllow هل مسموح عد الخدمات للحصول علي خدمة مجانية
            CounterFreeServiceWithout عدد الخدمات المجانية الغير مشروطة
            // PartnershipValue = ClsPartnership.ValuePartnership;
            CounterFreeServiceCondation عدد الخدمات المجانية المشروطة
            AmountDiscount قيمة الخصم
            PercentDiscount نسبة الخصم
         */
        decimal ValueServiceToCounter;//= (decimal)2.5; Value Servies to get free (ValueServicesToFreeSV)
        int CountServerGf; // عدد الخدمات التى سياخذها العميل ليحصل على الخدمة المجانية الشرط
        decimal ValueFreeServ; // قيمة الخدمة المجانية المقدمة
        int PeriodFreeServ;
        decimal PartnershipValue;
        DataTable Dt = new DataTable();
        public DataTable DTInvoice = new DataTable();
        public int idProductKey { get; set; }
        public int CustmerID { get; set; }
        public int IdOrder { get; set; }
        public bool FreeService { get; set; }
        public int NubmerServes { get; set; }  //To Display Button btnFree if longer than 5 servec Price above to 2.500 
        int Forx; // this Account to fill data in print taskes option view
        public int CounterForDis {get;set;} //جلب رقم عداد الخدمات التي استحق عليها العميل 25% خصم
        public decimal ValueSerToDiscountPercent { get; set; } // قيمة الخدمة التى ساحتسب لها خصم نسبة مئوية valueServicesToDiscount
        public decimal ValueSerToDiscountAmount { get; set; }//valueServiceToDiscAmount قيمة الخدمة التى ساحتسب لها خصم مبلغ ثابت
        public decimal AmountDiscount { get; set; } //DiscountValueAmount قيمة الخصم الذى سيحصل عليه العميل
        public int PercentDiscount { get; set; } //DiscountValue% قيمة النسبة المئوية المعطاه كخصم للعميل المشترك
        public int CounterFreeServiceWithout { get; set; } // عدد الخدمات المجانية التى سياخذها العميل بدون شروط
        public int CounterFreeServiceCondation { get; set; }//عدد الخدمات المجانية المشروطة بعدد خدمات مشتراه CtFreeServesconditional
        public bool IsContrFrSvCdtionAllow { get; set; }//هل نحتسب عدد للخدمات المجانية المشروطه ام لا 

        public Boolean PayedBefore { get; set; } = false;// لجعل الفاتورة مدفوعه مسبقا اى تحسب لكن لا تتدخل فى حساب الدرج 
        public bool AvailblePartner;
        string TelPranch = "92356448";


        #endregion

        private void FrmPOS_Load(object sender, EventArgs e)
        {
            //  button1.ImageList = 4;
            lblNameUser.Text = User.CurrentUserLogName;
            lblNoDorg.Text = User.CurrentUserShiftID.ToString();
            LoadCategories(); 
            Classes.Offers offers = new Classes.Offers();
            offers.GetRecordOffer();
            btn_OfferPrice.Enabled = offers.Actavition;
        }
        private void LoadCategories()
        {
            DataTable dt = clsCatgry.GetAllGategory();
            int i = 0;
            foreach (DataRow row in dt.Rows)
            {
                Button categoryButton = CreateCategoryButton(row, i);
                flowLPnlGategry.Controls.Add(categoryButton);
                i++;
            }
        }

        private Button CreateCategoryButton(DataRow row, int imageIndex)
        {
            Button btn = new Button();
            string lang = Properties.Settings.Default.Lang;
            btn.Text = lang == "ar-eg" ? $"{row[0]} - {row[2]}" : $"{row[0]} - {row[1]}";
            btn.Image = imageList1.Images[imageIndex % imageList1.Images.Count];
            btn.Size = new Size(73, 72);
            btn.Font = new Font("Times New Roman", 9);
            btn.TextImageRelation = TextImageRelation.ImageAboveText;
            btn.Click += new EventHandler(Categry_Click);
            return btn;
        }

        #region To Add in DataGridView

        void CreateDT()
        {
            Dt.Columns.Add("الباركود");
            Dt.Columns.Add("الاسم");
            Dt.Columns.Add("السعر");
            Dt.Columns.Add("الكمية");
            Dt.Columns.Add("الاجمالى");
            Dt.Columns.Add("كود المنتج");
            Dt.Columns.Add("IsFree");
            Dt.Columns.Add("This Free Service Without");
            Dt.Columns.Add("CodeFree");
            this.DGV_Products.DataSource = Dt;
            DGV_Products.Columns[5].Visible = false;
            DGV_Products.Columns[6].Visible = false;
            DGV_Products.Columns[7].Visible = false;
            DGV_Products.Columns[8].Visible = false;

        }
        void ResizeDGV()
        {

            this.DGV_Products.RowHeadersWidth = 20;
            this.DGV_Products.Columns[0].Width = 100;
            this.DGV_Products.Columns[1].Width = 155;
            this.DGV_Products.Columns[2].Width = 77;
            this.DGV_Products.Columns[3].Width = 77;
            this.DGV_Products.Columns[4].Width = 100;
            this.DGV_Products.Columns[5].Visible = false;
            DGV_Products.Columns[6].Visible = false;
        }
        void fillDGVServe(DataTable datT)
        {
            int Catgry, stock;
            decimal Price, Amnt;
            decimal.TryParse(datT.Rows[0][3].ToString(), out Price);
            int.TryParse(datT.Rows[0]["الفئة"].ToString(), out Catgry);
            int.TryParse(datT.Rows[0]["Stock"].ToString(), out stock);
            Amnt = Price * 1;
            DataRow r = Dt.NewRow();
            r[0] = datT.Rows[0][2].ToString();
            r[1] = datT.Rows[0][1].ToString();
            r[2] = Price;
            r[3] = 1;
            r[4] = Amnt;
            int idProduct;
            int.TryParse(datT.Rows[0][0].ToString(), out idProduct);
            r[5] = idProduct;

            if (Catgry == 20 )
            {
                if (stock >= 1)
                {
                    Dt.Rows.Add(r);
                    DGV_Products.DataSource = Dt;
                    ResizeDGV();
                }
                else
                {
                    MessageBox.Show("لا توجد كمية من هذا المنتج", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                Dt.Rows.Add(r);
                DGV_Products.DataSource = Dt;
                ResizeDGV();

            }


            if (AvailblePartner)
            {
                decimal discount;
                decimal.TryParse(txtDiscount.Text, out discount);
                if (Price >= ValueSerToDiscountAmount)
                {
                    discount += AmountDiscount;
                }
                if(ValueSerToDiscountPercent > 0)
                {
                    if (Price >= ValueSerToDiscountPercent)
                    {
                        if (CounterForDis <= 10)
                        {
                            decimal precent;
                            precent = Price * PercentDiscount / 100;
                            discount += precent;
                        }
                    }
                }
               
                txtDiscount.Text = Math.Round(discount, 3).ToString();
            }
            else
            {
                txtDiscount.Clear();
            }
        }
        void fillDatagridinItem()
        {
            DataRow r = Dt.NewRow();
            r[0] = textBox1.Text;
            r[1] = txtnameserv.Text;
            r[2] = txtPrice.Text;
            r[3] = txtQty.Text;
            r[4] = txtAmountProdct.Text;
            r[5] = idProductKey;
            Dt.Rows.Add(r);
            DGV_Products.DataSource = Dt;
            // AccountTotal();
            ClearBox();
        }
        private void btn_ChoiceProduct_Click(object sender, EventArgs e)
        {
            try
            {
                FrmChooseData frmChos = new FrmChooseData();
                frmChos.LoadData = clsProducts.GetAllProducts();
                if (Properties.Settings.Default.Lang == "ar-eg")
                    frmChos.lblTitel.Text = "اختار المنتج ";
                else if (Properties.Settings.Default.Lang == "en")
                    frmChos.lblTitel.Text = "Choose Services";
                frmChos.ShowDialog();
                DataRow r = Dt.NewRow();
                int CategoryID, Stock;
                int.TryParse(frmChos.Dgv_GetData.CurrentRow.Cells["Category"].Value.ToString(), out CategoryID);
                int.TryParse(frmChos.Dgv_GetData.CurrentRow.Cells["رصيد"].Value.ToString(), out Stock);
                r[0] = frmChos.Dgv_GetData.CurrentRow.Cells[2].Value.ToString();
                r[1] = frmChos.Dgv_GetData.CurrentRow.Cells[1].Value.ToString();
                decimal pric;
                decimal.TryParse(frmChos.Dgv_GetData.CurrentRow.Cells[3].Value.ToString(), out pric);
                r[2] = pric;
                r[4] = (pric) * 1;
                r[3] = 1; //Qte
                r[5] = frmChos.Dgv_GetData.CurrentRow.Cells[0].Value.ToString();
                // r[6] = "false";
                if (CategoryID ==20)
                {
                    if ( Stock >= 1)
                    {
                        Dt.Rows.Add(r);
                        DGV_Products.DataSource = Dt;
                    }
                    else
                    {
                        MessageBox.Show("لا توجد كمية من هذا المنتج", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                        return;
                    }                  
                }
                else
                {
                    Dt.Rows.Add(r);
                    DGV_Products.DataSource = Dt;                  
                }
                FreeService = true;
                if (clsFreeServec.GetFreeServes(CustmerID) <= 0)
                    btnFree.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnFServices_Click(object sender, EventArgs e)
        {
            FrmChooseData frmchoos = new FrmChooseData();
            frmchoos.LoadData = clsProducts.GetAllProducts(ValueServiceToCounter);
            frmchoos.ShowDialog();
            int CategoryID, Stock;
            int.TryParse(frmchoos.Dgv_GetData.CurrentRow.Cells["Category"].Value.ToString(), out CategoryID);
            int.TryParse(frmchoos.Dgv_GetData.CurrentRow.Cells["رصيد"].Value.ToString(), out Stock);
            DataRow r = Dt.NewRow();
            r[0] = frmchoos.Dgv_GetData.CurrentRow.Cells[2].Value.ToString();
            r[1] = frmchoos.Dgv_GetData.CurrentRow.Cells[1].Value.ToString() + " Free";
            decimal pric;
            decimal.TryParse(frmchoos.Dgv_GetData.CurrentRow.Cells[3].Value.ToString(), out pric);
            r[2] = pric;
            r[4] = 0;
            r[3] = 1; //Qte
            r[5] = frmchoos.Dgv_GetData.CurrentRow.Cells[0].Value.ToString();
            r[6] = "false";
            r[7] = "true";

            if (CategoryID == 20 )
            {
                if(Stock >= 1)
                {
                    Dt.Rows.Add(r);
                    DGV_Products.DataSource = Dt;
                    checkBox1_CheckedChanged(sender, e);
                    FreeService = true;
                }
                else
                {
                    MessageBox.Show("لا توجد كمية من هذا المنتج", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }
            }
            else
            {
                Dt.Rows.Add(r);
                DGV_Products.DataSource = Dt;
                checkBox1_CheckedChanged(sender, e);
                FreeService = true;
            }

        }

        private void btnFree_Click(object sender, EventArgs e)
        {
            FrmChooseData frmchoos = new FrmChooseData();
            frmchoos.LoadData = clsProducts.GetAllProducts();
            DataTable dataTable = clsFreeServec.GetAllFreeServes(CustmerID, 1);
            frmchoos.lblCounterService.Text = dataTable.Rows.Count.ToString();
            int min = Convert.ToInt32(dataTable.AsEnumerable().Min(row => row["الرقم"]));
            frmchoos.lblMinFreeCode.Text = min.ToString();
            frmchoos.lblTitel2.Visible = true;
            frmchoos.lblTital3.Visible = true;
            frmchoos.lblCounterService.Visible = true;
            frmchoos.lblMinFreeCode.Visible = true;
            frmchoos.lblTitel.Text = "اختر الخدمة المجانية";
            frmchoos.ShowDialog();
            DataRow r = Dt.NewRow();
            r[0] = frmchoos.Dgv_GetData.CurrentRow.Cells[2].Value.ToString();
            r[1] = frmchoos.Dgv_GetData.CurrentRow.Cells[1].Value.ToString() + " Free";
            decimal pric;
            decimal.TryParse(frmchoos.Dgv_GetData.CurrentRow.Cells[3].Value.ToString(), out pric);
            if (pric > ValueFreeServ)
            {
                r[2] = pric;
                r[4] = (pric - ValueFreeServ) * 1;
            }
            else
            {
                r[2] = pric;
                r[4] = 0;
            }
            r[3] = 1; //Qte
            r[5] = frmchoos.Dgv_GetData.CurrentRow.Cells[0].Value.ToString();
            r[6] = "True";
            r[8] = min;
            int CategoryID, Stock;
            int.TryParse(frmchoos.Dgv_GetData.CurrentRow.Cells["Category"].Value.ToString(), out CategoryID);
            int.TryParse(frmchoos.Dgv_GetData.CurrentRow.Cells["رصيد"].Value.ToString(), out Stock);

            if (CategoryID == 20)
            {
                if(Stock >= 1)
                {
                    Dt.Rows.Add(r);
                    DGV_Products.DataSource = Dt;
                }
                else
                {
                    MessageBox.Show("لا توجد كمية من هذا المنتج", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }
            }
            else
            {
                Dt.Rows.Add(r);
                DGV_Products.DataSource = Dt;
            }            
            //AccountTotal();
            checkBox1_CheckedChanged(sender, e);
            FreeService = true;
            btnFree.Visible = false;
        }
        void updateRowsDGV()
        {
            try
            {
                if (textBox1.Text == String.Empty && txtAmountProdct.Text == String.Empty)
                {
                    textBox1.Text = this.DGV_Products.CurrentRow.Cells[0].Value.ToString();
                    txtnameserv.Text = this.DGV_Products.CurrentRow.Cells[1].Value.ToString();
                    txtPrice.Text = this.DGV_Products.CurrentRow.Cells[2].Value.ToString();
                    txtQty.Text = this.DGV_Products.CurrentRow.Cells[3].Value.ToString();
                    txtAmountProdct.Text = this.DGV_Products.CurrentRow.Cells[4].Value.ToString();
                    idProductKey = Convert.ToInt32(this.DGV_Products.CurrentRow.Cells[5].Value.ToString());

                    Dt.Rows.RemoveAt(DGV_Products.CurrentRow.Index);
                    txtQty.Focus();
                    AccountTotal();


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        void CalclatAmountPro()
        {
            decimal Pric, amtPr;
            int qty;
            decimal.TryParse(txtPrice.Text, out Pric);
            int.TryParse(txtQty.Text, out qty);
            amtPr = Pric * qty;
            txtAmountProdct.Text = amtPr.ToString();
        }
        void AccountTotal()
        {
            var _total = (from DataGridViewRow row in DGV_Products.Rows
                             where row.Cells[4].FormattedValue.ToString() != string.Empty
                             select Convert.ToDecimal(row.Cells[4].FormattedValue)).Sum();
            lblTotalAmount.Text = _total.ToString();
            decimal dis;
            decimal.TryParse(txtDiscount.Text, out dis);
            decimal _vat = CalclateVAT(_total);
            txtVAT.Text =_vat.ToString();
            txtTAmount.Text = (Convert.ToDecimal(_total) - dis + _vat).ToString();
           
        }
        #region Tax VAT Calclate and Add
        public decimal  CalclateVAT(decimal Amount)
        {           
            decimal Vatpercent, vatValue, Total;
            Vatpercent=clsVat.GetVAT();
            vatValue =Amount*Vatpercent /100;
            vatValue = Math.Round(vatValue, 3);
            Total = Amount + vatValue;
            return vatValue;
        }
        void AddVat(int OrderID,decimal AmountOrder)
        {
            clsVat.Amount = AmountOrder;
            decimal vat = CalclateVAT(AmountOrder);           
            decimal _v;
            decimal.TryParse(txtVAT.Text, out _v);
            clsVat.IdOrder = OrderID;
            if (vat == _v)
                clsVat.taxVAT = vat;
            else
                clsVat.taxVAT = _v;
            clsVat.Add();
        }
        private void txtVAT_TextChanged(object sender, EventArgs e)
        {
            decimal _vat, _totalBefore, _amount, _vatChange;
            decimal.TryParse(lblTotalAmount.Text, out _totalBefore);
            _vat = CalclateVAT(_totalBefore);
            decimal.TryParse(txtTAmount.Text, out _amount);
            decimal.TryParse(txtVAT.Text, out _vatChange);
            if (_vat == _vatChange)
                return;
            else
            {
                decimal dis;
                decimal.TryParse(txtDiscount.Text, out dis);
                _amount = _totalBefore  + _vatChange -dis;
                txtTAmount.Text = _amount.ToString();
            }

        }
        #endregion

        void ClearBox()
        {
            textBox1.Clear();
            txtnameserv.Clear();
            txtPrice.Clear();
            txtQty.Clear();
            txtAmountProdct.Clear();
        }

        #endregion

        #region For Services And Counter 

        void checkServesNo() //ليتاكد من عدد الخدمات
        {
            //the code to verfied the serve for Order
            if (rbtCustmer.Checked)
            {
                if (lblCustmer.Text != string.Empty)
                {
                    NubmerServes = clsOrder.GetServeCount(CustmerID);
                    CounterForDis = clsOrder.GetCounterForDiscount(CustmerID);
                    lblCounter.Text = NubmerServes.ToString();
                    //لابد هنا من التأكد من نوع الاشتراك وهل يستحق عدد خدمات مجانيةمشروطة
                    if (IsContrFrSvCdtionAllow)
                    {

                        // CountServerGf; CounterFreeServiceCondation
                        //هل عدد الخدمات المسجلة في جدول الخدمات المجانية المشروطة ولم تستخدم بعد للعميل اكبر من صفر
                        if (clsFreeServec.GetFreeServes(CustmerID) >0)
                        {
                            btnFree.Visible = true;
                            // btnFree.Text = "من حق العميل خدمة مجانية فى حدود " + ValueFreeServ + "ريالات اضغط لاختيار الخدمة ";
                        }
                        else
                        {
                            btnFree.Visible = false;
                        }
                    }
                 
                }
                else
                {
                    MessageBox.Show("من فضلك اختار العميل صاحب الفاتورة ", "تنبية", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    btn_ChoiceCustomer.Focus();
                }
            }
        }
        //دالة لزيادة عداد الخدمات للكاستمر
        public void CounterService(int custmer, decimal PriceService)
        {
            if (custmer > 0)
            {
                if (ClsPartnership.GetTypePartnership(custmer) != 0)
                {
                    // وضع شرط عدم العد اذا كان الاشتراك لا يستخدم خدمات مجانية مشروطة
                    if (IsContrFrSvCdtionAllow)
                    {
                        if (PriceService >= (decimal)ValueServiceToCounter)
                            ClsPartnership.IncreaseCounterService(custmer);
                    }

                }
            }
            

        }
        void IncreaseForDis(int custmr ,decimal _priceService)
        {
            if (custmr > 0)
            {
                //اضافة رقم في العداد لحساب الخصم 25% للذهبي
                if (ClsPartnership.GetPrecentageDiscountPartnership(custmr) != 0)
                {
                    if (_priceService >= (decimal)ValueSerToDiscountPercent)
                        ClsPartnership.IncreaseCounterServiceForDiscount(custmr);
                }
            }
           
               
        }
        #endregion

        #region  Create Button To Category & Services
        Button btnItem;
        void getItems(int Catgory)
        {
            try
            {
                ClearPanalItem();
                DataTable dt = clsCatgry.GetItemsCategory(Catgory);
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    btnItem = new Button();
                    btnItem.Name = dt.Rows[i][1].ToString();
                    btnItem.Text = dt.Rows[i][0].ToString() + "  -" + dt.Rows[i][1].ToString() + " - Price : " + dt.Rows[i][3].ToString();
                    btnItem.Size = new Size(74, 72);
                    btnItem.Font = new Font("Times New Roman", 9);
                    btnItem.Click += new System.EventHandler(this.mainItem_Click);
                    flowLayoutPanel1.Controls.Add(btnItem);

                }
                if (Properties.Settings.Default.Lang== "ar-eg")
                    lblTitalCategry.Text = dt.Rows[0]["الفئة"].ToString();
                if(Properties.Settings.Default.Lang=="en")
                    lblTitalCategry.Text = dt.Rows[0]["Cateogry"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        void getGatogery()
        {
            DataTable dtCat = clsCatgry.GetAllGategory();
            ComponentResourceManager resources = new ComponentResourceManager(typeof(FrmPOS));
            foreach (DataRow row in dtCat.Rows)
            {
                Button btnCatgry = new Button();
                btnCatgry.Name = row[0].ToString();
                btnCatgry.Text = row[2].ToString();
                btnCatgry.Size = new Size(90, 66);
                btnCatgry.Font = new Font("Times New Roman", 9);
                btnCatgry.Click += new System.EventHandler(this.mainItem_Click);
                btnCatgry.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCatgry.BackgroundImage")));
                flowLayoutPanel1.Controls.Add(btnCatgry);
            }
        }
        void getItems()
        {
            ClearPanalItem();
            DataTable dt = clsCatgry.GetItemsCategory();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                btnItem = new Button();
                btnItem.Name = dt.Rows[i][1].ToString();
                btnItem.Text = dt.Rows[i][0].ToString() + "  -" + dt.Rows[i][1].ToString() + " - Price : " + dt.Rows[i][3].ToString();
                btnItem.Size = new Size(74, 72);
                btnItem.Font = new Font("Times New Roman", 9);
                btnItem.Click += new System.EventHandler(this.mainItem_Click);
                flowLayoutPanel1.Controls.Add(btnItem);
            }
        }
        void ClearPanalItem()
        {
            int Con = flowLayoutPanel1.Controls.Count;

            for (int i = 0; i < Con; i++)
            {
                flowLayoutPanel1.Controls.RemoveAt(0);
            }
        }
        private void mainItem_Click(object sender, EventArgs e)
        {
            // MessageBox.Show(sender.ToString());
            string id = sender.ToString();
            id = id.Substring(35, 4);
            // MessageBox.Show(id);
            id = id.Replace(" -", "");
            DataTable dtPro = new DataTable();
            int idPro;
            int.TryParse(id, out idPro);
            dtPro = clsOrder.getProudect(idPro);
            fillDGVServe(dtPro);
            textBox1.Focus();
        }

        private void btnOtherCatgry_Click(object sender, EventArgs e)
        {
            getItems();
        }
        private void Categry_Click(object sender, EventArgs e)
        {
            string id = sender.ToString();
            id = id.Substring(35, 4);
            id = id.Replace(" -", "");
            int idGatgry;
            int.TryParse(id, out idGatgry);
            getItems(idGatgry);
        }
        #endregion

        #region KeyPress Event To Write Numiric 
        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            char sp = Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != sp)
            {
                e.Handled = true;
            }
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            char sp = Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != sp)
            {
                e.Handled = true;
            }
        }
        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            char sp = Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != sp)
            {
                e.Handled = true;
            }
            else
            {
                if (txtDiscount.Text == string.Empty && e.KeyChar == sp)
                {
                }
            }
        }
        private void txtPayment_KeyPress(object sender, KeyPressEventArgs e)
        {
            char sp = Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != sp)
            {
                e.Handled = true;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F2:
                    lblPassInvoice_Click(new object(), new EventArgs());
                    return true;
                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        #endregion

        #region Save the Order
        private void rbtCash_CheckedChanged(object sender, EventArgs e)
        {
              
            if (rbtCash.Checked)
            {
                lblCustmer.Text = string.Empty;
                CustmerID = 0;
                lblCounter.Text = "";
                AvailblePartner = false;
                txtDiscount.Clear();
                if (clsFreeServec.GetFreeServes(CustmerID) <= 0)
                    btnFree.Visible = false;
                btnFServices.Visible = false;

            }
        }

        //void saveOrder()
        //{
        //    if (DGV_Products.Rows.Count != 0)
        //    {
        //        decimal Disc, Amnt,Amount;
        //        decimal.TryParse(txtDiscount.Text, out Disc);
        //        decimal.TryParse(lblTotalAmount.Text, out Amount);
        //        decimal.TryParse(txtTAmount.Text, out Amnt);
        //        clsOrder.TotalAmount = Amnt;
        //        clsOrder.Discount = Disc;
        //        if (rbtCash.Checked)
        //        {
        //            CustmerID = 0;
        //            clsOrder.CustmerID = CustmerID;
        //            clsOrder.PayState = 1;
        //        }
        //        else
        //        {
        //            clsOrder.CustmerID = CustmerID;
        //            clsOrder.PayState = 2;
        //        }
        //        clsOrder.payedBfrFree = PayedBefore;
        //        if (checkBox1.Checked)
        //            clsOrder.VisaPayment = true;
        //        else
        //            clsOrder.VisaPayment = false;
        //        if (ckbx_Bank.Checked)
        //            clsOrder.BankPayment = true;
        //        else
        //            clsOrder.BankPayment = false;
        //        clsOrder.OfferOrder = false;
        //        IdOrder = clsOrder.Add();
        //        VisaPayment();

        //        if (IdOrder != 0)
        //        {
        //            AddVat(IdOrder, Amount);
        //            for (int i = 0; i < DGV_Products.Rows.Count; i++)
        //            {

        //                int pro, q;
        //                decimal AmtPro, Prc;
        //                decimal.TryParse(DGV_Products.Rows[i].Cells[4].Value.ToString(), out AmtPro);
        //                decimal.TryParse(DGV_Products.Rows[i].Cells[2].Value.ToString(), out Prc);
        //                int.TryParse(DGV_Products.Rows[i].Cells[5].Value.ToString(), out pro);
        //                int.TryParse(DGV_Products.Rows[i].Cells[3].Value.ToString(), out q);
        //                idProductKey = pro;
        //                clsOrder.ProductID = idProductKey;
        //                clsOrder.Qty = q;
        //                clsOrder.AmountItem = AmtPro;
        //                clsOrder.Price = Prc;
        //                clsOrder.ID = IdOrder;
        //                clsOrder.CustmerID = CustmerID;
        //                // clsOrder.VerifayedRenewDateForCustmer(CustmerID);
        //                if (q > 0)
        //                {
                        // if (clsOrder.AddDetails())
        //                    {
        //                        if (IsContrFrSvCdtionAllow)
        //                        {

        //                            int count = clsFreeServec.GetCounterAllFreeServes(CustmerID);
        //                            if (count >= CounterFreeServiceCondation)
        //                            {
        //                                // btnFree.Text= "خدمات لن تضاف له خدمات اخرى "+count +" لقد وصلت الخدمات المجانية المستحقة للعميل ";
        //                            }
        //                            else
        //                            {
        //                                if (DGV_Products.Rows[i].Cells[6].Value.ToString() != "True" && DGV_Products.Rows[i].Cells[7].Value.ToString() != "true")
        //                                    CounterService(CustmerID, Prc);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (DGV_Products.Rows[i].Cells[6].Value.ToString() != "True" && DGV_Products.Rows[i].Cells[7].Value.ToString() != "true")
        //                                CounterService(CustmerID, Prc); //هنا لا يتم تعين كائن مرجعي
        //                        }
        //                    }
        //                    else 
        //                    {
        //                        MessageBox.Show("here wrong " + DTInvoice.TableName.ToString() );
        //                    }

        //                    if (DGV_Products.Rows[i].Cells[6].Value.ToString() == "True" && FreeService)
        //                    {
        //                        int freeServId;
        //                        int.TryParse(DGV_Products.Rows[i].Cells[8].Value.ToString(), out freeServId);
        //                        if (clsCustmer.FreeServeUpdate(CustmerID, freeServId))
        //                        {
        //                            //clsCustmer.AddFree(CustmerID);
        //                        }
        //                    }
        //                    if (DGV_Products.Rows[i].Cells[7].Value.ToString() == "true")
        //                    {
        //                        ClsPartnership.PlusFreeService(CustmerID);

        //                    }
        //                    IncreaseForDis(CustmerID, Prc); //لا يتم تعيين كائن مرجعي
        //                }
        //                else
        //                {
        //                    MessageBox.Show("Inter Qty");
        //                }

        //            }
        //            DTInvoice = clsOrder.getInvoice(IdOrder);
        //            btn_Return.Enabled = false;
        //        }
        //        else
        //        {
        //            MessageBox.Show(" اختار منتج للفاتورة ", "تنبية", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        //        }
        //    }
        //}
        void saveOrder()  // (decimal Discount, decimal totalAmountAfterDiscount)
        {
            if (DGV_Products.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد منتجات لحفظ الطلب.", "تنبيه");
                return;
            }

            ParseDecimal(txtDiscount.Text, out decimal discount);
            ParseDecimal(lblTotalAmount.Text, out decimal totalAmount);
            ParseDecimal(txtTAmount.Text, out decimal totalAmountAfterDiscount);
            //{
            //    MessageBox.Show("يرجى إدخال قيم صحيحة للخصم والمبالغ.", "خطأ");
            //    return;
            //}

            SetOrderPaymentDetails(discount, totalAmountAfterDiscount);

            IdOrder = clsOrder.Add();
            if (IdOrder == 0)
            {
                MessageBox.Show("خطأ فى ادخال البيانات اما اختار منتج للفاتورة او تسجيل قيمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // استدعاء دالة الدفع
            VisaPayment();

            AddVat(IdOrder, totalAmount);

            foreach (DataGridViewRow row in DGV_Products.Rows)
            {
                if (!ProcessProductRow(row))
                {
                    MessageBox.Show("حدث خطأ أثناء معالجة المنتج.", "خطأ");
                    return;
                }
            }

            DTInvoice = clsOrder.getInvoice(IdOrder);
            btn_Return.Enabled = false;
        }
        private bool ParseDecimal(string input, out decimal result)
        {
            return decimal.TryParse(input, out result);
        }

        private bool ParseInt(string input, out int result)
        {
            return int.TryParse(input, out result);
        }

        private void   SetOrderPaymentDetails(decimal discount, decimal totalAmountAfterDiscount)
        {
            clsOrder.TotalAmount = totalAmountAfterDiscount;
            clsOrder.Discount = discount;

            if (rbtCash.Checked)
            {
                CustmerID = 0;
                clsOrder.CustmerID = CustmerID;
                clsOrder.PayState = 1;
            }
            else
            {
                clsOrder.CustmerID = CustmerID;
                clsOrder.PayState = 2;
            }

            clsOrder.payedBfrFree = PayedBefore;
            clsOrder.VisaPayment = checkBox1.Checked;
            clsOrder.BankPayment = ckbx_Bank.Checked;
            clsOrder.OfferOrder = false;
        }

        private bool ProcessProductRow(DataGridViewRow row)
        {
            if (!ParseDecimal(row.Cells[4].Value.ToString(), out decimal amountPerProduct) ||
                !ParseDecimal(row.Cells[2].Value.ToString(), out decimal price) ||
                !ParseInt(row.Cells[5].Value.ToString(), out int productId) ||
                !ParseInt(row.Cells[3].Value.ToString(), out int quantity))
            {
                MessageBox.Show("يرجى إدخال قيم صحيحة للمنتج.", "خطأ");
                return false;
            }

            if (quantity <= 0)
            {
                MessageBox.Show("يرجى إدخال كمية صحيحة.", "خطأ");
                return false;
            }

            clsOrder.ProductID = productId;
            clsOrder.Qty = quantity;
            clsOrder.AmountItem = amountPerProduct;
            clsOrder.Price = price;
            clsOrder.ID = IdOrder;
            clsOrder.CustmerID = CustmerID;

            
             if (!clsOrder.AddDetails())
            {
                MessageBox.Show("حدث خطأ أثناء إضافة تفاصيل المنتج.", "خطأ");
                return false;
            }

            HandleFreeServices(row, price);
            IncreaseForDis(CustmerID, price);

            return true;
        }

        private void HandleFreeServices(DataGridViewRow row, decimal price)
        {
            if (IsContrFrSvCdtionAllow)
            {
                int count = clsFreeServec.GetCounterAllFreeServes(CustmerID);
                if (count < CounterFreeServiceCondation)
                {
                    if (row.Cells[6].Value.ToString() != "True" && row.Cells[7].Value.ToString() != "true")
                    {
                        CounterService(CustmerID, price);
                    }
                }
            }
            else
            {
                if (row.Cells[6].Value.ToString() != "True" && row.Cells[7].Value.ToString() != "true")
                {
                    CounterService(CustmerID, price);
                }
            }

            if (row.Cells[6].Value.ToString() == "True" && FreeService)
            {
                if (ParseInt(row.Cells[8].Value.ToString(), out int freeServiceId))
                {
                    clsCustmer.FreeServeUpdate(CustmerID, freeServiceId);
                }
            }

            if (row.Cells[7].Value.ToString() == "true")
            {
                ClsPartnership.PlusFreeService(CustmerID);
            }
        }
        

        private void btnSave_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            if (DGV_Products.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد منتجات لحفظ الطلب.", "تنبيه");
                return;
            }

            if (!decimal.TryParse(txtPayment.Text, out decimal payed) || !decimal.TryParse(txtTAmount.Text, out decimal amount) || ParseDecimal(txtDiscount.Text, out decimal discount))
            {
                MessageBox.Show("يرجى إدخال قيم صحيحة للدفع والمبلغ الإجمالي.", "خطأ");
                txtPayment.Focus();
                txtPayment.SelectAll();
                return;
            }

            if (!PayedBefore)
            {
                HandleNewPayment(payed, amount, sender);
            }
            else
            {
                FinalizeOrder(sender);
            }
            Cursor = Cursors.Default;
        }
        private void HandleNewPayment(decimal payed, decimal amount, object sender)
        {
            if (payed >= amount)
            {
                FinalizeOrder(sender);
            }
            else if (rbtCash.Checked)
            {
                MessageBox.Show("القيمة المدفوعة أقل من المشتريات.", "تنبيه");
                txtPayment.Focus();
                txtPayment.SelectAll();
            }
            else
            {
                HandlePartialPayment(payed, amount, sender);
            }
        }

        private void HandlePartialPayment(decimal payed, decimal amount, object sender)
        {
            if (MessageBox.Show("تحويل المتبقي من المبلغ لحساب العميل؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (CustmerID > 0 && !string.IsNullOrEmpty(lblCustmer.Text))
                {
                    saveOrder();
                    if (clsCustmer.AddAccountCustmer(CustmerID, payed, amount))
                    {
                        clsCustmer.Remark = "عربون فاتورة رقم " + IdOrder;
                        clsCustmer.AddPayment(CustmerID, payed, DateTime.Now.ToShortDateString());
                    }
                    FinalizeOrder(sender);
                }
                else
                {
                    MessageBox.Show("يرجى اختيار عميل.", "تنبيه");
                    btn_ChoiceCustomer.Focus();
                }
            }
            else
            {
                txtPayment.Focus();
                txtPayment.SelectAll();
            }
        }

        private void FinalizeOrder(object sender)
        {
            saveOrder();
            checkServesNo();
            btnTasks.Enabled = true;
            btnPrint.Enabled = true;
            btnSave.Enabled = false;
            btn_Return.Enabled = false;
            DGV_Products.ReadOnly = true;
            btnPrint_Click(sender, EventArgs.Empty);
        }

        #endregion

        #region To Print

        Font reglrFooter = new Font(FontFamily.GenericSansSerif, 10.0f, FontStyle.Regular);
        //طباعة فاتورة العميل
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Font regular = new Font(FontFamily.GenericSansSerif, 10.0f, FontStyle.Regular);
            Font regularDate = new Font(FontFamily.GenericSansSerif, 8.0f, FontStyle.Regular);
            Font bold = new Font(FontFamily.GenericSansSerif, 10.0f, FontStyle.Bold);
            Font bold2 = new Font(FontFamily.GenericSansSerif, 12.0f, FontStyle.Bold);
            Font reglr2 = new Font(FontFamily.GenericSansSerif, 8.0f, FontStyle.Regular);
            float[] dashvalue = { 5, 2, 5, 2 };
            Pen pendash = new Pen(Color.Gainsboro, 1);
            pendash.DashPattern = dashvalue;
            //print header
            graphics.DrawString("مركز وردة الصباح للحناء والتجميل ", bold2, Brushes.Black, 45, 8);
            graphics.DrawString("س.ت : 1267525 - ولاية البريمى ", regular, Brushes.Black, 80, 25);
            // graphics.DrawString("فرع الخضراء  ", regular, Brushes.Black, 120, 40);
            graphics.DrawString(Connection.NameBranch, regular, Brushes.Black, 120, 40);
            graphics.DrawString($"TEL : 968 - {TelPranch}", regular, Brushes.Black, 80, 60);
            graphics.DrawLine(Pens.Black, 60, 78, 250, 78);
            graphics.DrawString("فاتورة ", bold, Brushes.Black, 140, 80);
            graphics.DrawLine(Pens.Black, 60, 110, 250, 110);
            // invoice Data
            string NoInvoice = "الفاتورة رقم : " + " " + IdOrder;
            string DateInv = "التاريخ : " + " " + DTInvoice.Rows[0]["DATE_ORDER"].ToString();
            string nameCustmer = "اسم العميل : " + " " + DTInvoice.Rows[0]["CustmerName"].ToString();
            graphics.DrawString(NoInvoice, regularDate, Brushes.Black, 180, 120);
            graphics.DrawString(DateInv, regularDate, Brushes.Black, 10, 120);
            graphics.DrawString(nameCustmer, regular, Brushes.Black, 10, 140);
            //print items
            graphics.DrawString(" الكود  |الوصف               |الكمية|السعر | الأجمالى", bold, Brushes.Black, 10, 160);
            graphics.DrawLine(Pens.Black, 10, 180, 280, 180);
            int y = 190;
            decimal amountDtV = 0, proAmnt , _Vat=0;
            for (int i = 0; i < DTInvoice.Rows.Count; i++)
            {
                y = 190 + (i * 20);
                graphics.DrawString(DTInvoice.Rows[i][5].ToString(), regular, Brushes.Black, 10, y);
                graphics.DrawString(DTInvoice.Rows[i][4].ToString(), regular, Brushes.Black, 55, y);
                graphics.DrawString(DTInvoice.Rows[i][3].ToString(), regular, Brushes.Black, 110, y);
                graphics.DrawString(DTInvoice.Rows[i]["P_NameProduct"].ToString(), regular, Brushes.Black, 130, y);
                graphics.DrawString(DTInvoice.Rows[i][0].ToString(), regular, Brushes.Black, 240, y);
                decimal.TryParse(DTInvoice.Rows[i][5].ToString(), out proAmnt);
                amountDtV += proAmnt;
            }

            //print footer
            //...
            graphics.DrawLine(Pens.Black, 10, y + 20, 280, y + 20);
            string Disco = "خصم :" + " " + DTInvoice.Rows[0]["Discount"].ToString();
            string totAmnt = "اجمالى :" + " " + amountDtV.ToString();
            string VatValue = "ضريبة لقيمة المضافة :  " + " " + DTInvoice.Rows[0]["VAT"].ToString();
            string netAmt = "المستحق : " + " " + DTInvoice.Rows[0]["TotalAmount"].ToString();
            graphics.DrawString(totAmnt, bold, Brushes.Black, 20, y + 20);
            graphics.DrawString(VatValue, bold, Brushes.Black, 20, y + 40);
            graphics.DrawString(Disco, bold, Brushes.Black, 20, y + 60);
           
            graphics.DrawString(netAmt, bold, Brushes.Black, 20, y + 80);
            graphics.DrawLine(pendash, new Point(10, y + 110), new Point(280, y + 110));
            graphics.DrawString("حيث يلتقى الإبداع مع الجمال ", reglrFooter, Brushes.Gray, 90, y + 130);
            graphics.DrawString("إذا فقدت هذه الفاتورة ستفقد الخدمة", reglrFooter, Brushes.Black, 70, y + 145);
            graphics.DrawString("عند عدم استخدام الفاتورة يجب ان تكون مختومة ", reglrFooter, Brushes.Black, 50, y + 160);
           // graphics.DrawString("فاتورة عميل", reglrFooter, Brushes.Gray, 20, y + 148);
            //graphics.DrawString("المبلغ المدفوع غير مسترجع ", reglrFooter, Brushes.Gray, 90, y + 155);
            graphics.DrawLine(pendash, new Point(10, y + 185), new Point(320, y + 185));
            graphics.DrawString("Designe By Abna-mattar.com", reglr2, Brushes.Gray, 10, y + 185);
            regular.Dispose();
            bold.Dispose();
            bold2.Dispose();
            reglr2.Dispose();

            // Check to see if more pages are to be printed.
            e.HasMorePages = (itemList.Count > 20);
        }
        //طباعة توزيع المهام لكل خدمة
        private void printDocument2_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics graphics = e.Graphics;
            //string TelPranch = "92356448";
            Font regular = new Font(FontFamily.GenericSansSerif, 10.0f, FontStyle.Regular);
            Font regularDate = new Font(FontFamily.GenericSansSerif, 8.0f, FontStyle.Regular);
            Font bold = new Font(FontFamily.GenericSansSerif, 10.0f, FontStyle.Bold);
            Font bold2 = new Font(FontFamily.GenericSansSerif, 12.0f, FontStyle.Bold);
            Font reglr2 = new Font(FontFamily.GenericSansSerif, 8.0f, FontStyle.Regular);
            float[] dashvalue = { 5, 2, 5, 2 };
            Pen pendash = new Pen(Color.Gray, 1);
            pendash.DashPattern = dashvalue;
            //print header
            graphics.DrawString("مركز وردة الصباح للحناء والتجميل ", bold2, Brushes.Black, 45, 8);
            graphics.DrawString("س.ت : 1267525 - ولاية البريمى ", regular, Brushes.Black, 80, 25);
           // graphics.DrawString("فرع الخضراء  ", regular, Brushes.Black, 120, 40);
            graphics.DrawString(Connection.NameBranch , regular, Brushes.Black, 120, 40);
            graphics.DrawString($"TEL : 968 - {TelPranch}", regular, Brushes.Black, 80, 60);
            graphics.DrawLine(Pens.Black, 50, 78, 250, 78);
            graphics.DrawString("توزيع مهام  ", bold, Brushes.Black, 120, 85);
            graphics.DrawLine(Pens.Black, 50, 110, 250, 110);

            //pRINT BARCODE FOR oRDERDETAILS 
            int IdOrderDetails = int.Parse(DTInvoice.Rows[Forx][0].ToString());

            Image i = drawBarcode(IdOrderDetails);
            int Hig = i.Height;
            graphics.DrawImage(i, 95, 120, i.Width, Hig + 20);

            // invoice Data
            string NoInvoice = "الفاتورة رقم : " + " " + IdOrder;
            string DateInv = "التاريخ : " + " " + DTInvoice.Rows[0]["DATE_ORDER"].ToString();
            string nameCustmer = "اسم العميل : " + " " + DTInvoice.Rows[0]["CustmerName"].ToString();
            graphics.DrawString(DateInv, regularDate, Brushes.Black, 10, 120 + Hig + 40);
            graphics.DrawString(NoInvoice, regularDate, Brushes.Black, 170, 120 + Hig + 40);
            graphics.DrawString(nameCustmer, regular, Brushes.Black, 10, 140 + Hig + 40);
            //print items
            graphics.DrawString("  الكود   |الوصف              |الكمية |السعر |الأجمالى", bold, Brushes.Black, 10, 160 + Hig + 40);
            graphics.DrawLine(Pens.Black, 10, 180 + Hig + 40, 280, 180 + Hig + 40);
            int yx = 190 + Hig + 40;

            graphics.DrawString(DTInvoice.Rows[Forx][5].ToString(), regular, Brushes.Black, 10, yx);
            graphics.DrawString(DTInvoice.Rows[Forx][4].ToString(), regular, Brushes.Black, 55, yx);
            graphics.DrawString(DTInvoice.Rows[Forx][3].ToString(), regular, Brushes.Black, 105, yx);
            graphics.DrawString(DTInvoice.Rows[Forx]["P_NameProduct"].ToString(), regular, Brushes.Black, 130, yx);
            graphics.DrawString(DTInvoice.Rows[Forx][0].ToString(), regularDate, Brushes.Black, 240, yx);

            //print footer
            //...
            graphics.DrawLine(Pens.Black, 10, yx + 20, 280, yx + 20);
            string Disco = "" + " " + DTInvoice.Rows[0][9].ToString();
            // string totAmnt = "اجمالى :" + " " + amountDtV.ToString();
            string netAmt = "المستحق : " + " " + DTInvoice.Rows[0][10].ToString();
            graphics.DrawString(Disco, bold, Brushes.Black, 20, yx + 40);
            graphics.DrawLine(pendash, new Point(10, yx + 90), new Point(280, yx + 90));
            graphics.DrawString("إذا فقدت هذه الفاتورة ستفقد الخدمة", reglrFooter, Brushes.Black, 70, yx + 97);
            graphics.DrawString("عند عدم استخدام الفاتورة يجب ان تكون مختومة ", reglrFooter, Brushes.Black, 50, yx + 115);
            graphics.DrawString("Designe By Abna-mattar.com", reglr2, Brushes.Gray, 10, yx + 135);
            graphics.DrawLine(pendash, new Point(10, yx + 150), new Point(280, yx + 150));
            regular.Dispose();
            bold.Dispose();
            bold2.Dispose();
            reglr2.Dispose();
            // Check to see if more pages are to be printed.
            e.HasMorePages = (itemList.Count > 20);
        }


        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد طباعة فاتورة للعميل ؟", "سؤال", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (DGV_Products.Rows.Count > 0)
                {
                    // saveOrder();
                    string _Reson = Interaction.InputBox(" من فضلك ادخل سبب طباعة الفاتورة", " سبب الطباعة ", "");
                    if (_Reson !=string.Empty)
                    {
                        clsOrder.ReasonPrint = _Reson;
                        AddPrint();
                        printDocument1.Print();
                        //printDocument1.Print();
                        //btnTasks.Enabled = true;
                    }                                         
                           
                  
                }
            }
            btnTasks_Click(sender, e);
            

        }
        void AddPrint()
        {
            clsOrder.AddPrint();
        }
        void printTask(object sender, EventArgs e)
        {
            //if (MessageBox.Show("هل تريد طباعة توزيع المهام على العاملين؟","سؤال",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            //{
            btnTasks_Click(sender, e);
            // }
        }
        private void btnTasks_Click(object sender, EventArgs e)
        {

            for (Forx = 0; Forx < DTInvoice.Rows.Count; Forx++)
            {
                try
                {
                    if (Convert.ToInt32(DTInvoice.Rows[Forx]["P_CategoryID"]) != 20)
                    {
                        if (Convert.ToInt32(DTInvoice.Rows[Forx]["Qty"]) > 0)
                            printDocument2.Print();
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }             
            }
        }

        void GetConst()
        {
            ValueServiceToCounter = ClsPartnership.ServiceAmountToGitGift;
            CountServerGf = ClsPartnership.CountServiceToGetGiftCondtion;
            ValueFreeServ = ClsPartnership.FreeServiceAmount;
            PeriodFreeServ = ClsPartnership.ExpiredPartner;
            ValueSerToDiscountAmount = ClsPartnership.ServiceAmountToDiscountValue;
            ValueSerToDiscountPercent = ClsPartnership.ServiceAmountToPrecentDiscount;
            IsContrFrSvCdtionAllow = ClsPartnership.IsCFreeSCondtionAvalible;
            CounterFreeServiceWithout = ClsPartnership.CountFreeServices;
            // PartnershipValue = ClsPartnership.ValuePartnership;
            CounterFreeServiceCondation = ClsPartnership.CountFreeServiceConditional;
            AmountDiscount = ClsPartnership.DiscntAmnt;
            PercentDiscount = ClsPartnership.DiscountPrecent;
        }

        public Image drawBarcode(int OrderDetailsID)
        {
            try
            {
                Pen penWideBlack = new Pen(Color.Black, 6);
                Brush brushBlack = Brushes.Black;
                Font fontsm = new Font("Arial", 10);
                Image barimg;
                Code128BarcodeDraw barcode = BarcodeDrawFactory.Code128WithChecksum;
                string barcodeNo;
                int IdCat;
                IdCat = OrderDetailsID;
                string MaxidpZero = String.Format("{0:D3}", IdCat);
                string value = String.Format("{0:D3}", IdCat);
                barcodeNo = value;
                barimg = barcode.Draw(barcodeNo, 30);

                penWideBlack.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                penWideBlack.DashCap = System.Drawing.Drawing2D.DashCap.Round;
                return barimg;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }

        }

       

        #endregion

        #region Code For Visa Payed
        decimal TotalOrder;
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (checkBox1.Checked)
                {
                    ckbx_Bank.Checked = false;
                    decimal tot, discont,vat;
                    TotalOrder = decimal.Parse(lblTotalAmount.Text);
                    tot = Math.Round((decimal.Parse(lblTotalAmount.Text) * Convert.ToDecimal(0.000)) + decimal.Parse(lblTotalAmount.Text), 3);
                    lblTotalAmount.Text = tot.ToString();
                    decimal.TryParse(txtDiscount.Text, out discont);
                    decimal.TryParse(txtVAT.Text, out vat);
                    txtPayment.Enabled = false;
                    txtDiscount.Enabled = false;
                    txtTAmount.Text = (tot - discont+vat).ToString();
                    txtPayment.Text = txtTAmount.Text;

                }
                else
                {
                    decimal discont;
                    txtPayment.Enabled = true;
                    txtDiscount.Enabled = true;
                    txtPayment.Clear();
                    decimal.TryParse(txtDiscount.Text, out discont);
                    //  lblTotalAmount.Text = TotalOrder.ToString();
                    AccountTotal();
                    //txtTAmount.Text = (TotalOrder-discont).ToString();
                    txtRest.Clear();

                }

            }
            catch
            {

            }
        }
        //public void VisaPayment()
        //{
        //    clsPayment.CustomerId = CustmerID;
        //    clsPayment.IdOrder = IdOrder;
        //    clsPayment.ValuePayment = decimal.Parse(txtTAmount.Text);
        //    clsPayment.DatePay = DateTime.Now.ToShortDateString();
        //    if (checkBox1.Checked)
        //        clsPayment.AddVisaPayment();
        //    else if (ckbx_Bank.Checked)
        //        clsPayment.AddBankPayment();
        //}

        private void VisaPayment()
        {
            try
            {
                // التحقق من صحة القيم الأساسية
                if (CustmerID < 0 || IdOrder <= 0)
                {
                    ErrorLogger.LogError("لم يتم إعداد الطلب أو العميل بشكل صحيح.");
                    MessageBox.Show("لم يتم إعداد الطلب أو العميل بشكل صحيح.", "خطأ");
                    return;
                }

                // التحقق من صحة قيمة الدفع
                if (!decimal.TryParse(txtTAmount.Text, out decimal paymentValue) || paymentValue <= 0)
                {
                    ErrorLogger.LogError("قيمة الدفع غير صحيحة: " + txtTAmount.Text);
                    MessageBox.Show("يرجى إدخال قيمة صحيحة للدفع.", "خطأ");
                    return;
                }

                // إعداد بيانات الدفع
                clsPayment.CustomerId = CustmerID;
                clsPayment.IdOrder = IdOrder;
                clsPayment.ValuePayment = paymentValue;
                clsPayment.DatePay = DateTime.Now.ToShortDateString();

                // تحديد طريقة الدفع
                if (checkBox1.Checked)
                {
                    clsPayment.AddVisaPayment();
                }
                else if (ckbx_Bank.Checked)
                {
                    clsPayment.AddBankPayment();
                }
                else
                {
                    // الدفع نقدًا كافتراضي
                    clsPayment.AddCashPayment();
                }
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ
                ErrorLogger.LogError("خطأ أثناء معالجة الدفع: " + ex.Message);
                MessageBox.Show("حدث خطأ أثناء معالجة الدفع. يرجى المحاولة مرة أخرى.", "خطأ");
            }
        }

       
        #endregion


        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dtbl;
                if (textBox1.Text != string.Empty)
                {
                    dtbl = clsOrder.getProudectByBarcode(textBox1.Text);
                    if (dtbl.Rows.Count > 0)
                    {
                        int IdPro = Convert.ToInt32(dtbl.Rows[0][0].ToString());
                        idProductKey = IdPro;
                        txtnameserv.Text = dtbl.Rows[0][1].ToString();
                        txtQty.Text = Convert.ToString(1);
                        txtPrice.Text = dtbl.Rows[0][3].ToString();
                        decimal Qut = 1;
                        decimal Amount = Convert.ToDecimal(txtPrice.Text);
                        decimal totlAmount = System.Math.Round((Qut * Amount), 3);
                        txtAmountProdct.Text = totlAmount.ToString();

                        for (int i = 0; i < DGV_Products.Rows.Count - 1; i++)
                        {
                            if (DGV_Products.Rows[i].Cells[0].Value.ToString() == textBox1.Text)
                            {
                                int newQte;
                                newQte = Convert.ToInt32(DGV_Products.Rows[i].Cells[3].Value) + 1;
                                decimal totlAmountnew = System.Math.Round((newQte * Amount), 3);
                                DGV_Products.Rows[i].Cells[4].Value = totlAmountnew;
                                //AccountTotal();
                                return;
                            }
                        }
                        txtQty.Focus();
                    }
                    else
                    {
                        MessageBox.Show("المنتج غبر مسجل بقاعدة البيانات", "تنبية");
                        ClearBox();
                        textBox1.Focus();
                    }
                }
            }
        }

        private void btn_ChoiceCustomer_Click(object sender, EventArgs e) // Choose Custmor 
        {
            try
            {
                FrmChooseData frmChos = new FrmChooseData();
                frmChos.LoadData = clsCustmer.GetAll();
                frmChos.lblTitel.Text = "العملاء";
                frmChos.ShowDialog();
                lblCustmer.Text = frmChos.Dgv_GetData.CurrentRow.Cells[1].Value.ToString();
                CustmerID = Convert.ToInt32(frmChos.Dgv_GetData.CurrentRow.Cells[0].Value);
                Boolean Check = Convert.ToBoolean(frmChos.Dgv_GetData.CurrentRow.Cells["الاشتراك"].Value);
                if (clsFreeServec.GetFreeServes(CustmerID) <= 0)
                    btnFree.Visible = false;
                btnFServices.Visible = false;
                lblCounter.Text = "";

                if (Check)
                {
                    DateTime RenewPart = Convert.ToDateTime(frmChos.Dgv_GetData.CurrentRow.Cells["تاريخ انتهاء الاشتراك"].Value);
                    int typePart = ClsPartnership.GetTypePartnership(CustmerID);

                    int exp = ClsPartnership.ExpiredPartner;
                    if (DateTime.Now > RenewPart)
                    {
                        // يوجد كود مسح بيانات العميل والغاء اشتراكه لابد من وضعه هنا 
                        //كود الغاء اشتراك العميل لانتهاء صلاحية الاشتراك
                        ClsPartnership.ClearPartTblCustmer(CustmerID);
                        ClsPartnership.ClearPartTblPartner(CustmerID);
                        //مسح الخدمات المجانية
                        ClsPartnership.DeleteFreeService(CustmerID);
                        ClsPartnership.ClearCounterPartner(CustmerID);
                        AvailblePartner = false;
                        txtDiscount.Clear();
                    }
                    else
                    {
                        txtDiscount.Clear();
                        // MessageBox.Show("Vaild");
                        ClsPartnership.GetConstPartnership(CustmerID);
                        GetConst();
                        checkServesNo();
                        AvailblePartner = true;
                        if (ClsPartnership.CountFreeServices > 0) // هل العميل يستحق خدمات مجانية غير مشروطه
                        {
                            if(CounterFreeServiceWithout > ClsPartnership.GetFreeServiceCounter(CustmerID))
                            {
                                btnFServices.Visible = true;
                               
                            }
                                
                        }
                        if (DGV_Products.Rows.Count > 0) // حساب الخصم فى حاله استحقاقة لخصم
                        {
                            decimal discount, Price;
                            foreach (DataRow r in Dt.Rows)
                            {

                                decimal.TryParse(txtDiscount.Text, out discount);
                                decimal.TryParse(r["السعر"].ToString(), out Price);
                                if (Price >= ValueSerToDiscountAmount)
                                {
                                    discount += AmountDiscount;                                    
                                }
                                if (ValueSerToDiscountPercent > 0)
                                {
                                    if (Price >= ValueSerToDiscountPercent)
                                    {

                                        if (CounterForDis <= 10)
                                        {
                                            decimal precent;
                                            precent = Price * PercentDiscount / 100;
                                            discount += precent;
                                        }
                                    }
                                }
                                txtDiscount.Text = Math.Round(discount, 3).ToString();
                            }
                        }
                    }
                }
                else
                {
                    if (clsFreeServec.GetFreeServes(CustmerID) <= 0)
                        btnFree.Visible = false;
                    btnFServices.Visible = false;
                    lblCounter.Text = "";
                    txtDiscount.Clear(); 


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                btnPayedBefore.Enabled = true;

            }
        }

        private void rbtCustmer_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtCustmer.Checked)
            {
                btn_ChoiceCustomer.Enabled = true;
                btnAddCustmer.Enabled = true;
                lblAccountServes.Visible = true;
            }
            else
            {
                btnAddCustmer.Enabled = false;
                btn_ChoiceCustomer.Enabled = false;
                btnPayedBefore.Enabled = false;
                lblAccountServes.Visible = false;
            }
        }
           
        private void btnAddCustmer_Click(object sender, EventArgs e)
        {
            SQLConn.adding = true;
            SQLConn.updating = false;
            int init = 0;
            FrmAddEditCustmer frmCtmr = new FrmAddEditCustmer(init);
            if (frmCtmr.ShowDialog() != DialogResult.Cancel)
            {
                //subscrip();
            }
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            decimal dic, net, amn;
            decimal.TryParse(txtDiscount.Text, out dic);
            decimal.TryParse(lblTotalAmount.Text, out amn);
            if (AvailblePartner)
            {
                if(dic > (amn / 3))
                {
                    dic =Math.Round((amn / 3),3);
                    MessageBox.Show("أقصي قيمة للخصم 30%من المبيعات", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information); 
                }
            }else
            {
                if(dic > (amn / 10))
                {
                    dic = amn / 10;
                    MessageBox.Show("أقصي قيمة للخصم 10% من المبيعات", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
            decimal vat;
            decimal.TryParse(txtVAT.Text, out vat);
            net = amn - dic +vat;
            txtDiscount.Text = dic.ToString();
            txtTAmount.Text = net.ToString();
        }
      
        private void txtPayment_TextChanged(object sender, EventArgs e)
        {
            decimal pay, net, rest;
            decimal.TryParse(txtPayment.Text, out pay);
            decimal.TryParse(txtTAmount.Text, out net);
            rest = pay - net;
            txtRest.Text = rest.ToString();
            if (rest < 0)
            {
                txtRest.ForeColor = Color.Red;
            }
            else
            {
                txtRest.ForeColor = Color.Black;
            }
        }
        List<DataRow> itemList = new List<DataRow>()
        {
            //fill from somewhere in your code         

        };

      
        private void button2_Click(object sender, EventArgs e)
        {
            ClearPanalItem();
            btnTasks.Enabled = false;
            DGV_Products.ReadOnly = false;
            Dt.Clear();
            DGV_Products.DataSource = Dt;
            rbtCash.Checked = true;
            lblTotalAmount.ResetText();
            lblCustmer.Text = "";
            CustmerID = 0;
            txtAmountProdct.Clear();
            txtTAmount.Clear();
            txtDiscount.Clear();
            txtPayment.Clear();
            txtRest.Clear();
            txtVAT.Clear();
            lblCounter.Text = "";
            DGV_Products.ForeColor = Color.Black;
            DGV_Products.BackgroundColor = Color.White;
            PayedBefore = false;
            if (clsFreeServec.GetFreeServes(CustmerID) <= 0)
                btnFree.Visible = false;
            btnPrint.Enabled = false;
            btnSave.Enabled = true;
            checkBox1.Checked = false;
            ckbx_Bank.Checked = false;
            lblTotalAmount.Text = "";
            txtTAmount.Clear();
            btn_Return.Enabled = true;
        }
        private void DGV_Products_DoubleClick(object sender, EventArgs e)
        {
            updateRowsDGV();
          
        }

        private void txtQty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                fillDatagridinItem();
            }
        }
        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            CalclatAmountPro();
        }

        private void Del_TSMI_Click(object sender, EventArgs e)
        {
            if (DGV_Products.CurrentRow.Cells[6].Value.ToString() == "True" && !rbtCash.Checked)
            {
                if (clsFreeServec.GetFreeServes(CustmerID) > 0)
                    btnFree.Visible = true;
            }
            DGV_Products.Rows.RemoveAt(DGV_Products.CurrentRow.Index);            
            AccountTotal();
            checkBox1_CheckedChanged(sender, e);
        }

        private void UpDate_TSMI_Click(object sender, EventArgs e)
        {
            updateRowsDGV();
            checkBox1_CheckedChanged(sender, e);
        }
        private void btnPayedBefore_Click(object sender, EventArgs e)
        {
            if (PayedBefore == false)
            {
                PayedBefore = true;
                DGV_Products.BackgroundColor = Color.Yellow;
                DGV_Products.ForeColor = Color.Red;
            }
            else
            {
                PayedBefore = false;
                DGV_Products.BackgroundColor = Color.White;
                DGV_Products.ForeColor = Color.Black;
            }
        }
     
       
        private void lblPassInvoice_Click(object sender, EventArgs e)
        {
            FrmPOS frmPos = new FrmPOS();
            frmPos.ShowDialog();

        }
                        
        private void btn_RevenueOther_Click(object sender, EventArgs e)
        {
            FrmVariousIncome frm = new FrmVariousIncome();
            frm.ShowDialog();
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            FrmReturn frm = new FrmReturn();
            frm.ShowDialog();
            if (frm.CheckFrm)
            {
                CustmerID = frm.CustmerId;
                idProductKey = frm.ProductId;
                lblCustmer.Text = frm.NameCustmer;
                txtnameserv.Text = frm.txtNameService.Text;
                int qte = ((frm.Qte) * -1);
                txtQty.Text = qte.ToString();
                decimal price = frm.Price;
                txtPrice.Text = price.ToString();
                txtAmountProdct.Text = (qte * price).ToString();
                rbtCustmer.Checked = true;
                fillDatagridinItem();
                btn_Return.Enabled = false;
            }
        }

        private void txtTAmount_TextChanged(object sender, EventArgs e)
        {
            decimal t;
            decimal.TryParse(txtTAmount.Text, out t);
            if (t < 0)
                txtTAmount.ForeColor = Color.Red;
            else
                txtTAmount.ForeColor = Color.Black;

        }

      
        private void DGV_Products_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            AccountTotal();
            checkBox1_CheckedChanged(sender, e);
        }
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ckbx_Bank_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ckbx_Bank.Checked)
                {
                    checkBox1.Checked = false;
                    decimal tot, discont;
                    TotalOrder = decimal.Parse(lblTotalAmount.Text);
                    tot = Math.Round(decimal.Parse(lblTotalAmount.Text), 3);
                    lblTotalAmount.Text = tot.ToString();
                    decimal.TryParse(txtDiscount.Text, out discont);
                    txtPayment.Enabled = false;
                    txtDiscount.Enabled = false;
                    //txtTAmount.Text = (tot - discont).ToString();
                    txtPayment.Text = txtTAmount.Text;

                }
                else
                {
                    decimal discont;
                    txtPayment.Enabled = true;
                    txtDiscount.Enabled = true;
                    txtPayment.Clear();
                    decimal.TryParse(txtDiscount.Text, out discont);
                    AccountTotal();
                    txtRest.Clear();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btn_OfferPrice_Click(object sender, EventArgs e)
        {
            FrmPOSSourse posOffer = new FrmPOSSourse();
            posOffer.ShowDialog();
        }

        private void txtVAT_KeyPress(object sender, KeyPressEventArgs e)
        {
            char sp = Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != sp)
            {
                e.Handled = true;
            }
        }

    }
}
