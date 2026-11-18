# Testing — Event Management (US01, US02, US03)

Tester: Bhavesh  
Date run: 2026-11-18  
Build: `dotnet build` — 0 warnings, 0 errors  
Method: manual console tests using the three sample events (101, 102, 103)

| ID  | User story | Test                              | Steps (menu input)                                                                            | Expected result                                    | Actual result                                                                 | Status |
| --- | ---------- | --------------------------------- | --------------------------------------------------------------------------------------------- | -------------------------------------------------- | ----------------------------------------------------------------------------- | ------ |
| T01 | US01       | Add a valid event                 | 2 → ID 104, "New Year Party", 2026-12-31 20:00, capacity 50, price 20 → then 3 → 104          | "Event added successfully." and event 104 is found | "Event added successfully." Event 104 shown with capacity 50                  | Pass   |
| T02 | US01       | Reject duplicate event ID         | 2 → ID 101 (already exists)                                                                   | Rejected with a clear message                      | "Could not add event: An event with ID 101 already exists."                   | Pass   |
| T03 | US01       | Reject empty title                | 2 → ID 105, title is a blank space                                                            | Rejected with a clear message                      | "Could not add event: Event title cannot be empty."                           | Pass   |
| T04 | US01       | Reject zero capacity              | 2 → ID 106, capacity 0                                                                        | Rejected with a clear message                      | "Could not add event: Capacity must be greater than zero."                    | Pass   |
| T05 | US01       | Reject negative price             | 2 → ID 107, price -5                                                                          | Rejected with a clear message                      | "Could not add event: Ticket price cannot be negative."                       | Pass   |
| T06 | US01       | Reject non-number ID              | 2 → ID "abc"                                                                                  | Invalid input message, no crash                    | "Invalid number. Please enter a whole number."                                | Pass   |
| T07 | US02       | Search by part of title           | 3 → "music"                                                                                   | Shows Sudbury Music Night (101)                    | Event 101 "Sudbury Music Night" shown                                         | Pass   |
| T08 | US02       | Search by event ID                | 3 → "102"                                                                                     | Shows Comedy Evening (102)                         | Event 102 "Comedy Evening" shown                                              | Pass   |
| T09 | US02       | Search with no match              | 3 → "xyz"                                                                                     | "No events found."                                 | "No events found."                                                            | Pass   |
| T10 | US03       | Update an existing event          | 4 → 103, new title "Talent Show 2026", capacity 90, Enter to keep other values → then 3 → 103 | "Event updated successfully." and new values saved | "Event updated successfully." Event 103 shows "Talent Show 2026", capacity 90 | Pass   |
| T11 | US03       | Update an unknown event           | 4 → 999                                                                                       | Clear message, no crash                            | "No event found with ID 999."                                                 | Pass   |
| T12 | US03       | Reject invalid capacity on update | 4 → 101, capacity 0                                                                           | Rejected with a clear message                      | "Could not update event: Capacity must be greater than zero."                 | Pass   |
| T13 | Menu       | Invalid menu option               | 9                                                                                             | Invalid option message                             | "Invalid option. Please enter a number from 0 to 4."                          | Pass   |

## Pending

| ID  | User story | Test                                         | Expected result                                                              | Status                                                            |
| --- | ---------- | -------------------------------------------- | ---------------------------------------------------------------------------- | ----------------------------------------------------------------- |
| T14 | US03       | Capacity cannot go below active tickets sold | Update rejected: "Capacity cannot be lower than the X tickets already sold." | Blocked — needs ticket sales (RecordSale) to be implemented first |

## Defects

None found in event management during this test run.

## JSON Persistence Tests

Tester: Rishabh Bhutani
Date run: 2026-11-18

| ID  | Feature          | Test                             | Steps                                                                                            | Expected result                                                                 | Actual result                                                                                                                 | Status |
| --- | ---------------- | -------------------------------- | ------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------- | ------ |
| T15 | JSON loading     | Handle corrupted JSON safely     | Replace `Data/events.json` contents with `invalid json`; choose 6 to load, then 1 to list events | Display an error, preserve current records, and continue running                | JSON error displayed with “Current data was kept.” All four events remained available, and the application continued running  | Pass   |
| T16 | JSON loading     | Handle a missing file safely     | Rename `events.json` to `events-backup.json`; choose 6, then 1                                   | Display a missing-files message, preserve current records, and continue running | “Saved files are missing. Current data was kept.” displayed; all four events remained available and the app continued running | Pass   |
| T17 | JSON persistence | Save and reload after restarting | Add event 110; choose 5 to save; exit; restart; choose 6 to load, then 1 to list                 | The added event is restored with its saved details                              | Event 110 reappeared after restarting and loading, with its title, date, capacity, and price preserved                        | Pass   |
| T18 | JSON validation  | Reject invalid event capacity    | Change event 101’s capacity to 0 in `events.json`; choose 6, then 1                              | Reject the loaded data and preserve current records                             | “Capacity must be greater than zero.” displayed; event 101 retained capacity 100 and all four events remained available       | Pass   |
