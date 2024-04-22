namespace EFC.Services;

public class EngineManager
{
    public enum FeedbackModes
    {
        FixedFrequency,
        FixedRPM
    }

    static EngineManager? instance;
    private readonly IEngine engine;

    float last_rpm = 0;
    FeedbackModes _feedback_mode = FeedbackModes.FixedFrequency;
    float rpm_target;

    public static EngineManager Create()
    {
        instance ??= new EngineManager(new Inverters.VegaDrive_15P0087B5("/dev/ttyUSB0", 1));
        return instance;
    }

    EngineManager(IEngine engine)
    {
        this.engine = engine;
    }

    public IEngine GetEngine()
    {
        return engine;
    }

    public FeedbackModes FeedbackMode => _feedback_mode;

    public void SetFrequency(float frequency)
    {
        var prev_feedback_mode = FeedbackMode;
        _feedback_mode = FeedbackModes.FixedFrequency;
        try
        {
            engine.SetFrequency(frequency);
        }
        catch (EngineMessageException)
        {
            _feedback_mode = prev_feedback_mode;
            throw;
        }
    }

    public float GetRpmReading()
    {
        return last_rpm;
    }

    public void SetRpmReading(float rpm)
    {
        last_rpm = rpm;

        // Control
        if (engine.Status () == EngineStatus.Running &&
            rpm > 10) {
            if (rpm < rpm_target - 15)
                engine.SetFrequency (engine.GetFrequency () + 0.1f);
            else if (rpm > rpm_target + 15)
                engine.SetFrequency (engine.GetFrequency () - 0.1f);
        }
    }

    public float GetRpmTarget()
    {
        if (FeedbackMode != FeedbackModes.FixedRPM)
            throw new Exception("Not on fixed RPM mode");
        return rpm_target;
    }

    public void SetRpmTarget(float rpm)
    {
        _feedback_mode = FeedbackModes.FixedRPM;
        rpm_target = rpm;
    }
}
