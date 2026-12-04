using Programa3.Models;
using Programa3.Services;
using Programa3.Infrastructure;
using Programa3.Presentation;
using PairList = Programa3.DataStructures.LinkedList<Programa3.Models.DataPair>;

namespace Programa3;

internal static class Program
{
    private static readonly ConsoleUI UI = new();
    private static readonly FileReader Reader = new();
    private static readonly RegressionService Service = new();

    private static void Main()
    {
        while (true)
        {
            UI.ShowMenu();

            string? option = UI.RequestOption();

            try
            {
                switch (option)
                {
                    case "1":
                    case "01":
                        RunOfficialTests();
                        break;

                    case "2":
                    case "02":
                        ProcessManualInput();
                        break;

                    case "3":
                    case "03":
                        ProcessFile();
                        break;

                    case "0":
                    case "00":
                    case null:
                        UI.ShowMessage("Programa finalizado.");
                        return;

                    default:
                        UI.ShowError("Opcion no valida.");
                        break;
                }
            }
            catch (EndOfStreamException)
            {
                UI.ShowMessage("Entrada finalizada.");
                return;
            }
            catch (Exception ex) when (
                ex is IOException or
                ArithmeticException or
                UnauthorizedAccessException or
                ArgumentException or
                FormatException or
                InvalidOperationException or
                NotSupportedException)
            {
                UI.ShowError(ex.Message);
            }
        }
    }

    private static void RunOfficialTests()
    {
        string[] titles =
        {
            "TEST 01 - Proxy estimado vs. LOC reales",
            "TEST 02 - Proxy estimado vs. horas reales",
            "TEST 03 - LOC planificadas vs. LOC reales",
            "TEST 04 - LOC planificadas vs. horas reales"
        };

        for (int i = 0; i < titles.Length; i++)
        {
            string path = Path.Combine(
                AppContext.BaseDirectory,
                "data",
                $"test{i + 1:00}.txt");

            PairList pairs = Reader.ReadPairs(path);

            RegressionResult result =
                Service.Calculate(pairs, 386);

            UI.ShowResults(titles[i], result);
        }
    }

    private static void ProcessManualInput()
    {
        int count = UI.RequestCount();
        var pairs = new PairList();

        for (int i = 0; i < count; i++)
        {
            UI.ShowMessage($"Par de datos {i + 1}/{count}");

            double x = UI.RequestNumber("Valor X: ");
            double y = UI.RequestNumber("Valor Y: ");

            pairs.Add(new DataPair(x, y));
        }

        double xk = UI.RequestNumber("Valor Xk: ");

        UI.ShowResults(
            "REGRESION - ENTRADA MANUAL",
            Service.Calculate(pairs, xk));
    }

    private static void ProcessFile()
    {
        string? path = UI.RequestFilePath();

        if (string.IsNullOrWhiteSpace(path))
        {
            UI.ShowError("Debe ingresar una ruta valida.");
            return;
        }

        PairList pairs = Reader.ReadPairs(path);
        double xk = UI.RequestNumber("Valor Xk: ");

        UI.ShowResults(
            "REGRESION - ARCHIVO DE DATOS",
            Service.Calculate(pairs, xk));
    }
}
