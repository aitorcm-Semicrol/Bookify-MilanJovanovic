using Bookify.Domain.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookify.Domain.Users;

public sealed class User : Entity
{
    private User(
        Guid id,
        FirstName firstName,
        LastName lastName,
        Email email) : base(id)
    {
        this.firstName = firstName;
        this.lastName = lastName;
        this.email = email;
    }

    public FirstName firstName { get; private set; }
    public LastName lastName { get; private set; }
    public Email email { get; private set; }

    public static User CreateUser(
        Guid id,
        FirstName firstName,
        LastName lastName,
        Email email)
    {
        var user = new User(id, firstName, lastName, email);
        user.RaiseDomainEvent(new Events.UserCreatedDomainEvent(user.Id));

        return user;
    }
}