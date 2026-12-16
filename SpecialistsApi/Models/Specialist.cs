using System.ComponentModel.DataAnnotations;

namespace SpecialistsApi.Models;

public class Specialist
{
    public int Id { get; set; }

    [Required]
    //[MaxLength(100)]
    public string Name { get; set; } = "";
    public int Level { get; set; }
}
