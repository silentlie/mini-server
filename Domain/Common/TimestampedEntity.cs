using System;

namespace Domain.Common
{
    /// <summary>
    /// Base class providing CreatedAt and UpdatedAt timestamp behavior.
    /// Derived domain entities can inherit this to avoid repeating timestamp members.
    /// </summary>
    public abstract class TimestampedEntity
    {
        public DateTime CreatedAt { get; private init; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

        protected TimestampedEntity()
        {
            // Ensure UpdatedAt starts equal to CreatedAt
            UpdatedAt = CreatedAt;
        }

        /// <summary>
        /// Helper to update the UpdatedAt timestamp to now.
        /// </summary>
        public void Touch() => UpdatedAt = DateTime.UtcNow;
    }
}
