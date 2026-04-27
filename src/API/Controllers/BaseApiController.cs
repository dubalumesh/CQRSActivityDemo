using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        private IMessageBus? _bus;
        public IMessageBus Bus => _bus ??= HttpContext.RequestServices.GetService<IMessageBus>() ?? throw new InvalidOperationException("Wolverine service is not registered.");
    }
}
