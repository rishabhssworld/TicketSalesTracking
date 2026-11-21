namespace TicketSalesTracking;

public class TicketService
{
    public List<Event> Events { get; } = new();
    public List<Sale> Sales { get; } = new();
    public Queue<WaitlistEntry> Waitlist { get; } = new();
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

    // Sales management — Ifesi


    public void RecordSale(Sale newSale)
    {
        if (newSale == null)
            throw new ArgumentNullException(nameof(newSale), "Sale details are required.");

        if (newSale.SaleId <= 0)
            throw new ArgumentException("Sale ID must be a positive number.");

        if (Sales.Any(s => s.SaleId == newSale.SaleId))
            throw new ArgumentException($"A sale with ID {newSale.SaleId} already exists.");

        if (newSale.Quantity <= 0)
            throw new ArgumentException("Quantity must be a positive whole number.");

        if (string.IsNullOrWhiteSpace(newSale.BuyerAlias))
            throw new ArgumentException("Buyer alias cannot be empty.");

        Event? eventItem = FindEvent(newSale.EventId);
        if (eventItem == null)
            throw new ArgumentException($"No event found with ID {newSale.EventId}.");

        int ticketsSold = GetTicketsSold(eventItem.EventId);
        int remaining = eventItem.Capacity - ticketsSold;

        if (newSale.Quantity > remaining)
            throw new InvalidOperationException(
                $"Not enough tickets. Only {remaining} remaining for this event.");

        newSale.BuyerAlias = newSale.BuyerAlias.Trim();
        newSale.Timestamp = DateTime.Now;
        newSale.IsCancelled = false;
        Sales.Add(newSale);
    }

    public void CancelSale(int saleId)
    {
        Sale? sale = FindSale(saleId);
        if (sale == null)
            throw new KeyNotFoundException($"No sale found with ID {saleId}.");

        if (sale.IsCancelled)
            throw new InvalidOperationException("This sale is already cancelled.");

        Event? eventItem = FindEvent(sale.EventId);
        if (eventItem == null)
            throw new InvalidOperationException("Related event not found.");

        if (DateTime.Now >= eventItem.Date)
            throw new InvalidOperationException("Cannot cancel a sale after the event has started.");

        sale.IsCancelled = true;
    }

       public Sale? FindSale(int saleId)
    {
        return Sales.FirstOrDefault(s => s.SaleId == saleId);
    }

    public void AddToWaitlist(int eventId, string buyerAlias, int quantity)
    {
        if (FindEvent(eventId) == null)
            throw new ArgumentException($"No event found with ID {eventId}.");

        if (string.IsNullOrWhiteSpace(buyerAlias))
            throw new ArgumentException("Buyer alias cannot be empty.");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be a positive whole number.");

        Waitlist.Enqueue(new WaitlistEntry
        {
            EventId = eventId,
            BuyerAlias = buyerAlias.Trim(),
            Quantity = quantity
        });
    }

    public WaitlistEntry? ProcessNextWaitlist()
    {
        if (Waitlist.Count == 0)
            return null;

        return Waitlist.Dequeue();
    }
