using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Entities;

public class InnerMethodTuple()
{
    [ExcludeFromCodeCoverage]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public string Source { get; set; } = null!;

    public int ParentMethodId { get; set; }
    public Method ParentMethod { get; set; } = null!;

    public int InnerMethodId { get; set; }
    public Method InnerMethod { get; set; } = null!;

    public InnerMethodTuple(string source, Method parentMethod, Method innerMethod) : this()
    {
        Source = source;
        ParentMethod = parentMethod;
        ParentMethodId = parentMethod.Id;
        InnerMethod = innerMethod;
        InnerMethodId = innerMethod.Id;
    }
}
