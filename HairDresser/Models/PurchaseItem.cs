using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HairDresser.Models
{
    public class PurchaseItem
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; }
        public string Description { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public int TypeId { get; set; }
        public string TypeName { get; set; }
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }
        public decimal Total => Math.Round(Price * Quantity, 3);
    }
}
