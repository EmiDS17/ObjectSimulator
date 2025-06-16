namespace ObjectSimulator.Domain.Entities;

public class ApiKey
{

    public Guid Key { get; set; }

    public bool IsActive { get; set; }

    public ApiKey()
    {

    }
}
