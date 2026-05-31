namespace Shared.Exception;

public class EntityNotFoundException(string message) : System.Exception(message)
{
}
