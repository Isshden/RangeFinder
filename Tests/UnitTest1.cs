using RangeFinder.Exceptions;

namespace Tests
{
    public class UnitTest1
    {
        [Fact]
        public void IsDistanceFromMoscowToSPB634km()
        {
            var MoscowCoords = new RangeFinder.Models.Point(55.7522, 37.6156);
            var SpbCoords = new RangeFinder.Models.Point(59.9386, 30.3141);

            var distance = MoscowCoords.GetDistance(SpbCoords);

            Assert.Equal(634.0, Math.Round(distance, 0));
        }
        [Fact]
        public void WrongCoordsThrowError()
        {
            Assert.Throws<WrongCoordFormatException>(CreateWrongTestPoint);
        }
        private void CreateWrongTestPoint() 
        {
            new RangeFinder.Models.Point(413109.45, 6179368.47);
        }
    }
}