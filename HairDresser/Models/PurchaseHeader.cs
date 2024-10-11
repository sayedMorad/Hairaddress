using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HairDresser.Models
{
    public class PurchaseHeader
    {
        public int Id { get; set; }
        public string InvoiceNo { get; set; }
        public int SupplierId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal Tax { get; set; }
        public decimal AmountTotal { get; set; }
        public int CreatedBy { get; set; }
    }
}
