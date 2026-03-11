using System;
using System.Collections.Generic;

namespace Infrastructure.Entities
{
    public class Organization : Party
    {
        public required string LegalName { get; init; }
        public string? LegalIdentifier { get; init; }

        public ICollection<OrganizationMember> Members { get; private init; } = [];

        private Organization() : base() { }

        public Organization(string legalName, string? legalIdentifier = null) : base()
        {
            LegalName = legalName ?? throw new ArgumentNullException(nameof(legalName));
            LegalIdentifier = legalIdentifier;
        }

        public override string Name => LegalName;
    }
}
