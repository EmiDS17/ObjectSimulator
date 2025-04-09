using System.ComponentModel.DataAnnotations.Schema;

namespace ObjectSimulator.Domain.Entities;

public class Attribute(string name, Type type, Access accessType)
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }
    
    public string Name { get; set; } = name;
    
    public  Type Type { get; set; } = type;

    public Access AccessType { get; set; } = accessType;
}
        
