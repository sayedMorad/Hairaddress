using Microsoft.Office.Interop.Excel;
using System.Data;
using System.Windows.Forms;
using Application = Microsoft.Office.Interop.Excel.Application;

namespace HairDresser.Classes
{
    class Excel
    {
        public void ToExcel(System.Data.SqlClient.SqlDataReader dr)
        {
            try
            {

                System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
                Application WS = new Application();
                WS.Visible = true;
                Workbook wb;
                wb = WS.Workbooks.Add();
                wb.ReadOnlyRecommended = true;
                int iCols = 0;
                int iRows = 0;
                for (iCols = 0; iCols < dr.FieldCount; iCols++)
                {
                    WS.Cells[1, iCols + 1].Value = dr.GetName(iCols).ToString();
                }

                WS.Range[WS.Cells[1, 1], WS.Cells[1, dr.FieldCount]].Font.Bold = true;

                while (dr.Read())
                {

                    iRows += 1;
                    iCols = 0;
                    for (iCols = 0; iCols < dr.FieldCount; iCols++)
                    {
                        WS.Cells[iRows + 1, iCols + 1].Value = dr[iCols];
                    }
                    WS = null;
                    dr.Close();
                }
            }
            catch (System.Exception e)
            {
                MessageBox.Show(e.Message, "Error Loading Data", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        public void ToExcel(ADODB.Recordset rs)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            Microsoft.Office.Interop.Excel.Application WS = new Microsoft.Office.Interop.Excel.Application();
            WS.Visible = true;
            Microsoft.Office.Interop.Excel.Workbook wb;
            wb = WS.Workbooks.Add();
            wb.ReadOnlyRecommended = true;
            int iCols = 0;
           // int iRows = 0;
            for (iCols = 0; iCols < rs.Fields.Count - 1; iCols++)
            {
                WS.Cells[1, iCols + 1].Value = rs.Fields[iCols].Name;
            }
            WS.Range["A2"].CopyFromRecordset(rs);
            WS = null;
            rs.Close();
        }

        public bool ToExcel(System.Data.DataTable dt, int MaxCol)
        {


            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US"); ;
            Microsoft.Office.Interop.Excel.Application WS = new Microsoft.Office.Interop.Excel.Application();
            Microsoft.Office.Interop.Excel.Workbook wb;
            wb = WS.Workbooks.Add(XlWBATemplate.xlWBATWorksheet);


            WS.Visible = true;
            wb.ReadOnlyRecommended = true;
            int iCols = 0;
           
            if (MaxCol == 0)
            {
                MaxCol = dt.Columns.Count;
            }

            int i = -1;
            // WS.Range["A2"].Copy(dt);
            for (iCols = 0; iCols < MaxCol; iCols++)
            {
                if (dt.Columns[iCols].ColumnMapping != MappingType.Hidden)
                {
                    i++;
                    WS.Cells[1, i + 1] = dt.Columns[iCols].ColumnName.ToString();
                    WS.Cells[1, i + 1].EntireColumn.NumberFormat = "@";
                }
            }

            int maxRows = dt.Rows.Count;
            Range range = WS.Range[WS.Cells[2, 1], WS.Cells[maxRows + 1, MaxCol]];
            object[,] values = new object[maxRows, MaxCol];

            for (int row = 0; row < maxRows; row++)
            {
                for (int col = 0; col < MaxCol; col++)
                {
                    values[row, col] = dt.Rows[row][col];
                }
            }
            range.Value2 = values;

            //foreach (DataRow row in dt.Rows)
            //{

            //    iRows = iRows + 1;
            //    iCols = 0;
            //    i = -1;
            //    for (iCols = 0; iCols < MaxCol; iCols++)
            //    {
            //        if (dt.Columns[iCols].ColumnMapping != MappingType.Hidden)
            //        {
            //            i++;
            //            WS.Cells[iRows + 1, i + 1] = row[iCols];
            //        }
            //    }
            //}

            WS = null;

            return true;


        }
        public bool ToExcel(System.Data.DataView dv, int MaxCol)
        {
            bool _done;
            System.Data.DataTable dt = dv.ToTable();
            _done = ToExcel(dt, MaxCol);
            return _done;

        }

        public bool ToExcel(object obj, int MaxCol)
        {

            bool _done = false;

            if (obj.GetType() == typeof(System.Data.DataTable))
            {
                _done = ToExcel((System.Data.DataTable)obj, MaxCol);
            }
            if (obj.GetType() == typeof(System.Data.DataView))
            {
                _done = ToExcel((System.Data.DataView)obj, MaxCol);
            }
            return _done;
        }

    }
}
