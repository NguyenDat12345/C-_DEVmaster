using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab8_3
{
    class Film
    {
        public string FilmID { get; set; }
        public string FilmName { get; set; }
        public int Price { get; set; }
        public override string ToString()
        {
            return FilmID + ":" + FilmName + ":" + Price;
        }
    }
}
