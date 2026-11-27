module Series

let slices (str:string) length =
    let rec slices' (str:string) length index acc =
        match length, str.Length - index with
        | _, _ when length > str.Length -> acc
        | _, _ when length < 0 -> acc
        | _, _ when length = 0 -> str.[index..] :: acc
        | _, _ -> slices' str length (index + 1) (str.[index..index + length - 1] :: acc)
    slices' str length 0 []