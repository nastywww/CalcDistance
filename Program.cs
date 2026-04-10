using System.Globalization;
using System.Text;
using CalculateDistance;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Калькулятор расстояния между точками ===\n");

// Последовательный ввод с валидацией
var lat1 = ReadCoordinate("широта первой точки", -90, 90);
var lon1 = ReadCoordinate("долгота первой точки", -180, 180);
var lat2 = ReadCoordinate("широта второй точки", -90, 90);
var lon2 = ReadCoordinate("долгота второй точки", -180, 180);

var calculatorDistance = new CalculatorDistance();
var result = calculatorDistance.CalculateDistanceKm(lat1, lon1, lat2, lon2);
Console.WriteLine($"Расстояние между точек: {result} км.");
    


static double ReadCoordinate(string description, double min, double max)
{
    while (true)
    {
        Console.Write($"Введите {description} (в диапазоне: {min}..{max}): ");
        var input = Console.ReadLine()?.Trim();

        if (input is null)
        {
            Console.WriteLine("Конец.");
            Environment.Exit(0);
        }

        if (string.IsNullOrWhiteSpace(input))
        {
            continue;
        }

        var normalized = input.Replace(',', '.');

        if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
        {
            if (value >= min && value <= max) return value;
            
            Console.WriteLine($"Значение: {description} должно быть в диапазоне: [{min}, {max}].\n");
        }
        else
        {
            Console.WriteLine($"Некорректный формат числа: {normalized}. Пример: 55.7558 или 55,7558.\n");
        }
    }
}