using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.Domain.Entities;

public class Access(string name)
{
    [ExcludeFromCodeCoverage]
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = name;

    public static AccessDto ToDto(Access access)
    {
        ArgumentNullException.ThrowIfNull(access);

        if (string.IsNullOrWhiteSpace(access.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(access.Name));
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
