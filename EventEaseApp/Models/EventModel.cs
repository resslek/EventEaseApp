namespace EventEaseApp.Models;

/// <summary>Represents a single event in the EventEase system.</summary>
public record EventModel(
    int Id,
    string Name,
    DateOnly Date,
    string Location,
    string Description);
