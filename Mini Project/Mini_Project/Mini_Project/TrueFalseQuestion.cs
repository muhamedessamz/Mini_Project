using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Project
{
    using System;

    namespace Mini_Project
    {
        public class TrueFalseQuestion : Question
        {
            public TrueFalseQuestion()
            {
                Answers.Add(new Answer(1, "True"));
                Answers.Add(new Answer(2, "False"));
            }

            public override int DisplayAndGetMark()
            {
                Console.WriteLine($"{Body} (Marks: {Marks})");
                foreach (var ans in Answers)
                    Console.WriteLine($"{ans.Id}. {ans.Text}");

                Console.Write("Your Answer: ");
                var input = Console.ReadLine();

                return (input == CorrectAnswers.First().ToString()) ? Marks : 0;
            }
        }
    }


}
