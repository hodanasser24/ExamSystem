using System;
using System.Collections.Generic;
using ExamSystem.Questions;

namespace ExamSystem.Exams
{
    public class PracticeExam : Exam
    {
        public PracticeExam() : this(0, 0, new Subject("General"))
        {
        }

        public PracticeExam(int time, int numberOfQuestions, Subject subject)
            : base(time, numberOfQuestions, subject)
        {
        }

        public override void ShowExam()
        {
            StartExam();

            foreach (Question q in Questions)
            {
                List<int> userAnswers = q.TakeAnswer();
                bool isCorrect = IsCorrectAnswer(userAnswers, QuestionAnswerDictionary[q]);

                if (isCorrect)
                    Console.WriteLine("Correct");
                else
                    Console.WriteLine("Wrong");

                Console.Write("Right Answer(s): ");
                foreach (int ans in QuestionAnswerDictionary[q])
                {
                    Console.Write(ans + " ");
                }
                Console.WriteLine();
                Console.WriteLine();
            }

            Mode = Enums.ExamMode.Finished;
        }
    }
}