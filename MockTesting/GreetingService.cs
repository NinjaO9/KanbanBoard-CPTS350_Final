namespace MockTesting;

public interface IPaymentGateway
{
    public bool Charge(decimal total);
}