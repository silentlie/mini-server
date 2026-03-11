using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;

namespace Infrastructure.Entities
{

    public abstract class Party : TimestampedEntity
    {
        // Immutable identity properties. Provide safe defaults; EF will override when materializing.
        public Guid Id { get; private init; } = Guid.NewGuid();

        // Display name is computed by derived types (Person, Organization, JointParty).
        // It's NotMapped because it's a runtime convenience for UI; not used for searching/indexing.
        [NotMapped]
        public abstract string Name { get; }

        // CreatedAt/UpdatedAt are provided by TimestampedEntity

        // Accounts owned by this party (User or Organization)
        public ICollection<Account> Accounts { get; private init; } = [];

        // Protected ctor for EF
        protected Party()
        {
        }

        // Domain constructor for derived types. No Name here; derived classes compute Name from their fields.
    }
}
