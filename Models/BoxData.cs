using OpenCvSharp;

namespace Expo_2026.Models
{
    public class BoxData
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public bool Found { get; set; }

        public Rect BoundingRect { get; set; }
    }
}