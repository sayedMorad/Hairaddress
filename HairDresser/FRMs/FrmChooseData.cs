using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text; 
using System.Threading;
using System.Windows.Forms;
using UserControls;

namespace HairDresser.FRMs
{
    public partial class FrmChooseData : Form
    {
        public DataTable LoadData;
        DataView DV;
        [Flags]
        public enum TargetName
        {
            FreeServiceCondation =1
        }
        public TargetName FormName { get; set; }
        public DataRow SelectedServiceRow { get; private set; }
        public FrmChooseData()
        {
            Thread.CurrentThread.CurrentUICulture
             = new System.Globalization.CultureInfo(Properties.Settings.Default.Lang);
            InitializeComponent();
            filterBox1.FilterTextChanged += new System.EventHandler(BoxFilter_FilterTextChanged);
        }
        private void filterBox1_FilterTextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        public int CounterFreeServices { get; set; }
        public int Mincode { get; set; }

        private void BoxFilter_FilterTextChanged(object sender, EventArgs e)
        {

            if (LoadData == null) return;
            //throw new NotImplementedException();

            string Field = "";
            if ((filterBox1.Text == string.Empty) || (filterBox1.Text == filterBox1.EmptyStringText))
            {
                Field = string.Empty;
                Dgv_GetData.DataSource = LoadData;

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
                        sColumn = string.Format("[{0}] like '{1}%' ", LoadData.Columns[i].ColumnName, filterBox1.Text);
                        break;
                    case "System.DateTime":
                        DateTime date;
                        bool Ret = DateTime.TryParse(filterBox1.Text, out date);
                        if (Ret)
                            sColumn = string.Format("[{0}] >= '{1}' and [{0}] <'{2}' ", LoadData.Columns[i].ColumnName, date.ToShortDateString(), date.AddDays(1).ToShortDateString());
                        break;
                    case "System.Byte":
                    case "System.Int16":
                    case "System.Int32":
                    case "System.Int64":
                        Int64 value = -1;
                        bool ret = Int64.TryParse(filterBox1.Text, out value);
                        if (ret)
                            sColumn = string.Format("[{0}] = {1}", LoadData.Columns[i].ColumnName, value);
                        break;


                }


                Field = string.Format("{0} {1} ", Field, sColumn);

            }

            DV.RowFilter = Field;
            Dgv_GetData.DataSource = DV;

        }
        public Filter FilterText
        {

            get { return filterBox1; }

        }




        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_max_Click(object sender, EventArgs e)
        {
            this.MaximizeBox = true;
        }
        Classes.Products clsProduct = new Classes.Products();
        private void Dgv_GetData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
             switch (FormName)
            {
                case TargetName.FreeServiceCondation:
                    if (e.ColumnIndex == Dgv_GetData.Columns["اختيار الخدمة المجانية"].Index)
                    {
                        try
                        {
                            int BKID;
                            int.TryParse(Dgv_GetData.CurrentRow.Cells["الرقم"].Value.ToString(), out BKID);
                            FrmChooseData frm = new FrmChooseData();
                            frm.LoadData= clsProduct.GetAllProducts();
                            this.Close();
                            frm.lblTitel.Text = "الخدمات";
                            frm.ShowDialog();
                            
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }

                    }
                    break;

            }
        }

        private void Dgv_GetData_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = Dgv_GetData.Rows[e.RowIndex];
                if (row.DataBoundItem is DataRowView drv)
                {
                    SelectedServiceRow = drv.Row;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("من فضلك اختر خدمة صحيحة.");
                }
            }
        }
        private void FrmChoose_Load(object sender, EventArgs e)
        {

        }

        private void Dgv_GetData_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            
            switch (FormName)
            {
                case TargetName.FreeServiceCondation:
                    DataGridViewButtonColumn Contrect = new DataGridViewButtonColumn();
                    Contrect.Name = "اختيار الخدمة المجانية";
                    Contrect.Text = "اختيار الخدمة المجانية";
                    int columnIndex = Dgv_GetData.Columns.Count;
                    if (Dgv_GetData.Columns["اختيار الخدمة المجانية"] == null)
                    {
                        Dgv_GetData.Columns.Insert(columnIndex, Contrect);
                    }

                    break;
            }
           
        }

        private void filterBox1_Load(object sender, EventArgs e)
        {

        }
    }
}
