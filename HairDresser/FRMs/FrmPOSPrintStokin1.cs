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
using HairDresser.Classes;

//using MySql.Data.MySqlClient;
using Microsoft.Reporting.WinForms;
using System.Data.SqlClient;
using UserControls;

namespace HairDresser.FRMs
{
    public partial class FrmPOSPrintStokin1 : Form
    {
        DateTime StartDate;
        DateTime EndDate;
        SqlConnection LocalCon;
        public DataTable LoadData;
        DataView DV;
        public FrmPOSPrintStokin1(DateTime startDate, DateTime endDate)
        {
            InitializeComponent();
            filterBox1.FilterTextChanged += new System.EventHandler(BoxFilter_FilterTextChanged);
            StartDate = new DateTime (startDate.Year,startDate.Month,startDate.Day,00,00,00);
            EndDate = new DateTime(endDate.Year,endDate.Month,endDate.Day,23,59,59);
            LocalCon = new SqlConnection(Connection.connection_string);

        }

        private void frmReportStocksIn_Load(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                // SQLConn.sqL = "SELECT P_Id, P_NameProduct, SUM(Quantity) as Quantity, Convert(Date,DateIn,103) as DateIn "
                //  + "FROM Products as P, StockIn as S WHERE S.ProductNo = P.P_Id AND Convert(Date,DateIn,103) BETWEEN '" + StartDate.ToString("yyyy-MM-dd") + "' AND '" + EndDate.ToString("yyyy-MM-dd") + "' GROUP BY P.P_Id, DateIN ORDER BY DateIn, P_NameProduct";
                SQLConn.sqL = "SELECT P_Id as 'الكود', P_NameProduct as 'اسم المنتج',Quantity as 'الكمية', DateIn as 'تاريخ الاضافة' , St_PriceIn as 'السعر',P_StockOnHand as 'المخزون الحالى'  FROM StockIn as S  Left join Products on  P_Id =S.ProductNo "
                    + "WHERE DateIn BETWEEN @start AND @end     ORDER BY [تاريخ الاضافة], [اسم المنتج]";
                SQLConn.cmd = new SqlCommand(SQLConn.sqL, LocalCon);
                SQLConn.da = new SqlDataAdapter(SQLConn.cmd);
                SQLConn.cmd.Parameters.AddWithValue("@start", StartDate);
                SQLConn.cmd.Parameters.AddWithValue("@end", EndDate);
                this.dsReportC.StocksIn.Clear();
                SQLConn.da.Fill(this.dsReportC.StocksIn);
                //string Start, End;
                //Start= new DateTime(StartDate.Year, StartDate.Month, StartDate.Day, 00, 00, 00).ToString();
                //End = new DateTime(EndDate.Year, EndDate.Month, EndDate.Day, 23, 59, 59).ToString();
                //ReportParameter startDate = new ReportParameter("StartDate", Start);
                //ReportParameter endDate = new ReportParameter("EndDate", End);
                LoadData = dsReportC.StocksIn;
                DGVLoadData.DataSource = LoadData;

                //this.reportViewer1.LocalReport.SetParameters(new ReportParameter[] { startDate, endDate });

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
        private void filterBox1_FilterTextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BoxFilter_FilterTextChanged(object sender, EventArgs e)
        {

            if (LoadData == null) return;
            //throw new NotImplementedException();

            string Field = "";
            if ((filterBox1.Text == string.Empty) || (filterBox1.Text == filterBox1.EmptyStringText))
            {
                Field = string.Empty;
                DGVLoadData.DataSource = LoadData;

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
            DGVLoadData.DataSource = DV;

        }
        public Filter FilterText
        {

            get { return filterBox1; }

        }
    }
}
