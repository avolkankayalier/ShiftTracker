namespace ShiftTracker.Domain.Entities;

public class Payment
{
    public int ID { get; set; }

    public String Description { get; set; }
    
    public decimal Amount { get; set; }
}