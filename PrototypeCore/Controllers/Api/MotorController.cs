using EFC.Dto;
using EFC.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EFC.Controllers.Api;

[Route("api/motor")]
public class MotorController : ControllerBase
{
    readonly EngineManager engineManager;
    readonly IEngine engine;

    public MotorController()
    {
        engineManager = EngineManager.Create();
        engine = engineManager.GetEngine();
    }

    [HttpGet]
    [Route("status")]
    public IActionResult Status()
    {
        try
        {
            return Ok(engine.Status().ToString());
        }
        catch (EngineMessageException ex)
        {
            if (ex.keyword == "offline")
                return Ok("offline");
            else
                return Ok(ex.ToMotorErrorMessage());
        }
    }

    [HttpPost]
    [Route("start")]
    public IActionResult Start()
    {
        try
        {
            engine.Start();
            return Ok();
        }
        catch (EngineMessageException ex)
        {
            return Ok(ex.ToMotorErrorMessage());
        }
    }

    [HttpPost]
    [Route("stop")]
    public IActionResult Stop()
    {
        try
        {
            engine.Stop();
            return Ok();
        }
        catch (EngineMessageException ex)
        {
            return Ok(ex.ToMotorErrorMessage());
        }
    }

    [HttpPost]
    [Route("reverse")]
    public IActionResult Reverse()
    {
        try
        {
            engine.Reverse();
            return Ok();
        }
        catch (EngineMessageException ex)
        {
            return Ok(ex.ToMotorErrorMessage());
        }
    }

    [HttpPost]
    [Route("reset")]
    public IActionResult Reset()
    {
        try
        {
            engine.Reset();
            return Ok();
        }
        catch (EngineMessageException ex)
        {
            return Ok(ex.ToMotorErrorMessage());
        }
    }

    [HttpPost]
    [Route("emergencystop")]
    public IActionResult EmergencyStop()
    {
        try
        {
            engine.EmergencyStop();
            return Ok();
        }
        catch (EngineMessageException ex)
        {
            return Ok(ex.ToMotorErrorMessage());
        }
    }

    [HttpGet]
    [Route("frequency")]
    public IActionResult GetFrequency()
    {
        try
        {
            return Ok(engine.GetFrequency());
        }
        catch (EngineMessageException ex)
        {
            return Ok(ex.ToMotorErrorMessage());
        }
    }

    [HttpPost]
    [Route("frequency")]
    public IActionResult SetFrequency([FromBody] Metric frequency)
    {
        try
        {
            // log input
            Logger.Log(JsonConvert.SerializeObject(frequency));
            engineManager.SetFrequency(frequency.Value);
            return Ok();
        }
        catch (EngineMessageException ex)
        {
            return Ok(ex.ToMotorErrorMessage());
        }
    }

    [HttpGet]
    [Route("rpm")]
    public IActionResult GetRpmReading()
    {
        return Ok(engineManager.GetRpmReading());
    }

    [HttpPost]
    [Route("rpm")]
    public IActionResult SetRpmReading([FromBody] Metric rpm)
    {
        engineManager.SetRpmReading(rpm.Value);
        return Ok();
    }

    [HttpGet]
    [Route("getrpmtarget")]
    public IActionResult GetRpmTarget()
    {
        try
        {
            return Ok(engineManager.GetRpmTarget());
        }
        catch (Exception ex)
        {
            return Ok((new MotorError("invalid", ex.Message)).JsonSerialize());
        }
    }

    [HttpPost]
    [Route("setrpmtarget")]
    public IActionResult SetRpmTarget(float rpm)
    {
        engineManager.SetRpmTarget(rpm);
        return Ok();
    }
}
