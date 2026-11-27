module ComplexNumbers

let create real imaginary = { Real = real; Imaginary = imaginary }

let mul z1 z2 =
    let a = z1.Real
    let b = z1.Imaginary
    let c = z2.Real
    let d = z2.Imaginary
    create (a * c - b * d) (b * c + a * d)

let add z1 z2 =
    create (z1.Real + z2.Real) (z1.Imaginary + z2.Imaginary)

let sub z1 z2 =
    create (z1.Real - z2.Real) (z1.Imaginary - z2.Imaginary)

let div z1 z2 =
    let a = z1.Real
    let b = z1.Imaginary
    let c = z2.Real
    let d = z2.Imaginary
    let denominator = c * c + d * d
    create ((a * c + b * d) / denominator) ((b * c - a * d) / denominator)

let abs z =
    System.Math.Sqrt(z.Real * z.Real + z.Imaginary * z.Imaginary)

let conjugate z =
    create z.Real (-z.Imaginary)

let real z = z.Real

let imaginary z = z.Imaginary

let exp z =
    let a = z.Real
    let b = z.Imaginary
    let realPart = System.Math.Exp(a) * System.Math.Cos(b)
    let imaginaryPart = System.Math.Exp(a) * System.Math.Sin(b)
    create realPart imaginaryPart