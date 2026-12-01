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

## D03 — Revenue used the current event price

- **Location:** Sale.cs and TicketService.cs
- **Problem:** Changing an event’s ticket price changed the reported revenue for earlier sales.
- **Fix:** Added UnitPrice to each sale. RecordSale captures the event price when the sale is recorded, and revenue calculations use that stored price. Loaded sales with missing or negative prices are rejected.
- **Verification:** T31 confirmed earlier revenue stayed at $125 after a price change. T32 confirmed new sales used the updated price, producing $185 total revenue. T33 confirmed the mixed-price totals survived saving and restarting.
- **Status:** Resolved
- **Resolved by:** Rishabh Bhutani
