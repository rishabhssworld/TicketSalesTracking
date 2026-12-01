namespace TicketSalesTracking;

public class Sale
{
    public int SaleId { get; set; }
    public int EventId { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public string BuyerAlias { get; set; } = "";
    public DateTime Timestamp { get; set; }
    public bool IsCancelled { get; set; } = false;
}