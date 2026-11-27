using System;

public struct ComplexNumber
{
    public double Real { get; }
    public double Imaginary { get; }

    public ComplexNumber(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    public double Real()
    {
        return Real;
    }

    public double Imaginary()
    {
        return Imaginary;
    }

    public ComplexNumber Mul(ComplexNumber other)
    {
        double a = Real * other.Real - Imaginary * other.Imaginary;
        double b = Real * other.Imaginary + Imaginary * other.Real;
        return new ComplexNumber(a, b);
    }

    public ComplexNumber Add(ComplexNumber other)
    {
        double a = Real + other.Real;
        double b = Imaginary + other.Imaginary;
        return new ComplexNumber(a, b);
    }

    public ComplexNumber Sub(ComplexNumber other)
    {
        double a = Real - other.Real;
        double b = Imaginary - other.Imaginary;
        return new ComplexNumber(a, b);
    }

    public ComplexNumber Div(ComplexNumber other)
    {
        double denominator = other.Real * other.Real + other.Imaginary * other.Imaginary;
        double a = (Real * other.Real + Imaginary * other.Imaginary) / denominator;
        double b = (Imaginary * other.Real - Real * other.Imaginary) / denominator;
        return new ComplexNumber(a, b);
    }

    public double Abs()
    {
        return Math.Sqrt(Real * Real + Imaginary * Imaginary);
    }

    public ComplexNumber Conjugate()
    {
        return new ComplexNumber(Real, -Imaginary);
    }

    public ComplexNumber Exp()
    {
        double expReal = Math.Exp(Real);
        double cosImag = Math.Cos(Imaginary);
        double sinImag = Math.Sin(Imaginary);
        double a = expReal * cosImag;
        double b = expReal * sinImag;
        return new ComplexNumber(a, b);
    }
}