using System.Globalization;
using TicketSalesTracking;
using System.Text.Json;

TicketService service = new TicketService();
JsonStorage storage = new JsonStorage();

while (true)
{
    Console.WriteLine("\nTicket Sales and Tracking System");
    Console.WriteLine("Sample data only");
    Console.WriteLine("1. List events");
    Console.WriteLine("2. Add event");
    Console.WriteLine("3. Search events");
    Console.WriteLine("4. Update event");
    Console.WriteLine("5. Save data");
    Console.WriteLine("6. Load saved data");
    Console.WriteLine("7. View event sales summary");
    Console.WriteLine("8. View all summaries by date");
    Console.WriteLine("9. View sales grouped by event");
    Console.WriteLine("10. Compare LINQ and loop ticket totals");
    Console.WriteLine("11. Record a ticket sale");
    Console.WriteLine("12. Cancel a sale");
    Console.WriteLine("13. Look up a sale");
    Console.WriteLine("14. Add to waiting list");
    Console.WriteLine("15. Process next waiting list request");
    Console.WriteLine("16. View summaries by revenue");
    Console.WriteLine("0. Exit");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    if (choice == "0" || choice == null)
    {
        Console.WriteLine("Goodbye!");
        break;
    }

    switch (choice)
    {
        case "1":
            ShowEvents(service.Events);
            break;

        case "2":
            AddEventMenu(service);
            break;

        case "3":
            SearchEventsMenu(service);
            break;

        case "4":
            UpdateEventMenu(service);
            break;

        case "5":
        try
        {
            storage.SaveData(service.Events, service.Sales);
            Console.WriteLine("Events and sales saved successfully.");
        }
        catch (Exception ex) when (
            ex is IOException
            || ex is UnauthorizedAccessException
            || ex is JsonException)
        {
            Console.WriteLine($"Could not save data: {ex.Message}");
        }
        break;

        case "6":
        try
        {
            if (!File.Exists(Path.Combine("Data", "events.json"))
                || !File.Exists(Path.Combine("Data", "sales.json")))
            {
                Console.WriteLine(
                    "Saved files are missing. Current data was kept."
                );
                break;
            }

            // Read both files before changing the current data.
            List<Event> loadedEvents = storage.LoadEvents();
            List<Sale> loadedSales = storage.LoadSales();

            service.ReplaceData(loadedEvents, loadedSales);

            Console.WriteLine("Events and sales loaded successfully.");
        }
        catch (Exception ex) when (
            ex is IOException
            || ex is UnauthorizedAccessException
            || ex is JsonException
            || ex is ArgumentException)
        {
            Console.WriteLine($"Could not load data: {ex.Message}");
            Console.WriteLine("Current data was kept.");
        }
        break;

        case "7":
        int? summaryEventId = ReadInt("\nEnter event ID: ");

        if (summaryEventId != null)
        {
            try
            {
                Console.WriteLine(
                    service.GetEventSummary(summaryEventId.Value)
                );
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        break;

        case "8":
        List<string> summaries = service.GetAllEventSummaries();

        if (summaries.Count == 0)
        {
            Console.WriteLine("No events available.");
        }
        else
        {
            foreach (string summary in summaries)
            {
                Console.WriteLine();
                Console.WriteLine(summary);
            }
        }
        break;

        case "9":
        List<string> groupedSales = service.GetSalesGroupedByEvent();

        if (groupedSales.Count == 0)
        {
            Console.WriteLine("No active sales available.");
        }
        else
        {
            foreach (string groupSummary in groupedSales)
            {
                Console.WriteLine();
                Console.WriteLine(groupSummary);
            }
        }
        break;

        case "10":
        int? comparisonId = ReadInt("\nEnter event ID: ");

        if (comparisonId != null)
        {
            if (service.FindEvent(comparisonId.Value) == null)
            {
                Console.WriteLine(
                    $"No event found with ID {comparisonId.Value}.");
                break;
            }

            int linqTotal = service.GetTicketsSold(comparisonId.Value);
            int loopTotal = service.GetTicketsSoldUsingLoop(comparisonId.Value);

            Console.WriteLine($"LINQ total: {linqTotal}");
            Console.WriteLine($"Loop total: {loopTotal}");
            Console.WriteLine($"Results match: {linqTotal == loopTotal}");
        }
        break;

        case "11":
            RecordSaleMenu(service);
            break;

        case "12":
            CancelSaleMenu(service);
            break;

        case "13":
            LookupSaleMenu(service);
            break;
            
        case "14":
            AddToWaitlistMenu(service);
            break;

        case "15":
            ProcessWaitlistMenu(service);
            break;

        case "16":
        List<string> revenueSummaries = service.GetEventSummariesByRevenue();

        if (revenueSummaries.Count == 0)
        {
            Console.WriteLine("No events available.");
        }
        else
        {
            foreach (string summary in revenueSummaries)
            {
                Console.WriteLine();
                Console.WriteLine(summary);
            }
        }
        break;

        default:
            Console.WriteLine("Invalid option. Please enter a number from 0 to 16.");
            break;
    }
}

static void ShowEvents(List<Event> events)
{
    if (events.Count == 0)
    {
        Console.WriteLine("No events available.");
        return;
    }

    foreach (Event eventItem in events)
    {
        Console.WriteLine();
        Console.WriteLine($"Event ID: {eventItem.EventId}");
        Console.WriteLine($"Title: {eventItem.Title}");
        Console.WriteLine($"Date: {eventItem.Date:yyyy-MM-dd HH:mm}");
        Console.WriteLine($"Capacity: {eventItem.Capacity}");
        Console.WriteLine($"Ticket price: ${eventItem.TicketPrice:F2}");
    }
}

static void AddEventMenu(TicketService service)
{
    Console.WriteLine("\nAdd a new event");

    int? id = ReadInt("Event ID: ");
    if (id == null) return;

    Console.Write("Title: ");
    string title = Console.ReadLine() ?? "";

    DateTime? date = ReadDate("Date and time (yyyy-MM-dd HH:mm): ");
    if (date == null) return;

    int? capacity = ReadInt("Capacity: ");
    if (capacity == null) return;

    decimal? price = ReadDecimal("Ticket price: ");
    if (price == null) return;

    Event newEvent = new Event
    {
        EventId = id.Value,
        Title = title,
        Date = date.Value,
        Capacity = capacity.Value,
        TicketPrice = price.Value
    };

    try
    {
        service.AddEvent(newEvent);
        Console.WriteLine("Event added successfully.");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Could not add event: {ex.Message}");
    }
}

static void SearchEventsMenu(TicketService service)
{
    Console.Write("\nEnter an event ID or part of a title: ");
    string term = Console.ReadLine() ?? "";

    List<Event> results = service.SearchEvents(term);

    if (results.Count == 0)
    {
        Console.WriteLine("No events found.");
        return;
    }

    ShowEvents(results);
}

static void UpdateEventMenu(TicketService service)
{
    int? id = ReadInt("\nEnter the ID of the event to update: ");
    if (id == null) return;

    Event? existing = service.FindEvent(id.Value);
    if (existing == null)
    {
        Console.WriteLine($"No event found with ID {id}.");
        return;
    }

    Console.WriteLine("Press Enter to keep the current value.");

    Console.Write($"Title [{existing.Title}]: ");
    string? titleInput = Console.ReadLine();
    string title = string.IsNullOrWhiteSpace(titleInput) ? existing.Title : titleInput;

    Console.Write($"Date [{existing.Date:yyyy-MM-dd HH:mm}]: ");
    string? dateInput = Console.ReadLine();
    DateTime date = existing.Date;
    if (!string.IsNullOrWhiteSpace(dateInput)
        && !DateTime.TryParseExact(dateInput.Trim(), "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
    {
        Console.WriteLine("Invalid date. Use the format yyyy-MM-dd HH:mm.");
        return;
    }

    Console.Write($"Capacity [{existing.Capacity}]: ");
    string? capacityInput = Console.ReadLine();
    int capacity = existing.Capacity;
    if (!string.IsNullOrWhiteSpace(capacityInput) && !int.TryParse(capacityInput, out capacity))
    {
        Console.WriteLine("Invalid capacity. Please enter a whole number.");
        return;
    }

    Console.Write($"Ticket price [{existing.TicketPrice:F2}]: ");
    string? priceInput = Console.ReadLine();
    decimal price = existing.TicketPrice;
    if (!string.IsNullOrWhiteSpace(priceInput) && !decimal.TryParse(priceInput, out price))
    {
        Console.WriteLine("Invalid price. Please enter a number.");
        return;
    }

    Event updatedEvent = new Event
    {
        EventId = existing.EventId,
        Title = title,
        Date = date,
        Capacity = capacity,
        TicketPrice = price
    };

    try
    {
        service.UpdateEvent(updatedEvent);
        Console.WriteLine("Event updated successfully.");
    }
    catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException
                                || ex is KeyNotFoundException)
    {
        Console.WriteLine($"Could not update event: {ex.Message}");
    }
}

static int? ReadInt(string prompt)
{
    Console.Write(prompt);
    if (int.TryParse(Console.ReadLine(), out int value))
    {
        return value;
    }

    Console.WriteLine("Invalid number. Please enter a whole number.");
    return null;
}

static decimal? ReadDecimal(string prompt)
{
    Console.Write(prompt);
    if (decimal.TryParse(Console.ReadLine(), out decimal value))
    {
        return value;
    }

    Console.WriteLine("Invalid amount. Please enter a number.");
    return null;
}

static DateTime? ReadDate(string prompt)
{
    Console.Write(prompt);
    if (DateTime.TryParseExact(Console.ReadLine()?.Trim(), "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime value))
    {
        return value;
    }

    Console.WriteLine("Invalid date. Use the format yyyy-MM-dd HH:mm.");
    return null;
}
static void RecordSaleMenu(TicketService service)
{
    Console.WriteLine("\nRecord a ticket sale");

    int? saleId = ReadInt("Sale ID: ");
    if (saleId == null) return;

    int? eventId = ReadInt("Event ID: ");
    if (eventId == null) return;

    int? quantity = ReadInt("Quantity: ");
    if (quantity == null) return;

    Console.Write("Buyer alias: ");
    string alias = Console.ReadLine() ?? "";

    Sale newSale = new Sale
    {
        SaleId = saleId.Value,
        EventId = eventId.Value,
        Quantity = quantity.Value,
        BuyerAlias = alias
    };

    try
    {
        service.RecordSale(newSale);
        Console.WriteLine("Sale recorded successfully.");
    }
    catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
    {
        Console.WriteLine($"Could not record sale: {ex.Message}");
    }
}

static void CancelSaleMenu(TicketService service)
{
    int? saleId = ReadInt("\nEnter the Sale ID to cancel: ");
    if (saleId == null) return;

    try
    {
        service.CancelSale(saleId.Value);
        Console.WriteLine("Sale cancelled successfully.");
    }
    catch (Exception ex) when (ex is KeyNotFoundException || ex is InvalidOperationException)
    {
        Console.WriteLine($"Could not cancel sale: {ex.Message}");
    }
}

static void LookupSaleMenu(TicketService service)
{
    int? saleId = ReadInt("\nEnter the Sale ID to look up: ");
    if (saleId == null) return;

    Sale? sale = service.FindSale(saleId.Value);
    if (sale == null)
    {
        Console.WriteLine("No sale found with that ID.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine($"Sale ID: {sale.SaleId}");
    Console.WriteLine($"Event ID: {sale.EventId}");
    Console.WriteLine($"Quantity: {sale.Quantity}");
    Console.WriteLine($"Buyer: {sale.BuyerAlias}");
    Console.WriteLine($"Time: {sale.Timestamp:yyyy-MM-dd HH:mm}");
    Console.WriteLine($"Status: {(sale.IsCancelled ? "Cancelled" : "Active")}");
}
static void AddToWaitlistMenu(TicketService service)
{
    Console.WriteLine("\nAdd to waiting list");

    int? eventId = ReadInt("Event ID: ");
    if (eventId == null) return;

    Console.Write("Buyer alias: ");
    string alias = Console.ReadLine() ?? "";

    int? quantity = ReadInt("Quantity: ");
    if (quantity == null) return;

    try
    {
        service.AddToWaitlist(eventId.Value, alias, quantity.Value);
        Console.WriteLine("Added to waiting list.");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Could not add to waiting list: {ex.Message}");
    }
}

static void ProcessWaitlistMenu(TicketService service)
{
    WaitlistEntry? entry = service.ProcessNextWaitlist();
    if (entry == null)
    {
        Console.WriteLine("Waiting list is empty.");
        return;
    }

    Console.WriteLine("\nNext waiting list request:");
    Console.WriteLine($"Event ID: {entry.EventId}");
    Console.WriteLine($"Buyer: {entry.BuyerAlias}");
    Console.WriteLine($"Quantity: {entry.Quantity}");
}
