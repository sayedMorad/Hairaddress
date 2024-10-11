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
using HairDresser.Models;
using HairDresser.Servieces;
using Microsoft.VisualBasic;
using Zen.Barcode;

namespace HairDresser.FRMs
{
    public partial class FrmPOSSourse : Form
    {
        private readonly OrderService _orderService;
        private readonly VATService _vatService;
        private OrderModel _currentOrder;
        public FrmPOSSourse()
        {

            Thread.CurrentThread.CurrentUICulture
               = new System.Globalization.CultureInfo(Properties.Settings.Default.Lang);
            InitializeComponent();
            _vatService = new VATService();
            _orderService = new OrderService(_vatService);
            _currentOrder = new OrderModel();
            InitializeDataGridView();
            CreateDT();

        }
        #region All Varebiles
        Classes.Category clsCatgry = new Classes.Category();
        Classes.Order clsOrder = new Classes.Order();
        Classes.Customer clsCustmer = new Classes.Customer();
     
        Classes.Offers clsOffer = new Classes.Offers();

        Partnership ClsPartnership = new Partnership();
        FreeServecs clsFreeServec = new FreeServecs();
        TaxVAT clsVAT = new TaxVAT();

        Payment clsPayment = new Payment();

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
        public int CounterForDis { get; set; } //جلب رقم عداد الخدمات التي استحق عليها العميل 25% خصم
        public decimal ValueSerToDiscountPercent { get; set; } // قيمة الخدمة التى ساحتسب لها خصم نسبة مئوية valueServicesToDiscount
        public decimal ValueSerToDiscountAmount { get; set; }//valueServiceToDiscAmount قيمة الخدمة التى ساحتسب لها خصم مبلغ ثابت
        public decimal AmountDiscount { get; set; } //DiscountValueAmount قيمة الخصم الذى سيحصل عليه العميل
        public int PercentDiscount { get; set; } //DiscountValue% قيمة النسبة المئوية المعطاه كخصم للعميل المشترك
        public int CounterFreeServiceWithout { get; set; } // عدد الخدمات المجانية التى سياخذها العميل بدون شروط
        public int CounterFreeServiceCondation { get; set; }//عدد الخدمات المجانية المشروطة بعدد خدمات مشتراه CtFreeServesconditional
        public bool IsContrFrSvCdtionAllow { get; set; }//هل نحتسب عدد للخدمات المجانية المشروطه ام لا 

        public Boolean PayedBefore { get; set; } = false;// لجعل الفاتورة مدفوعه مسبقا اى تحسب لكن لا تتدخل فى حساب الدرج 
        public bool AvailblePartner;

        public decimal ValueOffer { set; get; }
        public int CountService { get; set; }

        #endregion

