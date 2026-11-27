module CryptoSquare

open System

let ciphertext (input: string) =
    let normalized = input.ToLower().Replace(" ", "").Replace(",", "")
    let size = int(Math.Ceiling(Math.Sqrt(float(normalized.Length))))
    let rows = Math.Max(size, normalized.Length / size)
    let columns = rows - (rows * rows - normalized.Length)
    let padding = String(' ', columns * rows - normalized.Length)
    let padded = normalized + padding
    let matrix =
        [| for i in 0 .. rows - 1 do
            yield padded.Substring(i * columns, columns) |]
    let result =
        String.Join(" ",
            [| for i in 0 .. columns - 1 do
                yield String.Join("",
                    [| for j in 0 .. rows - 1 do
                        yield matrix.[j].[i] |]) |])
    result