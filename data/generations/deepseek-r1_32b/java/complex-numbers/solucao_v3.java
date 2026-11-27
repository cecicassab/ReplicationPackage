class ComplexNumber {
    private double real;
    private double imaginary;

    public ComplexNumber(double real, double imaginary) {
        this.real = real;
        this.imaginary = imaginary;
    }

    public double getReal() {
        return real;
    }

    public double getImaginary() {
        return imaginary;
    }

    public double abs() {
        return Math.sqrt(real * real + imaginary * imaginary);
    }

    public ComplexNumber add(ComplexNumber other) {
        double newReal = real + other.getReal();
        double newImaginary = imaginary + other.getImaginary();
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber subtract(ComplexNumber other) {
        double newReal = real - other.getReal();
        double newImaginary = imaginary - other.getImaginary();
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber multiply(ComplexNumber other) {
        double newReal = real * other.getReal() - imaginary * other.getImaginary();
        double newImaginary = imaginary * other.getReal() + real * other.getImaginary();
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber divide(ComplexNumber other) {
        double denominator = other.getReal() * other.getReal() + other.getImaginary() * other.getImaginary();
        double newReal = (real * other.getReal() + imaginary * other.getImaginary()) / denominator;
        double newImaginary = (imaginary * other.getReal() - real * other.getImaginary()) / denominator;
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber conjugate() {
        return new ComplexNumber(real, -imaginary);
    }

    public ComplexNumber exponentialOf() {
        double a = real;
        double b = imaginary;
        double eA = Math.exp(a);
        double realPart = eA * Math.cos(b);
        double imaginaryPart = eA * Math.sin(b);
        return new ComplexNumber(realPart, imaginaryPart);
    }
}