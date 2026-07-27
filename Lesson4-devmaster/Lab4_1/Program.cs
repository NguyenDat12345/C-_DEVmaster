using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_1
{
    public class Program
    {
        static void Main(string[] args)
        {
            //khởi tạo lớp Window
            Window win = new Window(1, 2);
            //khởi tạo lớp listbox
            ListBox lb = new ListBox(3, 4, "Stand alone list box");
            //tạo lớp button
            Button btn = new Button(10, 20);
            win.DrawWindow();
            lb.DrawWindow();
            btn.DrawWindow();
            //khởi tạo mảng cửa sổ
            Window[] winArray = new Window[3];
            winArray[0] = new Window(1, 2);
            winArray[1] = new ListBox(3, 4, "List box in array");
            winArray[2] = new Button(10, 20);
            for (int i=0; i < 3; i++)
            {
                winArray[i].DrawWindow();
            }
            Console.ReadKey();
        }
    }
}
