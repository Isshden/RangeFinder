namespace RangeFinder.DTO
{
    public class Point
    {
        public double Lat { get; set; }
        public double Long { get; set; }
        public Models.Point ToDomainModel()
        {
            return new Models.Point(Lat,Long);
        }
    }
}
