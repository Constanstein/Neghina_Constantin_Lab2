using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Neghina_Constantin_Lab2.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public DateTime BirthDate { get; set; }

        public ICollection<Order>? Orders { get; set; }
    }
}
