namespace ObjectSimulator.Domain.Entities;

public class ApiKey
{
    public int Id { get; set; }

    public Guid Key { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public ApiKey()
    {
        Key = Guid.NewGuid();
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }
}
