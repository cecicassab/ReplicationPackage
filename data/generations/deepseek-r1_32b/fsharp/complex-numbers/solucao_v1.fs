module ComplexNumbers

open System.Math

let create real imaginary = (real, imaginary)

let mul z1 z2 =
    let a, b = z1
    let c, d = z2
    (a * c - b * d, a * d + b * c)

let add z1 z2 =
    let a, b = z1
    let c, d = z2
    (a + c, b + d)

let sub z1 z2 =
    let a, b = z1
    let c, d = z2
    (a - c, b - d)

let div z1 z2 =
    let a, b = z1
    let c, d = z2
    let denominator = c * c + d * d
    if denominator = 0.0 then failwith "Division by zero"
    let realPart = (a * c + b * d) / denominator
    let imaginaryPart = (b * c - a * d) / denominator
    (realPart, imaginaryPart)

let abs z =
    let a, b = z
    sqrt (a * a + b * b)

let conjugate z =
    let a, b = z
    (a, -b)

let real z = let a, b = z in a

let imaginary z = let a, b = z in b

let exp z =
    let a, b = z
    let e_a = exp a
    let realPart = e_a * cos b
    let imaginaryPart = e_a * sin b
    (realPart, imaginaryPart)