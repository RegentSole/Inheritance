using System;

namespace Task2
{
    public interface ITetragon
    {
        float CountPerimeter();
        float CountArea();
    }

    public class Parallelogram : ITetragon
    {
        protected float a, b, angle;

        public Parallelogram(float a, float b, float angle)
        {
            this.a = a;
            this.b = b;
            this.angle = angle;
        }

        public virtual float CountPerimeter()
        {
            return 2 * (a + b);
        }

        public virtual float CountArea()
        {
            return a * b * (float)Math.Sin(angle);
        }
    }

    public class Rectangle : Parallelogram
    {
        public Rectangle(float a, float b) : base(a, b, (float)(Math.PI / 2)) { }

        public override float CountArea()
        {
            return a * b;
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
}