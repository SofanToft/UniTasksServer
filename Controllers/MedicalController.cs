using Microsoft.AspNetCore.Mvc;
using Server.Models;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicalController : ControllerBase
{
    [HttpPost("convert")]
    public ActionResult<MedicalConversion> Convert([FromBody] MedicalConversion conversion)
    {
        var conversions = new Dictionary<string, double>
        {
            { "kg_to_g", 1000 },
            { "g_to_kg", 0.001 },
            { "kg_to_lb", 2.20462 },
            { "lb_to_kg", 0.453592 },
            { "g_to_mg", 1000 },
            { "mg_to_g", 0.001 },
            { "l_to_ml", 1000 },
            { "ml_to_l", 0.001 },
            { "m_to_cm", 100 },
            { "cm_to_m", 0.01 },
            { "cm_to_mm", 10 },
            { "mm_to_cm", 0.1 },
        };

        string key = $"{conversion.FromUnit}_to_{conversion.ToUnit}".ToLower();

        if (key == "c_to_f")
        {
            conversion.Result = (conversion.Value * 9 / 5) + 32;
            conversion.Formula = $"({conversion.Value} × 9/5) + 32";
        }
        else if (key == "f_to_c")
        {
            conversion.Result = (conversion.Value - 32) * 5 / 9;
            conversion.Formula = $"({conversion.Value} - 32) × 5/9";
        }
        else if (conversions.TryGetValue(key, out double factor) && factor > 0)
        {
            conversion.Result = conversion.Value * factor;
            conversion.Formula = $"{conversion.Value} × {factor}";
        }
        else
        {
            return BadRequest("تحويل غير مدعوم");
        }

        return Ok(conversion);
    }
}
