# Defect Log

## D01 — Extra closing brace after integration

- **Location:** TicketService.cs
- **Problem:** An extra closing brace placed GetTicketsSoldUsingLoop outside the TicketService class.
- **Effect:** The application failed to build with error CS1519.
- **Fix:** Removed the extra brace so the method stays inside the class.
- **Verification:** dotnet build passed after the integration fixes.
- **Status:** Resolved
- **Resolved by:** Rishabh Bhutani

## D02 — Sales menu functions were not connected

- **Location:** Program.cs
- **Problem:** RecordSaleMenu, CancelSaleMenu, and LookupSaleMenu existed but were not called from the combined menu.
- **Effect:** The build showed three CS8321 warnings, and users could not access those features.
- **Fix:** Added switch cases 11, 12, and 13 to call the sales functions.
- **Verification:** Build passed without warnings. Recording, cancellation, repeated-cancellation rejection, sale lookup, and overselling rejection were tested.
- **Status:** Resolved
- **Resolved by:** Rishabh Bhutani

## D03 — Revenue uses the current event price

- **Location:** TicketService.GetEventSummary
- **Problem:** Revenue is calculated using the event’s current ticket price. Changing that price would also change the reported revenue for earlier sales.
- **Planned fix:** Store the price charged with each sale and calculate revenue using that recorded price.
- **Verification:** Code inspection; a reproduction test and fix are still pending.
- **Status:** Open
- **Owner:** Rishabh Bhutani
