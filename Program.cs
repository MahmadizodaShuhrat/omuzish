CardPayment card1 = new CardPayment();

card1.Pay(500);
card1.Refund(200);
 

interface Ipayment
{
    public void Pay(decimal amount);
    public void Refund(decimal amount);
}

class CardPayment : Ipayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount}");
    }
    public void Refund(decimal amount)
    {
        Console.WriteLine($"Refunded {amount}");
    }
}