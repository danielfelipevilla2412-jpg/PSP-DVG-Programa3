using System.Globalization;
using Programa3.Models;
using Programa3.Infrastructure;

namespace Programa3.Presentation;

public sealed class ConsoleUI
{
    private const string Red = "\u001b[38;2;255;0;60m";
    private const string White = "\u001b[38;2;245;245;245m";
    private const string Gray = "\u001b[38;2;128;128;128m";
    private const string Reset = "\u001b[0m";

    private readonly bool _supportsAnsi =
        !Console.IsOutputRedirected &&
        Environment.GetEnvironmentVariable("TERM") != "dumb" &&
        (Environment.GetEnvironmentVariable("TERM") != null ||
         Environment.GetEnvironmentVariable("WT_SESSION") != null);

    public void ShowMenu()
    {
        Console.WriteLine();
        ShowSeparator();
        WriteStyled("PSP_03 | REGRESSION ENGINE", Red);
        WriteStyled("Personal Software Process - Programa 3", Gray);
        ShowSeparator();

        WriteStyled("[01] Ejecutar pruebas oficiales", White);
        WriteStyled("[02] Ingresar datos manualmente", White);
        WriteStyled("[03] Cargar archivo de datos", White);
        WriteStyled("[00] Salir", Gray);

        ShowSeparator();
    }

    public string? RequestOption()
    {
        Console.Write("Seleccione una opcion: ");
        return Console.ReadLine()?.Trim();
    }

    public string? RequestFilePath()
    {
        Console.Write("Ruta del archivo: ");
        return Console.ReadLine()?.Trim().Trim('"');
    }

    public double RequestNumber(string message)
    {
        while (true)
        {
            Console.Write(message);

            string? input = Console.ReadLine();

            if (input is null)
                throw new EndOfStreamException(
                    "Entrada finalizada.");

            if (FileReader.TryParseNumber(input, out double number))
                return number;

            ShowError("Ingrese un numero real valido.");
        }
    }

    public int RequestCount()
    {
        while (true)
        {
            Console.Write("Cantidad de pares: ");

            string? input = Console.ReadLine();

            if (input is null)
                throw new EndOfStreamException(
                    "Entrada finalizada.");

            if (int.TryParse(input, out int count) && count >= 2)
                return count;

            ShowError("Ingrese una cantidad entera mayor o igual a 2.");
        }
    }

    public void ShowResults(string title, RegressionResult result)
    {
        Console.WriteLine();
        ShowSeparator();
        WriteStyled(title, Red);
        ShowSeparator();

        Console.WriteLine($"Cantidad de pares : {result.Count}");
        Console.WriteLine($"Beta 0            : {Format(result.Beta0)}");
        Console.WriteLine($"Beta 1            : {Format(result.Beta1)}");
        Console.WriteLine($"Correlacion (r)   : {Format(result.R)}");
        Console.WriteLine($"Determinacion (r2): {Format(result.R2)}");
        Console.WriteLine($"Valor Xk          : {Format(result.Xk)}");
        Console.WriteLine($"Prediccion Yk     : {Format(result.Prediction)}");

        ShowSeparator();
    }

    public void ShowError(string message)
    {
        WriteStyled($"[ERROR] {message}", Red);
    }

    public void ShowMessage(string message)
    {
        WriteStyled(message, White);
    }

    private static string Format(double? value)
    {
        return value?.ToString(
            "0.000000",
            CultureInfo.InvariantCulture)
            ?? "Indefinido";
    }

    private void ShowSeparator()
    {
        WriteStyled(new string('=', 58), Red);
    }

    private void WriteStyled(string message, string color)
    {
        Console.WriteLine(
            _supportsAnsi
                ? $"{color}{message}{Reset}"
                : message);
    }
}
