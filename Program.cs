namespace _20251106_InheritancePolymorphismDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Rect r1 = new Rect()
            //{
            //    X = 10,
            //    Y = 20,
            //    X2 = 30,
            //    Y2 = 40
            //};

            Rect r1 = new Rect(10, 20, 30, 40);

            Show(r1);

            r1.Move(2, -10);

            Show(r1);

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Green;

            Circle c1 = new Circle(15, 25, 5);

            Show(c1);

            c1.Move(2, -10);

            Show(c1);

            #region Polymorphism 

            Console.WriteLine();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;

            // upcasting
            Figure2D r2 = new Rect(3, 5, 10, 7);

            Figure2D c2 = new Circle(12, 5, 3);

            Show(r2);
            Show(c2);

            r2.Move(2, 10);
            c2.Move(-2, 12);

            Show(r2);
            Show(c2);

            #endregion

            List<Figure2D> figures = new List<Figure2D>()
            {
                new Rect(1,2,3,4),
                new Circle(5,6,7),
                new Rect(8,9,10,11),
                new Circle(12,13,14)
            };

            for (int i = 0; i < figures.Count; i++)
            {
                figures[i].Move(3, 2);
                //Show(figures[i]);
            }

            for (int i = 0; i < figures.Count; i++)
            {
                figures[i].Scale(3.0);
                //Show(figures[i]);
            }


            Console.ReadKey();
        }

        public static void Show(Figure2D f)
        {
            if (f is Rect)    // downcasting
            {
                Console.WriteLine($"Rect: ({f.X}, {f.Y}) - ({((Rect)f).X2}, {((Rect)f).Y2})");
                return;
            }

            Circle c = f as Circle;    // downcasting
            if (c != null)
            {
                Console.WriteLine($"Circle: ({f.X}, {f.Y}), r = {c.R}");
                return;
            }
        }

        //public static void Show(Rect r)
        //{
        //    Console.WriteLine($"Rect: ({r.X}, {r.Y}) - ({r.X2}, {r.Y2})");
        //}

        //public static void Show(Circle c)
        //{
        //    Console.WriteLine($"Circle: ({c.X}, {c.Y}), r = {c.R}");
        //}
    }
}
