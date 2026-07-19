using Microsoft.AspNetCore.Mvc;
using UnitConversionWebApi.Models;
using UnitConversionWebApi.Services;

namespace UnitConversionWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConversionController : ControllerBase
    {
        private readonly IUnitConversionService _service;

        public ConversionController(IUnitConversionService service)
        {
            _service = service;
        }

        // POST api/conversion
        [HttpPost]
        public IActionResult Post([FromBody] ConversionRequest request)
        {
            if (request == null)
                return BadRequest("Request body required.");

            if (string.IsNullOrWhiteSpace(request.From) || string.IsNullOrWhiteSpace(request.To))
                return BadRequest("From and To units are required.");

            try
            {
                var res = _service.Convert(request.Value, request.From, request.To);
                return Ok(res);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET api/conversion/units
        [HttpGet("units")]
        public IActionResult Units()
        {
            var units = _service.GetUnits()
                .Select(u => new { u.Name, u.Symbol, Category = u.Category.ToString() })
                .OrderBy(u => u.Category)
                .ThenBy(u => u.Name);

            return Ok(units);
        }
    }
}
