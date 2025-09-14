using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Project
{
    public class FinalExam : Exam
    {
        public FinalExam(string title) : base(title) { }

        public override void ShowResult(int score)
        {
            Console.WriteLine(score >= (TotalMarks / 2) ? "You Passed!" : "You Failed!");
        }
    }
}
