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
        return Math.sqrt(Math.pow(real, 2) + Math.pow(imaginary, 2));
    }

    ComplexNumber add(ComplexNumber other) {
        return new ComplexNumber(this.real + other.getReal(), this.imaginary + other.getImaginary());
    }

    ComplexNumber subtract(ComplexNumber other) {
        return new ComplexNumber(this.real - other.getReal(), this.imaginary - other.getImaginary());
    }

    ComplexNumber multiply(ComplexNumber other) {
        double real = this.real * other.getReal() - this.imaginary * other.getImaginary();
        double imaginary = this.real * other.getImaginary() + this.imaginary * other.getReal();
        return new ComplexNumber(real, imaginary);
    }

    ComplexNumber divide(ComplexNumber other) {
        double denominator = Math.pow(other.getReal(), 2) + Math.pow(other.getImaginary(), 2);
        double real = (this.real * other.getReal() + this.imaginary * other.getImaginary()) / denominator;
        double imaginary = (this.imaginary * other.getReal() - this.real * other.getImaginary()) / denominator;
        return new ComplexNumber(real, imaginary);
    }

    ComplexNumber conjugate() {
        return new ComplexNumber(this.real, -this.imaginary);
    }

    ComplexNumber exponentialOf() {
        double e = Math.exp(this.real);
        double cos = Math.cos(this.imaginary);
        double sin = Math.sin(this.imaginary);
        return new ComplexNumber(e * cos, e * sin);
    }
}