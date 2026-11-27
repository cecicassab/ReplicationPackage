using System;

public struct ComplexNumber
{
    private double _real;
    private double _imaginary;

    public ComplexNumber(double real, double imaginary)
    {
        _real = real;
        _imaginary = imaginary;
    }

    public double Real()
    {
        return _real;
    }

    public double Imaginary()
    {
        return _imaginary;
    }

    public ComplexNumber Add(ComplexNumber other)
    {
        double newReal = this.Real() + other.Real();
        double newImaginary = this.Imaginary() + other.Imaginary();
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber Sub(ComplexNumber other)
    {
        double newReal = this.Real() - other.Real();
        double newImaginary = this.Imaginary() - other.Imaginary();
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber Mul(ComplexNumber other)
    {
        double a = this.Real();
        double b = this.Imaginary();
        double c = other.Real();
        double d = other.Imaginary();
        double newReal = a * c - b * d;
        double newImaginary = b * c + a * d;
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber Div(ComplexNumber other)
    {
        double a = this.Real();
        double b = this.Imaginary();
        double c = other.Real();
        double d = other.Imaginary();
        double denominator = c * c + d * d;
        if (denominator == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero complex number.");
        }
        double newReal = (a * c + b * d) / denominator;
        double newImaginary = (b * c - a * d) / denominator;
        return new ComplexNumber(newReal, newImaginary);
    }

    public double Abs()
    {
        double a = this.Real();
        double b = this.Imaginary();
        return Math.Sqrt(a * a + b * b);
    }

    public ComplexNumber Conjugate()
    {
        return new ComplexNumber(this.Real(), -this.Imaginary());
    }

    public ComplexNumber Exp()
    {
        double a = this.Real();
        double b = this.Imaginary();
        double eA = Math.Exp(a);
        double cosB = Math.Cos(b);
        double sinB = Math.Sin(b);
        double newReal = eA * cosB;
        double newImaginary = eA * sinB;
        return new ComplexNumber(newReal, newImaginary);
    }
}