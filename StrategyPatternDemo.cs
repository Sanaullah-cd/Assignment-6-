using System;

// 1. Strategy Interface
public interface IPaymentStrategy
{
    void Pay(double amount);
}

// 2. Concrete Strategies
public class CreditCardPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paid {amount}$ using Credit Card.");
    }
}

public class PayPalPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paid {amount}$ using PayPal.");
    }
}

public class CryptoPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paid {amount}$ using Cryptocurrency.");
    }
}

// 3. Context
public class PaymentContext
{
    private IPaymentStrategy _paymentStrategy;

    public void SetPaymentStrategy(IPaymentStrategy paymentStrategy)
    {
        _paymentStrategy = paymentStrategy;
    }

    public void ExecutePayment(double amount)
    {
        if (_paymentStrategy == null)
        {
            Console.WriteLine("Payment strategy not selected!");
        }
        else
        {
            _paymentStrategy.Pay(amount);
        }
    }
}

// 4. Client Code
class Program
{
    static void Main()
    {
        PaymentContext paymentContext = new PaymentContext();

        Console.WriteLine("Choose payment method: 1 - Card, 2 - PayPal, 3 - Crypto");
        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                paymentContext.SetPaymentStrategy(new CreditCardPayment());
                break;
            case 2:
                paymentContext.SetPaymentStrategy(new PayPalPayment());
                break;
            case 3:
                paymentContext.SetPaymentStrategy(new CryptoPayment());
                break;
            default:
                Console.WriteLine("Invalid choice!");
                return;
        }

        Console.Write("Enter amount to pay: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        paymentContext.ExecutePayment(amount);
    }
}
