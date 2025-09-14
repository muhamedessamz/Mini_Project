using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Project
{
    public class PracticeExam : Exam
    {
        public PracticeExam(string title) : base(title) { }

        public override void ShowResult(int score)
        {
            Console.WriteLine("Practice Exam Finished! (No Pass/Fail)");
        }
    }
}
