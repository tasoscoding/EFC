using Newtonsoft.Json;

namespace EFC.Services;

[Serializable]
public class MotorError(string keyword, string description)
{
    public string keyword = keyword;
    public string description = description;

    public string JsonSerialize()
    {
        return JsonConvert.SerializeObject(this);
    }
}
