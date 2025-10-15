using System;

namespace MauiCalculator.Services;

public static class CalculatorService
{
    public static double SafeDivide(double a, double b)
    {
        if (Math.Abs(b) < double.Epsilon)
            throw new DivideByZeroException("Bölen sıfır olamaz.");
        return a / b;
    }

    public static double Pow(double a, double b) => Math.Pow(a, b);
    public static double Sqrt(double a) => Math.Sqrt(a);
    public static double Exp(double a) => Math.Exp(a);
    public static double Log(double a) => Math.Log10(a);
    public static double Ln(double a) => Math.Log(a);
    public static double Sin(double a) => Math.Sin(a);
    public static double Cos(double a) => Math.Cos(a);
    public static double Tan(double a) => Math.Tan(a);
}
