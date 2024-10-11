using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HairDresser.Models
{
    public class CustomerModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ServiceCount { get; set; }
        public decimal AccountBalance { get; set; }
        public int FreeServiceCount { get; set; }

    }
}
