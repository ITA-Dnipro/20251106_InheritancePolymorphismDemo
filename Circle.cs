using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20251106_InheritancePolymorphismDemo
{
    public class Circle : Figure2D
    {
        private int _r;

        public Circle(int x, int y, int r)
            : base(x, y)
        {
            _r = r;
        }

        public int R
        {
            get
            {
                return _r;
            }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("R must be >= 0");
                    return;
                }

                _r = value;
            }
        }

        public override void Scale(double factor)
        {
            //throw new NotImplementedException();
        }
    }
}