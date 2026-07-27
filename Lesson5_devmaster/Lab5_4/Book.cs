using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5_4
{
    internal class Book
    {
        private string name;
        private Chapter[] chapters;

        public Book()
        {

        }

        public Book(string name, string[] chapters)
        {
            this.name = name;
            chapters = chapters;
        }

        public string Name
        {
            get { return name; }
            set {
                if (value == null)
                    throw new ArgumentNullException();
                name = value;
            }
        }

        //indexer for chapters
        public Chapter this[int index]
        {
            get
            {
                if (index < 0 || index >= chapters.Length)
                    throw new IndexOutOfRangeException();
                return chapters[index];
            }
            set
            {
                if (index < 0 || index >= chapters.Length)
                    throw new ArgumentOutOfRangeException();
                chapters[index] = value;
            }
        }

        //indexer for chapters with name
        public Chapter this[string name]
        {
            get
            {
                for (int i = 0; i < chapters.Length; i++)
                {
                    if (chapters[i].Name == name)
                        return chapters[i];
                }
                throw new ArgumentException("Chapter not found");
            }
            set
            {
                for (int i = 0; i < chapters.Length; i++)
                {
                    if (chapters[i].Name == name)
                    {
                        chapters[i] = value;
                        return;
                    }
                }
                throw new ArgumentException("Chapter not found");
            }
        }
    }
}
