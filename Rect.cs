using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20251106_InheritancePolymorphismDemo
{
    public class Rect : Figure2D
    {
        private int _x2;
        private int _y2;

        public Rect(int x, int y, int x2, int y2)
            : base(x, y)
        {
            _x2 = x2;
            _y2 = y2;
        }

        public int X2
        {
            get
            {
                return _x2;
            }
            set
            {
                _x2 = value;
            }
        }

        public int Y2
        {
            get
            {
                return _y2;
            }
            set
            {
                _y2 = value;
            }
        }

        public override void Move(int deltaX, int deltaY)
        {
            base.Move(deltaX, deltaY);
            //_x += deltaX;
            //_y += deltaY;
            _x2 += deltaX;
            _y2 += deltaY;
        }

        public override void Scale(double factor)
        {
            //throw new NotImplementedException();
        }
    }
}