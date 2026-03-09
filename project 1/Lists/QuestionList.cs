using System.Collections.Generic;
using System.IO;
using ExamSystem.Questions;

namespace ExamSystem.Lists
{
    public class QuestionList : List<Question>
    {
        public string FileName { get; set; }

        public QuestionList() : this("QuestionsLog.txt")
        {
        }

        public QuestionList(string fileName)
        {
            FileName = fileName;
        }

        public new void Add(Question question)
        {
            base.Add(question);

            using (StreamWriter writer = new StreamWriter(FileName, true))
            {
                writer.WriteLine(question.ToString());
            }
        }
    }
}