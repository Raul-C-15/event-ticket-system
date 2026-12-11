# Event & Ticket Management System (C# / .NET)

![C#](https://img.shields.io/badge/C%23-.NET_8%2B-239120?style=flat-square&logo=csharp&logoColor=white)
![JSON](https://img.shields.io/badge/Persistence-JSON-000000?style=flat-square&logo=json&logoColor=white)

A layered object-oriented **C# (.NET)** console application for managing events, ticket tiers, client purchases, cancellations, and sales reporting, backed by local JSON persistence.

*Developed as a team OOP project by Darius Miron, Raul Cetean, and Cosmin Ciocan.*

---

## Features & Business Rules

- **Role-Based Menus (`Organizer` & `Client`):**
  - **Organizer:** Create, update, cancel, and delete events; configure multiple ticket tiers (e.g., *Standard*, *VIP*) with per-tier pricing and capacity; generate per-event sales reports.
  - **Client:** Register/authenticate, search events by date, location, or category, purchase tickets, inspect active tickets/purchase history, and cancel bookings.
- **Domain Validation & Lifecycle Rules:**
  - Enforces both per-tier ticket limits and overall event capacity constraints.
  - Prevents deleting ticket tiers that already have active sales (`Sold > 0`) and automatically flags edited events as `Modificat`.
  - Allows ticket cancellations up to **24 hours** prior to scheduled events (or anytime if an event is cancelled by the organizer).
- **Clean Layered Architecture:**
  - `Models/` (`User`, `Event`, `TicketType`, `Purchase`)
  - `Services/` (`AuthService`, `EventsService`, `PurchasesService`)
  - `Persistence/` (`AppData`, `JsonDatabase` over `Data/database.json`)
  - `Utils/` (`InputHelper`)

---

## Running Locally

```bash
dotnet run
```
