using System;
using System.Collections.Generic;
using ExamSystem.Answers;
using ExamSystem.Exams;
using ExamSystem.Questions;

namespace ExamSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Subject oop = new Subject("OOP");

            Student s1 = new Student("Hoda");
            Student s2 = new Student("Mona");

            oop.Students.Add(s1);
            oop.Students.Add(s2);

            PracticeExam practiceExam = new PracticeExam(60, 3, oop);
            FinalExam finalExam = new FinalExam(60, 3, oop);

            practiceExam.ExamStarted += s1.ReceiveNotification;
            practiceExam.ExamStarted += s2.ReceiveNotification;

            finalExam.ExamStarted += s1.ReceiveNotification;
            finalExam.ExamStarted += s2.ReceiveNotification;

            TrueFalseQuestion q1 = new TrueFalseQuestion(
                "Q1",
                "C# is object oriented",
                5,
                new List<int> { 1 });

            ChooseOneQuestion q2 = new ChooseOneQuestion(
                "Q2",
                "Which language is used with .NET?",
                5,
                new List<int> { 2 });

            q2.Answers.Add(new Answer(1, "Java"));
            q2.Answers.Add(new Answer(2, "C#"));
            q2.Answers.Add(new Answer(3, "Python"));
            q2.Answers.Add(new Answer(4, "PHP"));

            ChooseAllQuestion q3 = new ChooseAllQuestion(
                "Q3",
                "Select all programming languages",
                10,
                new List<int> { 1, 2, 4 });

            q3.Answers.Add(new Answer(1, "C#"));
            q3.Answers.Add(new Answer(2, "Java"));
            q3.Answers.Add(new Answer(3, "HTML"));
            q3.Answers.Add(new Answer(4, "Python"));

            practiceExam.Questions.Add(q1);
            practiceExam.Questions.Add(q2);
            practiceExam.Questions.Add(q3);

            practiceExam.QuestionAnswerDictionary.Add(q1, q1.RightAnswers);
            practiceExam.QuestionAnswerDictionary.Add(q2, q2.RightAnswers);
            practiceExam.QuestionAnswerDictionary.Add(q3, q3.RightAnswers);

            finalExam.Questions.Add(q1);
            finalExam.Questions.Add(q2);
            finalExam.Questions.Add(q3);

            finalExam.QuestionAnswerDictionary.Add(q1, q1.RightAnswers);
            finalExam.QuestionAnswerDictionary.Add(q2, q2.RightAnswers);
            finalExam.QuestionAnswerDictionary.Add(q3, q3.RightAnswers);

            Console.WriteLine("Choose Exam Type:");
            Console.WriteLine("1 - Practice Exam");
            Console.WriteLine("2 - Final Exam");

            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
                practiceExam.ShowExam();
            else
                finalExam.ShowExam();

            Console.WriteLine();
            Console.WriteLine("Program finished.");
            Console.ReadLine();
        }
    }
}