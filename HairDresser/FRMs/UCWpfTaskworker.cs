using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HairDresser.FRMs
{
    /// <summary>
    /// Interaction logic for UCWpfTaskworker.xaml
    /// </summary>
    public partial class UCWpfTaskworker : UserControl, IComponentConnector
    {
        internal TextBox txtSearch;
        internal Button btnSearch;
        internal Button btnAddWorker;
        internal Button btnReport;
        internal DataGrid dgWorkers;
        internal DataGrid dgServices;
        private bool _contentLoaded;

        public UCWpfTaskworker()
        {
            InitializeComponent();
        }

        public void InitializeComponent()
        {
            if (_contentLoaded)
            {
                return;
            }
            _contentLoaded = true;
            // Implementation of InitializeComponent
        }

        void IComponentConnector.InitializeComponent()
        {
            InitializeComponent();
        }

        public void Connect(int connectionId, object target)
        {
            switch (connectionId)
            {
                case 1:
                    this.txtSearch = (TextBox)target;
                    break;
                case 2:
                    this.btnSearch = (Button)target;
                    break;
                case 3:
                    this.btnAddWorker = (Button)target;
                    break;
                case 4:
                    this.btnReport = (Button)target;
                    break;
                case 5:
                    this.dgWorkers = (DataGrid)target;
                    break;
                case 6:
                    this.dgServices = (DataGrid)target;
                    break;
                default:
                    this._contentLoaded = true;
                    break;
            }
        }
    }
}
