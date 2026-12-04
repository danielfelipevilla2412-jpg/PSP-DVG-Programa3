using System.Globalization;
using Programa3.Models;
using PairList = Programa3.DataStructures.LinkedList<Programa3.Models.DataPair>;

namespace Programa3.Infrastructure;

/// <summary>
/// Lee y valida archivos de pares de números reales.
/// </summary>
public sealed class FileReader
{
    public PairList ReadPairs(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException(
                "La ruta del archivo no puede estar vacía.",
                nameof(path));

        var pairs = new PairList();
        int lineNumber = 0;

        foreach (string line in File.ReadLines(path))
        {
            lineNumber++;

            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] values = line.Split(
                ';', StringSplitOptions.TrimEntries);

            if (values.Length != 2)
                throw new FormatException(
                    $"Formato incorrecto en la línea {lineNumber}.");

            if (!TryParseNumber(values[0], out double x) ||
                !TryParseNumber(values[1], out double y))
            {
                throw new FormatException(
                    $"Datos inválidos en la línea {lineNumber}.");
            }

            pairs.Add(new DataPair(x, y));
        }

        if (pairs.Count < 2)
            throw new InvalidOperationException(
                "El archivo debe contener al menos dos pares.");

        return pairs;
    }

    public static bool TryParseNumber(
        string? value, out double number)
    {
        return double.TryParse(
            value,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out number)
            && double.IsFinite(number);
    }
}
