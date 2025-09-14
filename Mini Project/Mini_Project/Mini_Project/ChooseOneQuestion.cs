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
        public class ChooseOneQuestion : Question
        {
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
