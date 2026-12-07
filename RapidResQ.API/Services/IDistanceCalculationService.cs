namespace RapidResQ.API.Services
{
    public interface IDistanceCalculationService
    {
        double CalculateDistanceInKm(
            double latitude1,
            double longitude1,
            double latitude2,
            double longitude2);
    }
}