namespace EFC.Services;

[Serializable]
public class EngineMessageException : Exception
{
    public string keyword = string.Empty;

    public static EngineMessageException Offline(string message)
    {
        return new EngineMessageException(message)
        {
            keyword = "offline"
        };
    }

    public string ToMotorErrorMessage()
    {
        return $"\"MotorError\": {new MotorError(keyword, Message).JsonSerialize()}";
    }

    public EngineMessageException(string message) : base(message) { }
    public EngineMessageException(string message, Exception inner) : base(message, inner) { }
}

[Flags]
public enum EngineStatus
{
    Stopped = 0,
    Running = 1,
    Reverse = 2,
    Fault = 4,
    Accelerating = 8,
    Decelerating = 10,
    DcBreaking = 14
}

public enum EngineModel {
    VegaDrive = 7
}

public enum EngineVersion {
    Version_1_0_E = 313045,
    Version_5_0_E = 353045        
}

public interface IEngine
{
    EngineStatus Status();
    void Start();
    void Stop();
    void Reverse();
    void Reset();
	void EmergencyStop();
	float GetFrequency();
	void SetFrequency(float frequency);

    EngineModel GetInverterModel();
    EngineVersion GetInverterVersion();
}
