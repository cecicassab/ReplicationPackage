using System;

public struct ComplexNumber
{
    private double real;
    private double imaginary;

    public ComplexNumber(double real, double imaginary)
    {
        this.real = real;
        this.imaginary = imaginary;
    }

    public double Real()
    {
        return real;
    }

    public double Imaginary()
    {
        return imaginary;
    }

    public ComplexNumber Add(ComplexNumber other)
    {
        double newReal = this.real + other.real;
        double newImaginary = this.imaginary + other.imaginary;
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber Sub(ComplexNumber other)
    {
        double newReal = this.real - other.real;
        double newImaginary = this.imaginary - other.imaginary;
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber Mul(ComplexNumber other)
    {
        double a = this.real;
        double b = this.imaginary;
        double c = other.real;
        double d = other.imaginary;

        double newReal = a * c - b * d;
        double newImaginary = a * d + b * c;
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber Div(ComplexNumber other)
    {
        double a = this.real;
        double b = this.imaginary;
        double c = other.real;
        double d = other.imaginary;

        double denominator = c * c + d * d;
        if (denominator == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero complex number.");
        }

        double newReal = (a * c + b * d) / denominator;
        double newImaginary = (b * c - a * d) / denominator;
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber Conjugate()
    {
        return new ComplexNumber(this.real, -this.imaginary);
    }

    public double Abs()
    {
        return Math.Sqrt(this.real * this.real + this.imaginary * this.imaginary);
    }

    public ComplexNumber Exp()
    {
        double a = this.real;
        double b = this.imaginary;

        double eToA = Math.Exp(a);
        double cosB = Math.Cos(b);
        double sinB = Math.Sin(b);

        double newReal = eToA * cosB;
        double newImaginary = eToA * sinB;

        return new ComplexNumber(newReal, newImaginary);
    }
}