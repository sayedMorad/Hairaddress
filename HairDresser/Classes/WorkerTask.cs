using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HairDresser.Classes
{
    public class WorkerTask
    {
        public int WorkerId { get; set; }
        public int OrderDetailsId { get; set; }
        public int Quantity { get; set; }
        public bool IsTransferred { get; set; }
        public int ProductId { get; set; }
        public string Remarks { get; set; }
        public decimal AmountTask { get; set; }
        public string ExecutionDate { get; set; }
        public string DateCreate { get; set; }
        public int CreateBy { get; set; }

        // The WorkerID, OrderDEtailsId Old for Update
        public int IdWorkerOld_update { get; set; }
        public int IdOrderDetailsOld_update { get; set; }
    }
}
