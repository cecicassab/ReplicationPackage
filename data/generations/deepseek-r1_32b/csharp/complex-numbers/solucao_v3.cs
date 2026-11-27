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
        return Math.Sqrt(Real() * Real() + Imaginary() * Imaginary());
    }

    public ComplexNumber Conjugate()
    {
        return new ComplexNumber(Real(), -Imaginary());
    }

    public ComplexNumber Exp()
    {
        double a = Real();
        double b = Imaginary();
        double eA = Math.Exp(a);
        double cosB = Math.Cos(b);
        double sinB = Math.Sin(b);
        double newReal = eA * cosB;
        double newImaginary = eA * sinB;
        return new ComplexNumber(newReal, newImaginary);
    }
}