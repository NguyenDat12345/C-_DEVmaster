using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Namespace kho hàng
namespace Store
{
    public class StoreItem
    {
        public int itemNo { get; set; }
        public string itemName { get; set; }
        public decimal itemPrice { get; set; }
    }
}

//Namespace nhà cung cấp
namespace Supply
{
    public class Manufacturer
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
