using System;

namespace ExamSystem
{
    public class Student
    {
        public string Name { get; set; }

        public Student() : this("Student")
        {
        }

        public Student(string name)
        {
            Name = name;
        }

        public void ReceiveNotification(string message)
        {
            Console.WriteLine($"{Name} received notification: {message}");
        }
    }
}