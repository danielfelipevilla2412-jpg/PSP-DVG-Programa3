namespace Programa3.Models;

/// <summary>
/// Representa los resultados de regresión lineal
/// y correlación estadística.
/// </summary>
public sealed record RegressionResult(
    int Count,
    double Beta0,
    double Beta1,
    double? R,
    double? R2,
    double Xk,
    double Prediction
);
