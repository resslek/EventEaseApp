using EventEaseApp.Models;

namespace EventEaseApp.Services;

/// <summary>
/// Tracks event registrations across all user sessions.
/// Registered as a singleton so every circuit shares the same live data.
/// </summary>
public class AttendanceService
{
    private readonly List<RegistrationModel> _registrations = [];
    private readonly Lock _lock = new();

    /// <summary>Raised on any registration change. Subscribers must use InvokeAsync(StateHasChanged) in Blazor components.</summary>
    public event Action? RegistrationsChanged;

    /// <summary>Records a new event registration and notifies subscribers.</summary>
    public void Register(RegistrationModel registration)
    {
        lock (_lock)
        {
            _registrations.Add(registration);
        }

        // Capture before invoke to avoid race with concurrent unsubscribe
        RegistrationsChanged?.Invoke();
    }

    /// <summary>Returns all registrations for a specific event.</summary>
    public IReadOnlyList<RegistrationModel> GetRegistrationsForEvent(int eventId)
    {
        lock (_lock)
        {
            return _registrations.Where(r => r.EventId == eventId).ToList();
        }
    }

    /// <summary>Returns the total number of registrants for an event.</summary>
    public int GetAttendeeCount(int eventId)
    {
        lock (_lock)
        {
            return _registrations.Count(r => r.EventId == eventId);
        }
    }

    /// <summary>Returns true when the given email already has a registration for the event.</summary>
    public bool IsRegistered(int eventId, string email)
    {
        lock (_lock)
        {
            return _registrations.Any(r =>
                r.EventId == eventId &&
                string.Equals(r.Email, email, StringComparison.OrdinalIgnoreCase));
        }
    }

    /// <summary>Returns a snapshot of every registration across all events.</summary>
    public IReadOnlyList<RegistrationModel> GetAllRegistrations()
    {
        lock (_lock)
        {
            return [.. _registrations];
        }
    }
}
