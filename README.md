# Ticket Sales and Tracking System

STY1991 – Software Engineering Concepts  
Fall 2026  
Instructor: Dr. Habeeb Omotunde

## Team Members

- Rishabh Bhutani
- Bhavesh
- Ifesi

## Project Overview

Option C: Ticket Sales and Tracking System.

A C# console application for a small event organizer to manage events, record and cancel ticket sales, view reports, and simulate a waiting list.

All supplied records are synthetic. Buyer aliases replace real customer information. The application does not collect payments.

## Implemented Features

- Add, list, search, and update events.
- Record sales with unique IDs and capacity checks.
- Cancel eligible sales and reject repeated cancellations.
- Look up individual sales.
- Calculate active tickets sold, remaining capacity, and revenue.
- Display summaries sorted by date or revenue.
- Group active sales by event.
- Compare LINQ and loop ticket totals.
- Save and load events and sales as JSON.
- Reject missing, corrupted, or invalid loaded data while preserving current records.
- Process waiting-list requests in arrival order using Queue<T>.
- Supply three events and twelve sample sales.

## Build and Run

### Requirements

- .NET 10 SDK
- Terminal, VS Code, or Visual Studio with C# support

### Commands

```bash
git clone https://github.com/rishabhssworld/TicketSalesTracking.git
cd TicketSalesTracking
dotnet build
dotnet run
```

The repository is private; access is required before cloning.

Run the application from the project directory so it uses the supplied Data folder.

The application starts with three sample events. Choose option 6 to load the supplied events and sales.

## Menu

| Option | Action                              |
| ------ | ----------------------------------- |
| 1      | List events                         |
| 2      | Add event                           |
| 3      | Search events                       |
| 4      | Update event                        |
| 5      | Save data                           |
| 6      | Load saved data                     |
| 7      | View event sales summary            |
| 8      | View all summaries by date          |
| 9      | View sales grouped by event         |
| 10     | Compare LINQ and loop ticket totals |
| 11     | Record a ticket sale                |
| 12     | Cancel a sale                       |
| 13     | Look up a sale                      |
| 14     | Add to waiting list                 |
| 15     | Process next waiting-list request   |
| 16     | View summaries by revenue           |
| 0      | Exit                                |

Enter dates and times as `yyyy-MM-dd HH:mm`, for example `2026-12-20 18:00`.

## Business Rules

- Event and sale IDs must be positive and unique within their respective collections.
- Event titles and buyer aliases cannot be blank.
- Event capacity must be positive; ticket prices cannot be negative.
- Sale quantities must be positive whole numbers.
- A sale must refer to an existing event and cannot exceed remaining capacity.
- Event capacity cannot be reduced below active tickets sold.
- A sale can be cancelled only once and before its event starts.
- Cancelled sales remain in the records but are excluded from active ticket totals and revenue.
- Each new sale captures UnitPrice at the time of recording. Later event-price changes do not change earlier sales revenue.
- Loaded sales must include a non-negative UnitPrice.

## Collections and LINQ

- `List<Event>` stores events.
- `List<Sale>` stores sales, including cancelled records.
- `Queue<WaitlistEntry>` processes waiting requests in first-in, first-out order.

LINQ is used for searching and filtering, ticket totals, revenue calculations, date sorting, revenue sorting, and grouping active sales by event.

The loop comparison applies the same event and cancellation filters as the LINQ ticket-total calculation.

## JSON Storage

Events and sales are saved using System.Text.Json:

- `Data/events.json`
- `Data/sales.json`

Loading reads both files and validates their records before replacing either current list. Missing files, malformed JSON, and invalid records produce an error message.

Older sales files without UnitPrice are rejected. Their known original sale prices must be added before loading; the application does not guess historical prices.

Choose option 5 to save changes. Exiting does not save automatically. Saving overwrites the existing events and sales files.

## Sample Data

The supplied dataset contains three events and twelve sales, including three cancelled sales.

Expected results after choosing option 6:

| Event                       | Active tickets sold | Remaining capacity | Revenue |
| --------------------------- | ------------------: | -----------------: | ------: |
| 101 — Sudbury Music Night   |                  10 |                 90 | $250.00 |
| 102 — Comedy Evening        |                  13 |                 47 | $195.00 |
| 103 — Community Talent Show |                  23 |                 57 | $230.00 |

Revenue sorting displays events in order 101, 103, 102.

## Architecture and Files

| File                       | Purpose                                                   |
| -------------------------- | --------------------------------------------------------- |
| Program.cs                 | Console presentation and input handling                   |
| Event.cs                   | Event data model                                          |
| Sale.cs                    | Sale data, recorded unit price, and cancellation status   |
| WaitlistEntry.cs           | Waiting-request data model                                |
| TicketService.cs           | Business operations, validation, collections, and reports |
| JsonStorage.cs             | JSON serialization and file access                        |
| Data/events.json           | Synthetic event records                                   |
| Data/sales.json            | Synthetic sale records                                    |
| TESTING.md                 | Manual test cases and recorded results                    |
| DEFECT_LOG.md              | Discovered defects, fixes, and verification               |
| TicketSalesTracking.csproj | Project configuration                                     |
| TicketSalesTracking.sln    | Visual Studio solution                                    |

## Testing

Build with:

```bash
dotnet build
```

Manual test steps, expected results, actual results, and statuses are recorded in [TESTING.md](TESTING.md).

Testing includes invalid input, duplicates, capacity boundaries, cancellation, JSON failures, save/reload, revenue preservation, sorting, and waiting-list order.

Earlier test results identify historical datasets and menu versions. The current sample dataset has twelve sales.

See [DEFECT_LOG.md](DEFECT_LOG.md) for defect details.

## Responsibilities

| Member   | Main responsibilities                                                          |
| -------- | ------------------------------------------------------------------------------ |
| Rishabh  | Coordination, integration, JSON persistence, LINQ summaries, and revenue fixes |
| Bhavesh  | Event management, model review, and code review                                |
| Ifesi    | Sales, cancellation, sale lookup, and waiting list                             |
| Everyone | Testing, documentation, and Git contributions                                  |

## Current Limitations

- Waiting-list processing displays and removes the next request; it does not automatically create a sale or reserve tickets.
- Waiting-list requests are held in memory and are not saved to JSON.
- Saving events and sales uses two separate file writes, so a partial save is possible if one write fails.
- The application is a local educational prototype without authentication or payment processing.

## AI Assistance

ChatGPT assisted with drafting requirements, starter code, debugging, test instructions, dividing the work, the initial design, and documentation.

Each team member is responsible for reviewing, understanding, and testing the code they implement.
