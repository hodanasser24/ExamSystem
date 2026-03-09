using System.Collections.Generic;
using ExamSystem.Answers;

namespace ExamSystem.Questions
{
    public abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; }
        public AnswerList Answers { get; set; }
        public List<int> RightAnswers { get; set; }

        public Question() : this("Question", "No Body", 0, new List<int>())
        {
        }

        public Question(string header, string body, int marks, List<int> rightAnswers)
        {
            Header = header;
            Body = body;
            Marks = marks;
            Answers = new AnswerList();
            RightAnswers = rightAnswers;
        }

        public abstract List<int> TakeAnswer();

        public override string ToString()
        {
            return $"{Header} - {Body} ({Marks} Marks)";
        }

        public override bool Equals(object obj)
        {
            Question other = obj as Question;
            if (other == null)
                return false;

            return Header == other.Header && Body == other.Body && Marks == other.Marks;
        }

        public override int GetHashCode()
        {
            return (Header + Body + Marks).GetHashCode();
        }
    }
}