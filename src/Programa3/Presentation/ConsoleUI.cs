using System.Globalization;
using Programa3.Models;
using Programa3.Infrastructure;

namespace Programa3.Presentation;

public sealed class ConsoleUI
{
    private const string Red = "\u001b[38;2;255;0;60m";
    private const string White = "\u001b[38;2;245;245;245m";
    private const string Gray = "\u001b[38;2;150;150;150m";
    private const string Green = "\u001b[38;2;46;204;113m";
    private const string Bold = "\u001b[1m";
    private const string Reset = "\u001b[0m";

    private const int Width = 66;

    private readonly bool _supportsAnsi =
        !Console.IsOutputRedirected &&
        Environment.GetEnvironmentVariable("TERM") != "dumb" &&
        (Environment.GetEnvironmentVariable("TERM") != null ||
         Environment.GetEnvironmentVariable("WT_SESSION") != null);

    public void ShowMenu()
    {
        Console.WriteLine();

        Border();
        Panel("PERSONAL SOFTWARE PROCESS / 03", Gray);
        Panel("REGRESSION ENGINE", Red + Bold);
        Panel("LINEAR REGRESSION & CORRELATION", White);
        Border();

        Console.WriteLine();
        WriteStyled("  01 // PANEL DE OPERACIONES", Red + Bold);

        Border();
        MenuOption("01", "Ejecutar pruebas oficiales");
        MenuOption("02", "Ingresar datos manualmente");
        MenuOption("03", "Cargar archivo de datos");
        MenuOption("00", "Salir del programa");
        Border();

        WriteStyled("  [LISTO] SISTEMA OPERATIVO | PSP_03", Gray);
        Console.WriteLine();
    }

    public string? RequestOption()
    {
        Prompt("Seleccione una opcion");
        return Console.ReadLine()?.Trim();
    }

    public string? RequestFilePath()
    {
        Console.WriteLine();
        WriteStyled("  03 // CARGA DE ARCHIVO", Red + Bold);
        Border();
        WriteStyled("  Formato esperado: X;Y", Gray);
        WriteStyled("  Separador decimal: punto (.)", Gray);

        Prompt("Ruta del archivo");
        return Console.ReadLine()?.Trim().Trim('"');
    }

    public double RequestNumber(string message)
    {
        while (true)
        {
            Prompt(message.Trim().TrimEnd(':'));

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
        Console.WriteLine();
        WriteStyled("  02 // ENTRADA MANUAL", Red + Bold);
        Border();
        WriteStyled("  Minimo requerido: 2 pares de datos.", Gray);
        WriteStyled("  Separador decimal: punto (.)", Gray);

        while (true)
        {
            Prompt("Cantidad de pares");

            string? input = Console.ReadLine();

            if (input is null)
                throw new EndOfStreamException(
                    "Entrada finalizada.");

            if (int.TryParse(input, out int count) && count >= 2)
                return count;

            ShowError(
                "Ingrese una cantidad entera mayor o igual a 2.");
        }
    }

    public void ShowResults(string title, RegressionResult result)
    {
        Console.WriteLine();

        Border();
        Panel("RESULTADOS ESTADISTICOS", Red + Bold);
        Panel(title, White);
        Border();

        ResultRow("INDICADOR", "RESULTADO", Red + Bold);
        Border('-');

        ResultRow(
            "Cantidad de pares",
            result.Count.ToString(CultureInfo.InvariantCulture));

        ResultRow("Intercepto (Beta 0)", Format(result.Beta0));
        ResultRow("Pendiente (Beta 1)", Format(result.Beta1));
        ResultRow("Correlacion (r)", Format(result.R));
        ResultRow("Determinacion (r2)", Format(result.R2));
        ResultRow("Valor Xk", Format(result.Xk));

        Border();
        ResultRow(
            "PREDICCION Yk",
            Format(result.Prediction),
            Red + Bold);
        Border();

        if (result.R is null)
        {
            WriteStyled(
                "  [AVISO] Correlacion indefinida.",
                Gray);
        }

        WriteStyled(
            "  [OK] Calculo completado correctamente.",
            Green);

        Console.WriteLine();
    }

    public void ShowError(string message)
    {
        Console.WriteLine();
        WriteStyled($"  [ERROR] {message}", Red + Bold);
        Console.WriteLine();
    }

    public void ShowMessage(string message)
    {
        Console.WriteLine();

        if (message.StartsWith(
            "Par de datos",
            StringComparison.Ordinal))
        {
            Border('-');
            WriteStyled($"  >> {message}", Red + Bold);
        }
        else
        {
            WriteStyled($"  [INFO] {message}", White);
        }
    }

    private static string Format(double? value)
    {
        return value?.ToString(
            "0.000000",
            CultureInfo.InvariantCulture)
            ?? "Indefinido";
    }

    private void Border(char character = '=')
    {
        WriteStyled(
            "+" + new string(character, Width - 2) + "+",
            Red);
    }

    private void Panel(string message, string color)
    {
        WriteInline("| ", Red);
        WriteInline(message.PadRight(Width - 4), color);
        WriteStyled(" |", Red);
    }

    private void MenuOption(string number, string description)
    {
        string option = $"[{number}]";

        WriteInline("| ", Red);
        WriteInline(option, Red + Bold);
        WriteInline(
            ("  " + description).PadRight(
                Width - 4 - option.Length),
            number == "00" ? Gray : White);
        WriteStyled(" |", Red);
    }

    private void ResultRow(
        string label,
        string value,
        string color = White)
    {
        int available = Width - 4;
        int labelWidth = 29;
        int valueWidth = available - labelWidth;

        if (value.Length > valueWidth)
        {
            Panel(label, color);
            WriteStyled($"  {value}", color);
            return;
        }

        WriteInline("| ", Red);
        WriteInline(label.PadRight(labelWidth), color);
        WriteInline(value.PadLeft(valueWidth), color);
        WriteStyled(" |", Red);
    }

    private void Prompt(string message)
    {
        WriteInline($"  {message} ", White);
        WriteInline("> ", Red + Bold);
    }

    private void WriteInline(string message, string color)
    {
        Console.Write(
            _supportsAnsi
                ? $"{color}{message}{Reset}"
                : message);
    }

    private void WriteStyled(string message, string color)
    {
        Console.WriteLine(
            _supportsAnsi
                ? $"{color}{message}{Reset}"
                : message);
    }
}
