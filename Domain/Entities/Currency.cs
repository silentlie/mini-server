using System;

namespace Domain.Entities
{
    public record Currency
    {
        // ISO 4217 code, e.g. USD, EUR
        // Use private init and provide domain ctor; keep a parameterless ctor for EF/serializers.
        public string Code { get; private init; } = null!;
        public string Name { get; private init; } = null!;
        public string? Symbol { get; private init; }
        public byte DecimalPlaces { get; private init; } = 2;

        private Currency() { }

        public Currency(string code, string name, string? symbol = null, byte decimalPlaces = 2)
        {
            ArgumentNullException.ThrowIfNull(code);
            ArgumentNullException.ThrowIfNull(name);

            Code = code;
            Name = name;
            Symbol = symbol;
            DecimalPlaces = decimalPlaces;
        }
    }
}
