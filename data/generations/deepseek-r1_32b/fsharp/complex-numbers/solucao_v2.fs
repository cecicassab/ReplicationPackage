module ComplexNumbers

let create real imaginary = (real, imaginary)

let mul z1 z2 = 
    let (a, b) = z1
    let (c, d) = z2
    (a * c - b * d, b * c + a * d)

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
    ( (a * c + b * d) / denominator, (b * c - a * d) / denominator )

let abs z = 
    let (a, b) = z
    sqrt (a * a + b * b)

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
    (e_a * Math.Cos(b), e_a * Math.Sin(b))