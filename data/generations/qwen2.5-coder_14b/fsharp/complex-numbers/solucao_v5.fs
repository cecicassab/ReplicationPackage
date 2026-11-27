module ComplexNumbers

type Complex = { real: float; imaginary: float }

let create real imaginary = { real = real; imaginary = imaginary }

let mul z1 z2 =
    { real = z1.real * z2.real - z1.imaginary * z2.imaginary
      imaginary = z1.real * z2.imaginary + z1.imaginary * z2.real }

let add z1 z2 =
    { real = z1.real + z2.real
      imaginary = z1.imaginary + z2.imaginary }

let sub z1 z2 =
    { real = z1.real - z2.real
      imaginary = z1.imaginary - z2.imaginary }

let div z1 z2 =
    let denominator = z2.real * z2.real + z2.imaginary * z2.imaginary
    { real = (z1.real * z2.real + z1.imaginary * z2.imaginary) / denominator
      imaginary = (z1.imaginary * z2.real - z1.real * z2.imaginary) / denominator }

let abs z =
    sqrt (z.real * z.real + z.imaginary * z.imaginary)

let conjugate z =
    { real = z.real; imaginary = -z.imaginary }

let real z = z.real

let imaginary z = z.imaginary

let exp z =
    let eReal = exp z.real
    { real = eReal * cos z.imaginary
      imaginary = eReal * sin z.imaginary }