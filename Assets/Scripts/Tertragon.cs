using System;

namespace Task1
{
    public class Tetragon
    {
        protected float a, b, angle; // угол в радианах

        public Tetragon(float a, float b, float angle)
        {
            this.a = a;
            this.b = b;
            this.angle = angle;
        }

        public virtual float CountPerimeter()
        {
            return 0; // базовый класс не знает формулы, переопределить обязательно
        }

        public virtual float CountArea()
        {
            return 0;
        }
    }

    public class Parallelogram : Tetragon
    {
        public Parallelogram(float a, float b, float angle) : base(a, b, angle) { }

        public override float CountPerimeter()
        {
            return 2 * (a + b);
        }

        public override float CountArea()
        {
            return a * b * (float)Math.Sin(angle);
        }
    }

    public class Rectangle : Parallelogram
    {
        public Rectangle(float a, float b) : base(a, b, (float)(Math.PI / 2)) { }

        public override float CountArea()
        {
            return a * b; // sin(90°)=1
        }
    }

    public class Square : Rectangle
    {
        public Square(float side) : base(side, side) { }

        public override float CountPerimeter()
        {
            return 4 * a;
        }

        public override float CountArea()
        {
            return a * a;
        }
    }

    public class Rhombus : Parallelogram
    {
        public Rhombus(float side, float angle) : base(side, side, angle) { }

        public override float CountPerimeter()
        {
            return 4 * a;
        }

        public override float CountArea()
        {
            return a * a * (float)Math.Sin(angle);
        }
    }

    // Проверка
    class Program
    {
        static void Main()
        {
            Parallelogram p = new Parallelogram(5, 7, (float)(Math.PI / 3));
            Console.WriteLine($"Параллелограмм: P={p.CountPerimeter()}, S={p.CountArea()}");

            Rectangle r = new Rectangle(4, 6);
            Console.WriteLine($"Прямоугольник: P={r.CountPerimeter()}, S={r.CountArea()}");

            Square s = new Square(5);
            Console.WriteLine($"Квадрат: P={s.CountPerimeter()}, S={s.CountArea()}");

            Rhombus rh = new Rhombus(6, (float)(Math.PI / 4));
            Console.WriteLine($"Ромб: P={rh.CountPerimeter()}, S={rh.CountArea()}");
        }
    }
}