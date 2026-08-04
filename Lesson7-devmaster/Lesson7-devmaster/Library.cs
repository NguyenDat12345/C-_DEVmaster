using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//namespace lồng nhau
namespace Electronic
{

    /// <summary>
    /// namespace Sony
    /// </summary>
    namespace Sony
    {
        public class XperiaZ
        {
            public void Display()
            {
                Console.WriteLine("This is a Sony TV.");
            }
        }
    }

    /// <summary>
    /// namespace Samsung
    /// </summary>
    namespace Samsung
    {
        public class Galaxy5
        {
            public void Display()
            {
                Console.WriteLine("This is a Samsung TV.");
            }
        }
    }
    internal class TV
    {
        public void Display()
        {
            Console.WriteLine("This is a TV.");
        }
    }
}
