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

namespace HairDresser.UC
{
    public partial class MainDataCustmer : UserControl
    {
        public MainDataCustmer()
        {
            InitializeComponent();
            filter1.FilterTextChanged += new System.EventHandler(BoxFilter_FilterTextChanged);
        
        
    }
        private void filter1_FilterTextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        public DataTable LoadData;
        DataView DV;
        private void BoxFilter_FilterTextChanged(object sender, EventArgs e)
        {

            if (LoadData == null) return;
            //throw new NotImplementedException();

            string Field = "";
            if ((filter1.Text == string.Empty) || (filter1.Text == filter1.EmptyStringText))
            {
                Field = string.Empty;
                DataGridLoad.DataSource = LoadData;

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
            DataGridLoad.DataSource = DV;

        }
        public Filter FilterText
        {

            get { return filter1; }

        }

    }
}
