namespace Bookify.Domain.Apartments;

public sealed record Address(
     string Description,
     string Country,
     string State,
     string ZipCode,
     string City,
     string Street
);
