using Expo_2026.Models;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace Expo_2026.Services
{
    public class VisionService
    {
        public BoxData ProcessImage(Bitmap bmp)
        {
            Mat src = BitmapConverter.ToMat(bmp);

            Mat gray = new Mat();
            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);

            Mat thresh = new Mat();

            Cv2.Threshold(
                gray,
                thresh,
                100,
                255,
                ThresholdTypes.Binary);

            OpenCvSharp.Point[][] contours;
            HierarchyIndex[] hierarchy;

            Cv2.FindContours(
                thresh,
                out contours,
                out hierarchy,
                RetrievalModes.External,
                ContourApproximationModes.ApproxSimple);

            if (contours.Length == 0)
            {
                return new BoxData()
                {
                    Found = false
                };
            }

            Rect rect =
                Cv2.BoundingRect(contours[0]);

            return new BoxData()
            {
                X = rect.X,
                Y = rect.Y,
                Z = 150,
                Found = true
            };
        }
    }
}