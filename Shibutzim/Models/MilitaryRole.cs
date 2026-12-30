using System.ComponentModel.DataAnnotations;

public class MilitaryRole
{
    public int Id { get; set; }

    [Display(Name = "שם התפקיד")]
    public string RoleName { get; set; } = string.Empty;

    [Display(Name = "תיאור התפקיד")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "דפ\"ר מינימלי")]
    public int MinDapar { get; set; }

    // דרישות סף מינימליות ל-11 תתי-הציונים (ברירת מחדל: 1)
    [Display(Name = "סביבת הדרכה (מינ')")]
    public int MinInstructionScore { get; set; } = 1;

    [Display(Name = "סביבת טיפול באדם (מינ')")]
    public int MinPeopleCareScore { get; set; } = 1;

    [Display(Name = "סביבת טכני-פעולה (מינ')")]
    public int MinTechnicalActionScore { get; set; } = 1;

    [Display(Name = "סביבת מנהל וארגון (מינ')")]
    public int MinManagementOrgScore { get; set; } = 1;

    [Display(Name = "סביבת עיבוד מידע (מינ')")]
    public int MinInfoProcessingScore { get; set; } = 1;

    [Display(Name = "מדד פיקוד (מינ')")]
    public int MinCommandScore { get; set; } = 1;

    [Display(Name = "מדד עבודת צוות (מינ')")]
    public int MinTeamworkScore { get; set; } = 1;

    [Display(Name = "השקעה והתמדה (מינ')")]
    public int MinPersistenceScore { get; set; } = 1;

    [Display(Name = "התנהגות מסגרתית (מינ')")]
    public int MinFrameworkBehaviorScore { get; set; } = 1;

    [Display(Name = "בגרות ובשלות (מינ')")]
    public int MinMaturityScore { get; set; } = 1;

    [Display(Name = "תפיסה מרחבית (מינ')")]
    public int MinSpatialPerceptionScore { get; set; } = 1;

    [Display(Name = "חיל")]
    public int CorpsId { get; set; }

    [Display(Name = "חיל")]
    public Corps? Corps { get; set; }

    [Display(Name = "מילות מפתח")]
    public List<Keyword> Keywords { get; set; } = new();

    public int MinProfile { get; set; } = 0; // פרופיל רפואי מינימלי נדרש לתפקיד
}