using System.Globalization;
using UnitConversionWebApi.Models;

namespace UnitConversionWebApi.Services
{
    public class UnitConversionService : IUnitConversionService
    {
        private readonly Dictionary<string, UnitDefinition> _units = new(StringComparer.OrdinalIgnoreCase);

        public UnitConversionService()
        {
            // Length - base unit: meter
            Add(new UnitDefinition { Name = "meter", Symbol = "m", Category = UnitCategory.Length, FactorToBase = 1.0 });
            Add(new UnitDefinition { Name = "kilometer", Symbol = "km", Category = UnitCategory.Length, FactorToBase = 1000.0 });
            Add(new UnitDefinition { Name = "centimeter", Symbol = "cm", Category = UnitCategory.Length, FactorToBase = 0.01 });
            Add(new UnitDefinition { Name = "millimeter", Symbol = "mm", Category = UnitCategory.Length, FactorToBase = 0.001 });
            Add(new UnitDefinition { Name = "inch", Symbol = "in", Category = UnitCategory.Length, FactorToBase = 0.0254 });
            Add(new UnitDefinition { Name = "foot", Symbol = "ft", Category = UnitCategory.Length, FactorToBase = 0.3048 });
            Add(new UnitDefinition { Name = "yard", Symbol = "yd", Category = UnitCategory.Length, FactorToBase = 0.9144 });
            Add(new UnitDefinition { Name = "mile", Symbol = "mi", Category = UnitCategory.Length, FactorToBase = 1609.344 });

            // Mass - base unit: kilogram
            Add(new UnitDefinition { Name = "kilogram", Symbol = "kg", Category = UnitCategory.Mass, FactorToBase = 1.0 });
            Add(new UnitDefinition { Name = "gram", Symbol = "g", Category = UnitCategory.Mass, FactorToBase = 0.001 });
            Add(new UnitDefinition { Name = "milligram", Symbol = "mg", Category = UnitCategory.Mass, FactorToBase = 0.000001 });
            Add(new UnitDefinition { Name = "pound", Symbol = "lb", Category = UnitCategory.Mass, FactorToBase = 0.45359237 });
            Add(new UnitDefinition { Name = "ounce", Symbol = "oz", Category = UnitCategory.Mass, FactorToBase = 0.028349523125 });
            Add(new UnitDefinition { Name = "ton", Symbol = "t", Category = UnitCategory.Mass, FactorToBase = 1000.0 });

            // Temperature - base unit: Kelvin (special handling)
            // For temperatures we use FactorToBase and OffsetToBase such that: base = value * FactorToBase + OffsetToBase
            Add(new UnitDefinition { Name = "kelvin", Symbol = "K", Category = UnitCategory.Temperature, FactorToBase = 1.0, OffsetToBase = 0.0 });
            Add(new UnitDefinition { Name = "celsius", Symbol = "C", Category = UnitCategory.Temperature, FactorToBase = 1.0, OffsetToBase = 273.15 });
            // Fahrenheit to Kelvin: (F - 32) * 5/9 + 273.15 -> FactorToBase = 5/9, OffsetToBase = -32 * 5/9 + 273.15
            Add(new UnitDefinition { Name = "fahrenheit", Symbol = "F", Category = UnitCategory.Temperature, FactorToBase = 5.0/9.0, OffsetToBase = -32.0 * (5.0/9.0) + 273.15 });
        }

        private void Add(UnitDefinition u)
        {
            _units[u.Symbol] = u;
            _units[u.Name] = u;
        }

        public IEnumerable<UnitDefinition> GetUnits()
        {
            // return distinct definitions
            return _units.Values.Distinct();
        }

        public bool TryGetUnit(string key, out UnitDefinition? unit)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                unit = null;
                return false;
            }

            return _units.TryGetValue(key.Trim(), out unit);
        }

        public ConversionResponse Convert(double value, string from, string to)
        {
            if (!TryGetUnit(from, out var uFrom))
                throw new ArgumentException($"Unknown unit: {from}", nameof(from));
            if (!TryGetUnit(to, out var uTo))
                throw new ArgumentException($"Unknown unit: {to}", nameof(to));

            if (uFrom.Category != uTo.Category)
                throw new InvalidOperationException("Cannot convert between different unit categories.");

            double result;

            if (uFrom.Category == UnitCategory.Temperature)
            {
                // Convert from source to Kelvin using base formula: base = value * factor + offset
                double baseValue = value * uFrom.FactorToBase + uFrom.OffsetToBase;
                // Convert Kelvin to target: target = (base - offsetToBase) / factorToBase
                result = (baseValue - uTo.OffsetToBase) / uTo.FactorToBase;
            }
            else
            {
                // Convert to base (e.g., meters, kilograms)
                double baseValue = value * uFrom.FactorToBase;
                // Convert base to target
                result = baseValue / uTo.FactorToBase;
            }

            return new ConversionResponse
            {
                OriginalValue = value,
                From = uFrom.Symbol,
                ConvertedValue = Math.Round(result, 8),
                To = uTo.Symbol,
                Category = uFrom.Category.ToString()
            };
        }
    }
}
