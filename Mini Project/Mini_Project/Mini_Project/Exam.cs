using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Project
{
    public abstract class Exam
    {
        public string Title { get; set; }
        public QuestionList Questions { get; set; } = new QuestionList();
        public int TotalMarks { get; set; }

        public event Action<string> ExamStarted;

        public Exam(string title)
        {
            Title = title;
        }

        public void StartExam(Student student)
        {
            ExamStarted?.Invoke($"Exam for {Title} has started!");
            int score = 0;

            foreach (var q in Questions)
            {
                score += q.DisplayAndGetMark();
                Console.WriteLine();
            }

            Console.WriteLine($"{student.Name}, you scored {score}/{TotalMarks}");
            ShowResult(score);
        }

        public abstract void ShowResult(int score);
    }
}
