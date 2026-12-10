using System;

interface IPayment
{
    void Pay(double amount);
}

interface IRefund
{
    void Refund(double amount);
}

interface IReceipt
{
    void PrintReceipt(string orderId);
}

class CardTerminal : IPayment, IRefund, IReceipt
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Card Terminal: Paid {amount} Tk by card.");
    }

    public void Refund(double amount)
    {
        Console.WriteLine($"Card Terminal: Refunded {amount} Tk to the card.");
    }

    public void PrintReceipt(string orderId)
    {
        Console.WriteLine($"Card Terminal: Receipt printed for order {orderId}.");
    }
}

class CashCounter : IPayment
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Cash Counter: Paid {amount} Tk in cash.");
    }
}

class Program
{
    public static void Main()
    {
        CardTerminal card = new CardTerminal();
        card.Pay(1500.00);
        card.Refund(300.00);
        card.PrintReceipt("ORD-7781");

        CashCounter cash = new CashCounter();
        cash.Pay(850.50);
    }
}
