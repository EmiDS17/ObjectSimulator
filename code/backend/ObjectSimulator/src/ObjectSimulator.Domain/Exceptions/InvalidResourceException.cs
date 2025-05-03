namespace ObjectSimulator.Domain.Exceptions;

public class InvalidResourceException(string message) : BusinessException(message)
{
}
