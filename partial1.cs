partial class PaymentForm    {  
    public PaymentForm (decimal amount, PaymentType type)
    {
        ValidatePayment (amount, type);
    }
    partial void ValidatePayment (decimal amount, PaymentType type);
}
public enum PaymentType {
    creditCard,
    debitCard,
    cash,
    crypto
}