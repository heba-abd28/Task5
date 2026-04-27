using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        // Base Class
        public abstract class Payment
        {
            // Method to be implemented by derived classes
            public abstract void ProcessPayment(decimal amount, string currency);

            // Overload 1
            public void Pay(decimal amount)
            {
                ProcessPayment(amount, "USD"); // default currency
            }

            // Overload 2
            public void Pay(decimal amount, string currency)
            {
                ProcessPayment(amount, currency);
            }
        }

        // Cash Class
        public class Cash : Payment
        {
            public override void ProcessPayment(decimal amount, string currency)
            {
                Console.WriteLine($"Processing CASH payment: {amount} {currency}");
            }
        }

        // Credit Card Class
        public class CreditCard : Payment
        {
            private string cardNumber;
            private string cvv; // 3-digit security code

            // Constructor
            public CreditCard(string cardNumber, string cvv)
            {
                this.cardNumber = cardNumber;
                this.cvv = cvv;
            }

            public override void ProcessPayment(decimal amount, string currency)
            {
                Console.WriteLine($"Processing CREDIT CARD payment:");
                Console.WriteLine($"Card: **** **** **** {cardNumber.Substring(cardNumber.Length - 4)}");
                Console.WriteLine($"Amount: {amount} {currency}");
            }
        }
        static void Main(string[] args)
        {

            Payment cashPayment = new Cash();
            cashPayment.Pay(100); // default USD
            cashPayment.Pay(200, "JOD");

            Payment cardPayment = new CreditCard("1234567812345678", "123");
            cardPayment.Pay(300);
            cardPayment.Pay(400, "EUR");


        }
    }
}
