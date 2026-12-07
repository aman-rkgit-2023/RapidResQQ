namespace RapidResQ.API.Services
{
    public class DistanceCalculationService : IDistanceCalculationService
    {
        public double CalculateDistanceInKm(
            double latitude1,
            double longitude1,
            double latitude2,
            double longitude2)
        {
            const double earthRadiusKm = 6371.0;

            double lat1Radians = DegreesToRadians(latitude1);
            double lat2Radians = DegreesToRadians(latitude2);

            double deltaLatitude =
                DegreesToRadians(latitude2 - latitude1);

            double deltaLongitude =
                DegreesToRadians(longitude2 - longitude1);

            double a =
                Math.Sin(deltaLatitude / 2) *
                Math.Sin(deltaLatitude / 2) +
                Math.Cos(lat1Radians) *
                Math.Cos(lat2Radians) *
                Math.Sin(deltaLongitude / 2) *
                Math.Sin(deltaLongitude / 2);

            double c =
                2 * Math.Atan2(
                    Math.Sqrt(a),
                    Math.Sqrt(1 - a));

            return earthRadiusKm * c;
        }

        private double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }
    }
}