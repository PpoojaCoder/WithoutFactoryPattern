using System;
using WithoutFactoryPattern;

class Program
{
    static void Main(string[] args)
    {
        PaymentService paymentService = new PaymentService();

        Console.WriteLine("Sending Email Notification:");
        paymentService.Notify("Email");

        Console.WriteLine();

        Console.WriteLine("Sending SMS Notification:");
        paymentService.Notify("SMS");

        Console.ReadLine(); // Keeps console open
    }
}
