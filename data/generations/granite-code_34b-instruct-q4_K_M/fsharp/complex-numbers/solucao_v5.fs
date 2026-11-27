module ComplexNumbers

let create real imaginary = (real, imaginary)

let mul (z1r, z1i) (z2r, z2i) =
    (z1r * z2r - z1i * z2i, z1r * z2i + z1i * z2r)

let add (z1r, z1i) (z2r, z2i) =
    (z1r + z2r, z1i + z2i)

let sub (z1r, z1i) (z2r, z2i) =
    (z1r - z2r, z1i - z2i)

let div (z1r, z1i) (z2r, z2i) =
    let denominator = z2r * z2r + z2i * z2i
    ((z1r * z2r + z1i * z2i) / denominator, (z1i * z2r - z1r * z2i) / denominator)

let abs (z1r, z1i) =
    sqrt (z1r * z1r + z1i * z1i)

let conjugate (z1r, z1i) =
    (z1r, -z1i)

let real (z1r, _) =
    z1r

let imaginary (_, z1i) =
    z1i

let exp (z1r, z1i) =
    let expReal = exp z1r
    (expReal * cos z1i, expReal * sin z1i)