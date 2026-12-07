using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task1
{
    public class Circle
    {
        public double radius ;
        public string color;
        public Circle()
        {
        }
        public Circle(double radius, string color)
        {
            this.radius = radius;
            this.color = color;
        }
        public Circle(double radius)
        {
            this.radius = radius;
        }
        public double getradius()
        {
            return radius;
        }
        public void SetRadius(double radius)
        {
            this.radius = radius;
        }
        public string GetColor()
        {
            return color;
        }
        public void SetColor(string color)
        {
            this.color = color;
        }
        public double GetArea()
        {
            return Math.PI * radius * radius;
        }
        public override string ToString()
        {
            return $"Circle[radius={radius},color={color}]";
        }
    }
    public class Cylinder : Circle
    {
        public double height;
        public Cylinder()
        {

        }
        public Cylinder(double radius) : base(radius)
        {

        }
        public Cylinder(double radius, double height) : base(radius)
        {
            this.height = height;
        }
        public Cylinder(double radius, double height, string color) : base(radius, color)
        {
            this.height = height;
        }
        public double GetHeight()
        {
            return height;
        }
        public void SetHeight(double height)
        {
            this.height = height;
        }
        public new double GetArea()
        {
            return base.GetArea() * height;
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            Circle c1 = new Circle(3.3,"Red");
            Console.WriteLine(c1);
            Circle c2 = new Circle(4.2);
            Console.WriteLine(c2);
            Console.WriteLine("Area: " + c1.GetArea());
            Cylinder cy1 = new Cylinder(2.0, 5.0, "blue");
            Console.WriteLine(cy1);
            Console.WriteLine("Volume: " + cy1.GetArea());
        }
    }
}
