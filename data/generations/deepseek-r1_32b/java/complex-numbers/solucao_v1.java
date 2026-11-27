class ComplexNumber {

    private double real;
    private double imaginary;

    ComplexNumber(double real, double imaginary) {
        this.real = real;
        this.imaginary = imaginary;
    }

    double getReal() {
        return real;
    }

    double getImaginary() {
        return imaginary;
    }

    double abs() {
        return Math.sqrt(real * real + imaginary * imaginary);
    }

    ComplexNumber add(ComplexNumber other) {
        double newReal = this.real + other.getReal();
        double newImaginary = this.imaginary + other.getImaginary();
        return new ComplexNumber(newReal, newImaginary);
    }

    ComplexNumber subtract(ComplexNumber other) {
        double newReal = this.real - other.getReal();
        double newImaginary = this.imaginary - other.getImaginary();
        return new ComplexNumber(newReal, newImaginary);
    }

    ComplexNumber multiply(ComplexNumber other) {
        double realPart = this.real * other.getReal() - this.imaginary * other.getImaginary();
        double imaginaryPart = this.real * other.getImaginary() + this.imaginary * other.getReal();
        return new ComplexNumber(realPart, imaginaryPart);
    }

    ComplexNumber divide(ComplexNumber other) {
        double denominator = other.getReal() * other.getReal() + other.getImaginary() * other.getImaginary();
        if (denominator == 0) {
            throw new ArithmeticException("Division by zero.");
        }
        double realPart = (this.real * other.getReal() + this.imaginary * other.getImaginary()) / denominator;
        double imaginaryPart = (this.imaginary * other.getReal() - this.real * other.getImaginary()) / denominator;
        return new ComplexNumber(realPart, imaginaryPart);
    }

    ComplexNumber conjugate() {
        return new ComplexNumber(this.real, -this.imaginary);
    }

    ComplexNumber exponentialOf() {
        double a = this.real;
        double b = this.imaginary;
        double eA = Math.exp(a);
        double cosB = Math.cos(b);
        double sinB = Math.sin(b);
        double newReal = eA * cosB;
        double newImaginary = eA * sinB;
        return new ComplexNumber(newReal, newImaginary);
    }
}