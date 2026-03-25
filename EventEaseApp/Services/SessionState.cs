namespace EventEaseApp.Services;

/// <summary>
/// Tracks the current user's profile and registrations within a single Blazor Server circuit.
/// Registered as Scoped so each browser tab/connection gets its own independent instance.
/// </summary>
public class SessionState
{
    private readonly HashSet<int> _registeredEventIds = [];

    /// <summary>The user's display name, set after their first registration.</summary>
    public string? UserName { get; private set; }

    /// <summary>The user's email address, set after their first registration.</summary>
    public string? UserEmail { get; private set; }

    /// <summary>IDs of events the user has registered for in this session.</summary>
    public IReadOnlySet<int> RegisteredEventIds => _registeredEventIds;

    /// <summary>Returns true when the user has registered for the given event in this session.</summary>
    public bool IsRegistered(int eventId) => _registeredEventIds.Contains(eventId);

    /// <summary>Raised when any session state changes. Components should call StateHasChanged in response.</summary>
    public event Action? OnChange;

    /// <summary>Persists the user's name and email from a completed registration form.</summary>
    public void SetUserProfile(string name, string email)
    {
        UserName = name;
        UserEmail = email;
        NotifyStateChanged();
    }

    /// <summary>Records that the user has successfully registered for an event.</summary>
    public void AddRegistration(int eventId)
    {
        _registeredEventIds.Add(eventId);
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
