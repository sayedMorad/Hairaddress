using HairDresser.UC;
using System;

using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HairDresser.FRMs
{
    public partial class FrmPurachersAllTask : Form
    {

        private static FrmPurachersAllTask _instance;

        public static FrmPurachersAllTask Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new FrmPurachersAllTask();
                    _instance.FormClosed += FrmPurchasersAllTask_FormClosed;
                }
                return _instance;
            }
        }

        private static void FrmPurchasersAllTask_FormClosed(object sender, FormClosedEventArgs e)
        {
            _instance = null;
        }

        



        public FrmPurachersAllTask()
        {
            InitializeComponent();
            if (_instance == null)
                _instance = this;           
        }

        private void ButtonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private  void ButtonShowLibrary_Click(object sender, EventArgs e)
        {
            //FrmPrucherAppLibary frmPur = new FrmPrucherAppLibary();
            //frmPur.ShowDialog();
            //GridAllPurcheres();
            using (var frmLibrary = new FrmPrucherAppLibary())
            {
                frmLibrary.ShowDialog();
            }
             LoadAllPurchasesAsync();

        }
        private void LoadAllPurchasesAsync()
        {
            var ucAll = CreateExpGrid(ExpGrid.TargetName.Purchases);
            ucAll.LoadRequestedDataAsync();
        }
        private  void FrmPurachersAllTask_Load(object sender, EventArgs e)
        {
            //GridAllPurcheres();

             LoadAllPurchasesAsync(); 
        }
        private ExpGrid CreateExpGrid(ExpGrid.TargetName targetName)
        {
            var ucAll = new ExpGrid
            {
                FormName = targetName,
                Dock = DockStyle.Fill,
                Visible = true
            };
            pnlMain.Controls.Add(ucAll);
            ucAll.BringToFront();
            return ucAll;
        }

        
        private async void ButtonAddSupplier_Click(object sender, EventArgs e)
        {
            //// GridAddSuppliers();
            await LoadAddSuppliersAsync();
        }
        private async Task LoadAddSuppliersAsync()
        {
            var ucAll = new AddSuppliers
            {
                Dock = DockStyle.Fill,
                Visible = true
            };
            pnlMain.Controls.Add(ucAll);
            ucAll.BringToFront();
        }

        private  void ButtonOperatingMaterial_Click(object sender, EventArgs e)
        {
            ////GridOperatingMaterial();
             LoadOperatingMaterialAsync();
        }
        private  void LoadOperatingMaterialAsync()
        {
            var ucAll = CreateExpGrid(ExpGrid.TargetName.OperatingMaterial);
             ucAll.LoadRequestedDataAsync();
        }

            private void btnAddPurchers_Click(object sender, EventArgs e)
        {
            FRMs.FrmPrucherAppLibary frmpur = new FrmPrucherAppLibary();
            frmpur.ShowDialog();
            //GridAllPurcheres();
        }

        private async void ButtonWithdrawOM_Click(object sender, EventArgs e)
        {
            ////WithDrawOM();
            await LoadWithdrawOMAsync();
        }
        private async Task LoadWithdrawOMAsync()
        {
            var ucAll = new AddWithDrawOM
            {
                Dock = DockStyle.Fill,
                Visible = true
            };
            pnlMain.Controls.Add(ucAll);
            ucAll.BringToFront();
        }

       
        void DisplayWithDrawOM()
        {
            UserControls.QueryOperationMaterialWithDraw ucAll = new UserControls.QueryOperationMaterialWithDraw();
            //ucAll.FormName = ExpGrid.TargetName.OperatingMaterial;
            pnlMain.Controls.Add(ucAll);
            ucAll.Dock = DockStyle.Fill;
            ucAll.BringToFront();
            ucAll.Visible = true;
        }

        private void ButtonTransferMaterial_Click(object sender, EventArgs e)
        {
           //// FRMs.TransfarMaterial frmTrans = new TransfarMaterial();
            ////frmTrans.ShowDialog();
            using (var frmTransfer = new TransfarMaterial())
            {
                frmTransfer.ShowDialog();
            }
        }



        /*  void GridAllPurcheres()
        {
            ExpGrid ucAll = new ExpGrid();
        ucAll.FormName = ExpGrid.TargetName.Purchases;
            pnlMain.Controls.Add(ucAll);
            ucAll.Dock = DockStyle.Fill;
            ucAll.BringToFront();
            ucAll.Visible = true;
            Thread th = new Thread(ucAll.LoadRequestedData);
        th.Start(this);

        }
        void GridOperatingMaterial()
        {
            ExpGrid ucAll = new ExpGrid();
            ucAll.FormName = ExpGrid.TargetName.OperatingMaterial;
            pnlMain.Controls.Add(ucAll);
            ucAll.Dock = DockStyle.Fill;
            ucAll.BringToFront();
            ucAll.Visible = true;
            Thread th = new Thread(ucAll.LoadRequestedData);
            th.Start(this);

        }
        void GridAddSuppliers()
        {
            AddSuppliers ucAll = new AddSuppliers();
            //ucAll.FormName = ExpGrid.TargetName.OperatingMaterial;
            pnlMain.Controls.Add(ucAll);
            ucAll.Dock = DockStyle.Fill;
            ucAll.BringToFront();
              //Thread th = new Thread(ucAll.LoadRequestedData);
            //th.Start(this);

        }

         void WithDrawOM()
        {
            AddWithDrawOM ucAll = new AddWithDrawOM();
            //ucAll.FormName = ExpGrid.TargetName.OperatingMaterial;
            pnlMain.Controls.Add(ucAll);
            ucAll.Dock = DockStyle.Fill;
            ucAll.BringToFront();
            ucAll.Visible = true;
        }
 */
    }
}
