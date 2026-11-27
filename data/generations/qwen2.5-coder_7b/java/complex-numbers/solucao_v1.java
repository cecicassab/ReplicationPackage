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
        double newReal = real + other.real;
        double newImaginary = imaginary + other.imaginary;
        return new ComplexNumber(newReal, newImaginary);
    }

    ComplexNumber subtract(ComplexNumber other) {
        double newReal = real - other.real;
        double newImaginary = imaginary - other.imaginary;
        return new ComplexNumber(newReal, newImaginary);
    }

    ComplexNumber multiply(ComplexNumber other) {
        double newReal = real * other.real - imaginary * other.imaginary;
        double newImaginary = real * other.imaginary + imaginary * other.real;
        return new ComplexNumber(newReal, newImaginary);
    }

    ComplexNumber divide(ComplexNumber other) {
        double denominator = other.real * other.real + other.imaginary * other.imaginary;
        double newReal = (real * other.real + imaginary * other.imaginary) / denominator;
        double newImaginary = (imaginary * other.real - real * other.imaginary) / denominator;
        return new ComplexNumber(newReal, newImaginary);
    }

    ComplexNumber conjugate() {
        return new ComplexNumber(real, -imaginary);
    }

    ComplexNumber exponentialOf() {
        double magnitude = Math.exp(real);
        double angle = imaginary;
        double newReal = magnitude * Math.cos(angle);
        double newImaginary = magnitude * Math.sin(angle);
        return new ComplexNumber(newReal, newImaginary);
    }
}