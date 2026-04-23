using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;

namespace immutableID
{
    internal class Program
    {
        class Student
        {
            // auto-implemented properties
            public int Id { get; init; }
            public string FirstName { get; set; }
            public string LastName { get; set; }

            // default constructor
            public Student()
            {
                Id = 0;
                FirstName = "";
                LastName = "";
            }
            // parameterized constructor
            public Student(int i, string First, string Last)
            {
                Id = i;
                FirstName = First;
                LastName = Last;
            }

            // Id constructor only
            public Student(int i)
            {
                Id = i;
                FirstName = "";
                LastName = "";
            }
            public void displayInfo()
            {
                Console.WriteLine("Id: " + this.Id + "\nFirst name: " + this.FirstName + "\nLast name: " + this.LastName + "\n---------------------------");
            }
        }
        static void Main(string[] args)
        {
            Student student1 = new Student(7);
            student1.FirstName = "John";
            student1.LastName = "Doe";

            Student student2 = new Student(21, "Jane", "Doe");

            Console.WriteLine("---------------------------");
            student1.displayInfo();
            student2.displayInfo();
        }
    }
}
