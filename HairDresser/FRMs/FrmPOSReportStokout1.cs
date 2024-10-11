using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Linq;
using System.Xml.Linq;

//using MySql.Data.MySqlClient;
using Microsoft.Reporting.WinForms;
using System.Data.SqlClient;
using HairDresser.Classes;
using UserControls;

namespace HairDresser.FRMs
{
    public partial class FrmPOSReportStokout1 : Form
    {
        DateTime StartDate;
        DateTime EndDate;
        SqlConnection LocalCon;
        public DataTable LoadData;
        DataView DV;
        public FrmPOSReportStokout1(DateTime startDate, DateTime endDate)
        {
            InitializeComponent();
            LocalCon = new SqlConnection(Connection.connection_string);
            StartDate = new DateTime(startDate.Year,startDate.Month,startDate.Day,00,00,00);
            EndDate = new DateTime(endDate.Year,endDate.Month,endDate.Day,23,59,59);
            filter1.FilterTextChanged += new System.EventHandler(BoxFilter_FilterTextChanged);
        }

        private void frmReportStocksOut_Load(object sender, EventArgs e)
        {

            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                if (InvoiceSetting() == 1)
                {
                    ////SQLConn.sqL = "SELECT ProductCode, P.Description, STR_TO_DATE(REPLACE(TDate, '-', '/'), '%m/%d/%Y') as DateOut" +
                    // //   ", SUM(TD.Quantity) as Quantity, TD.ItemPrice as Price, (SUM(TD.Quantity) * TD.ItemPrice)" +
                    //    " as TotalAmount FROM Product as P, Transactions as T, TransactionDetails as TD " +
                    //    "WHERE P.ProductNo = TD.ProductNo AND TD.InvoiceNo = T.InvoiceNo AND STR_TO_DATE(REPLACE(TDate, '-', '/')" +
                    //    ", '%m/%d/%Y') BETWEEN '" + StartDate.ToString("yyyy-MM-dd") + "' AND '" + EndDate.ToString("yyyy-MM-dd") + "' " +
                    //    "AND T.Status != 1 GROUP BY P.ProductNo, TDate ORDER By TDate, Description";
                    SQLConn.sqL = "Select ProductNo as 'الكود',P_NameProduct as 'اسم المنتج',DateOut as 'تاريخ الصرف',Quantity as 'الكمية',P_StockOnHand as 'المخزون الحالى' " +
                        ",us_Username as 'اسم الكاشير'   from StockOut  left join Products on P_Id=ProductNo Left join tblUsers on us_id =So_CreateBy" +
                        " where DateOut BETWEEN @Start and @End  ";
                    
                }
                else
                {
                    //SQLConn.sqL = "SELECT ProductCode, P.Description, STR_TO_DATE(REPLACE(TDate, '-', '/'), '%m/%d/%Y') as DateOut" +
                    //    ", SUM(TD.Quantity) as Quantity, TD.ItemPrice as Price, (SUM(TD.Quantity) * TD.ItemPrice)" +
                    //    " as TotalAmount FROM Product as P, Transactions as T, TransactionDetails as TD " +
                    //    "WHERE P.ProductNo = TD.ProductNo AND TD.InvoiceNo = T.InvoiceNo AND STR_TO_DATE(REPLACE(TDate, '-', '/'), '%m/%d/%Y')" +
                    //    " BETWEEN '" + StartDate.ToString("yyyy-MM-dd") + "' AND '" + EndDate.ToString("yyyy-MM-dd") + "' " +
                    //    "GROUP BY P.ProductNo, TDate ORDER By TDate, Description";
                    SQLConn.sqL = "Select ProductNo as 'الكود',P_NameProduct as 'اسم المنتج',DateOut as 'تاريخ الصرف',Quantity as 'الكمية',P_StockOnHand as 'المخزون الحالى' " +
                        ",us_Username as 'اسم الكاشير'   from StockOut  left join Products on P_Id=ProductNo Left join tblUsers on us_id =So_CreateBy" +
                        " where DateOut BETWEEN @Start and @End ";
                }

                //SQLConn.ConnDB();
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, LocalCon);
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                SQLConn.da = new SqlDataAdapter(SQLConn.cmd);

                this.dsReportC.StocksOut.Clear();
                SQLConn.cmd.Parameters.AddWithValue("@Start",StartDate);
                SQLConn.cmd.Parameters.AddWithValue("@End", EndDate); 
                SQLConn.da.Fill(this.dsReportC.StocksOut);
                LoadData = this.dsReportC.StocksOut;
                dataGridView1.DataSource = LoadData; 
               ReportParameter startDate = new ReportParameter("StartDate", StartDate.ToString());
                ReportParameter endDate = new ReportParameter("EndDate", EndDate.ToString());
                //  this.reportViewer1.LocalReport.SetParameters();// new ReportParameter[] { startDate, endDate });
             //   this.reportViewer1.LocalReport.se;
                //this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                //this.reportViewer1.ZoomPercent = 90;
                //this.reportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.Percent;

                //this.reportViewer1.RefreshReport();

            }
            catch (Exception ex)
            {

                Interaction.MsgBox(ex.ToString());
                MessageBox.Show(ex.Message);
            }
        }

        int InvoiceSetting()
        {
            int ret = 0;
            try
            {
                SQLConn.sqL = "SELECT isnull(Count(Quantity),0) as HInvoice FROM StockOut";
                //SQLConn.ConnDB();
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, LocalCon);
                if (LocalCon.State == ConnectionState.Closed)
                    LocalCon.Open();
                SQLConn.dr = SQLConn.cmd.ExecuteReader();


                if (SQLConn.dr.Read() == true)
                {
                    ret = Convert.ToInt32(SQLConn.dr["HInvoice"]);
                }
                SQLConn.dr.Close();
            }
            catch (Exception ex)
            {
                Interaction.MsgBox(ex.ToString());
                MessageBox.Show(ex.Message);
            }
            finally
            {
                SQLConn.cmd.Dispose();
                SQLConn.conn.Close();
            }

            return ret;
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void filter1_FilterTextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        private void BoxFilter_FilterTextChanged(object sender, EventArgs e)
        {

            if (LoadData == null) return;
            //throw new NotImplementedException();

            string Field = "";
            if ((filter1.Text == string.Empty) || (filter1.Text == filter1.EmptyStringText))
            {
                Field = string.Empty;
                dataGridView1.DataSource = LoadData;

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
            dataGridView1.DataSource = DV;

        }
        public Filter FilterText
        {

            get { return filter1; }

        }
    }
}
