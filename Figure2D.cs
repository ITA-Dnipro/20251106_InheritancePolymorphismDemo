using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20251106_InheritancePolymorphismDemo
{
    public abstract class Figure2D
    {
        private int _x;
        private int _y;

        //protected int _x;
        //protected int _y;

        public Figure2D(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public int X 
        { 
            get
            {
                return _x;
            }
            set
            { 
                _x = value;
            }
        }

        public int Y 
        { 
            get
            {
                return _y;
            }
            set
            { 
                _y = value;
            }
        }

        public virtual void Move(int deltaX, int deltaY)
        {
            _x += deltaX;
            _y += deltaY;
        }

        //public virtual void Scale(double factor)
        //{
        //    // do nothing
        //}

        public abstract void Scale(double factor);
    }
}
