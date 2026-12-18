namespace MonoToMicro.Ordering.Domain.Exceptions;

public class EmptyCartException : Exception
{
    public EmptyCartException(string cartId) 
        : base($"Shopping cart '{cartId}' is empty.")
    {
    }
}
