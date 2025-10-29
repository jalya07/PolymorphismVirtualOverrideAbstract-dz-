using System;
namespace PolymorphismVirtualOverrideAbstract1
{
	public abstract class Shape
	{
		public abstract double CalculateArea();
		
	}
	public class Circle : Shape
	{
        public Circle(double radius)
        {
            Radius = radius;
        }

        public double Radius { get; set; }
        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }
    }
    public class Rectangle : Shape
    {
        public Rectangle(double height, double width)
        {
            Height = height;
            Width = width;
        }

        public double Height { get; set; }
        public double Width { get; set; }
        public override double CalculateArea()
        {
            return Height * Width;
        }

    }
}

