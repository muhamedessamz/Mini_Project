using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Project
{
    public class Student
    {
        public string Name { get; set; }

        public Student(string name)
        {
            Name = name;
        }

        public void OnExamStarted(string message)
        {
            Console.WriteLine($"{Name} got notification: {message}");
        }
    }
}

