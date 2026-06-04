using HslCommunication;
using HslCommunication.Profinet.Melsec;

namespace Expo_2026.Services
{
    public class MitsubishiPLCService
    {
        private MelsecMcNet _plc;

        public bool Connect(string ip, int port)
        {
            try
            {
                _plc = new MelsecMcNet(ip, port);

                OperateResult result =
                    _plc.ConnectServer();

                return result.IsSuccess;
            }
            catch
            {
                return false;
            }
        }

        public bool WriteXYZ(
            float x,
            float y,
            float z)
        {
            try
            {
                _plc.Write("D100", (short)x);
                _plc.Write("D102", (short)y);
                _plc.Write("D104", (short)z);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public float ReadX()
        {
            return _plc.ReadInt16("D100").Content;
        }

        public float ReadY()
        {
            return _plc.ReadInt16("D102").Content;
        }

        public float ReadZ()
        {
            return _plc.ReadInt16("D104").Content;
        }

        public bool ReadTrigger()
        {
            return _plc.ReadBool("M100").Content;
        }

        public void SetVisionComplete()
        {
            _plc.Write("M101", true);
        }

        public void ResetVisionComplete()
        {
            _plc.Write("M101", false);
        }
    }
}