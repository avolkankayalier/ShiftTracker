namespace ShiftTracker.Domain.Entities;

public class Shift
{
    public int ID { get; set; }
    public DateTime Date { get; set; }

    public decimal Cash { get; set; }
    public decimal CreditCardYapiKredi { get; set; }
    public decimal CreditCardAkBank { get; set; }
    public decimal SystemSales { get; set; }

    public List<Credit> Credits { get; set; } = new();
    public List<Payment> Payments { get; set; } = new();

    public decimal TotalCreditCard => CreditCardYapiKredi + CreditCardAkBank;
    public decimal TotalCredit => Credits.Sum(c => c.Amount);
    public decimal TotalPayment => Payments.Sum(p => p.Amount);

    public decimal TotalAmount => Cash + TotalCreditCard + TotalPayment + TotalCredit;
    public decimal Difference => TotalAmount - SystemSales;
}