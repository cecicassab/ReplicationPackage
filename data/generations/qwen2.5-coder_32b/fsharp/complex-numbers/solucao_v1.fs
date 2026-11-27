module ComplexNumbers

let create real imaginary = (real, imaginary)

let mul (a1, b1) (a2, b2) = (a1 * a2 - b1 * b2, a1 * b2 + b1 * a2)

let add (a1, b1) (a2, b2) = (a1 + a2, b1 + b2)

let sub (a1, b1) (a2, b2) = (a1 - a2, b1 - b2)

let div (a1, b1) (a2, b2) = 
    let denom = a2 * a2 + b2 * b2
    ((a1 * a2 + b1 * b2) / denom, (b1 * a2 - a1 * b2) / denom)

let abs (a, b) = sqrt (a * a + b * b)

let conjugate (a, b) = (a, -b)

let real (a, _) = a

let imaginary (_, b) = b

let exp (a, b) = (exp a * cos b, exp a * sin b)