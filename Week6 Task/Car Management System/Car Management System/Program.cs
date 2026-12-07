using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Management_System
{
    public class CAR
    {
        protected string model;
        protected string color;
        protected double price;
        protected double fuelCapacity;
        public CAR(string model, string color, double price, double fuelCapacity)
        {
            this.model = model;
            this.color = color;
            this.price = price;
            this.fuelCapacity = fuelCapacity;
        }
        public double CalculateFuel(double distance)
        {
            return distance / fuelCapacity;
        }
        public string Cardisplay()
        {
            return $"Model: {model},Color: {color},Price: {price},Fuel Tank: {fuelCapacity}";
        }
        public string getmodel()
        {
            return model ;
        }
        public double GetPrice()
        {
            return price ;
        }
    }
    public class BMW : CAR
    {
        private bool turbo;
        private bool sportmode;
        public BMW(string model,string color, double price,double fuelCapacity,bool turbo,bool sportmode): base(model,color,price,fuelCapacity)
        {
            this.turbo = turbo;
            this.sportmode = sportmode;
        }
        public void enablesportmode(bool sportmode)
        {
            sportmode = true;
            Console.WriteLine("Sport mode enable");
        }
        public new double CalculateFuel(double distance)
        {
            double fuelConsume=base.CalculateFuel(distance);
            if(sportmode)
            {
                fuelConsume = fuelConsume * 1.3;
            }
            return fuelConsume;
        }
        public string display()
        {
            return base.Cardisplay() + $",Turbo: {turbo},Sport mode: {sportmode}";
        }
    }
    public class Audi : CAR
    {
        private bool FourWheel;
        public Audi(string model, string color, double price, double fuelCapacity, bool FourWheel) : base(model, color, price, fuelCapacity)
        {
            FourWheel = FourWheel;
        }
        public void enableFourWheel(bool FourWheel)
        {
            FourWheel = true;
            Console.WriteLine("Four Wheel is enable");
        }
        public double calculateFuel(double distance)
        {
            double fuelconsume=base.CalculateFuel(distance);
            if(FourWheel)
            {
                fuelconsume = fuelconsume * 1.5;
            }
            return fuelconsume;
        }
        public string display()
        {
            return base.Cardisplay() + $",Four Wheel: {FourWheel}";
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            BMW b1 = new BMW("BMW", "Black", 10000, 50,true,false);
            Console.WriteLine(b1.display());
            BMW b2 =new BMW("BMW 2006","White",70000,20,true,true);
            Console.WriteLine(b2.display());
            Audi A1 = new Audi("Audi", "Red", 50000, 40, false);
            Console.WriteLine(A1.display());
        }
    }
}
