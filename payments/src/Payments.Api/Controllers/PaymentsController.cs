using Microsoft.AspNetCore.Mvc;

namespace Payments.Api.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentsController : ControllerBase
    {
        [HttpPost("authorize")]
        public IActionResult Authorize() => Ok(new { paymentId = Guid.NewGuid(), status = "authorized" });
    }
}
