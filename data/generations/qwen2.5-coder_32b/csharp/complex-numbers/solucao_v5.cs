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

    public ComplexNumber Mul(ComplexNumber other)
    {
        double newReal = real * other.real - imaginary * other.imaginary;
        double newImaginary = real * other.imaginary + imaginary * other.real;
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber Add(ComplexNumber other)
    {
        double newReal = real + other.real;
        double newImaginary = imaginary + other.imaginary;
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber Sub(ComplexNumber other)
    {
        double newReal = real - other.real;
        double newImaginary = imaginary - other.imaginary;
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber Div(ComplexNumber other)
    {
        double denominator = other.real * other.real + other.imaginary * other.imaginary;
        double newReal = (real * other.real + imaginary * other.imaginary) / denominator;
        double newImaginary = (imaginary * other.real - real * other.imaginary) / denominator;
        return new ComplexNumber(newReal, newImaginary);
    }

    public double Abs()
    {
        return Math.Sqrt(real * real + imaginary * imaginary);
    }

    public ComplexNumber Conjugate()
    {
        return new ComplexNumber(real, -imaginary);
    }
    
    public ComplexNumber Exp()
    {
        double expReal = Math.Exp(real);
        double newReal = expReal * Math.Cos(imaginary);
        double newImaginary = expReal * Math.Sin(imaginary);
        return new ComplexNumber(newReal, newImaginary);
    }
}