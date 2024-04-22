using Microsoft.AspNetCore.Mvc;

namespace EFC.Controllers;

public class MotorInterfaceController(IConfiguration configuration) : Controller
{
    const string ApiUrlConfigKey = "MotorControlApi:BaseUrl";

    public IActionResult Index()
    {
        ViewBag.ApiUrl = configuration.GetValue<string>(ApiUrlConfigKey);
        return View();
    }
}
