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
        return this.real;
    }

    public double Imaginary()
    {
        return this.imaginary;
    }

    public ComplexNumber Mul(ComplexNumber other)
    {
        double real = this.real * other.real - this.imaginary * other.imaginary;
        double imaginary = this.real * other.imaginary + this.imaginary * other.real;
        return new ComplexNumber(real, imaginary);
    }

    public ComplexNumber Add(ComplexNumber other)
    {
        double real = this.real + other.real;
        double imaginary = this.imaginary + other.imaginary;
        return new ComplexNumber(real, imaginary);
    }

    public ComplexNumber Sub(ComplexNumber other)
    {
        double real = this.real - other.real;
        double imaginary = this.imaginary - other.imaginary;
        return new ComplexNumber(real, imaginary);
    }

    public ComplexNumber Div(ComplexNumber other)
    {
        double denominator = other.real * other.real + other.imaginary * other.imaginary;
        double real = (this.real * other.real + this.imaginary * other.imaginary) / denominator;
        double imaginary = (this.imaginary * other.real - this.real * other.imaginary) / denominator;
        return new ComplexNumber(real, imaginary);
    }

    public double Abs()
    {
        return Math.Sqrt(this.real * this.real + this.imaginary * this.imaginary);
    }

    public ComplexNumber Conjugate()
    {
        return new ComplexNumber(this.real, -this.imaginary);
    }
    
    public ComplexNumber Exp()
    {
        double expReal = Math.Exp(this.real);
        double expImaginary = Math.Exp(this.imaginary);
        double cosImaginary = Math.Cos(this.imaginary);
        double sinImaginary = Math.Sin(this.imaginary);
        double real = expReal * cosImaginary;
        double imaginary = expReal * sinImaginary;
        return new ComplexNumber(real, imaginary);
    }
}