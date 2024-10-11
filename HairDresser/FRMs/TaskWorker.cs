using HairDresser.Classes;
using HairDresser.UC;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HairDresser.FRMs
{
    public partial class TaskWorker : Form
    {
        private static TaskWorker taskWorker;
        private static readonly object lockObj = new object();

        public static TaskWorker GetTaskWorker
        {
            get
            {
                if (taskWorker == null)
                {
                    lock (lockObj)
                    {
                        if (taskWorker == null)
                        {
                            taskWorker = new TaskWorker();
                            taskWorker.FormClosed += new FormClosedEventHandler(taskWorker_FormClosed);
                        }
                    }
                }
                return taskWorker;
            }
        }

        static void taskWorker_FormClosed(object sender, FormClosedEventArgs e)
        {
            taskWorker = null;
        }
        public TaskWorker()
        {
            InitializeComponent();
          
        }

        private void TaskWorker_Load(object sender, EventArgs e)
        {
         
            // Load initial data or user control if needed
            ShowUserControl(new ExpGrid { FormName = ExpGrid.TargetName.Worker });
        }
        private void ShowUserControl(UserControl userControl)
        {
            clearPanel();
            userControl.Dock = DockStyle.Fill; // Fill the panel
            pnlMainSource.Controls.Add(userControl);
            userControl.BringToFront();
            //userControl.LoadRequestedDataAsync(); // Load data if applicable

            // تأكد من أن UserControl يحتوي على الدالة LoadRequestedDataAsync
            if (userControl is ILoadable loadable)
            {
                loadable.LoadRequestedDataAsync(); // Load data if applicable
            }
        }


        

        public void clearPanel()
        {
            pnlMainSource.Controls.Clear(); // Clear all controls in the panel
        }

        private void buttonAddWorker_Click(object sender, EventArgs e)
        {

          
            ShowUserControl(new AddWorker { IsNew = true });

        }

        public void buttonWorker_Click(object sender, EventArgs e)
        {
            
            ShowUserControl(new ExpGrid { FormName = ExpGrid.TargetName.Worker });
        }
        private async void GridAllWorker()
        {
            clearPanel();
            ExpGrid ucAll = new ExpGrid
            {
                FormName = ExpGrid.TargetName.Worker,
                Dock = DockStyle.Top,
                Visible = true
            };
            pnlMainSource.Controls.Add(ucAll);
            ucAll.BringToFront();
           
             await ucAll.LoadRequestedDataAsync();
        }
        private void buttonAddTaskWorker_Click(object sender, EventArgs e)
        {
            using (FrmAddTaskWorker frm = new FrmAddTaskWorker())
            {
                frm.lblTitel.Text = "إضافة المهام للموظفات";
                frm.lblTitel.ForeColor = Color.White;
                frm.ShowDialog();
            }
        }
        private  void ButtonDisplayTasks_Click(object sender, EventArgs e)
        {
            using (frmDisplayTaskworker frm = new frmDisplayTaskworker())
            {
                frm.ShowDialog();
            }

        }

        private void ButtonQuaryCounterTask_Click(object sender, EventArgs e)
        {
          
            ShowUserControl(new QueryTaskWorker());
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
