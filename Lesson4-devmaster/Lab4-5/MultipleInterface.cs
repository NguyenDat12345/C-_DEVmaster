using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_5
{
        //tạo IDrivable
        public interface IDrivable
        {
            void Start();
            void Stop();
            bool Started { get; }
        }

        //tạo ISteerable
        public interface ISteerable
        {
            void TurnLeft();
            void TurnRight();
        }

        //tạo IMovable 
        public interface IMovable : IDrivable, ISteerable
        {
            void Accelerate();
            void Brake();
        }
}
