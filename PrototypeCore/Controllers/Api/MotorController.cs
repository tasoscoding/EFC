using EFC.Services;
using Microsoft.AspNetCore.Mvc;

namespace EFC.Controllers.Api;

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
    [Route("api/motor/status")]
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
    [Route("api/motor/start")]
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
    [Route("api/motor/stop")]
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
    [Route("api/motor/reverse")]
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
    [Route("api/motor/reset")]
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
    [Route("api/motor/emergencystop")]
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
    [Route("api/motor/getfrequency")]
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
    [Route("api/motor/setfrequency")]
    public IActionResult SetFrequency(float frequency)
    {
        try
        {
            engineManager.SetFrequency(frequency);
            return Ok();
        }
        catch (EngineMessageException ex)
        {
            return Ok(ex.ToMotorErrorMessage());
        }
    }

    [HttpGet]
    [Route("api/motor/getrpmreading")]
    public IActionResult GetRpmReading()
    {
        return Ok(engineManager.GetRpmReading());
    }

    [HttpPost]
    [Route("api/motor/setrpmreading")]
    public IActionResult SetRpmReading(float rpm)
    {
        engineManager.SetRpmReading(rpm);
        return Ok();
    }

    [HttpGet]
    [Route("api/motor/getrpmtarget")]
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
    [Route("api/motor/setrpmtarget")]
    public IActionResult SetRpmTarget(float rpm)
    {
        engineManager.SetRpmTarget(rpm);
        return Ok();
    }
}
