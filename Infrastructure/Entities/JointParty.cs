using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Infrastructure.Entities
{
    public class JointParty : Party
    {
        // People who are members of this joint party (many-to-many navigation)
        private readonly List<Person> _people = [];
        public IReadOnlyCollection<Person> People => _people.AsReadOnly();

        // Parameterless ctor for EF
        private JointParty() : base() { }

        // Domain ctor: create a joint party from given people
        public JointParty(IEnumerable<Person> people) : base()
        {
            ArgumentNullException.ThrowIfNull(people);
            var list = people.ToList();
            if (list.Count < 2) throw new ArgumentException("A joint party must contain at least two people.", nameof(people));
            _people.AddRange(list);
        }

        public override string Name => _people != null && _people.Count != 0
            ? string.Join(" and ", _people.Select(p => p.Name))
            : "Joint Party";
    }
}
