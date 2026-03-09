using System;
using System.Collections.Generic;
using System.Linq;
using ExamSystem.Answers;

namespace ExamSystem.Questions
{
    public class ChooseAllQuestion : Question
    {
        public ChooseAllQuestion() : this("Q", "Choose All Question", 1, new List<int> { 1 })
        {
        }

        public ChooseAllQuestion(string header, string body, int marks, List<int> rightAnswers)
            : base(header, body, marks, rightAnswers)
        {
        }

        public override List<int> TakeAnswer()
        {
            Console.WriteLine(Header);
            Console.WriteLine(Body);

            foreach (Answer a in Answers)
            {
                Console.WriteLine(a);
            }

            Console.Write("Enter all correct answers separated by comma: ");
            string input = Console.ReadLine();

            List<int> userAnswers = input.Split(',')
                                         .Select(x => int.Parse(x.Trim()))
                                         .OrderBy(x => x)
                                         .ToList();

            return userAnswers;
        }
    }
}