using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HairDresser.FRMs
{
    public partial class FrmPreviewCustmer : Form
    {
        public FrmPreviewCustmer()
        {
            InitializeComponent();
            filter1.FilterTextChanged += new System.EventHandler(BoxFilter_FilterTextChanged);
        }

        DataTable LoadData = new DataTable();
        UC.ExpGrid Grid = new UC.ExpGrid();
        private DataView DV;

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        Classes.Customer clsCustmer = new Classes.Customer();
        private void FrmPreviewCustmer_Load(object sender, EventArgs e)
        {
            
            LoadData = clsCustmer.GetAll();
            dataGridView1.DataSource = LoadData;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SQLConn.adding = true;
            SQLConn.updating = false;
            int init = 0;
            FRMs.FrmAddEditCustmer frmCustmer = new FrmAddEditCustmer(init);
            frmCustmer.ShowDialog();
            LoadData = clsCustmer.GetAll();
            dataGridView1.DataSource = LoadData;

        }

        private void pnlBody_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_story_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                int x;
                int.TryParse(dataGridView1.CurrentRow.Cells[0].Value.ToString(),out x);
                UC.CustmerStoryUC grid = new UC.CustmerStoryUC();
                grid.IdCustmer = x;
                grid.NameCustmer = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                pnlBody.Controls.Add(grid);
                grid.BringToFront();
                pnlBody.BackColor = Color.WhiteSmoke;



            }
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

        private void button2_Click(object sender, EventArgs e)
        {
            panel1.BringToFront();
           //  pnlBody.SendToBack();
        }
    }
}
