module ComplexNumbers

let create real imaginary = (real, imaginary)

let mul z1 z2 =
    let (a, b) = z1
    let (c, d) = z2
    (a * c - b * d, a * d + b * c)

let add z1 z2 =
    let (a, b) = z1
    let (c, d) = z2
    (a + c, b + d)

let sub z1 z2 =
    let (a, b) = z1
    let (c, d) = z2
    (a - c, b - d)

let div z1 z2 =
    let (a, b) = z1
    let (c, d) = z2
    let denominator = c * c + d * d
    if denominator = 0.0 then failwith "Division by zero"
    let realPart = (a * c + b * d) / denominator
    let imaginaryPart = (b * c - a * d) / denominator
    (realPart, imaginaryPart)

let abs z =
    let (a, b) = z
    Math.Sqrt(a * a + b * b)

let conjugate z =
    let (a, b) = z
    (a, -b)

let real z =
    let (a, _) = z
    a

let imaginary z =
    let (_, b) = z
    b

let exp z =
    let (a, b) = z
    let e_a = Math.Exp(a)
    let cos_b = Math.Cos(b)
    let sin_b = Math.Sin(b)
    (e_a * cos_b, e_a * sin_b)