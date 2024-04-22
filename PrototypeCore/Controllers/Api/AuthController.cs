using EFC.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EFC.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IConfiguration configuration) : ControllerBase
    {
        private const string ApiPasswordConfigKey = "MotorControlApi:LoginPassword";

        [HttpPost]
        public ActionResult<LoginResult> Login([FromBody] LoginInfo loginInfo)
        {
            var apiPassword = configuration.GetValue<string>(ApiPasswordConfigKey);
            if (loginInfo == null || loginInfo.Password == null || apiPassword != loginInfo.Password)
                return new LoginResult(false, null);

            return new LoginResult(true, "dummy token");
        }
    }
}
