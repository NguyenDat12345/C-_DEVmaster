using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson5_devmaster
{
    internal class Indexer
    {
        string[] names;
        public Indexer(int n)
        {
            names = new string[n];
        }

        public string this[int i]
        {
            get { return names[i]; }
            set { names[i] = value; }
        }
    }
}
