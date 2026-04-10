namespace CalculateDistance;

public class CalculatorDistance
{
    /// <summary>
    /// Метод, вычисляющий расстояние от одной точки на карте до второй в километрах по формуле гаверсинусов.
    /// </summary>
    /// <param name="lat1">Широта первых координат</param>
    /// <param name="lon1">Долгота Первых координат</param>
    /// <param name="lat2">Широта вторых координат</param>
    /// <param name="lon2">Широта первых координат</param>
    /// <returns></returns>
    public double CalculateDistanceKm(
        double lat1, double lon1,
        double lat2, double lon2)
    {
        const double earthRadius = 6371.0;

        var (f1, f2, lf, dl) = ConvertDegreeToRadians(lat1, lon1, lat2, lon2);

        // Формула гаверсинусов
        var a = Math.Sin(lf / 2) * Math.Sin(lf / 2) +
                Math.Cos(f1) * Math.Cos(f2) *
                Math.Sin(dl / 2) * Math.Sin(dl / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        var d = earthRadius * c;

        return d;
        
        (double f1, double f2, double lf, double dl) ConvertDegreeToRadians(double lat1, double lon1, double lat2,
            double lon2)
        {
            var f1 = lat1 * Math.PI / 180.0;
            var f2 = lat2 * Math.PI / 180.0;
            var lf = (lat2 - lat1) * Math.PI / 180.0;
            var dl = (lon2 - lon1) * Math.PI / 180.0;
        
            return (f1, f2, lf, dl);
        }
    }
}