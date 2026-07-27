using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_1
{
    internal class Button:Window
    {
        //phương thức khởi tạo
        public Button(int top, int left):base(top,left)
        {

        }

        //ghi đè phương thức vẽ cửa sổ
        public override void DrawWindow()
        {
            base.DrawWindow();
            Console.WriteLine("Button: drawing button at {0}, {1}\n", top, left);
        }

    }
}
