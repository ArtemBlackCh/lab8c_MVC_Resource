using System.Globalization;

namespace MVC_Resource;

public class ControllerResource
{
    private readonly ResourceEfficiency model = new ResourceEfficiency();

    public double Calculate(string benefitsText, string costText)
    {
        model.Benefits = ParseNumber(benefitsText, "Вигоди від ресурсу");
        model.TotalCost = ParseNumber(costText, "Загальні витрати на ресурс");
        return model.Coefficient();
    }

    private static double ParseNumber(string text, string fieldName)
    {
        string normalized = (text ?? string.Empty).Trim().Replace(',', '.');
        if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            || !double.IsFinite(value))
        {
            throw new FormatException($"{fieldName}: введіть числове значення.");
        }
        return value;
    }
}
