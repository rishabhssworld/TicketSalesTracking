namespace TicketSalesTracking;

public class TicketService
{
    public List<Event> Events { get; } = new();
    public List<Sale> Sales { get; } = new();

    public TicketService()
    {
        Events.Add(new Event
        {
            EventId = 101,
            Title = "Sudbury Music Night",
            Date = new DateTime(2026, 12, 20, 18, 0, 0),
            Capacity = 100,
            TicketPrice = 25.00m
        });

        Events.Add(new Event
        {
            EventId = 102,
            Title = "Comedy Evening",
            Date = new DateTime(2026, 12, 22, 19, 0, 0),
            Capacity = 60,
            TicketPrice = 15.00m
        });

        Events.Add(new Event
        {
            EventId = 103,
            Title = "Community Talent Show",
            Date = new DateTime(2026, 12, 28, 17, 0, 0),
            Capacity = 80,
            TicketPrice = 10.00m
        });
    }
    // Event management — Bhavesh

    public void AddEvent(Event newEvent)
    {
        // TODO: Bhavesh — validate event details and reject duplicate IDs.
        throw new NotImplementedException();
    }

    public List<Event> SearchEvents(string searchTerm)
    {
        // TODO: Bhavesh — search by event ID or title.
        throw new NotImplementedException();
    }

    public void UpdateEvent(Event updatedEvent)
    {
        // TODO: Bhavesh — validate and update an existing event.
        // Capacity must not fall below the number of active tickets sold.
        throw new NotImplementedException();
    }

    // Sales management — Ifesi

    public void RecordSale(Sale newSale)
    {
        // TODO: Ifesi — validate the event, sale ID, quantity and buyer alias.
        // Reject sales exceeding remaining capacity.
        throw new NotImplementedException();
    }

    public void CancelSale(int saleId)
    {
        // TODO: Ifesi — cancel an active sale before the event starts.
        // Reject unknown sales and repeated cancellations.
        throw new NotImplementedException();
    }

    public Sale? FindSale(int saleId)
    {
        // TODO: Ifesi — return the matching sale, or null if not found.
        throw new NotImplementedException();
    }
}