using UnitConversionWebApi.Models;

namespace UnitConversionWebApi.Services
{
    public interface IUnitConversionService
    {
        ConversionResponse Convert(double value, string from, string to);
        IEnumerable<UnitDefinition> GetUnits();
        bool TryGetUnit(string key, out UnitDefinition? unit);
    }
}
