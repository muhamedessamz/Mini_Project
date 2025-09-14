using Mini_Project.Mini_Project;
using System;

namespace Mini_Project
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Select Exam Type: 1. Practice  2. Final");
            int choice = int.Parse(Console.ReadLine());

            Exam exam = (choice == 1) ? new PracticeExam("C# Programming") : new FinalExam("C# Programming");

            exam.TotalMarks = 15; 

            
            var student = new Student("Zakaria");
            exam.ExamStarted += student.OnExamStarted;

           
            var q1 = new TrueFalseQuestion
            {
                Id = 1,
                Body = "C# is Object Oriented?",
                Marks = 5
            };
            q1.CorrectAnswers.Add(1);

            
            var q2 = new ChooseOneQuestion
            {
                Id = 2,
                Body = "Which of these is a value type?",
                Marks = 5
            };
            q2.Answers.Add(new Answer(1, "Class"));
            q2.Answers.Add(new Answer(2, "Struct"));
            q2.Answers.Add(new Answer(3, "Interface"));
            q2.CorrectAnswers.Add(2);

            
            var q3 = new ChooseAllQuestion
            {
                Id = 3,
                Body = "Which of these are OOP concepts?",
                Marks = 5
            };
            q3.Answers.Add(new Answer(1, "Encapsulation"));
            q3.Answers.Add(new Answer(2, "Polymorphism"));
            q3.Answers.Add(new Answer(3, "Inheritance"));
            q3.Answers.Add(new Answer(4, "Compilation"));
           
            q3.CorrectAnswers.AddRange(new int[] { 1, 2, 3 });

            
            exam.Questions.Add(q1);
            exam.Questions.Add(q2);
            exam.Questions.Add(q3);

           
            exam.StartExam(student);
        }
    }
}
