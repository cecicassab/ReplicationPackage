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
        double a = this.real;
        double b = this.imaginary;
        double c = other.getReal();
        double d = other.getImaginary();
        double newReal = a * c - b * d;
        double newImaginary = b * c + a * d;
        return new ComplexNumber(newReal, newImaginary);
    }

    ComplexNumber divide(ComplexNumber other) {
        double c = other.getReal();
        double d = other.getImaginary();
        double denominator = c * c + d * d;
        if (denominator == 0) {
            throw new ArithmeticException("Division by zero complex number.");
        }
        double a = this.real;
        double b = this.imaginary;
        double newReal = (a * c + b * d) / denominator;
        double newImaginary = (b * c - a * d) / denominator;
        return new ComplexNumber(newReal, newImaginary);
    }

    ComplexNumber conjugate() {
        return new ComplexNumber(real, -imaginary);
    }

    ComplexNumber exponentialOf() {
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