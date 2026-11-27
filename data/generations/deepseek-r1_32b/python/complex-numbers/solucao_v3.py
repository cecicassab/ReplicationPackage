import math

class ComplexNumber:
    def __init__(self, real, imaginary):
        self.real = real
        self.imaginary = imaginary

    def __eq__(self, other):
        if not isinstance(other, ComplexNumber):
            return False
        return self.real == other.real and self.imaginary == other.imaginary

    def __add__(self, other):
        return ComplexNumber(self.real + other.real, self.imaginary + other.imaginary)

    def __sub__(self, other):
        return ComplexNumber(self.real - other.real, self.imaginary - other.imaginary)

    def __mul__(self, other):
        real_part = self.real * other.real - self.imaginary * other.imaginary
        imaginary_part = self.imaginary * other.real + self.real * other.imaginary
        return ComplexNumber(real_part, imaginary_part)

    def __truediv__(self, other):
        if not isinstance(other, ComplexNumber):
            return NotImplemented
        denominator = other.real ** 2 + other.imaginary ** 2
        if denominator == 0:
            raise ZeroDivisionError("Cannot divide by zero complex number")
        real_part = (self.real * other.real + self.imaginary * other.imaginary) / denominator
        imaginary_part = (self.imaginary * other.real - self.real * other.imaginary) / denominator
        return ComplexNumber(real_part, imaginary_part)

    def __abs__(self):
        return math.sqrt(self.real ** 2 + self.imaginary ** 2)

    def conjugate(self):
        return ComplexNumber(self.real, -self.imaginary)

    def exp(self):
        e_a = math.exp(self.real)
        cos_b = math.cos(self.imaginary)
        sin_b = math.sin(self.imaginary)
        real_part = e_a * cos_b
        imaginary_part = e_a * sin_b
        return ComplexNumber(real_part, imaginary_part)