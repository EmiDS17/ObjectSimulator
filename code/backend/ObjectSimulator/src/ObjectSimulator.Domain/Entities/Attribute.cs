using System.ComponentModel.DataAnnotations.Schema;

namespace ObjectSimulator.Domain.Entities;

public class Attribute(string name)
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }
    
    public string Name { get; set; } = name;
}
        
