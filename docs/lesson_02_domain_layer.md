# 02 Domain Layer
 
The Domain Layer should cover the majority of the logic and rules of the business part of the application.

This layer must contain:

- Entities
- Value Objects
- Domain Events
- Domain services
- Interfaces
- Exceptions
- Enums

## The exercise

This exercise uses this entities and relationships

```mermaid
erDiagram
    
    User ||--o{ Booking : makes
    Apartment ||--o{ Booking : has
    User ||--o{ Review : writes
    Apartment ||--o{ Review : receives


    User {
        Id Guid
        FirstName String
        LastName String
        Email String
    }

    Apartment {
        Id Guid
        Name String
        Description String
        Address Address
        Price Money
        CleaningFee Money
        Amenities Int[]
        LastBookedOnUtc DateTime
    }

    Booking {
        Id Guid
        ApartmentId Guid
        UserId Guid
        Start Date
        End Date
        PriceForPeriod Money
        CleaningFee Money
        AmenitiesUpCharge Money
        TotalPrice Money
        Status Int
        CreatedOnUtc DateTime
        ConfirmedOnUtc DateTime
        RejectedOnUtc DateTime
        CompletedOnUtc DateTime
        CancelledOnUtc DateTime
    }

    Review {
        Id Guid
        ApartmentId Guid
        UserId Guid
        Rating Int
        Comment String
        CreatedOnUtc DateTime
    }
```

### How to

First step is to create the Domain project inside our solution in our source folder, that would be Bookify/src/Bookify.Domain in this exercise.

Secondly, we must create the entities, there are several ways to do it, in this case we are going to group the entities with the function they perform in our application.