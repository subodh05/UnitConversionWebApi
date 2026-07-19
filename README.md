# Unit Conversion API

This solution extends the existing UnitConversionWebApi project with a small ASP.NET Core Web API that converts numerical values between different units of measurement.

Supported categories (minimum):
- Length (meter, kilometer, centimeter, millimeter, inch, foot, yard, mile)
- Temperature (Kelvin, Celsius, Fahrenheit)
- Mass / Weight (kilogram, gram, milligram, pound, ounce, ton)

Design notes
- Units are currently hardcoded in UnitConversionWebApi/Services/UnitConversionService.cs.
- Length and mass conversions use a base unit and multiplicative factors.
- Temperature conversions use Kelvin as the base and include offsets.
- The design is intentionally simple; the UnitConversionService exposes a small API and can be extended to load many units from configuration or a database in future.

Run locally
1. Using Visual Studio 2026: open `UnitConversionWebApi.slnx` and run the project.
2. Using dotnet CLI:
   - Navigate to the project folder: `cd UnitConversionWebApi`
   - Restore and run: `dotnet run`

API
- POST /api/conversion
  Body: { "value": 100, "from": "C", "to": "F" }
  Response: { "originalValue":100, "from":"C", "convertedValue":212, "to":"F", "category":"Temperature" }

- GET /api/conversion/units
  Returns a list of supported units with name, symbol and category.

Examples (curl)
- Convert 1 meter to feet:
  curl -s -X POST "https://localhost:5001/api/conversion" -H "Content-Type: application/json" -d "{\"value\":1,\"from\":\"m\",\"to\":\"ft\"}"

- List units:
  curl -s "https://localhost:5001/api/conversion/units"

Notes
- This project is a minimal, team-friendly structure: services are registered in DI and controllers are attribute routed. Unit data is centralized in one service for now.
- Do NOT mention any company names in code or documentation.

