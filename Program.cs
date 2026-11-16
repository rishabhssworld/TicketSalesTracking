using TicketSalesTracking;

TicketService service = new TicketService();

while (true)
{
    Console.WriteLine("\nTicket Sales and Tracking System");
    Console.WriteLine("Sample data only");
    Console.WriteLine("1. List events");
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
            ShowEvents(service);
            break;

        default:
            Console.WriteLine("Invalid option. Please enter 1 or 0.");
            break;
    }
}

static void ShowEvents(TicketService service)
{
    if (service.Events.Count == 0)
    {
        Console.WriteLine("No events available.");
        return;
    }

    foreach (Event eventItem in service.Events)
    {
        Console.WriteLine();
        Console.WriteLine($"Event ID: {eventItem.EventId}");
        Console.WriteLine($"Title: {eventItem.Title}");
        Console.WriteLine($"Date: {eventItem.Date:yyyy-MM-dd HH:mm}");
        Console.WriteLine($"Capacity: {eventItem.Capacity}");
        Console.WriteLine($"Ticket price: ${eventItem.TicketPrice:F2}");
    }
}
