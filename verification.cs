using System;
public partial class PaymentForm {
    partial void ValidatePayment(decimal amount, PaymentType type) {
        if (type == PaymentType.cash && amount < 50) 
            Console.WriteLine("amount: " + amount + "\nCash Payments below 50 are not accepted");
        else if (type == PaymentType.crypto && amount < 100) 
            Console.WriteLine("amount: "+ amount + "\nCrypto Payments below 100 are not accepted");
        else if (type == PaymentType.debitCard && amount < 150) 
            Console.WriteLine("amount: "+ amount + "\nDebit card payments below 150 are not accepted");
        else if (type == PaymentType.creditCard && amount < 150)
            Console.WriteLine("amount: "+ amount + "\nCredit card payments below 150 are not accepted");
        else 
            Console.WriteLine("All Good! Please proceed");
    }
}
