using Microsoft.AspNetCore.Mvc;

namespace EFC.Controllers;

public class LoginPageController(IConfiguration configuration) : Controller
{
    const string AllowGuestsConfigKey = "MotorControlApi:AllowGuests";
    const string ApiUrlConfigKey = "MotorControlApi:BaseUrl";

    public IActionResult Index()
    {
        ViewBag.AllowGuests = configuration.GetValue<bool>(AllowGuestsConfigKey);
        ViewBag.ApiUrl = configuration.GetValue<string>(ApiUrlConfigKey);
        return View();
    }
}
