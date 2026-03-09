using System.Collections.Generic;

namespace ExamSystem
{
    public class Subject
    {
        public string Name { get; set; }
        public List<Student> Students { get; set; }

        public Subject() : this("General Subject")
        {
        }

        public Subject(string name)
        {
            Name = name;
            Students = new List<Student>();
        }

        public override string ToString()
        {
            return Name;
        }
    }
}