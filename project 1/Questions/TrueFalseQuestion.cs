using System;
using System.Collections.Generic;
using ExamSystem.Answers;

namespace ExamSystem.Questions
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion() : this("Q", "True / False Question", 1, new List<int> { 1 })
        {
        }

        public TrueFalseQuestion(string header, string body, int marks, List<int> rightAnswers)
            : base(header, body, marks, rightAnswers)
        {
            Answers.Add(new Answer(1, "True"));
            Answers.Add(new Answer(2, "False"));
        }

        public override List<int> TakeAnswer()
        {
            Console.WriteLine(Header);
            Console.WriteLine(Body);

            foreach (Answer a in Answers)
            {
                Console.WriteLine(a);
            }

            Console.Write("Enter your answer: ");
            int userAnswer = int.Parse(Console.ReadLine());

            return new List<int> { userAnswer };
        }
    }
}