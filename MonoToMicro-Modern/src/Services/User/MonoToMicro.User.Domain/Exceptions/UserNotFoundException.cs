namespace MonoToMicro.User.Domain.Exceptions;

public class UserNotFoundException : Exception
{
    public UserNotFoundException(int id) : base($"User with ID {id} was not found.") { }
    public UserNotFoundException(string username) : base($"User '{username}' was not found.") { }
}