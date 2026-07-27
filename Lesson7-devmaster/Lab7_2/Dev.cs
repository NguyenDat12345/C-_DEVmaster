using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Namespace kinh doanh
namespace Business
{
    //Lớp nhà ở
    public class House
    {
        public string HouseNo { get; set; }
        public decimal Price { get; set; }
    }

    //tạo namespace con bên trong namespace kinh doanh
    namespace Dealership
    {
        //Lớp xe
        public class Car
        {
            public string CarNo { get; set; }
            public decimal Price { get; set; }
        }
    }
}