        private void InitializeDataGridView()
        {
            DGV_Products.DataSource = _currentOrder.Items;
            DGV_Products.Columns["ProductId"].Visible = false;
            DGV_Products.Columns["Total"].DefaultCellStyle.Format = "F2";
        }
        private void FrmPOS_Load(object sender, EventArgs e)
        {
            //  button1.ImageList = 4;
            lblNameUser.Text = User.CurrentUserLogName;
            lblNoDorg.Text = User.CurrentUserShiftID.ToString();
            GetGatogeyAndVarbials();


        }
        void GetGatogeyAndVarbials()
        {
            DataTable dt = clsOffer.GetGategoryOffer();
            int i = 0;
            foreach (DataRow row in dt.Rows)
            {
                Button btn1 = new Button();
                string _lang = Properties.Settings.Default.Lang;

                if (_lang == "ar-eg")
                    btn1.Text = row[0].ToString() + " - " + row[2].ToString();
                else if (_lang == "en")
                    btn1.Text = row[0].ToString() + " - " + row[1].ToString();
                if (imageList1.Images.Count - 1 < i) i = 0;
                btn1.Image = imageList1.Images[i];
                btn1.Size = new Size(72, 71);
                btn1.Font = new Font("Times New Roman", 9);
                btn1.TextImageRelation = TextImageRelation.ImageAboveText;
                btn1.Click += new System.EventHandler(this.Categry_Click);
                flowLPnlGategry.FlowDirection = FlowDirection.RightToLeft;
                flowLPnlGategry.Controls.Add(btn1);
                i += 1;
            }
            clsOffer.GetRecordOffer();
            ValueOffer = clsOffer.ValueOffer;
            CountService = clsOffer.CountService;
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
            if (DGV_Products.RowCount >= CountService)
            {
                MessageBox.Show("لقد تم اختيار الحد الاقصي لعدد الخدمات في العرض .." + CountService + " ", "Warrning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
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

                if (Catgry == 20)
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

            }

        }
        void fillDatagridinItem()
        {
            if (DGV_Products.RowCount >= CountService)
            {
                MessageBox.Show("لقد تم اختيار الحد الاقصي لعدد الخدمات في العرض .." + CountService + " ", "Warrning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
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
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                FrmChooseData frmChos = new FrmChooseData();
                frmChos.LoadData = clsOffer.GetAllItemsToOffer();
                //clsProducts.GetAllProducts();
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
                if (DGV_Products.RowCount >= CountService)
                {
                    MessageBox.Show("لقد تم اختيار عدد خدمات العرض .... " + CountService + " ", "Warring", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    //DGV_Products.CurrentRow.Cells.Clear();
                }
                else
                {

                    if (CategoryID == 20)
                    {
                        if (Stock >= 1)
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
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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
        void AccountTotal()
        {
            var Total = (from DataGridViewRow row in DGV_Products.Rows
                         where row.Cells[4].FormattedValue.ToString() != string.Empty
                         select Convert.ToDecimal(row.Cells[4].FormattedValue)).Sum();
            lblTotalAmount.Text = Total.ToString();
            decimal dis, _vat;
            decimal.TryParse(txtDiscount.Text, out dis);
            _vat = CalclateVAT(ValueOffer);
            txtVat.Text = _vat.ToString();
            txtTAmount.Text = (ValueOffer + _vat).ToString(); //(Convert.ToDecimal(lblTotalAmount.Text) - dis).ToString();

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

                }
                else
                {
                    MessageBox.Show("من فضلك اختار العميل صاحب الفاتورة ", "تنبية", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    btnChoiceCustomer.Focus();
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

        #endregion

        #region  Create Button To Category & Services
        Button btnItem;
        void getItems(int Catgory)
        {
            try
            {
                ClearPanalItem();
                // DataTable dt = clsCatgry.GetItemsCategory(Catgory);
                DataTable dt = clsOffer.GetItemsCategoryToOffer(Catgory);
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
                if (Properties.Settings.Default.Lang == "ar-eg")
                    lblTitalCategry.Text = dt.Rows[0]["الفئة"].ToString();
                if (Properties.Settings.Default.Lang == "en")
                    lblTitalCategry.Text = dt.Rows[0]["Cateogry"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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


            }
        }

        void saveOrder()
        {
            if (DGV_Products.Rows.Count != 0)
            {
                decimal Disc, Amnt, Amount;
                decimal.TryParse(lblTotalAmount.Text, out Amount);
                decimal.TryParse(txtDiscount.Text, out Disc);
                decimal.TryParse(txtTAmount.Text, out Amnt);
                clsOrder.TotalAmount = Amnt;
                clsOrder.Discount = Disc;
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
                if (checkBox1.Checked)
                    clsOrder.VisaPayment = true;
                else
                    clsOrder.VisaPayment = false;
                if (ckbx_Bank.Checked)
                    clsOrder.BankPayment = true;
                else
                    clsOrder.BankPayment = false;
                clsOrder.OfferOrder = true;
                IdOrder = clsOrder.Add();
                VisaPayment();
                if (IdOrder != 0)
                {
                    AddVat(IdOrder, ValueOffer);
                    for (int i = 0; i < DGV_Products.Rows.Count; i++)
                    {

                        int pro, q;
                        decimal AmtPro, Prc;
                        decimal.TryParse(DGV_Products.Rows[i].Cells[4].Value.ToString(), out AmtPro);
                        decimal.TryParse(DGV_Products.Rows[i].Cells[2].Value.ToString(), out Prc);
                        int.TryParse(DGV_Products.Rows[i].Cells[5].Value.ToString(), out pro);
                        int.TryParse(DGV_Products.Rows[i].Cells[3].Value.ToString(), out q);
                        idProductKey = pro;
                        clsOrder.ProductID = idProductKey;
                        clsOrder.Qty = q;
                        clsOrder.AmountItem = AmtPro;
                        clsOrder.Price = Prc;
                        clsOrder.ID = IdOrder;
                        clsOrder.CustmerID = CustmerID;
                        // clsOrder.VerifayedRenewDateForCustmer(CustmerID);
                        if (q > 0)
                        {
                            if (clsOrder.AddDetails())
                            {
                                if (IsContrFrSvCdtionAllow)
                                {

                                    int count = clsFreeServec.GetCounterAllFreeServes(CustmerID);
                                    if (count >= CounterFreeServiceCondation)
                                    {
                                        // btnFree.Text= "خدمات لن تضاف له خدمات اخرى "+count +" لقد وصلت الخدمات المجانية المستحقة للعميل ";
                                    }
                                    else
                                    {
                                        if (DGV_Products.Rows[i].Cells[6].Value.ToString() != "True" && DGV_Products.Rows[i].Cells[7].Value.ToString() != "true")
                                            CounterService(CustmerID, Prc);
                                    }
                                }
                                else
                                {
                                    if (DGV_Products.Rows[i].Cells[6].Value.ToString() != "True" && DGV_Products.Rows[i].Cells[7].Value.ToString() != "true")
                                        CounterService(CustmerID, Prc); //هنا لا يتم تعين كائن مرجعي
                                }
                            }

                            if (DGV_Products.Rows[i].Cells[6].Value.ToString() == "True" && FreeService)
                            {
                                int freeServId;
                                int.TryParse(DGV_Products.Rows[i].Cells[8].Value.ToString(), out freeServId);
                               
                            }
                            if (DGV_Products.Rows[i].Cells[7].Value.ToString() == "true")
                            {
                                ClsPartnership.PlusFreeService(CustmerID);

                            }

                        }
                        else
                        {

                        }

                    }
                    DTInvoice = clsOrder.getInvoice(IdOrder);
                }
                else
                {
                    MessageBox.Show(" اختار منتج للفاتورة ", "تنبية", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (DGV_Products.Rows.Count > 0)
            {
                decimal payed, Amount;
                decimal.TryParse(txtPayment.Text, out payed);
                decimal.TryParse(txtTAmount.Text, out Amount);
                if (!PayedBefore)
                {
                    if ((payed >= Amount))
                    {
                        saveOrder();
                        //checkServesNo();
                        btnTasks.Enabled = true;
                        btnPrint.Enabled = true;
                        btnSave.Enabled = false;
                        DGV_Products.ReadOnly = true;
                        btnPrint_Click(sender, e);
                        printTask(sender, e);

                    }
                    else
                    {
                        if (rbtCash.Checked)
                        {
                            MessageBox.Show("القيمة المدفوعة اقل من المشتريات", "Info");
                            txtPayment.Focus();
                            txtPayment.SelectAll();
                        }
                        else
                        {
                            if (MessageBox.Show("تحويل المتبقى من المبلغ لحساب العميل", "تنبية", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                if (CustmerID > 0 && lblCustmer.Text != string.Empty)
                                {
                                    saveOrder();
                                    if (clsCustmer.AddAccountCustmer(CustmerID, payed, Amount))
                                    {
                                        clsCustmer.Remark = "عربون فاتورة رقم " + IdOrder;
                                        clsCustmer.AddPayment(CustmerID, payed, DateTime.Now.ToShortDateString());
                                    }
                                    checkServesNo();
                                    btnTasks.Enabled = true;
                                    btnPrint.Enabled = true;
                                    btnSave.Enabled = false;
                                    btnPrint_Click(sender, e);
                                    printTask(sender, e);

                                }
                                else
                                {
                                    MessageBox.Show("اختار عميل");
                                    btnChoiceCustomer.Focus();
                                    return;
                                }

                            }
                            else
                            {
                                txtPayment.Focus();
                                txtPayment.SelectAll();
                            }
                        }
                    }

                }
                else
                {
                    saveOrder();
                    //  checkServesNo();
                    btnTasks.Enabled = true;
                    btnPrint.Enabled = true;
                    btnSave.Enabled = false;
                    DGV_Products.ReadOnly = true;
                    btnPrint_Click(sender, e);
                    printTask(sender, e);

                }

            }
        }

        #endregion

        #region Calcate VAT and Add
        public decimal CalclateVAT(decimal Amount)
        {
            decimal Vatpercent, vatValue, Total;
            Vatpercent = clsVAT.GetVAT();
            vatValue = Amount * Vatpercent / 100;
            vatValue = Math.Round(vatValue, 3);
            Total = Amount + vatValue;
            return vatValue;
        }
        void AddVat(int OrderID, decimal AmountOrder)
        {
            clsVAT.Amount = AmountOrder;
            decimal vat = CalclateVAT(AmountOrder);
            decimal _v;
            decimal.TryParse(txtVat.Text, out _v);
            clsVAT.IdOrder = OrderID;
            if (vat == _v)
                clsVAT.taxVAT = vat;
            else
                clsVAT.taxVAT = _v;
            clsVAT.Add();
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
            graphics.DrawString("سلطنة عمان - ولاية البريمى ", regular, Brushes.Black, 80, 25);
            // graphics.DrawString("فرع الخضراء  ", regular, Brushes.Black, 120, 40);
            graphics.DrawString(Connection.NameBranch, regular, Brushes.Black, 120, 40);
            graphics.DrawString("TEL : 968 - 92356448", regular, Brushes.Black, 80, 60);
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
            decimal amountDtV = 0, proAmnt;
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
            string netAmt = "المستحق : " + " " + DTInvoice.Rows[0]["TotalAmount"].ToString();
            graphics.DrawString(Disco, bold, Brushes.Black, 20, y + 40);
            graphics.DrawString(totAmnt, bold, Brushes.Black, 20, y + 20);
            graphics.DrawString(netAmt, bold, Brushes.Black, 20, y + 60);
            graphics.DrawLine(pendash, new Point(10, y + 90), new Point(280, y + 90));
            graphics.DrawString("حيث يلتقى الإبداع مع الجمال ", reglrFooter, Brushes.Gray, 90, y + 110);
            graphics.DrawString("إذا فقدت هذه الفاتورة ستفقد الخدمة", reglrFooter, Brushes.Black, 70, y + 125);
            graphics.DrawString("عند عدم استخدام الفاتورة يجب ان تكون مختومة ", reglrFooter, Brushes.Black, 50, y + 140);
            // graphics.DrawString("فاتورة عميل", reglrFooter, Brushes.Gray, 20, y + 148);
            //graphics.DrawString("المبلغ المدفوع غير مسترجع ", reglrFooter, Brushes.Gray, 90, y + 155);
            graphics.DrawLine(pendash, new Point(10, y + 165), new Point(320, y + 165));
            graphics.DrawString("Designe By Abna-mattar.com", reglr2, Brushes.Gray, 10, y + 165);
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
            graphics.DrawString("سلطنة عمان - ولاية البريمى ", regular, Brushes.Black, 80, 25);
            // graphics.DrawString("فرع الخضراء  ", regular, Brushes.Black, 120, 40);
            graphics.DrawString(Connection.NameBranch, regular, Brushes.Black, 120, 40);
            graphics.DrawString("TEL : 968 - 92356448", regular, Brushes.Black, 80, 60);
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
            graphics.DrawString("  الكود |الوصف                   |الكمية |السعر |الأجمالى", bold, Brushes.Black, 10, 160 + Hig + 40);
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
                    if (_Reson != string.Empty)
                    {
                        clsOrder.ReasonPrint = _Reson;
                        AddPrint();
                        printDocument1.Print();
                        //printDocument1.Print();
                        btnTasks.Enabled = true;
                    }


                }
            }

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
                catch
                {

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
                    decimal tot, discont;
                    TotalOrder = decimal.Parse(txtTAmount.Text);
                    tot = Math.Round((decimal.Parse(txtTAmount.Text) * Convert.ToDecimal(0.000)) + decimal.Parse(txtTAmount.Text), 3);
                    lblTotalAmount.Text = tot.ToString();
                    decimal.TryParse(txtDiscount.Text, out discont);
                    txtPayment.Enabled = false;
                    txtDiscount.Enabled = false;
                    txtTAmount.Text = (tot - discont).ToString();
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
        public void VisaPayment()
        {
            clsPayment.CustomerId = CustmerID;
            clsPayment.IdOrder = IdOrder;
            clsPayment.ValuePayment = decimal.Parse(txtTAmount.Text);
            clsPayment.DatePay = DateTime.Now.ToShortDateString();
            if (checkBox1.Checked)
                clsPayment.AddVisaPayment();
            else if (ckbx_Bank.Checked)
                clsPayment.AddBankPayment();
        }
        /*  public void BankPayment()
          {
              clsPayment.CustomerId = CustmerID;
              clsPayment.IdOrder = IdOrder;
              clsPayment.ValuePayment = decimal.Parse(txtTAmount.Text);
              clsPayment.DatePay = DateTime.Now.ToShortDateString();
              if (checkBox1.Checked)
                  clsPayment.AddBankPayment();
          }*/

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
                                // AccountTotal();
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


        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            decimal dic, net, amn;
            decimal.TryParse(txtDiscount.Text, out dic);
            decimal.TryParse(lblTotalAmount.Text, out amn);
            net = amn - dic;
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
            lblCounter.Text = "";
            DGV_Products.ForeColor = Color.Black;
            DGV_Products.BackgroundColor = Color.White;
            PayedBefore = false;
            btnPrint.Enabled = false;
            btnSave.Enabled = true;
            checkBox1.Checked = false;
            lblTotalAmount.Text = "";
            txtTAmount.Clear();
            ckbx_Bank.Checked = false;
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
            DGV_Products.Rows.RemoveAt(DGV_Products.CurrentRow.Index);
            AccountTotal();
            checkBox1_CheckedChanged(sender, e);
        }

        private void UpDate_TSMI_Click(object sender, EventArgs e)
        {
            updateRowsDGV();
            checkBox1_CheckedChanged(sender, e);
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
        private void ckbx_Bank_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ckbx_Bank.Checked)
                {
                    checkBox1.Checked = false;
                    decimal tot, discont;
                    TotalOrder = decimal.Parse(txtTAmount.Text);
                    tot = Math.Round(decimal.Parse(txtTAmount.Text), 3);
                    //lblTotalAmount.Text = tot.ToString();
                    decimal.TryParse(txtDiscount.Text, out discont);
                    txtPayment.Enabled = false;
                    txtDiscount.Enabled = false;
                    txtTAmount.Text = (tot - discont).ToString();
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtVat_TextChanged(object sender, EventArgs e)
        {
            decimal _vat, _amount, _vatChange;

            _vat = CalclateVAT(ValueOffer);

            decimal.TryParse(txtVat.Text, out _vatChange);
            if (_vat == _vatChange)
                return;
            else
            {
                _amount = ValueOffer + _vatChange;
                txtTAmount.Text = _amount.ToString();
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

        private void rbtCustmer_CheckedChanged(object sender, EventArgs e)
        {

            if (rbtCustmer.Checked)
            {
                btnChoiceCustomer.Enabled = true;
                btnAddCustmer.Enabled = true;
                lblAccountServes.Visible = true;
            }
            else
            {
                btnAddCustmer.Enabled = false;
                btnChoiceCustomer.Enabled = false;
                btnPayedBefore.Enabled = false;
                lblAccountServes.Visible = false;
            }
        }

        private void btnChoiceCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                // فتح نافذة اختيار العميل
                using (FrmChooseData frmChos = new FrmChooseData())
                {
                    frmChos.LoadData = clsCustmer.GetAll();
                    frmChos.lblTitel.Text = "العملاء";
                    frmChos.ShowDialog();
                    if (frmChos.Dgv_GetData.CurrentRow == null)
                        return;
                    // استخراج بيانات العميل المختار
                    var row = frmChos.Dgv_GetData.CurrentRow;
                    lblCustmer.Text = row.Cells[1].Value?.ToString() ?? "";
                    CustmerID = Convert.ToInt32(row.Cells[0].Value);
                    bool isSubscribed = Convert.ToBoolean(row.Cells["الاشتراك"].Value);
                    DateTime? subscriptionEndDate = row.Cells["تاريخ انتهاء الاشتراك"].Value as DateTime?;

                    ResetUI();

                    if (isSubscribed)
                    {
                        HandleSubscription(CustmerID, subscriptionEndDate);
                    }
                    else
                    {
                        HandleNonSubscribed(CustmerID);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء معالجة البيانات:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnPayedBefore.Enabled = true;
            }

        }

        private void ResetUI()
        {
           //btnFree.Visible = false;
           //      btnFServices.Visible = false;
            lblCounter.Text = string.Empty;
            txtDiscount.Clear();
        }

        private void HandleSubscription(int customerId, DateTime? endDate)
        {
            if (!endDate.HasValue)
                return;

            if (DateTime.Now > endDate.Value)
            {
                // إلغاء الاشتراك لانتهاء الصلاحية
                CancelSubscription(customerId);
                AvailblePartner = false;
                return;
            }

            // الاشتراك ساري
            AvailblePartner = true;
            ClsPartnership.GetConstPartnership(customerId);
            GetConst();
            checkServesNo();

            // التحقق من الخدمات المجانية
            if (ClsPartnership.CountFreeServices > 0 && CounterFreeServiceWithout > ClsPartnership.GetFreeServiceCounter(customerId))
                MessageBox.Show("btnFServices.Visible = true this code delete"); //btnFServices.Visible = true; 

            // التحقق من الخصومات
            if (DGV_Products.Rows.Count > 0)
                CalculateDiscount();
        }

        private void HandleNonSubscribed(int customerId)
        {
            //if (clsFreeServec.GetFreeServes(customerId) > 0)
               // btnFree.Visible = true;
        }

        private void CancelSubscription(int customerId)
        {
            ClsPartnership.ClearPartTblCustmer(customerId);
            ClsPartnership.ClearPartTblPartner(customerId);
            ClsPartnership.DeleteFreeService(customerId);
            ClsPartnership.ClearCounterPartner(customerId);
            txtDiscount.Clear();
        }

        private void CalculateDiscount()
        {
            decimal totalDiscount = 0m;

            foreach (DataRow r in Dt.Rows)
            {
                if (!decimal.TryParse(r["السعر"].ToString(), out decimal price))
                    continue;

                // خصم ثابت بالمبلغ
                if (price >= ValueSerToDiscountAmount)
                    totalDiscount += AmountDiscount;

                // خصم نسبي بالنسبة المئوية
                if (ValueSerToDiscountPercent > 0 && price >= ValueSerToDiscountPercent && CounterForDis <= 10)
                {
                    decimal percentDiscount = price * PercentDiscount / 100;
                    totalDiscount += percentDiscount;
                }
            }

            txtDiscount.Text = Math.Round(totalDiscount, 3).ToString();
        }

    }
}
