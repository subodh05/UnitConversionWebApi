namespace UnitConversionWebApi.Models
{
    public class UnitDefinition
    {
        public string Name { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        public UnitCategory Category { get; set; }
        // Factor to convert from this unit to category base unit (e.g., meters for length, kilograms for mass)
        public double FactorToBase { get; set; }
        // Offset applied when converting to base (used for temperatures)
        public double OffsetToBase { get; set; }
    }
}
