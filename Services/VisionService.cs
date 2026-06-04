using Expo_2026.Models;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace Expo_2026.Services
{
    public class VisionService
    {
        private readonly BoxDetectionService _boxDetection;

        public VisionService()
        {
            _boxDetection =
                new BoxDetectionService();
        }

        public BoxData ProcessImage(Bitmap bmp)
        {
            Mat src =
                BitmapConverter.ToMat(bmp);

            Rect rect =
                _boxDetection.DetectBox(src);

            if (rect.Width == 0)
            {
                return new BoxData()
                {
                    Found = false
                };
            }

            return new BoxData()
            {
                Found = true,

                X = rect.X,
                Y = rect.Y,
                Z = rect.Height,

                BoundingRect = rect
            };
        }
    }
}