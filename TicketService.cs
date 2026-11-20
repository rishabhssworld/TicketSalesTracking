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
        ValidateEvent(newEvent);

        if (newEvent.EventId <= 0)
        {
            throw new ArgumentException("Event ID must be a positive number.");
        }

        if (Events.Any(e => e.EventId == newEvent.EventId))
        {
            throw new ArgumentException($"An event with ID {newEvent.EventId} already exists.");
        }

        newEvent.Title = newEvent.Title.Trim();
        Events.Add(newEvent);
    }

    public List<Event> SearchEvents(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return Events.ToList();
        }

        string term = searchTerm.Trim();
        bool isNumber = int.TryParse(term, out int id);

        return Events
            .Where(e => (isNumber && e.EventId == id)
                     || e.Title.Contains(term, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public void UpdateEvent(Event updatedEvent)
    {
        ValidateEvent(updatedEvent);

        Event? existing = FindEvent(updatedEvent.EventId);
        if (existing == null)
        {
            throw new KeyNotFoundException($"No event found with ID {updatedEvent.EventId}.");
        }

        int ticketsSold = GetTicketsSold(existing.EventId);
        if (updatedEvent.Capacity < ticketsSold)
        {
            throw new InvalidOperationException(
                $"Capacity cannot be lower than the {ticketsSold} tickets already sold.");
        }

        existing.Title = updatedEvent.Title.Trim();
        existing.Date = updatedEvent.Date;
        existing.Capacity = updatedEvent.Capacity;
        existing.TicketPrice = updatedEvent.TicketPrice;
    }

    public Event? FindEvent(int eventId)
    {
        return Events.FirstOrDefault(e => e.EventId == eventId);
    }

    public int GetTicketsSold(int eventId)
    {
        return Sales
            .Where(s => s.EventId == eventId && !s.IsCancelled)
            .Sum(s => s.Quantity);
    }

    private static void ValidateEvent(Event eventItem)
    {
        if (eventItem == null)
        {
            throw new ArgumentNullException(nameof(eventItem), "Event details are required.");
        }

        if (string.IsNullOrWhiteSpace(eventItem.Title))
        {
            throw new ArgumentException("Event title cannot be empty.");
        }

        if (eventItem.Capacity <= 0)
        {
            throw new ArgumentException("Capacity must be greater than zero.");
        }

        if (eventItem.TicketPrice < 0)
        {
            throw new ArgumentException("Ticket price cannot be negative.");
        }

        if (eventItem.Date == default)
        {
            throw new ArgumentException("Event date is required.");
        }
    }

    public string GetEventSummary(int eventId)
    {
        Event? eventItem = FindEvent(eventId);

        if (eventItem == null)
        {
            throw new KeyNotFoundException(
                $"No event found with ID {eventId}.");
        }

        int ticketsSold = GetTicketsSold(eventId);
        int remainingCapacity = eventItem.Capacity - ticketsSold;

        decimal grossRevenue = Sales
            .Where(s => s.EventId == eventId && !s.IsCancelled)
            .Sum(s => s.Quantity * eventItem.TicketPrice);

        return $"Event: {eventItem.Title}\n"
            + $"Tickets sold: {ticketsSold}\n"
            + $"Remaining capacity: {remainingCapacity}\n"
            + $"Gross sales revenue: ${grossRevenue:F2}";
    }

    public List<string> GetAllEventSummaries()
    {
        return Events
            .OrderBy(e => e.Date)
            .ThenBy(e => e.EventId)
            .Select(e => GetEventSummary(e.EventId))
            .ToList();
    }

    public List<string> GetSalesGroupedByEvent()
    {
        return Sales
            .Where(s => !s.IsCancelled)
            .GroupBy(s => s.EventId)
            .OrderBy(group => group.Key)
            .Select(group =>
                $"Event ID: {group.Key}\n"
            + $"Active sales: {group.Count()}\n"
            + $"Tickets sold: {group.Sum(s => s.Quantity)}")
            .ToList();
    }

    public void ReplaceData(List<Event> loadedEvents, List<Sale> loadedSales)
    {
        // Validate everything before changing the current records.
        foreach (Event eventItem in loadedEvents)
        {
            ValidateEvent(eventItem);

            if (eventItem.EventId <= 0)
            {
                throw new ArgumentException("Event IDs must be positive.");
            }
        }

        if (loadedEvents.Select(e => e.EventId).Distinct().Count()
            != loadedEvents.Count)
        {
            throw new ArgumentException("Loaded events contain duplicate IDs.");
        }

        foreach (Sale sale in loadedSales)
        {
            if (sale == null)
            {
                throw new ArgumentException("Loaded sales contain a null record.");
            }

            if (sale.SaleId <= 0 || sale.Quantity <= 0)
            {
                throw new ArgumentException(
                    "Sale IDs and quantities must be positive.");
            }

            if (string.IsNullOrWhiteSpace(sale.BuyerAlias)
                || sale.Timestamp == default)
            {
                throw new ArgumentException(
                    "Each sale needs a buyer alias and timestamp.");
            }

            if (!loadedEvents.Any(e => e.EventId == sale.EventId))
            {
                throw new ArgumentException(
                    $"Sale {sale.SaleId} refers to a missing event.");
            }
        }

        if (loadedSales.Select(s => s.SaleId).Distinct().Count()
            != loadedSales.Count)
        {
            throw new ArgumentException("Loaded sales contain duplicate IDs.");
        }

        foreach (Event eventItem in loadedEvents)
        {
            long sold = loadedSales
                .Where(s => s.EventId == eventItem.EventId && !s.IsCancelled)
                .Sum(s => (long)s.Quantity);

            if (sold > eventItem.Capacity)
            {
                throw new ArgumentException(
                    $"Sales exceed capacity for event {eventItem.EventId}.");
            }
        }

        Events.Clear();
        Events.AddRange(loadedEvents);

        Sales.Clear();
        Sales.AddRange(loadedSales);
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

    public int GetTicketsSoldUsingLoop(int eventId)
    {
        int total = 0;

        foreach (Sale sale in Sales)
        {
            if (sale.EventId == eventId && !sale.IsCancelled)
            {
                total = checked(total + sale.Quantity);
            }
        }

        return total;
    }
}
