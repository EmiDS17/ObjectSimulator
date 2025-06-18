using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.Domain.Entities;

[ExcludeFromCodeCoverage]
public class Access(string name) : IIdentifiable
{
    public static int PublicAccessId = 1;

    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = name;

    public static AccessDto ToDto(Access access)
    {
        ArgumentNullException.ThrowIfNull(access);

        if(string.IsNullOrWhiteSpace(access.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(access));
        }

        return (AccessDto)access.Id;
    }

    public static Access FromDto(AccessDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new Access(dto.ToString())
        {
            Id = (int)dto
        };
    }
}
