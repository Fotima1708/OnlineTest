using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineTest.Models
{
    public class Question
    {
        public int Id { get; set; }
        public int TestId { get; set; }

        [ForeignKey("TestId")]
        public Test Test { get; set; }  // Add this navigation property

        public string QuestionText { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectAnswer { get; set; }
        public int Points { get; set; } = 1;
    }
}