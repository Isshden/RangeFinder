using RangeFinder.Exceptions;

namespace RangeFinder.Models
{
    public class Point
    {
        public double Lat { get; private set; }
        public double Long { get; private set; }
        public Point(double lat, double lon) 
        {
            if (lat < -90 || lat > 90 || lon < -180 || lon > 180) throw new WrongCoordFormatException("Coordinates are not in EPSG:3857");
            Lat = lat;
            Long = lon;
        }
        public double GetDistance(Point otherPoint) 
        {
            double R = 6371;
            var lat = Deg2rad(otherPoint.Lat - Lat);
            var lng = Deg2rad(otherPoint.Long - Long);
            var h1 = Math.Sin(lat / 2) * Math.Sin(lat / 2) +
                          Math.Cos(Deg2rad(Lat)) * Math.Cos(Deg2rad(otherPoint.Lat)) *
                          Math.Sin(lng / 2) * Math.Sin(lng / 2);
            var h2 = 2 * Math.Asin(Math.Min(1, Math.Sqrt(h1)));
            return R * h2;
        }
        private double Deg2rad(double deg)
        {
            return (deg * Math.PI / 180.0);
        }
    }
}
