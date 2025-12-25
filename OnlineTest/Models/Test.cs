namespace OnlineTest.Models
{
    public class Test
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Subject { get; set; }
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }
        public bool IsActive { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? PublishedAt { get; set; }

        // Navigation property to Questions
        public ICollection<Question> Questions { get; set; }
    }
}