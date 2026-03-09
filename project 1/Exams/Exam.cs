using System;
using System.Collections.Generic;
using System.Linq;
using ExamSystem.Enums;
using ExamSystem.Lists;
using ExamSystem.Questions;

namespace ExamSystem.Exams
{
    public delegate void ExamStartedHandler(string message);

    public abstract class Exam : ICloneable, IComparable
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public QuestionList Questions { get; set; }
        public Dictionary<Question, List<int>> QuestionAnswerDictionary { get; set; }
        public Subject Subject { get; set; }
        public ExamMode Mode { get; set; }

        public event ExamStartedHandler ExamStarted;

        public Exam() : this(0, 0, new Subject("General"))
        {
        }

        public Exam(int time, int numberOfQuestions, Subject subject)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Subject = subject;
            Questions = new QuestionList($"{subject.Name}_Questions.txt");
            QuestionAnswerDictionary = new Dictionary<Question, List<int>>();
            Mode = ExamMode.Queued;
        }

        public void StartExam()
        {
            Mode = ExamMode.Starting;
            OnExamStarted($"Exam for subject {Subject.Name} has started");

            foreach (Question q in Questions)
            {
                if (!QuestionAnswerDictionary.ContainsKey(q))
                {
                    QuestionAnswerDictionary.Add(q, q.RightAnswers);
                }
            }
        }

        protected void OnExamStarted(string message)
        {
            if (ExamStarted != null)
                ExamStarted(message);
        }

        protected bool IsCorrectAnswer(List<int> userAnswers, List<int> correctAnswers)
        {
            List<int> sortedUser = userAnswers.OrderBy(x => x).ToList();
            List<int> sortedCorrect = correctAnswers.OrderBy(x => x).ToList();

            return sortedUser.SequenceEqual(sortedCorrect);
        }

        public object Clone()
        {
            Exam clonedExam = (Exam)this.MemberwiseClone();
            clonedExam.Questions = new QuestionList(Questions.FileName);

            foreach (Question q in Questions)
            {
                clonedExam.Questions.Add(q);
            }

            clonedExam.QuestionAnswerDictionary = new Dictionary<Question, List<int>>();

            foreach (var item in QuestionAnswerDictionary)
            {
                clonedExam.QuestionAnswerDictionary.Add(item.Key, new List<int>(item.Value));
            }

            return clonedExam;
        }

        public int CompareTo(object obj)
        {
            Exam other = obj as Exam;
            if (other == null)
                return 1;

            return Time.CompareTo(other.Time);
        }

        public override string ToString()
        {
            return $"{Subject.Name} Exam - Time: {Time} - Questions: {NumberOfQuestions}";
        }

        public override bool Equals(object obj)
        {
            Exam other = obj as Exam;
            if (other == null)
                return false;

            return Time == other.Time &&
                   NumberOfQuestions == other.NumberOfQuestions &&
                   Subject.Name == other.Subject.Name;
        }

        public override int GetHashCode()
        {
            return (Time + NumberOfQuestions + Subject.Name).GetHashCode();
        }

        public abstract void ShowExam();
    }
}