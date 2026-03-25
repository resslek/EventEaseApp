namespace EventEaseApp.Models;

/// <summary>Represents a completed event registration submitted by an attendee.</summary>
public record RegistrationModel(
    int EventId,
    string FullName,
    string Email,
    string Company,
    string Phone,
    TicketType TicketType,
    DateTimeOffset RegisteredAt);
