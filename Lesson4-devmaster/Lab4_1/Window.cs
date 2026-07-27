using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_1
{
    internal class Window
    {
        //khai báo các trường
        protected int top;
        protected int left;

        //phương thức khởi tạo
        public Window(int top, int left)
        {
            this.top = top;
            this.left = left;
        }

        //phương thức vitual vẽ cửa sổ
        public virtual void DrawWindow()
        {
            Console.WriteLine("Window: drawing window at {0}, {1}", top, left);
        }
    }
}
