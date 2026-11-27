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
        double a = real;
        double b = imaginary;
        double c = other.getReal();
        double d = other.getImaginary();
        double newReal = a * c - b * d;
        double newImaginary = b * c + a * d;
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber divide(ComplexNumber other) {
        double c = other.getReal();
        double d = other.getImaginary();
        double denominator = c * c + d * d;
        double a = real;
        double b = imaginary;
        double newReal = (a * c + b * d) / denominator;
        double newImaginary = (b * c - a * d) / denominator;
        return new ComplexNumber(newReal, newImaginary);
    }

    public ComplexNumber conjugate() {
        return new ComplexNumber(real, -imaginary);
    }

    public ComplexNumber exponentialOf() {
        double a = real;
        double b = imaginary;
        double eA = Math.exp(a);
        double cosB = Math.cos(b);
        double sinB = Math.sin(b);
        double newReal = eA * cosB;
        double newImaginary = eA * sinB;
        return new ComplexNumber(newReal, newImaginary);
    }
}