using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Challenge3
{
    public class Person
    {
        private string name;
        private string address;
        public Person(string name, string address)
        {
            this.name = name;
            this.address = address;
        }
        public string getName(string name)
        {
            return this.name;
        }
        public string getAddress(string address)
        {
            return this.address;
        }
        public void setAddress(string address)
        {
            this.address = address;
        }
        public override string ToString()
        {
            return "Person: Name = " + name + " \n Address = " + address + ",";
        }
    }
    public class Student : Person
    {
        public string program;
        public int year;
        public double fee;

        public Student(string name, string address, string program, int year, double fee) : base(name, address)
        {
            this.program = program;
            this.year = year;
            this.fee = fee;
        }
        public string getProgram(string program)
        {
            return this.program;
        }
        public void setProgram(string program)
        {
            this.program = program;
        }
        public int getYear(int year)
        {
            return this.year;
        }
        public void setYear(int year)
        {
            this.year = year;
        }
        public double getFee(double fee)
        {
            return this.fee;
        }
        public void setFee(double fee)
        {
            this.fee = fee;
        }
        public override string ToString()
        {
            return base.ToString()+$" \n Program = " + program + " \n Year = " + year + " \n Fee = " + fee;
        }
    }
    public class Staff : Person
    {
        public string school;
        public double pay;
        public Staff(string name, string address, string school, double pay) : base(name, address)
        {
            this.school = school;
            this.pay = pay;
        }
        public string getSchool(string school)
        {
            return this.school;
        }
        public void setSchool(string school)
        {
            this.school = school;
        }
        public double getPay(double pay)
        {
            return this.pay;
        }
        public void setPay(double pay)
        {
            this.pay = pay;

        }
        public override string ToString()
        {

            return base.ToString() + "School = " + school + ",Pay = " + pay;
        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("Ali","Lahore", "Computer Science", 2, 15000.00);
            Student s2 = new Student("Ahmad","Karachi", "Mathematics", 3, 12000.00);
            Staff st1 = new Staff("Hassan","Islamabad", "XYZ High School", 50000.00);
            Staff st2 = new Staff("Ali","Lahore", "ABC Elementary School", 40000.00);
            Console.WriteLine(st2.ToString());
            Console.WriteLine(s1.ToString());
            Console.WriteLine(st1.ToString());
            Console.WriteLine(s2.ToString());
        }
    }
}