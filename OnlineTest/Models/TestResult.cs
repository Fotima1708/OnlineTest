namespace OnlineTest.Models
{
    public class TestResult
    {
        public int Id { get; set; }
        public int TestId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.Now;
    }
}