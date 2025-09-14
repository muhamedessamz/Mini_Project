using Mini_Project.Mini_Project;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Project
{
    public class ChooseAllQuestion : Question
    {
        public override int DisplayAndGetMark()
        {
            Console.WriteLine($"{Body} (Marks: {Marks})");
            foreach (var ans in Answers)
                Console.WriteLine($"{ans.Id}. {ans.Text}");

            Console.Write("Your Answer(s) (separate by space): ");
            var input = Console.ReadLine();
            var selected = input.Split(' ').Select(int.Parse).ToList();

            return selected.OrderBy(x => x).SequenceEqual(CorrectAnswers.OrderBy(x => x)) ? Marks : 0;
        }
    }
}




