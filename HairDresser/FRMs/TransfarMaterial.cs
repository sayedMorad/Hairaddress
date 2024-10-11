using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserControls;

namespace HairDresser.FRMs
{
    public partial class TransfarMaterial : Form
    {
        public TransfarMaterial()
        {
            InitializeComponent();
            filter1.FilterTextChanged += new System.EventHandler(BoxFilter_FilterTextChanged);
        }
        public int ProductID;
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public DataTable DT ;

        Classes.Products clsPro = new Classes.Products();
        private void TransfarMaterial_Load(object sender, EventArgs e)
        {
            FillDGV();            
        }

        void FillDGV()
        {
            DT = clsPro.GetProductsOnly();
            dataGridView1.DataSource = DT;
            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[2].Visible = false;
            dataGridView1.Columns[4].Visible = false;
        }
        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            txtName.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtCatagroy.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txtPrice.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txtQty.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            int.TryParse(dataGridView1.CurrentRow.Cells[0].Value.ToString(), out ProductID);
            int QtyMat =clsPro.GetQtyProductMatOpr(ProductID);
            TxtQtyOpration.Text = QtyMat.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            int _qty=0;
            int.TryParse(txtQtyTrn.Text, out _qty);

            if (rdbtnSaleToOpr.Checked)
            {
                int TotalQty;
                int.TryParse(txtQty.Text, out TotalQty);
                if (TotalQty >= _qty)
                {
                    if (clsPro.TrancfarQty(ProductID, _qty))
                    {
                        MessageBox.Show("تم التحويل بنجاح");
                    }
                    else
                        return;
                }
                else
                {
                    MessageBox.Show("لا يجوز نقل كمية اكبر من الكمية الموجودة");
                    txtQtyTrn.Focus();
                    return;
                }

            }
            else if (rdbtnOprToSales.Checked)
            {
                int TotalQtyT;
                int.TryParse(TxtQtyOpration.Text, out TotalQtyT);
                if (TotalQtyT >= _qty)
                {
                    if (clsPro.TrancfarQtyToSales(ProductID, _qty))
                    {
                        MessageBox.Show("تم التحويل بنجاح");
                    }
                    else
                        return;

                }
                else
                {
                    MessageBox.Show("لا يجوز نقل كمية اكبر من الكمية الموجودة");
                    txtQtyTrn.Focus();
                    return;
                }

            }
           
            ClearTxt();
            FillDGV();
        }
        void ClearTxt()
        {
            txtName.Clear();
            txtPrice.Clear();
            txtQty.Clear();
            TxtQtyOpration.Clear();
            txtQtyTrn.Clear();
            txtCatagroy.Clear();
            ProductID = 0;
        }

        private void txtQtyTrn_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
                e.Handled = true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
        #region Filter Code 
        DataView DV;
        private void BoxFilter_FilterTextChanged(object sender, EventArgs e)
        {

            if (DT == null) return;
            //throw new NotImplementedException();

            string Field = "";
            if ((filter1.Text == string.Empty) || (filter1.Text == filter1.EmptyStringText))
            {
                Field = string.Empty;
                dataGridView1.DataSource = DT;

                return;
            }
            DV = new DataView(DT);
            int i = 0;

            string sColumn = "";

            for (i = 0; i < DT.Columns.Count; i++)
            {
                if (Field.Trim() != "") Field = Field + " OR ";


                switch (DT.Columns[i].DataType.ToString())
                {
                    case "System.String":
                        sColumn = string.Format("[{0}] like '{1}%' ", DT.Columns[i].ColumnName, filter1.Text);
                        break;
                    case "System.DateTime":
                        DateTime date;
                        bool Ret = DateTime.TryParse(filter1.Text, out date);
                        if (Ret)
                            sColumn = string.Format("[{0}] >= '{1}' and [{0}] <'{2}' ", DT.Columns[i].ColumnName, date.ToShortDateString(), date.AddDays(1).ToShortDateString());
                        break;
                    case "System.Byte":
                    case "System.Int16":
                    case "System.Int32":
                    case "System.Int64":
                        Int64 value = -1;
                        bool ret = Int64.TryParse(filter1.Text, out value);
                        if (ret)
                            sColumn = string.Format("[{0}] = {1}", DT.Columns[i].ColumnName, value);
                        break;


                }


                Field = string.Format("{0} {1} ", Field, sColumn);

            }

            DV.RowFilter = Field;
            dataGridView1.DataSource = DV;

        }
        public Filter FilterText
        {

            get { return filter1; }

        }

        #endregion


    }
}
