namespace TicketSalesTracking;

public class Event
{
    public int EventId { get; set; }
    public string Title { get; set; } = "";
    public DateTime Date { get; set; }
    public int Capacity { get; set; }
    public decimal TicketPrice { get; set; }
}