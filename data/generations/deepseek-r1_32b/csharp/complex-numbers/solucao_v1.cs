public struct ComplexNumber
{
    private readonly double _real;
    private readonly double _imaginary;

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
        return new ComplexNumber(
            _real + other._real,
            _imaginary + other._imaginary
        );
    }

    public ComplexNumber Sub(ComplexNumber other)
    {
        return new ComplexNumber(
            _real - other._real,
            _imaginary - other._imaginary
        );
    }

    public ComplexNumber Mul(ComplexNumber other)
    {
        double newReal = _real * other._real - _imaginary * other._imaginary;
        double newImaginary = _imaginary * other._real + _real * other._imaginary;
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber Div(ComplexNumber other)
    {
        double denominator = other._real * other._real + other._imaginary * other._imaginary;
        if (denominator == 0)
        {
            throw new DivideByZeroException();
        }
        double newReal = (_real * other._real + _imaginary * other._imaginary) / denominator;
        double newImaginary = (_imaginary * other._real - _real * other._imaginary) / denominator;
        return new ComplexNumber(newReal, newImaginary);
    }

    public double Abs()
    {
        return Math.Sqrt(_real * _real + _imaginary * _imaginary);
    }

    public ComplexNumber Conjugate()
    {
        return new ComplexNumber(_real, -_imaginary);
    }

    public ComplexNumber Exp()
    {
        double ePower = Math.Exp(_real);
        double cosValue = Math.Cos(_imaginary);
        double sinValue = Math.Sin(_imaginary);
        return new ComplexNumber(ePower * cosValue, ePower * sinValue);
    }
}