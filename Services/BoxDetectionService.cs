using OpenCvSharp;

namespace Expo_2026.Services
{
    public class BoxDetectionService
    {
        public Rect DetectBox(Mat src)
        {
            Mat gray = new Mat();

            Cv2.CvtColor(
                src,
                gray,
                ColorConversionCodes.BGR2GRAY);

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
                return new Rect();

            double maxArea = 0;
            int maxIndex = -1;

            for (int i = 0; i < contours.Length; i++)
            {
                double area =
                    Cv2.ContourArea(contours[i]);

                if (area > maxArea)
                {
                    maxArea = area;
                    maxIndex = i;
                }
            }

            if (maxIndex < 0)
                return new Rect();

            return Cv2.BoundingRect(
                contours[maxIndex]);
        }
    }
}