using System.ComponentModel.DataAnnotations;

public class Candidate
{
    public int Id { get; set; }

    [Required(ErrorMessage = "חובה להזין שם מלא")]
    [Display(Name = "שם מלא")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "דפ\"ר")]
    [Range(10, 90, ErrorMessage = "דפ\"ר חייב להיות בין 10 ל-90")]
    public int Dapar { get; set; }

    // 11 תתי-ציונים של יום המאה (1 עד 5)
    [Display(Name = "סביבת הדרכה")]
    [Range(1, 5)]
    public int InstructionScore { get; set; } = 3;

    [Display(Name = "סביבת טיפול באדם")]
    [Range(1, 5)]
    public int PeopleCareScore { get; set; } = 3;

    [Display(Name = "סביבת טכני-פעולה")]
    [Range(1, 5)]
    public int TechnicalActionScore { get; set; } = 3;

    [Display(Name = "סביבת מנהל וארגון")]
    [Range(1, 5)]
    public int ManagementOrgScore { get; set; } = 3;

    [Display(Name = "סביבת עיבוד מידע")]
    [Range(1, 5)]
    public int InfoProcessingScore { get; set; } = 3;

    [Display(Name = "מדד פיקוד")]
    [Range(1, 5)]
    public int CommandScore { get; set; } = 3;

    [Display(Name = "מדד עבודת צוות")]
    [Range(1, 5)]
    public int TeamworkScore { get; set; } = 3;

    [Display(Name = "השקעה והתמדה")]
    [Range(1, 5)]
    public int PersistenceScore { get; set; } = 3;

    [Display(Name = "התנהגות מסגרתית")]
    [Range(1, 5)]
    public int FrameworkBehaviorScore { get; set; } = 3;

    [Display(Name = "בגרות ובשלות")]
    [Range(1, 5)]
    public int MaturityScore { get; set; } = 3;

    [Display(Name = "תפיסה מרחבית")]
    [Range(1, 5)]
    public int SpatialPerceptionScore { get; set; } = 3;

    // מילות המפתח שהמשתמש בחר
    [Display(Name = "מילות מפתח נבחרות")]
    public List<Keyword> SelectedKeywords { get; set; } = new();

    public int Profile { get; set; } = 0; // פרופיל רפואי: 97, 82, 72, 64, 45, 25, 21 (0 = עדיין לא הוזן)

    public string? Email { get; set; }
    public string? PasswordHash { get; set; }
    public bool IsAuthorized { get; set; } = false;
    public string? PasswordResetTokenHash { get; set; }
    public DateTime? PasswordResetExpiry { get; set; }
    public int PasswordResetFailedAttempts { get; set; } = 0;
}