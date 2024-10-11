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
    public partial class FrmAddTaskWorker : Form
    {
        public FrmAddTaskWorker()
        {
            InitializeComponent();
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmAddTaskWorker_Load(object sender, EventArgs e)
        {
            UC.AddTasksForWorkerNew grid = new UC.AddTasksForWorkerNew();            
            pnl_Source.Controls.Add(grid);
            grid.Dock = DockStyle.Fill;
            grid.BringToFront();
            grid.Visible = true;
        }
    }
}
