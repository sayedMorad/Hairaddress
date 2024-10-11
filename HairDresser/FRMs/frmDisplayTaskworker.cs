using HairDresser.Classes;
using HairDresser.UC;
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
    public partial class frmDisplayTaskworker : Form
    {
        public frmDisplayTaskworker()
        {
            InitializeComponent();
        }

       
        private void frmDisplayTaskworker_Load(object sender, EventArgs e)
        {
            ShowUserControl(new ExpGrid { FormName = ExpGrid.TargetName.TaskWorker });
        }
        private void ShowUserControl(UserControl userControl)
        {
            clearPanel();
            userControl.Dock = DockStyle.Fill; // Fill the panel
            panelDisplayG.Controls.Add(userControl);
            userControl.BringToFront();
            // تأكد من أن UserControl يحتوي على الدالة LoadRequestedDataAsync
            if (userControl is ILoadable loadable)
            {
                loadable.LoadRequestedDataAsync(); // Load data if applicable
            }
        }
        public void clearPanel()
        {
            panelDisplayG.Controls.Clear(); // Clear all controls in the panel
        }
        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
