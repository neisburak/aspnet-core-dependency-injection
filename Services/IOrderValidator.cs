namespace OrderApi.Services;

public interface IOrderValidator
{
    void Validate(string customerEmail, string productName, decimal amount);
}
