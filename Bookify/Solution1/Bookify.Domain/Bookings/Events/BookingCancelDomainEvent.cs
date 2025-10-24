using Bookify.Domain.Abstraction;

namespace Bookify.Domain.Bookings.Events;

public sealed record BookingCancelDomainEvent (Guid Id): IDomainEvent;