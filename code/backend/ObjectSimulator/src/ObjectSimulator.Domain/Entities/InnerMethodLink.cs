using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Entities;

public class InnerMethodLink()
{
    [ExcludeFromCodeCoverage]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public string Source { get; set; } = null!;

    public int InnerMethodId { get; set; }
    public virtual Method InnerMethod { get; set; } = null!;

    public InnerMethodLink(string source, Method innerMethod) : this()
    {
        Source = source;
        InnerMethod = innerMethod;
        InnerMethodId = innerMethod.Id;
    }
}
