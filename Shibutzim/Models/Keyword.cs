using System.ComponentModel.DataAnnotations;

public class Keyword
{
    public int Id { get; set; }

    [Display(Name = "מילת מפתח")]
    public string Word { get; set; } = string.Empty;

    [Display(Name = "תפקידים")]
    public List<MilitaryRole> Roles { get; set; } = new();
}