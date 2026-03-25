using EventEaseApp.Models;
using Microsoft.AspNetCore.Components.Web.Virtualization;

namespace EventEaseApp.Services;

/// <summary>Provides mock event data for the EventEase application.</summary>
public class EventService
{
    private static readonly List<EventModel> Events =
    [
        new(1, "Annual Tech Summit", new DateOnly(2025, 9, 15), "Seattle Convention Center, WA",
            "A full-day summit bringing together industry leaders to discuss the latest trends in technology, cloud computing, and AI."),
        new(2, "Corporate Leadership Retreat", new DateOnly(2025, 10, 3), "Aspen Mountain Lodge, CO",
            "An exclusive two-day retreat for executives to align on company strategy, team culture, and upcoming initiatives."),
        new(3, "Product Launch Gala", new DateOnly(2025, 11, 20), "Grand Hyatt, New York, NY",
            "An elegant evening celebrating the launch of our newest product line, featuring live demos, keynote speakers, and networking."),
        new(4, "Holiday Charity Fundraiser", new DateOnly(2025, 12, 5), "Marriott Marquis, Chicago, IL",
            "An annual charity gala supporting local community organizations through dinner, auctions, and entertainment."),
        new(5, "Spring Networking Mixer", new DateOnly(2026, 3, 22), "Rooftop Lounge, Austin, TX",
            "A casual evening of networking for professionals across industries, featuring guest speakers and interactive roundtables."),
    ];

    /// <summary>Returns all available events.</summary>
    public IReadOnlyList<EventModel> GetAllEvents() => Events;

    /// <summary>Returns a single event by its ID, or null if not found.</summary>
    public EventModel? GetEventById(int id) =>
        Events.FirstOrDefault(e => e.Id == id);

    /// <summary>
    /// Returns a paged slice of events for use with the Blazor Virtualize component's ItemsProvider.
    /// In a real application this would query a database with Skip/Take.
    /// </summary>
    public ValueTask<ItemsProviderResult<EventModel>> GetEventsAsync(ItemsProviderRequest request)
    {
        var items = Events
            .Skip(request.StartIndex)
            .Take(request.Count)
            .ToList();

        return ValueTask.FromResult(new ItemsProviderResult<EventModel>(items, Events.Count));
    }
}
