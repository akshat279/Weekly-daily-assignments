using System.ComponentModel.DataAnnotations;

public class Profile
{
    [Required]
    public string Name { get; set; }
    [Required]
    public string Gender { get; set; }
    public bool KnowsCSharp { get; set; }
    public bool KnowsSql { get; set; }
}