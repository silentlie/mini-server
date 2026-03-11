using System;
using System.Collections.Generic;

namespace Infrastructure.Entities
{
    public class Person : Party
    {
        public string FirstName { get; private set; } = null!;
        public string LastName { get; private set; } = null!;

        public string Email { get; private set; } = null!;
        public string Phone { get; private set; } = null!;
        public ICollection<OrganizationMember> Memberships { get; private init; } = [];
        // Many-to-many: the joint parties this person is a member of.
        public ICollection<JointParty> JointParties { get; private init; } = [];

        private Person() : base()
        {
        }

        public Person(string firstName, string lastName, string email, string phone) : base()
        {
            ArgumentNullException.ThrowIfNull(firstName);
            ArgumentNullException.ThrowIfNull(lastName);
            ArgumentNullException.ThrowIfNull(email);

            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
        }

        public override string Name => $"{FirstName} {LastName}";
    }
}
