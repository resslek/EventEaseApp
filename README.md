# EventEase 🎉

A corporate and social event management web application built with **Blazor Server** on **.NET 10**. EventEase allows users to browse upcoming events, view full event details, register with a validated form, and track live attendance — all within a fast, interactive single-page experience.

---

## Features

### 🗓️ Event Browsing
- Virtualized event list using Blazor's `Virtualize` component with `ItemsProvider` for performant rendering of large datasets
- Per-event card showing name, date, location, and live registrant count
- Skeleton placeholder cards shown while data loads

### 📋 Event Details
- Full event detail page with date, location, and description
- Live **attendee count badge** that updates in real time when anyone registers
- **"You're Registered"** session badge when the current user has already signed up
- Context-sensitive register button (switches to "Register Again" post-registration)

### 📝 Registration Form
- **Full input validation** powered by `DataAnnotations` and Blazor's `EditContext`
- Fields: Full Name, Email, Phone *(optional)*, Company *(optional)*, Ticket Type *(In-Person / Virtual)*
- Bootstrap `is-valid` / `is-invalid` field styling via a custom `FieldCssClassProvider`
- **Duplicate registration guard** — blocks the same email from registering twice for the same event
- **Session pre-fill** — name and email are automatically populated after the first registration

### 👤 Session State
- Per-circuit scoped `SessionState` service tracks the current user's profile and which events they have registered for across the entire session
- No login required — state is tied to the Blazor Server SignalR circuit (browser tab)

### 📊 Attendance Tracker
- Live dashboard at `/attendance` showing:
  - **Summary stats**: total registrations, events with attendees, in-person vs virtual split
  - **Per-event accordion** with in-person / virtual / total badge counts
  - Expandable **attendee table** (name, email, company, ticket type, registration timestamp)
- Real-time updates — the dashboard re-renders automatically when any user registers, using the `RegistrationsChanged` event and `InvokeAsync(StateHasChanged)`

### 🔀 Routing & Navigation
- Type-safe route constraints (`{id:int}`) on detail and registration pages
- Automatic redirect to a user-friendly `/not-found` page for unknown event IDs
- Breadcrumb navigation on all inner pages

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core Blazor Server |
| Runtime | .NET 10 |
| UI Styling | Bootstrap 5 |
| State Management | Scoped `SessionState` service (per-circuit) |
| Data Store | In-memory singleton (`EventService`, `AttendanceService`) |
| Form Validation | `DataAnnotations` + custom `FieldCssClassProvider` |
| Performance | Blazor `Virtualize` with `ItemsProvider` |
| Thread Safety | `System.Threading.Lock` (.NET 9+) |

---

## Project Structure

```
EventEaseApp/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor        # App shell with sidebar nav
│   │   └── NavMenu.razor           # Navigation links
│   ├── Pages/
│   │   ├── Home.razor              # Landing page         /
│   │   ├── EventList.razor         # Event grid           /events
│   │   ├── EventDetail.razor       # Event detail         /events/{id}
│   │   ├── EventRegistration.razor # Registration form    /events/{id}/register
│   │   ├── AttendanceTracker.razor # Attendance dashboard /attendance
│   │   └── NotFound.razor          # 404 page             /not-found
│   ├── EventCard.razor             # Reusable event card component
│   └── _Imports.razor              # Global @using directives
├── Models/
│   ├── EventModel.cs               # Event data record
│   ├── RegistrationModel.cs        # Completed registration record
│   └── TicketType.cs               # InPerson / Virtual enum
├── Services/
│   ├── EventService.cs             # Mock event data + paged loading
│   ├── AttendanceService.cs        # Singleton registration store
│   └── SessionState.cs             # Scoped per-user session tracking
└── Program.cs                      # DI registration + middleware
```

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Any modern browser
- (Optional) [Visual Studio 2022 v17.14+](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/) with the C# Dev Kit extension

### Run Locally

```bash
# Clone the repository
git clone https://github.com/resslek/EventEaseApp.git
cd EventEaseApp

# Restore and run
dotnet run --project EventEaseApp
```

Then open your browser at `https://localhost:{port}` (the port is printed in the terminal).

### Build

```bash
dotnet build EventEaseApp
```

---

## Pages & Routes

| Route | Page | Description |
|---|---|---|
| `/` | Home | Landing page with call-to-action |
| `/events` | Event List | Virtualized grid of all events |
| `/events/{id}` | Event Detail | Full details for a single event |
| `/events/{id}/register` | Registration | Validated registration form |
| `/attendance` | Attendance Tracker | Live registration dashboard |
| `/not-found` | Not Found | 404 fallback page |

---

## Architecture Notes

### Service Lifetimes

| Service | Lifetime | Reason |
|---|---|---|
| `EventService` | Singleton | Read-only mock data shared by all users |
| `AttendanceService` | Singleton | Shared mutable registration store; uses `Lock` for thread safety |
| `SessionState` | Scoped | Per-circuit (per-browser-tab) user profile and registration tracking |

### Real-Time Updates
`AttendanceService` exposes a `RegistrationsChanged` event. Components that display live counts (`EventDetail`, `AttendanceTracker`) subscribe in `OnInitialized` and call `InvokeAsync(StateHasChanged)` from the handler to safely marshal UI updates back onto their own Blazor circuit. All subscribers unsubscribe in `Dispose()` to prevent memory leaks.

### Form Validation
The registration form uses a custom `BootstrapFieldCssClassProvider` (implementing `FieldCssClassProvider`) that maps Blazor's internal field validity state directly to Bootstrap's `is-valid` / `is-invalid` CSS classes, giving users immediate visual feedback as they type.

---

## Mock Data

The app ships with five pre-loaded mock events. To add more, edit the `Events` list in `EventService.cs`:

```csharp
new(6, "Your Event Name", new DateOnly(2026, 6, 1), "Venue, City, ST",
    "A short description of the event."),
```

---

## License

This project is licensed under the [MIT License](LICENSE).
