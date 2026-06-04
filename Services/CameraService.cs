using Basler.Pylon;

namespace Expo_2026.Services
{
    public class CameraService
    {
        private Camera _camera;

        public bool Connect()
        {
            try
            {
                _camera = new Camera();

                _camera.Open();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public Bitmap CaptureImage()
        {
            IGrabResult result =
                _camera.StreamGrabber.GrabOne(5000);

            if (result.GrabSucceeded)
            {
                Bitmap bitmap =
                    new Bitmap(result.Width, result.Height);

                return bitmap;
            }

            return null;
        }

        public void Disconnect()
        {
            if (_camera != null)
            {
                _camera.Close();
            }
        }
    }
}