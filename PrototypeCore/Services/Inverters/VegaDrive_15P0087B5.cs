using EFC.DataAccess;
using System.IO.Ports;

namespace EFC.Services.Inverters;

public class VegaDrive_15P0087B5(string port, byte address) : IEngine
{
    private readonly string port = port;
    private readonly byte address = address;

    public short ReadRegister(ushort reg)
    {
        Modbus link = new();
        bool ret = link.Open(port, 9600, 8, Parity.None, StopBits.Two);
        if (!ret) throw EngineMessageException.Offline(
            $"Opening port {port} failed: " + link.modbusStatus);
        short[] val = new short[1];
        ret = link.SendFc3(address, reg, 1, ref val);
        if (!ret) throw new EngineMessageException(
            $"Read from register 0x{reg:x} failed: " + link.modbusStatus);
        link.Close();
        return val[0];
    }

    public bool WriteRegister(ushort reg, short value)
    {
        Modbus link = new();
			bool ret = link.Open(port, 9600, 8, Parity.None, StopBits.Two);
			if (!ret) throw EngineMessageException.Offline(
            $"Opening port {port} failed: " + link.modbusStatus);
        short[] val = [value];
			Logger.Log(
            $"Writing 0x{value:x} to register 0x{reg:x} to address 0x{address:x}");
        ret = link.SendFc16(address, reg, 1, val);
        if (!ret) throw new EngineMessageException(
            $"Writing 0x{value:x} to register 0x{reg:x} failed: " + link.modbusStatus);
        link.Close();
			return ret;
    }

    public void EmergencyStop()
    {
        WriteRegister(0x6, 0x10);
    }

    public void Reset()
    {
        WriteRegister(0x6, 0x8);
    }

    public void Reverse()
    {
        WriteRegister(0x6, 0x4);
    }

    public void Start()
    {
        WriteRegister(0x6, 0x2);
    }

    public EngineStatus Status()
    {
        short s = ReadRegister(0x6);
        return s switch
        {
            0x1 => EngineStatus.Stopped,
            0x2 => EngineStatus.Running,
            0x4 => EngineStatus.Reverse,
            _ => throw new EngineMessageException(
                $"The inverter responded with unknown status code {s} in register 0x6"),
        };
    }

    public void Stop()
    {
        WriteRegister(0x6, 0x1);
    }

		public float GetFrequency()
		{
			return Convert.ToSingle (ReadRegister (0x5)) / 100.0f;
		}

		public void SetFrequency(float frequency)
		{
			WriteRegister (0x5, Convert.ToInt16 (frequency * 100));
		}

    public EngineModel GetInverterModel() {
        short model = ReadRegister(0x00);
        return model switch
        {
            7 => EngineModel.VegaDrive,
            _ => throw new EngineMessageException($"The inverter responded with unknown model code {model} in register 0x0"),
        };
    }

    public EngineVersion GetInverterVersion() {
        short version = ReadRegister(0x03);
        return version switch
        {
            // Return values in the manual are bonkers.
            1 => EngineVersion.Version_1_0_E,
            5 => EngineVersion.Version_5_0_E,
            _ => throw new EngineMessageException($"The inverter responded with unknown version code {version} in register 0x03"),
        };
    }
}
