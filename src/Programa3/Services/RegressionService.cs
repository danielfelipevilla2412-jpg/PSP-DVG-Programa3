using Programa3.Models;
using PairList = Programa3.DataStructures.LinkedList<Programa3.Models.DataPair>;

namespace Programa3.Services;

public sealed class RegressionService
{
    public RegressionResult Calculate(PairList pairs, double xk)
    {
        ArgumentNullException.ThrowIfNull(pairs);

        if (pairs.Count < 2)
            throw new ArgumentException(
                "Se requieren al menos dos pares de datos.");

        if (!double.IsFinite(xk))
            throw new ArgumentException(
                "El valor Xk debe ser finito.");

        double sumX = 0;
        double sumY = 0;
        DataPair? firstPair = null;
        bool variesX = false;
        bool variesY = false;

        foreach (var pair in pairs)
        {
            if (pair is null || !double.IsFinite(pair.X) ||
                !double.IsFinite(pair.Y))
            {
                throw new ArgumentException(
                    "Los datos deben ser números finitos.");
            }

            firstPair ??= pair;
            variesX |= pair.X != firstPair.X;
            variesY |= pair.Y != firstPair.Y;

            sumX += pair.X;
            sumY += pair.Y;
        }

        int n = pairs.Count;

        double meanX = sumX / n;
        double meanY = sumY / n;

        double sxx = 0;
        double syy = 0;
        double sxy = 0;

        foreach (var pair in pairs)
        {
            double dx = pair.X - meanX;
            double dy = pair.Y - meanY;

            sxx += dx * dx;
            syy += dy * dy;
            sxy += dx * dy;
        }

        if (!double.IsFinite(sxx) ||
            !double.IsFinite(syy) ||
            !double.IsFinite(sxy))
        {
            throw new OverflowException(
                "Los datos exceden la capacidad numérica.");
        }

        if (!variesX)
            throw new InvalidOperationException(
                "La regresión es indefinida: X no presenta variación.");

        if (sxx == 0 || (variesY && syy == 0))
            throw new ArithmeticException(
                "La variacion es demasiado pequena para calcular la regresion.");

        if (!variesY)
        {
            meanY = firstPair!.Y;
            sxy = 0;
            syy = 0;
        }

        double beta1 = sxy / sxx;
        double beta0 = meanY - beta1 * meanX;

        double? r = !variesY
            ? null
            : Math.Clamp(
                sxy / Math.Sqrt(sxx) / Math.Sqrt(syy),
                -1.0, 1.0);

        double? r2 = r * r;

        double prediction = beta0 + beta1 * xk;

        if (!double.IsFinite(beta0) ||
            !double.IsFinite(beta1) ||
            !double.IsFinite(prediction))
        {
            throw new OverflowException(
                "El resultado excede la capacidad numérica.");
        }

        return new RegressionResult(
            n,
            beta0,
            beta1,
            r,
            r2,
            xk,
            prediction);
    }
}
