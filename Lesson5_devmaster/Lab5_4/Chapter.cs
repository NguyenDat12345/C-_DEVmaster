using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5_4
{
    internal class Chapter
    {
        public string Name { get; set; }
        public string Content { get; set; }

        public Chapter() { 
            Name = "";
            Content = "";
        }

        public Chapter(string name, string content)
        {
            Name = name;
            Content = content;
        }

        public override string ToString()
        {
            return $"Chapter Name: {Name}, Content: {Content}";
        }
    }
}
