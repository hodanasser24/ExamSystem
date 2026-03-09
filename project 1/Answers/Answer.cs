namespace ExamSystem.Answers
{
    public class Answer
    {
        public int Id { get; set; }
        public string Text { get; set; }

        public Answer() : this(0, "No Answer")
        {
        }

        public Answer(int id, string text)
        {
            Id = id;
            Text = text;
        }

        public override string ToString()
        {
            return $"{Id}. {Text}";
        }

        public override bool Equals(object obj)
        {
            Answer other = obj as Answer;
            if (other == null)
                return false;

            return Id == other.Id && Text == other.Text;
        }

        public override int GetHashCode()
        {
            return (Id + Text).GetHashCode();
        }
    }
}