# Ticket Sales and Tracking System

STY1991 – Software Engineering Concepts  
Fall 2026  
Instructor: Dr. Habeeb Omotunde

## Team Members

- Rishabh Bhutani
- Bhavesh
- Ifesi

## Project Overview

We selected Option C: Ticket Sales and Tracking System.

This C# console application will help a small event organizer manage events, record ticket sales, cancel sales, and check ticket availability and revenue.

The application uses synthetic data and buyer aliases. It does not collect payments or real customer information.

## Current Progress — Phase 1

The initial prototype includes:

- A console menu.
- Three sample events.
- Event listing with ID, title, date, capacity, and ticket price.
- Invalid menu option handling.
- An exit option.
- Event and Sale model classes.
- Method placeholders for future event and sales operations.

The team has also prepared draft user stories, acceptance criteria, a class diagram, collection choices, and a product backlog.

## Build and Run

### Requirements

- .NET 10 SDK
- VS Code or Visual Studio with C# support

### Instructions

Clone the repository:

```bash
git clone https://github.com/rishabhssworld/TicketSalesTracking.git
cd TicketSalesTracking
```

Build the application:

```bash
dotnet build
```

Run the application:

```bash
dotnet run
```

Choose:

- `1` — List events
- `2` — Add event
- `3` — Search events
- `4` — Update event
- `0` — Exit

The repository is private. Team members must accept their invitations before cloning it.

## Event Management (US01–US03)

Implemented by Bhavesh in `TicketService.cs` and `Program.cs`.

- **Add event (option 2):** checks for a positive and unique event ID, a non-empty title, a date, capacity above zero, and a price that is not negative.
- **Search events (option 3):** finds events by event ID or by part of the title (not case-sensitive). Shows "No events found." when nothing matches.
- **Update event (option 4):** finds the event by ID and lets the user change the title, date, capacity, or price. Pressing Enter keeps the current value. Capacity cannot be set below the number of active tickets already sold.
- **Helper methods:** `FindEvent(id)` returns an event or null, and `GetTicketsSold(id)` totals active (not cancelled) ticket sales for an event. These can be reused by the sales features.

Test cases and results are in [TESTING.md](TESTING.md).

## Project Files

| File | Purpose |
|---|---|
| Program.cs | Console menu and event display |
| Event.cs | Event information |
| Sale.cs | Sale information and cancellation status |
| TicketService.cs | Event and sale collections, sample events, and planned operations |
| TicketSalesTracking.csproj | C# project configuration |
| TicketSalesTracking.sln | Visual Studio solution |
| .gitignore | Excludes generated files from Git |

## Planned Features

- Add, search, and update events.
- Record sales and prevent overselling.
- Cancel eligible sales and restore available capacity.
- Look up individual sales.
- Calculate tickets sold, remaining capacity, and gross sales revenue.
- Implement at least five meaningful LINQ queries.
- Compare one LINQ query with a loop implementation.
- Save and load events and sales using JSON.
- Handle missing or corrupted data files safely.
- Simulate a waiting list using Queue<T>.
- Include at least three events and twelve sample sales.
- Complete testing, defect records, and supporting documentation.

## Planned Responsibilities

| Member | Main Responsibilities |
|---|---|
| Rishabh | Coordination, integration, LINQ summaries, and JSON persistence |
| Bhavesh | Data model review and event management |
| Ifesi | Sales, cancellation, sale lookup, and waiting list |
| Everyone | Testing, documentation, and Git contributions |

## Current Limitations

Event listing, adding, searching, and updating are implemented. Sales, cancellation, summaries, and saving are still in progress.

Methods marked TODO throw NotImplementedException and are not connected to the menu.

Sales data, business-rule validation, LINQ summaries, JSON persistence, and the waiting list are not implemented yet.

Sample events are recreated whenever the application starts. Changes are not saved.

## Initial Manual Checks

| Check | Expected Result | Observed Result |
|---|---|---|
| Enter 1 | Display three sample events | Passed |
| Enter an unsupported option | Display an invalid-option message | Passed |
| Enter 0 | Exit the application | Passed |

These checks cover the initial prototype. The full test matrix will be developed as features are implemented.

## AI Assistance

ChatGPT assisted with drafting requirements, dividing the work, the initial design, and documentation. 

Each team member is responsible for reviewing, understanding, and testing the code they implement.
