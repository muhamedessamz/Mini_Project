using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Project
{
    namespace Mini_Project
    {
        public abstract class Question
        {
            public int Id { get; set; }
            public string Body { get; set; }
            public int Marks { get; set; }
            public List<Answer> Answers { get; set; } = new List<Answer>();
            public List<int> CorrectAnswers { get; set; } = new List<int>();

            public abstract int DisplayAndGetMark();
        }
    }

}
