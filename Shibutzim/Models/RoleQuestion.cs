namespace Shibutzim.Data
{
    public class RoleQuestion
    {
        public int Id { get; set; }
        public int MilitaryRoleId { get; set; }
        public MilitaryRole? MilitaryRole { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string? AskerName { get; set; }
        public bool IsAnonymous { get; set; }
        public string? AnswerText { get; set; }
        public bool IsAnswered => !string.IsNullOrWhiteSpace(AnswerText);
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}