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
        if isinstance(other, ComplexNumber):
            return ComplexNumber(self.real + other.real, self.imaginary + other.imaginary)
        elif isinstance(other, (int, float)):
            return ComplexNumber(self.real + other, self.imaginary)
        else:
            return NotImplemented

    def __sub__(self, other):
        if isinstance(other, ComplexNumber):
            return ComplexNumber(self.real - other.real, self.imaginary - other.imaginary)
        elif isinstance(other, (int, float)):
            return ComplexNumber(self.real - other, self.imaginary)
        else:
            return NotImplemented

    def __mul__(self, other):
        if isinstance(other, ComplexNumber):
            a = self.real
            b = self.imaginary
            c = other.real
            d = other.imaginary
            real_part = a * c - b * d
            imaginary_part = b * c + a * d
            return ComplexNumber(real_part, imaginary_part)
        elif isinstance(other, (int, float)):
            return ComplexNumber(self.real * other, self.imaginary * other)
        else:
            return NotImplemented

    def __truediv__(self, other):
        if isinstance(other, ComplexNumber):
            a = self.real
            b = self.imaginary
            c = other.real
            d = other.imaginary
            denominator = c**2 + d**2
            if denominator == 0:
                raise ZeroDivisionError("Cannot divide by zero complex number")
            real_part = (a * c + b * d) / denominator
            imaginary_part = (b * c - a * d) / denominator
            return ComplexNumber(real_part, imaginary_part)
        elif isinstance(other, (int, float)):
            if other == 0:
                raise ZeroDivisionError("Cannot divide by zero")
            return ComplexNumber(self.real / other, self.imaginary / other)
        else:
            return NotImplemented

    def __abs__(self):
        return (self.real**2 + self.imaginary**2) ** 0.5

    def conjugate(self):
        return ComplexNumber(self.real, -self.imaginary)

    def exp(self):
        a = self.real
        b = self.imaginary
        e_a = math.exp(a)
        cos_b = math.cos(b)
        sin_b = math.sin(b)
        real_part = e_a * cos_b
        imaginary_part = e_a * sin_b
        return ComplexNumber(real_part, imaginary_part)