namespace ObjectSimulator.Domain.Exceptions;

public class ResourceNotFoundException(string message) : BusinessException(message)
{
}
