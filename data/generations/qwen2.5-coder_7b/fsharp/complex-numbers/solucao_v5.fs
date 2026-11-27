module ComplexNumbers

type Complex = { Real: float; Imaginary: float }

let create real imaginary = { Real = real; Imaginary = imaginary }

let mul z1 z2 = 
    { Real = z1.Real * z2.Real - z1.Imaginary * z2.Imaginary
      Imaginary = z1.Real * z2.Imaginary + z1.Imaginary * z2.Real }

let add z1 z2 = 
    { Real = z1.Real + z2.Real
      Imaginary = z1.Imaginary + z2.Imaginary }

let sub z1 z2 = 
    { Real = z1.Real - z2.Real
      Imaginary = z1.Imaginary - z2.Imaginary }

let div z1 z2 = 
    let denominator = z2.Real * z2.Real + z2.Imaginary * z2.Imaginary
    { Real = (z1.Real * z2.Real + z1.Imaginary * z2.Imaginary) / denominator
      Imaginary = (z1.Imaginary * z2.Real - z1.Real * z2.Imaginary) / denominator }

let abs z = 
    sqrt (z.Real * z.Real + z.Imaginary * z.Imaginary)

let conjugate z = 
    { Real = z.Real
      Imaginary = -z.Imaginary }

let real z = z.Real

let imaginary z = z.Imaginary

let exp z = 
    let expA = exp z.Real
    let cosB = cos z.Imaginary
    let sinB = sin z.Imaginary
    { Real = expA * cosB
      Imaginary = expA * sinB }