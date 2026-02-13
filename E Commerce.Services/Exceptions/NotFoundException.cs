namespace E_Commerce.Services.Exceptions;

public abstract class NotFoundException(string Message) : Exception(Message)
{
}

public sealed class ProductNotFoundException(int id): NotFoundException($"Product With id = {id} Not Found")
{
}

public sealed class BasketNotFoundException(string id): NotFoundException($"Brand With id = {id} Not Found")
{
}