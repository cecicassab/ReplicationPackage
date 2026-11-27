import math

class ComplexNumber:
    def __init__(self, real, imaginary):
        self.real = real
        self.imaginary = imaginary

    def __eq__(self, other):
        return self.real == other.real and self.imaginary == other.imaginary

    def __add__(self, other):
        return ComplexNumber(self.real + other.real, self.imaginary + other.imaginary)

    def __mul__(self, other):
        a, b, c, d = self.real, self.imaginary, other.real, other.imaginary
        return ComplexNumber(a * c - b * d, b * c + a * d)

    def __sub__(self, other):
        return ComplexNumber(self.real - other.real, self.imaginary - other.imaginary)

    def __truediv__(self, other):
        a, b, c, d = self.real, self.imaginary, other.real, other.imaginary
        denominator = c**2 + d**2
        return ComplexNumber((a * c + b * d) / denominator, (b * c - a * d) / denominator)

    def __abs__(self):
        return math.sqrt(self.real**2 + self.imaginary**2)

    def conjugate(self):
        return ComplexNumber(self.real, -self.imaginary)

    def exp(self):
        exp_real = math.exp(self.real)
        cos_imag = math.cos(self.imaginary)
        sin_imag = math.sin(self.imaginary)
        return ComplexNumber(exp_real * cos_imag, exp_real * sin_imag)