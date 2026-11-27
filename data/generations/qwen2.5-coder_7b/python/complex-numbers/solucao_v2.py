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
        a, b = self.real, self.imaginary
        c, d = other.real, other.imaginary
        return ComplexNumber(a * c - b * d, b * c + a * d)

    def __sub__(self, other):
        return ComplexNumber(self.real - other.real, self.imaginary - other.imaginary)

    def __truediv__(self, other):
        a, b = self.real, self.imaginary
        c, d = other.real, other.imaginary
        denominator = c**2 + d**2
        return ComplexNumber((a * c + b * d) / denominator, (b * c - a * d) / denominator)

    def __abs__(self):
        return math.sqrt(self.real**2 + self.imaginary**2)

    def conjugate(self):
        return ComplexNumber(self.real, -self.imaginary)

    def exp(self):
        a, b = self.real, self.imaginary
        return ComplexNumber(math.exp(a) * math.cos(b), math.exp(a) * math.sin(b))