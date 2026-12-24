namespace MonoToMicro.Ordering.Domain.Exceptions;

public class CartConcurrencyException : Exception
{
    public CartConcurrencyException(string cartId)
        : base($"Cart '{cartId}' was modified by another request. Reload the cart and try again.")
    {
    }
}
